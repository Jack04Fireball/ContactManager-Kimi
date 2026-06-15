# ContactManager — Semesterprojekt Programming Foundation II

> **Entwickelt mit KI-Unterstützung durch Kimi** 🤖  
> Eine voll funktionsfähige C# .NET Windows-Forms-Anwendung zur Verwaltung von Kunden und Mitarbeitern.

---

## 📋 Funktionsübersicht

### Pflichtanforderungen (alle umgesetzt ✅)

| Funktion | Status | Details |
|----------|--------|---------|
| **Kunden erfassen** | ✅ | Anrede, Vorname, Nachname, Geburtsdatum, Geschlecht, Titel, Telefon, Mobile, E-Mail, Status |
| **Mitarbeiter erfassen** | ✅ | Mitarbeiternummer (automatisch), Abteilung, AHV-Nummer, Adresse, PLZ, Wohnort, Nationalität, Eintritts-/Austrittsdatum, Beschäftigungsgrad, Rolle, Kaderstufe (0–5), Lehrjahre, aktuelles Lehrjahr, Geschäftsadresse, Telefon, Mobile, E-Mail, Status |
| **Mutieren (Update)** | ✅ | Alle Felder nachträglich bearbeitbar |
| **Aktivieren / Deaktivieren** | ✅ | Status-Wechsel mit Bestätigungsdialog |
| **Löschen** | ✅ | Inkl. Bestätigungsdialog |
| **Automatische Mitarbeiternummern** | ✅ | Beginn bei 1000, automatisch inkrementierend |
| **Kontaktnotizen + Historie** | ✅ | Protokollierung jedes Kundenkontakts mit Datum, Autor und Kontaktart |
| **Suche** | ✅ | Über Name, Vorname, Geburtsdatum, E-Mail, Abteilung, Rolle — filterbar nach Kunde/Mitarbeiter/Alle |
| **Automatisches Speichern / Laden** | ✅ | XML-Serialisierung in `%AppData%\ContactManager\daten.xml` |

### Optionale Anforderungen (umgesetzt ✅)

| Funktion | Status | Details |
|----------|--------|---------|
| **Dashboard-View** | ✅ | Übersicht: aktive/passive Kunden & Mitarbeiter, Lernende, Kader, Kontaktnotizen, letzte Änderungen |
| **Import CSV** | ✅ | Kunden- und Mitarbeiter-CSV-Import mit definiertem Format |
| **Import VCard** | ✅ | vCard 3.0-Import (.vcf) für Kunden |
| **Mutationshistorie** | 🟡 | Datenstruktur vorhanden, erweiterbar für visuelle Anzeige |
| **Login** | ❌ | Nicht implementiert (optional, nicht verlangt) |

---

## 🏗️ Architektur

```
ContactManager/
├── Models/          # Datenmodell mit Vererbungshierarchie
│   ├── Person.cs              ← Abstrakte Basisklasse
│   ├── Kunde.cs               ← Erbt von Person
│   ├── Mitarbeiter.cs         ← Erbt von Person
│   ├── KontaktNotiz.cs        ← Kundenkontakt-Historie
│   └── MutationsHistorie.cs   ← Änderungsprotokoll
├── Services/        # Geschäftslogik & Persistenz
│   ├── DataStore.cs           ← Singleton, CRUD, XML-Serialisierung
│   ├── SearchService.cs       ← Suchlogik
│   └── ImportService.cs       ← CSV- & VCard-Import
├── Forms/           # Windows-Forms GUI
│   ├── MainForm.cs            ← Dashboard & Navigation
│   ├── KundeForm.cs           ← Kunden-CRUD + Notizen
│   ├── MitarbeiterForm.cs     ← Mitarbeiter-CRUD
│   ├── SuchForm.cs            ← Suche
│   ├── KontaktNotizForm.cs    ← Notiz hinzufügen
│   └── ImportForm.cs          ← Import-Dialog
└── Program.cs       ← Anwendungseinstieg
```

### Vererbungshierarchie (Pflicht gemäss Anforderung)

```
Person (abstract)
├── Kunde
│   └── Titel, KontaktHistorie, MutationsHistorie
└── Mitarbeiter
    └── MitarbeiterNummer, Abteilung, AHV, Adresse, PLZ, Wohnort,
        Nationalität, Eintrittsdatum, Austrittsdatum, Beschäftigungsgrad,
        Rolle, Kaderstufe, Lehrjahre, aktuelles Lehrjahr, Geschäftsadresse,
        MutationsHistorie
```

---

## 🚀 Schnellstart

### Voraussetzungen
- Windows 10/11
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) oder Visual Studio 2022

### Starten
```bash
# Repo klonen
git clone https://github.com/Jack04Fireball/ContactManager-Kimi.git
cd ContactManager-Kimi

# Build & Run
dotnet build
dotnet run
```

### Alternativ: Visual Studio
1. `ContactManager.csproj` öffnen
2. `F5` drücken

---

## 📁 Beispieldateien

| Datei | Zweck |
|-------|-------|
| `Beispiel-Kunden.csv` | Import-Beispiel für Kunden |
| `Beispiel-Mitarbeiter.csv` | Import-Beispiel für Mitarbeiter |
| `Beispiel-Kontakt.vcf` | VCard-Import-Beispiel |

---

## 📝 Nicht-funktionale Anforderungen

| Anforderung | Umsetzung |
|-------------|-----------|
| **C# .NET + Windows Forms** | ✅ .NET 8.0, Windows Forms |
| **Durchdachte Architektur** | ✅ 3-Schichten (Models/Services/Forms), Vererbung |
| **Gute Benutzbarkeit** | ✅ Intuitive Navigation, Dashboard, Farbige Buttons, Bestätigungsdialoge |
| **Hohe Stabilität** | ✅ Pflichtfeld-Validierung, try-catch-Blöcke, Fehlermeldungen, keine Abstürze bei Fehleingaben |
| **XML-Dokumentation** | ✅ Alle `public` Klassen, Methoden und Properties sind dokumentiert |

---

## 👥 Gruppenmitglieder

- [Vorname Nachname 1 eintragen]
- [Vorname Nachname 2 eintragen]
- [Vorname Nachname 3 eintragen — falls vorhanden]

**Teamleiter:** [Name eintragen]

---

## 📅 Abgabe

- **Abgabefrist:** 20.09.2026 23:00 Uhr
- **Modul:** Programming Foundation II
- **Schule:** ZbW — Zentrum für berufliche Weiterbildung

---

## 📄 Lizenz

Dieses Projekt ist im Rahmen eines Semesterprojekts entstanden und dient ausschliesslich zu Bildungszwecken.

---

*Generiert mit Unterstützung von Kimi (Moonshot AI)* 🌙
