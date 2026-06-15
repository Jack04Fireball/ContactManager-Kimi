using System;

namespace ContactManager.Models
{
    /// <summary>
    /// Repräsentiert eine Kontaktnotiz in der Kundenkontakt-Historie.
    /// Jede Notiz dokumentiert einen Kontakt mit einem Kunden.
    /// </summary>
    [Serializable]
    public class KontaktNotiz
    {
        #region Eigenschaften

        /// <summary>
        /// Eindeutige ID der Notiz
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Datum und Uhrzeit des Kontakts
        /// </summary>
        public DateTime Datum { get; set; } = DateTime.Now;

        /// <summary>
        /// Inhalt der Notiz
        /// </summary>
        public string Notiz { get; set; } = string.Empty;

        /// <summary>
        /// Autor der Notiz (z.B. Mitarbeitername)
        /// </summary>
        public string Autor { get; set; } = string.Empty;

        /// <summary>
        /// Art des Kontakts (z.B. Telefon, E-Mail, Meeting)
        /// </summary>
        public string KontaktArt { get; set; } = "Telefon";

        #endregion

        #region Konstruktoren

        /// <summary>
        /// Standardkonstruktor
        /// </summary>
        public KontaktNotiz()
        {
        }

        /// <summary>
        /// Konstruktor mit allen Parametern.
        /// </summary>
        /// <param name="notiz">Inhalt</param>
        /// <param name="autor">Autor</param>
        /// <param name="kontaktArt">Art des Kontakts</param>
        public KontaktNotiz(string notiz, string autor, string kontaktArt = "Telefon")
        {
            Notiz = notiz;
            Autor = autor;
            KontaktArt = kontaktArt;
            Datum = DateTime.Now;
        }

        #endregion

        #region Methoden

        /// <summary>
        /// Gibt eine formatierte Zusammenfassung der Notiz zurück.
        /// </summary>
        /// <returns>Formatierte Notiz</returns>
        public string GetSummary()
        {
            return $"[{Datum:dd.MM.yyyy HH:mm}] {Autor} ({KontaktArt}): {Notiz}";
        }

        /// <summary>
        /// Gibt eine Zeichenkette für die Anzeige zurück.
        /// </summary>
        /// <returns>String-Darstellung</returns>
        public override string ToString()
        {
            return $"{Datum:dd.MM.yyyy HH:mm} - {Autor}: {Notiz}";
        }

        #endregion
    }
}
