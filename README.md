# CalculatorAPITask

## Vorbereitung Lokale Einstellungen

**Hinweis:** Die Datei 'env.json' in Ordner CalculatorAPI ist aus Sicherheitsgründen nicht im Repository enthalten.
Sie muss lokal erstellt und mit den benötigten Umgebungswerten konfiguriert werden.
```bash
{
  "apiBaseUrl": "http://localhost:5203/api/calculator"
}
```

## Ausführung der .NET 8 Service

1. Öffne den Ordner **CalculatorAPI** und öffne dort ein Terminal.
2. Starte den .NET 8 Service mit folgendem Befehl:

```bash
dotnet run
```
## Ausführung der Tests
1. Öffne anschließend den Ordner **CalculatorAPI.Tests** und öffne dort ein Terminal.
2. Starte die Playwright-Tests mit folgendem Befehl:

```bash
npx playwright test
```

