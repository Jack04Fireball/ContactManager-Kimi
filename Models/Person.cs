using System;
using System.Collections.Generic;
using System.Linq;

namespace ContactManager.Models
{
    /// <summary>
    /// Abstrakte Basisklasse für alle Personen im ContactManager.
    /// Enthält gemeinsame Eigenschaften und Methoden für Kunden und Mitarbeiter.
    /// </summary>
    [Serializable]
    public abstract class Person
    {
        #region Eigenschaften

        /// <summary>
        /// Eindeutige ID der Person (für interne Verwaltung)
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Anrede der Person (z.B. Herr, Frau, Dr.)
        /// </summary>
        public string Anrede { get; set; } = string.Empty;

        /// <summary>
        /// Vorname der Person
        /// </summary>
        public string Vorname { get; set; } = string.Empty;

        /// <summary>
        /// Nachname der Person
        /// </summary>
        public string Nachname { get; set; } = string.Empty;

        /// <summary>
        /// Geburtsdatum der Person
        /// </summary>
        public DateTime Geburtsdatum { get; set; } = DateTime.Now.AddYears(-30);

        /// <summary>
        /// Geschlecht der Person
        /// </summary>
        public string Geschlecht { get; set; } = string.Empty;

        /// <summary>
        /// Telefonnummer Geschäft
        /// </summary>
        public string TelefonGeschaeft { get; set; } = string.Empty;

        /// <summary>
        /// Mobiltelefonnummer
        /// </summary>
        public string Mobiltelefon { get; set; } = string.Empty;

        /// <summary>
        /// E-Mail-Adresse
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Status der Person (true = aktiv, false = passiv)
        /// </summary>
        public bool Status { get; set; } = true;

        /// <summary>
        /// Zeitstempel der Erstellung
        /// </summary>
        public DateTime ErstelltAm { get; set; } = DateTime.Now;

        /// <summary>
        /// Zeitstempel der letzten Änderung
        /// </summary>
        public DateTime GeaendertAm { get; set; } = DateTime.Now;

        #endregion

        #region Methoden

        /// <summary>
        /// Gibt den vollständigen Namen der Person zurück.
        /// </summary>
        /// <returns>Vorname + Nachname</returns>
        public virtual string GetFullName()
        {
            return $"{Vorname} {Nachname}";
        }

        /// <summary>
        /// Gibt eine lesbare Zeichenkette mit den Details zurück.
        /// </summary>
        /// <returns>Details der Person</returns>
        public abstract string GetDetails();

        /// <summary>
        /// Gibt den Status als Text zurück.
        /// </summary>
        /// <returns>"Aktiv" oder "Passiv"</returns>
        public string GetStatusText()
        {
            return Status ? "Aktiv" : "Passiv";
        }

        /// <summary>
        /// Formatiert die Telefonnummer für die Schweiz.
        /// </summary>
        /// <param name="nummer">Roh-Telefonnummer</param>
        /// <returns>Formatierte Telefonnummer</returns>
        public static string FormatTelefonnummer(string nummer)
        {
            if (string.IsNullOrWhiteSpace(nummer)) return string.Empty;
            string rein = new string(nummer.Where(char.IsDigit).ToArray());
            if (rein.StartsWith("0041") && rein.Length > 4)
                rein = "41" + rein.Substring(4);
            if (rein.StartsWith("0") && rein.Length > 1)
                rein = "41" + rein.Substring(1);
            if (rein.Length == 11 && rein.StartsWith("41"))
                return $"+{rein.Substring(0, 2)} {rein.Substring(2, 2)} {rein.Substring(4, 3)} {rein.Substring(7, 2)} {rein.Substring(9, 2)}";
            return nummer;
        }

        /// <summary>
        /// Prüft, ob alle Pflichtfelder gültig sind.
        /// </summary>
        /// <returns>True wenn gültig, sonst False</returns>
        public virtual bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Vorname) && !string.IsNullOrWhiteSpace(Nachname);
        }

        #endregion
    }
}
