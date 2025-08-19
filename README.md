# PdfRagCli

## Summary
PdfRagCli is a .NET 8 console application that applies Retrieval-Augmented Generation (RAG) over a collection of local documents. It indexes text from PDF, Markdown and plain text files, stores embeddings locally and uses the GitHub Models REST API to generate answers in the context of retrieved snippets.

```
PDF/MD/TXT → extract → chunk → embeddings → query → top‑K → chat
```

## Features
- **Indexing**: `index <folder>` – parses PDF, `.md` and `.txt` files, splits the text into fragments and saves embeddings to `vectordb.json`.
- **Asking questions**: `ask "question" [-k 8] [-m MODEL]` – searches for the most relevant fragments and sends them with the question to the model.
- **Source citations**: responses include citations in the form `(source.pdf, page X)` or `(source.md)`.

## Requirements and installation
### Prerequisites
- .NET 8 SDK
- Git
- Personal Access Token (PAT) with the `models:read` permission

### Commands
```bash
dotnet new console -n PdfRagCli
cd PdfRagCli
dotnet add package UglyToad.PdfPig
```

### Environment variables
- `GITHUB_TOKEN` – **required**
- `GITHUB_ORG` – optional, used for organization models

## Configuration
- Default models:
  - embeddings: `openai/text-embedding-3-small`
  - chat: `openai/gpt-4o-mini`
- Parameters: `CHUNK_SIZE=1200`, `CHUNK_OVERLAP=200`, `TOP_K=8`, `MaxContextChars=20000`
- Change models:
  - via CLI: `ask "?" -m MODEL`
  - or environment variables `GH_MODEL` and `GH_EMBED_MODEL`

## Usage
### Indexing
```bash
mkdir docs
# put documents into ./docs
dotnet run -- index ./docs
```

### Questions
```bash
dotnet run -- ask "What are the main API endpoints and prerequisites?"
dotnet run -- ask "How do I authenticate?" -k 10 -m openai/gpt-4o-mini
```

### Example output
```
Q: What are the main API endpoints and prerequisites?
A: The application requires the /v1/login and /v1/data endpoints. Prerequisites are a registered account and an active token.

[1] (Specification.pdf, page 12)
[2] (Guide.pdf, page 5)
```
The answer contains a text segment and a list of citations in the format `(source, page X)`.

## Vector database structure
`vectordb.json` contains objects with fields:
- `Id`
- `Source`
- `Page`
- `ChunkIndex`
- `Text`
- `Embedding` *(float[])*

A custom `JsonConverter` is used for `float[]` so the JSON stays compact.

## Troubleshooting
- **401/403**: check the token or GitHub policy.
- **Rate limiting**: temporarily reduce the number of requests.
- **"Vector DB not found"**: run `index` before `ask`.
- **PDF without text**: the file is likely a scan; use an OCR tool before indexing.
- **Large documents**: increase `TOP_K`, `CHUNK_SIZE` or `CHUNK_OVERLAP` as needed.

## Security and privacy
- PDF, MD and TXT contents remain local; only selected context is sent to the model.
- Keep `GITHUB_TOKEN` in a secure environment variable.
- Exclude `vectordb.json` from the repository.

### Recommended `.gitignore`
```
/vectordb.json
/docs/
bin/
obj/
```
