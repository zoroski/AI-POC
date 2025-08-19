/*
README
======
NuGet package: UglyToad.PdfPig

Build:
  dotnet build

Examples:
  dotnet run -- index ./docs
  dotnet run -- ask "What are the main API endpoints and prerequisites?"
  dotnet run -- ask "How do I authenticate?" -k 10 -m openai/gpt-4o-mini
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

class Program
{
    const int CHUNK_SIZE = 1200;
    const int CHUNK_OVERLAP = 200;
    const int MaxContextChars = 20_000;
    const string VdbFile = "vectordb.json";
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintHelp();
            return;
        }

        var cmd = args[0];
        if (cmd == "index" && args.Length >= 2)
        {
            await IndexAsync(args[1]);
        }
        else if (cmd == "ask" && args.Length >= 2)
        {
            int k = 8;
            string model = "openai/gpt-4o-mini";
            string question = args[1];
            for (int i = 2; i < args.Length; i++)
            {
                if (args[i] == "-k" && i + 1 < args.Length && int.TryParse(args[i + 1], out var val))
                {
                    k = val; i++;
                }
                else if (args[i] == "-m" && i + 1 < args.Length)
                {
                    model = args[i + 1]; i++;
                }
            }
            await AskAsync(question, k, model);
        }
        else
        {
            PrintHelp();
        }
    }

    static async Task IndexAsync(string folder)
    {
        var token = ReadTokenOrThrow();
        var org = Environment.GetEnvironmentVariable("GITHUB_ORG");
        var files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
                     || f.EndsWith(".md", StringComparison.OrdinalIgnoreCase)
                     || f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (files.Length == 0)
        {
            Console.WriteLine("No documents found.");
            return;
        }
        Console.WriteLine($"Found {files.Length} documents.");

        var items = new List<VectorItem>();
        foreach (var file in files)
        {
            if (file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                var pages = ExtractAllText(file);
                foreach (var p in pages)
                {
                    int chunkIndex = 0;
                    foreach (var chunk in ChunkText(p.Text, CHUNK_SIZE, CHUNK_OVERLAP))
                    {
                        items.Add(new VectorItem
                        {
                            Id = Guid.NewGuid(),
                            Source = Path.GetFileName(file),
                            Page = p.Page,
                            ChunkIndex = chunkIndex++,
                            Text = chunk
                        });
                    }
                }
            }
            else
            {
                var text = NormalizeWhitespace(File.ReadAllText(file));
                int chunkIndex = 0;
                foreach (var chunk in ChunkText(text, CHUNK_SIZE, CHUNK_OVERLAP))
                {
                    items.Add(new VectorItem
                    {
                        Id = Guid.NewGuid(),
                        Source = Path.GetFileName(file),
                        Page = 0,
                        ChunkIndex = chunkIndex++,
                        Text = chunk
                    });
                }
            }
        }
        Console.WriteLine($"Total chunks: {items.Count}.");

        var client = new GitHubModelsClient(token, org);
        const string embedModel = "openai/text-embedding-3-small";
        int batch = 64;
        for (int i = 0; i < items.Count; i += batch)
        {
            var slice = items.Skip(i).Take(batch).ToArray();
            var texts = slice.Select(s => s.Text).ToArray();
            var embs = await client.EmbedAsync(texts, embedModel);
            for (int j = 0; j < slice.Length; j++)
            {
                slice[j].Embedding = embs[j];
            }
            Console.Write('.');
        }
        Console.WriteLine();

        var db = new VectorDb { Items = items };
        db.Save(VdbFile);
        Console.WriteLine($"Vector DB saved to {VdbFile}.");
    }

    static async Task AskAsync(string question, int k, string model)
    {
        if (!File.Exists(VdbFile))
        {
            Console.WriteLine("Vector DB not found.");
            return;
        }
        var token = ReadTokenOrThrow();
        var org = Environment.GetEnvironmentVariable("GITHUB_ORG");
        var db = VectorDb.Load(VdbFile);
        if (db.Items.Count == 0)
        {
            Console.WriteLine("Vector DB is empty.");
            return;
        }
        var client = new GitHubModelsClient(token, org);
        var queryEmb = (await client.EmbedAsync(new[] { question }, "openai/text-embedding-3-small"))[0];

        var ranked = db.Items
            .Select(it => new { Item = it, Score = CosineSim(queryEmb, it.Embedding) })
            .OrderByDescending(x => x.Score)
            .Take(k)
            .ToList();

        var sb = new StringBuilder();
        var cites = new List<string>();
        foreach (var r in ranked)
        {
            if (sb.Length + r.Item.Text.Length > MaxContextChars) break;
            sb.AppendLine(r.Item.Text);
            sb.AppendLine();
            var cite = r.Item.Page > 0 ? $"({r.Item.Source}, page {r.Item.Page})" : $"({r.Item.Source})";
            cites.Add(cite);
        }

        var prompt = $"Be helpful, concise, and accurate. If steps or lists are needed, present them as numbered items. At the end, add a short list of citations in the format (source, page X). CONTEXT: {sb} QUESTION: {question}";

        var answer = await client.ChatAsync(prompt, model);
        Console.WriteLine(answer);
        Console.WriteLine(string.Join(" ", cites.Distinct()));
    }

    static List<(int Page, string Text)> ExtractAllText(string pdfPath)
    {
        var result = new List<(int, string)>();
        using var doc = PdfDocument.Open(pdfPath);
        foreach (var page in doc.GetPages())
        {
            var words = page.GetWords();
            var text = string.Join(' ', words.Select(w => w.Text));
            text = NormalizeWhitespace(text);
            result.Add((page.Number, text));
        }
        return result;
    }

    static IEnumerable<string> ChunkText(string text, int size, int overlap)
    {
        for (int start = 0; start < text.Length; start += size - overlap)
        {
            int len = Math.Min(size, text.Length - start);
            yield return text.Substring(start, len);
        }
    }

    static string NormalizeWhitespace(string input) => Regex.Replace(input, "\\s+", " ").Trim();

    static double CosineSim(float[] a, float[] b)
    {
        double dot = 0, aMag = 0, bMag = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            aMag += a[i] * a[i];
            bMag += b[i] * b[i];
        }
        return dot / (Math.Sqrt(aMag) * Math.Sqrt(bMag) + 1e-10);
    }

    static string ReadTokenOrThrow()
    {
        var token = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
        if (string.IsNullOrWhiteSpace(token))
        {
            Console.Error.WriteLine("GITHUB_TOKEN is not set.");
            Environment.Exit(1);
        }
        return token!;
    }

    static void PrintHelp()
    {
        Console.WriteLine("index <folder_with_documents>");
        Console.WriteLine("ask \"question\" [-k 8] [-m MODEL]");
    }
}

class VectorDb
{
    public List<VectorItem> Items { get; set; } = new();

    static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = false,
        Converters = { new FloatArrayJsonConverter() }
    };

    public void Save(string path)
    {
        var json = JsonSerializer.Serialize(Items, Options);
        File.WriteAllText(path, json);
    }

    public static VectorDb Load(string path)
    {
        var json = File.ReadAllText(path);
        var items = JsonSerializer.Deserialize<List<VectorItem>>(json, Options) ?? new List<VectorItem>();
        return new VectorDb { Items = items };
    }
}

class VectorItem
{
    public Guid Id { get; set; }
    public string Source { get; set; } = "";
    public int Page { get; set; }
    public int ChunkIndex { get; set; }
    public string Text { get; set; } = "";
    public float[] Embedding { get; set; } = Array.Empty<float>();
}

class FloatArrayJsonConverter : JsonConverter<float[]>
{
    public override float[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray) throw new JsonException();
        var list = new List<float>();
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray) break;
            if (reader.TokenType == JsonTokenType.Number)
            {
                list.Add(reader.GetSingle());
            }
            else throw new JsonException();
        }
        return list.ToArray();
    }

    public override void Write(Utf8JsonWriter writer, float[] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var f in value) writer.WriteNumberValue(f);
        writer.WriteEndArray();
    }
}

class GitHubModelsClient : IDisposable
{
    readonly HttpClient _http;
    readonly string? _org;

    public GitHubModelsClient(string token, string? org)
    {
        _org = org;
        _http = new HttpClient();
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        _http.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
    }

    string EmbedUrl => _org == null ?
        "https://models.github.ai/inference/embeddings" :
        $"https://models.github.ai/orgs/{_org}/inference/embeddings";

    const string ChatUrl = "https://models.github.ai/inference/chat/completions";

    public async Task<float[][]> EmbedAsync(string[] inputs, string model)
    {
        var payload = new { model, input = inputs, encoding_format = "float" };
        var json = JsonSerializer.Serialize(payload);
        var resp = await _http.PostAsync(EmbedUrl, new StringContent(json, Encoding.UTF8, "application/json"));
        resp.EnsureSuccessStatusCode();
        using var stream = await resp.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        var data = doc.RootElement.GetProperty("data");
        var result = new float[data.GetArrayLength()][];
        for (int i = 0; i < data.GetArrayLength(); i++)
        {
            var emb = data[i].GetProperty("embedding");
            var arr = new float[emb.GetArrayLength()];
            int j = 0;
            foreach (var v in emb.EnumerateArray()) arr[j++] = v.GetSingle();
            result[i] = arr;
        }
        return result;
    }

    public async Task<string> ChatAsync(string prompt, string model)
    {
        var payload = new
        {
            model,
            temperature = 0.2,
            messages = new[] { new { role = "user", content = prompt } }
        };
        var json = JsonSerializer.Serialize(payload);
        var resp = await _http.PostAsync(ChatUrl, new StringContent(json, Encoding.UTF8, "application/json"));
        resp.EnsureSuccessStatusCode();
        using var stream = await resp.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        var content = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
        return content ?? string.Empty;
    }

    public void Dispose() => _http.Dispose();
}

