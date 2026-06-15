using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ContactManager.Models;

namespace ContactManager.Services
{
    /// <summary>
    /// Service für Import-Funktionen (CSV und VCard).
    /// Ermöglicht den Import von Kontakten aus externen Dateien.
    /// </summary>
    public class ImportService
    {
        #region Eigenschaften

        private readonly DataStore _dataStore;

        #endregion

        #region Konstruktor

        /// <summary>
        /// Erstellt eine neue Instanz des ImportService.
        /// </summary>
        /// <param name="dataStore">Der zu verwendende DataStore</param>
        public ImportService(DataStore dataStore)
        {
            _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        }

        #endregion

        #region CSV Import

        /// <summary>
        /// Importiert Kunden aus einer CSV-Datei.
        /// Format: Anrede,Vorname,Nachname,Geburtsdatum,Geschlecht,Titel,Telefon,Mobil,Email,Status
        /// </summary>
        /// <param name="dateipfad">Pfad zur CSV-Datei</param>
        /// <returns>Liste importierter Kunden</returns>
        public List<Kunde> ImportiereKundenAusCsv(string dateipfad)
        {
            var importiert = new List<Kunde>();
            if (!File.Exists(dateipfad))
                throw new FileNotFoundException("CSV-Datei nicht gefunden.", dateipfad);

            string[] zeilen = File.ReadAllLines(dateipfad, Encoding.UTF8);
            if (zeilen.Length < 2) return importiert;

            // Header überspringen
            for (int i = 1; i < zeilen.Length; i++)
            {
                string[] felder = ZeileParsen(zeilen[i]);
                if (felder.Length < 10) continue;

                try
                {
                    var kunde = new Kunde
                    {
                        Anrede = felder[0].Trim(),
                        Vorname = felder[1].Trim(),
                        Nachname = felder[2].Trim(),
                        Geburtsdatum = DateTime.TryParse(felder[3].Trim(), out DateTime gd) ? gd : DateTime.Now.AddYears(-30),
                        Geschlecht = felder[4].Trim(),
                        Titel = felder[5].Trim(),
                        TelefonGeschaeft = felder[6].Trim(),
                        Mobiltelefon = felder[7].Trim(),
                        Email = felder[8].Trim(),
                        Status = felder[9].Trim().ToLower() == "aktiv"
                    };

                    if (kunde.IsValid())
                    {
                        _dataStore.KundeHinzufuegen(kunde);
                        importiert.Add(kunde);
                    }
                }
                catch { /* Ungültige Zeile überspringen */ }
            }

            return importiert;
        }

        /// <summary>
        /// Importiert Mitarbeiter aus einer CSV-Datei.
        /// </summary>
        /// <param name="dateipfad">Pfad zur CSV-Datei</param>
        /// <returns>Liste importierter Mitarbeiter</returns>
        public List<Mitarbeiter> ImportiereMitarbeiterAusCsv(string dateipfad)
        {
            var importiert = new List<Mitarbeiter>();
            if (!File.Exists(dateipfad))
                throw new FileNotFoundException("CSV-Datei nicht gefunden.", dateipfad);

            string[] zeilen = File.ReadAllLines(dateipfad, Encoding.UTF8);
            if (zeilen.Length < 2) return importiert;

            for (int i = 1; i < zeilen.Length; i++)
            {
                string[] felder = ZeileParsen(zeilen[i]);
                if (felder.Length < 12) continue;

                try
                {
                    var mitarbeiter = new Mitarbeiter
                    {
                        Anrede = felder[0].Trim(),
                        Vorname = felder[1].Trim(),
                        Nachname = felder[2].Trim(),
                        Geburtsdatum = DateTime.TryParse(felder[3].Trim(), out DateTime gd) ? gd : DateTime.Now.AddYears(-30),
                        Geschlecht = felder[4].Trim(),
                        Abteilung = felder[5].Trim(),
                        Rolle = felder[6].Trim(),
                        TelefonGeschaeft = felder[7].Trim(),
                        Mobiltelefon = felder[8].Trim(),
                        Email = felder[9].Trim(),
                        Status = felder[10].Trim().ToLower() == "aktiv",
                        Eintrittsdatum = DateTime.TryParse(felder[11].Trim(), out DateTime ed) ? ed : DateTime.Now
                    };

                    if (mitarbeiter.IsValid())
                    {
                        _dataStore.MitarbeiterHinzufuegen(mitarbeiter);
                        importiert.Add(mitarbeiter);
                    }
                }
                catch { /* Ungültige Zeile überspringen */ }
            }

            return importiert;
        }

