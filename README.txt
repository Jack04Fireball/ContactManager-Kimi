ContactManager - Semesterprojekt Programming Foundation II
===========================================================

Gruppenmitglieder:
------------------
- [Vorname Nachname 1 eintragen]
- [Vorname Nachname 2 eintragen]
- [Vorname Nachname 3 eintragen - falls vorhanden]

Funktionsübersicht:
-------------------

✅ FUNKTIONIERT:
- Erfassung von Kunden (CRUD)
- Erfassung von Mitarbeitern (CRUD)
- Automatische Vergabe von Mitarbeiternummern (beginnt bei 1000)
- Aktivieren und Deaktivieren von Kunden und Mitarbeitern
- Löschen von Kunden und Mitarbeitern
- Protokollieren von Notizen in Kundenkontakten inkl. Historie
- Suchmöglichkeiten über gespeicherte Informationen (Name, Vorname, Geburtsdatum, Typ)
- Automatisches Speichern und Laden des Datenstamms auf Festplatte (XML-Serialisierung)
- Dashboard mit Übersicht über aktive/passive Kunden, Mitarbeiter, Lernende, Kader, Notizen
- Import von Kontakten im CSV-Format und VCard-Format (.vcf)
- Mutationshistorie (Datenstruktur vorhanden, erweiterbar)
- Gute Benutzbarkeit mit intuitivem GUI-Design
- Fehlerbehandlung und Validierung (Pflichtfelder prüfen, Abstürze verhindern)
- XML-Dokumentation aller public Klassen, Methoden und Properties

⚠️ HINWEIS:
- Login-Funktionalität ist nicht implementiert (optional, aber nicht umgesetzt)
- Mutationshistorie wird im Datenmodell geführt, aber nicht visuell angezeigt (erweiterbar)

Login (falls implementiert):
----------------------------
- Benutzername: [nicht implementiert]
- Passwort: [nicht implementiert]

Technische Details:
-------------------
- Sprache: C# .NET 8.0
- GUI: Windows Forms
- Architektur: 3-Schichten (Models, Services, Forms)
- Vererbung: Person (abstract) -> Kunde, Mitarbeiter
- Persistenz: XML-Serialisierung in %AppData%\ContactManager\daten.xml
- Datenformat: Schweiz (Telefonnummern, PLZ, AHV-Nummer)

Anleitung:
----------
1. Projekt in Visual Studio oder Rider öffnen
2. ContactManager.csproj laden
3. Build & Start (F5)
4. Die Daten werden automatisch im AppData-Verzeichnis gespeichert

Beispieldateien:
----------------
- Beispiel-Kunden.csv: Import-Beispiel für Kunden
- Beispiel-Mitarbeiter.csv: Import-Beispiel für Mitarbeiter
- Beispiel-Kontakt.vcf: Import-Beispiel für VCard

GitHub:
-------
- Repository: [Link einfügen]
- Abgabedatum: 20.09.2026

Zusätzliche Informationen:
--------------------------
- Das Projekt wurde gemäss den Anforderungen des Semesterprojekts umgesetzt.
- Alle CRUD-Operationen sind voll funktionsfähig.
- Die Anwendung ist stabil und abgestürzt bei Fehleingaben abgefangen.
- Die In-Line Dokumentation (XML-Dokumentation) ist in allen Klassen vorhanden.
