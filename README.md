# MiniRadar

Ein kleines C#-Konsolenprogramm, das Stellenanzeigen aus einer JSON-Datei einliest,
unpassende Jobs herausfiltert und die übrigen nach Punkten bewertet.

Ich entwickle das Projekt nebenbei, um meine C#-Kenntnisse zu vertiefen.

## Was es kann

- Jobs aus `jobs.json` laden
- Jobs mit „Senior“, „Lead“ oder „Praktikum“ im Titel aussortieren
- Die restlichen Jobs bewerten:
  - „Junior“ oder „Trainee“ im Titel: +3 Punkte
  - „C#“ im Titel: +2 Punkte
  - Standort Wien: +1 Punkt
- Ergebnis sortiert nach Punkten ausgeben

## Beispielausgabe

```
6 Punkte - Junior C# Developer bei TechCorp in Wien
4 Punkte - Junior Java Developer bei CodeHaus in Wien
3 Punkte - Trainee Software bei StartupXY in St. Pölten
Insgesamt: 3 von 5 Jobs passen
```

## Starten

```
dotnet run
```

## Tests

Filter und Bewertung sind mit xUnit getestet:

```
dotnet test
```

## Aufbau

- `Filtering/JobFilter.cs`: entscheidet, ob ein Job passt
- `Scoring/JobScorer.cs`: vergibt Punkte
- `MiniRadar.Tests/`: Unit-Tests

## Geplant

- Filterwörter und Punkte konfigurierbar machen
- Jobs aus einer echten Quelle laden statt aus einer Datei
