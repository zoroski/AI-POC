# PdfRagCli

## Sažetak
PdfRagCli je .NET 8 konzolna aplikacija koja primenjuje Retrieval-Augmented Generation (RAG) nad kolekcijom PDF dokumenata. Alat indeksira sadržaj ~30 PDF fajlova, čuva embeddings lokalno i koristi GitHub Models REST API za generisanje odgovora u kontekstu pronađenih isečaka.

```
PDF → ekstrakcija → chunk → embeddings → query → top-K → chat
```

## Funkcionalnosti
- **Indeksiranje**: `index <folder>` – parsira PDF fajlove, deli tekst na fragmente i snima embeddinge u `vectordb.json`.
- **Postavljanje pitanja**: `ask "pitanje" [-k 8] [-m MODEL]` – pretražuje najrelevantnije fragmente i šalje ih modelu uz postavljeno pitanje.
- **Citiranje izvora**: odgovori navode izvor u formatu `(ime.pdf, strana X)`.

## Zahtevi i instalacija
### Prerequisites
- .NET 8 SDK
- Git
- Personal Access Token (PAT) sa dozvolom `models:read`

### Komande
```bash
dotnet new console -n PdfRagCli
cd PdfRagCli
dotnet add package UglyToad.PdfPig
```

### Podešavanje okruženja
- `GITHUB_TOKEN` – **obavezno**
- `GITHUB_ORG` – opciono, koristi se za modele iz organizacija

## Konfiguracija
- Podrazumevani modeli:
  - embeddings: `openai/text-embedding-3-small`
  - chat: `openai/gpt-4o-mini`
- Parametri: `CHUNK_SIZE=1200`, `CHUNK_OVERLAP=200`, `TOP_K=8`, `MaxContextChars=20000`
- Promena modela:
  - preko CLI: `ask "?" -m MODEL`
  - ili promenljivom okruženja `GH_MODEL`; za embeddings se može koristiti `GH_EMBED_MODEL`

## Upotreba
### Indeksiranje
```bash
mkdir docs
# ubaciti PDF-ove u ./docs
dotnet run -- index ./docs
```

### Pitanja
```bash
dotnet run -- ask "Koji su glavni API endpointi i pre-rekviziti?"
dotnet run -- ask "Kako se autentifikujem?" -k 10 -m openai/gpt-4o-mini
```

### Primer izlaza
```
Q: Koji su glavni API endpointi i pre-rekviziti?
A: Aplikacija zahteva /v1/login i /v1/data endpoint. Pre-rekviziti su registrovan nalog i aktivan token.

[1] (Specifikacija.pdf, strana 12)
[2] (Uputstvo.pdf, strana 5)
```
Odgovor sadrži tekstualni deo i listu citata u formatu `(ime.pdf, strana X)`.

## Struktura vektorske baze
`vectordb.json` sadrži objekte sa poljima:
- `Id`
- `Source`
- `Page`
- `ChunkIndex`
- `Text`
- `Embedding` *(float[])*

Koristi se prilagođeni `JsonConverter` za `float[]` kako bi JSON bio kompaktan.

## Troubleshooting
- **401/403**: proveriti token ili GitHub policy.
- **Rate limiting**: privremeno smanjiti broj upita.
- **"Nema vektor baze"**: pokrenuti `index` pre `ask`.
- **PDF bez teksta**: fajl je verovatno sken; koristiti eksterni OCR alat pre indeksiranja.
- **Veliki dokumenti**: povećati `TOP_K`, `CHUNK_SIZE` ili `CHUNK_OVERLAP` po potrebi.

## Bezbednost i privatnost
- Tekst PDF fajlova ostaje lokalno; ka modelu se šalje samo odabrani kontekst.
- Čuvajte `GITHUB_TOKEN` u bezbednoj promenljivoj okruženja.
- Izuzeti `vectordb.json` iz repozitorijuma.

### Preporučeni `.gitignore`
```
/vectordb.json
/docs/
bin/
obj/
```

