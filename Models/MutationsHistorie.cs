using System;

namespace ContactManager.Models
{
    /// <summary>
    /// Repräsentiert einen Eintrag in der Mutationshistorie.
    /// Protokolliert Änderungen an Kontaktdaten für Nachvollziehbarkeit.
    /// </summary>
    [Serializable]
    public class MutationsHistorie
    {
        #region Eigenschaften

        /// <summary>
        /// Eindeutige ID des Mutations-Eintrags
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Zeitpunkt der Änderung
        /// </summary>
        public DateTime Zeitpunkt { get; set; } = DateTime.Now;

        /// <summary>
        /// Name des geänderten Feldes
        /// </summary>
        public string Feldname { get; set; } = string.Empty;

        /// <summary>
        /// Alter Wert des Feldes
        /// </summary>
        public string AlterWert { get; set; } = string.Empty;

        /// <summary>
        /// Neuer Wert des Feldes
        /// </summary>
        public string NeuerWert { get; set; } = string.Empty;

        /// <summary>
        /// Benutzer, der die Änderung vorgenommen hat
        /// </summary>
        public string Benutzer { get; set; } = string.Empty;

        /// <summary>
        /// Art der Änderung (CREATE, UPDATE, DELETE)
        /// </summary>
        public string Aenderungsart { get; set; } = "UPDATE";

        #endregion

        #region Konstruktoren

        /// <summary>
        /// Standardkonstruktor
        /// </summary>
        public MutationsHistorie()
        {
        }

        /// <summary>
        /// Konstruktor mit allen Parametern.
        /// </summary>
        /// <param name="feldname">Geändertes Feld</param>
        /// <param name="alterWert">Alter Wert</param>
        /// <param name="neuerWert">Neuer Wert</param>
        /// <param name="benutzer">Benutzer</param>
        /// <param name="aenderungsart">Art der Änderung</param>
        public MutationsHistorie(string feldname, string alterWert, string neuerWert, string benutzer, string aenderungsart = "UPDATE")
        {
            Feldname = feldname;
            AlterWert = alterWert;
            NeuerWert = neuerWert;
            Benutzer = benutzer;
            Aenderungsart = aenderungsart;
            Zeitpunkt = DateTime.Now;
        }

        #endregion

        #region Methoden

        /// <summary>
        /// Gibt eine formatierte Zusammenfassung des Mutations-Eintrags zurück.
        /// </summary>
        /// <returns>Formatierter Eintrag</returns>
        public string GetSummary()
        {
            return $"[{Zeitpunkt:dd.MM.yyyy HH:mm}] {Benutzer} - {Aenderungsart}: {Feldname} '{AlterWert}' → '{NeuerWert}'";
        }

        /// <summary>
        /// Gibt eine Zeichenkette für die Anzeige zurück.
        /// </summary>
        /// <returns>String-Darstellung</returns>
        public override string ToString()
        {
            return GetSummary();
        }

        #endregion
    }
}
