using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ContactManager.Models
{
    /// <summary>
    /// Repräsentiert einen Mitarbeiter im ContactManager.
    /// Erbt von Person und erweitert um mitarbeiterspezifische Eigenschaften.
    /// </summary>
    [Serializable]
    public class Mitarbeiter : Person
    {
        #region Eigenschaften

        /// <summary>
        /// Eindeutige Mitarbeiternummer (automatisch vergeben)
        /// </summary>
        public int MitarbeiterNummer { get; set; }

        /// <summary>
        /// Abteilung des Mitarbeiters
        /// </summary>
        public string Abteilung { get; set; } = string.Empty;

        /// <summary>
        /// AHV-Nummer (Schweizer Sozialversicherungsnummer)
        /// </summary>
        public string AHVNummer { get; set; } = string.Empty;

        /// <summary>
        /// Wohnort des Mitarbeiters
        /// </summary>
        public string Wohnort { get; set; } = string.Empty;

        /// <summary>
        /// Nationalität des Mitarbeiters
        /// </summary>
        public string Nationalitaet { get; set; } = string.Empty;

        /// <summary>
        /// Adresse (Strasse und Hausnummer)
        /// </summary>
        public string Adresse { get; set; } = string.Empty;

        /// <summary>
        /// Postleitzahl
        /// </summary>
        public string PLZ { get; set; } = string.Empty;

        /// <summary>
        /// Eintrittsdatum in das Unternehmen
        /// </summary>
        public DateTime Eintrittsdatum { get; set; } = DateTime.Now;

        /// <summary>
        /// Austrittsdatum (null wenn noch aktiv im Unternehmen)
        /// </summary>
        public DateTime? Austrittsdatum { get; set; } = null;

        /// <summary>
        /// Beschäftigungsgrad in Prozent (z.B. 100 = 100%)
        /// </summary>
        public int Beschaeftigungsgrad { get; set; } = 100;

        /// <summary>
        /// Rolle / Tätigkeitsbezeichnung
        /// </summary>
        public string Rolle { get; set; } = string.Empty;

        /// <summary>
        /// Kaderstufe (0-5, 0 = kein Kader)
        /// </summary>
        public int Kaderstufe { get; set; } = 0;

        /// <summary>
        /// Anzahl Lehrjahre (0 wenn kein Lernender)
        /// </summary>
        public int Lehrjahre { get; set; } = 0;

        /// <summary>
        /// Aktuelles Lehrjahr (nur relevant wenn Lehrjahre > 0)
        /// </summary>
        public int? AktuellesLehrjahr { get; set; } = null;

        /// <summary>
        /// Geschäftsadresse (falls abweichend von Privatadresse)
        /// </summary>
        public string Geschaeftsadresse { get; set; } = string.Empty;

        /// <summary>
        /// Mutationshistorie für Änderungen an Kontaktdaten
        /// </summary>
        public List<MutationsHistorie> MutationsHistorie { get; set; } = new List<MutationsHistorie>();

        #endregion

        #region Konstruktoren

        /// <summary>
        /// Standardkonstruktor für einen neuen Mitarbeiter.
        /// </summary>
        public Mitarbeiter()
        {
        }

        /// <summary>
        /// Konstruktor mit Pflichtfeldern.
        /// </summary>
        /// <param name="mitarbeiternummer">Mitarbeiternummer</param>
        /// <param name="anrede">Anrede</param>
        /// <param name="vorname">Vorname</param>
        /// <param name="nachname">Nachname</param>
        /// <param name="abteilung">Abteilung</param>
        /// <param name="rolle">Rolle</param>
        /// <param name="eintrittsdatum">Eintrittsdatum</param>
        public Mitarbeiter(int mitarbeiternummer, string anrede, string vorname, string nachname, string abteilung, string rolle, DateTime eintrittsdatum)
        {
            MitarbeiterNummer = mitarbeiternummer;
            Anrede = anrede;
            Vorname = vorname;
            Nachname = nachname;
            Abteilung = abteilung;
            Rolle = rolle;
            Eintrittsdatum = eintrittsdatum;
        }

        #endregion

        #region Methoden

        /// <summary>
        /// Gibt an, ob der Mitarbeiter ein Lernender ist.
        /// </summary>
        /// <returns>True wenn Lehrjahre > 0</returns>
        public bool IstLernender()
        {
            return Lehrjahre > 0;
        }

        /// <summary>
        /// Gibt an, ob der Mitarbeiter aktuell im Kader ist.
        /// </summary>
        /// <returns>True wenn Kaderstufe > 0</returns>
        public bool IstKader()
        {
            return Kaderstufe > 0;
        }

        /// <summary>
        /// Gibt die vollständige Adresse zurück.
        /// </summary>
        /// <returns>Adresse, PLZ Wohnort</returns>
        public string GetFullAdresse()
        {
            return $"{Adresse}, {PLZ} {Wohnort}";
        }

        /// <summary>
        /// Gibt eine Detailbeschreibung des Mitarbeiters zurück.
        /// </summary>
        /// <returns>Details des Mitarbeiters</returns>
        public override string GetDetails()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Mitarbeiter: {GetFullName()} (Nr. {MitarbeiterNummer})");
            sb.AppendLine($"Abteilung: {Abteilung}");
            sb.AppendLine($"Rolle: {Rolle}");
            sb.AppendLine($"Kaderstufe: {Kaderstufe}");
            sb.AppendLine($"Geburtsdatum: {Geburtsdatum:dd.MM.yyyy}");
            sb.AppendLine($"AHV: {AHVNummer}");
            sb.AppendLine($"Adresse: {GetFullAdresse()}");
            sb.AppendLine($"Nationalität: {Nationalitaet}");
            sb.AppendLine($"Eintritt: {Eintrittsdatum:dd.MM.yyyy}");
            if (Austrittsdatum.HasValue)
                sb.AppendLine($"Austritt: {Austrittsdatum.Value:dd.MM.yyyy}");
            sb.AppendLine($"Beschäftigungsgrad: {Beschaeftigungsgrad}%");
            sb.AppendLine($"E-Mail: {Email}");
            sb.AppendLine($"Telefon: {TelefonGeschaeft}");
            sb.AppendLine($"Mobile: {Mobiltelefon}");
            sb.AppendLine($"Status: {GetStatusText()}");
            if (IstLernender())
                sb.AppendLine($"Lehrjahr: {AktuellesLehrjahr} von {Lehrjahre}");
            return sb.ToString();
        }

        /// <summary>
        /// Prüft, ob alle Pflichtfelder gültig sind.
        /// </summary>
        /// <returns>True wenn gültig, sonst False</returns>
        public override bool IsValid()
        {
            return base.IsValid() && !string.IsNullOrWhiteSpace(Abteilung) && !string.IsNullOrWhiteSpace(Rolle) && MitarbeiterNummer > 0;
        }

        /// <summary>
        /// Gibt eine Zeichenkette für die Listenanzeige zurück.
        /// </summary>
        /// <returns>String-Darstellung</returns>
        public override string ToString()
        {
            return $"[{MitarbeiterNummer}] {Nachname}, {Vorname} | {Abteilung} | {Rolle} | {GetStatusText()}";
        }

        #endregion
    }
}