        /// <summary>
        /// Parst eine CSV-Zeile mit Unterstützung für Anführungszeichen.
        /// </summary>
        /// <param name="zeile">Die CSV-Zeile</param>
        /// <returns>Array der Felder</returns>
        private string[] ZeileParsen(string zeile)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            foreach (char c in zeile)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            result.Add(sb.ToString());
            return result.ToArray();
        }

        #endregion

        #region VCard Import

        /// <summary>
        /// Importiert Kunden aus einer VCard-Datei (v3.0 Format).
        /// </summary>
        /// <param name="dateipfad">Pfad zur VCard-Datei</param>
        /// <returns>Liste importierter Kunden</returns>
        public List<Kunde> ImportiereAusVCard(string dateipfad)
        {
            var importiert = new List<Kunde>();
            if (!File.Exists(dateipfad))
                throw new FileNotFoundException("VCard-Datei nicht gefunden.", dateipfad);

            string inhalt = File.ReadAllText(dateipfad, Encoding.UTF8);
            var vcards = inhalt.Split(new[] { "BEGIN:VCARD" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var vcard in vcards)
            {
                if (!vcard.Contains("END:VCARD")) continue;

                var kunde = new Kunde();
                string[] zeilen = vcard.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string zeile in zeilen)
                {
                    if (zeile.StartsWith("FN:"))
                    {
                        string[] namen = zeile.Substring(3).Trim().Split(' ');
                        if (namen.Length >= 1) kunde.Vorname = namen[0];
                        if (namen.Length >= 2) kunde.Nachname = namen[namen.Length - 1];
                    }
                    else if (zeile.StartsWith("N:"))
                    {
                        string[] namen = zeile.Substring(2).Split(';');
                        if (namen.Length >= 1) kunde.Nachname = namen[0].Trim();
                        if (namen.Length >= 2) kunde.Vorname = namen[1].Trim();
                        if (namen.Length >= 4) kunde.Titel = namen[3].Trim();
                    }
                    else if (zeile.StartsWith("TEL;TYPE=CELL:") || zeile.StartsWith("TEL;TYPE=MOBILE:"))
                    {
                        kunde.Mobiltelefon = zeile.Substring(zeile.IndexOf(':') + 1).Trim();
                    }
                    else if (zeile.StartsWith("TEL;TYPE=WORK:") || zeile.StartsWith("TEL:"))
                    {
                        kunde.TelefonGeschaeft = zeile.Substring(zeile.IndexOf(':') + 1).Trim();
                    }
                    else if (zeile.StartsWith("EMAIL:"))
                    {
                        kunde.Email = zeile.Substring(6).Trim();
                    }
                    else if (zeile.StartsWith("BDAY:"))
                    {
                        string bday = zeile.Substring(5).Trim();
                        if (bday.Length >= 8)
                        {
                            kunde.Geburtsdatum = new DateTime(
                                int.Parse(bday.Substring(0, 4)),
                                int.Parse(bday.Substring(4, 2)),
                                int.Parse(bday.Substring(6, 2)));
                        }
                    }
                }

                if (kunde.IsValid())
                {
                    kunde.Status = true;
                    _dataStore.KundeHinzufuegen(kunde);
                    importiert.Add(kunde);
                }
            }

            return importiert;
        }

        #endregion
    }
}
