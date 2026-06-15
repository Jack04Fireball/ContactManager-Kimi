using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ContactManager.Models
{
    /// <summary>
    /// Repräsentiert einen Kunden im ContactManager.
    /// Erbt von Person und erweitert um kundenspezifische Eigenschaften.
    /// </summary>
    [Serializable]
    public class Kunde : Person
    {
        #region Eigenschaften

        /// <summary>
        /// Titel des Kunden (z.B. Dr., Prof., Dipl. Ing.)
        /// </summary>
        public string Titel { get; set; } = string.Empty;

        /// <summary>
        /// Liste der Kontaktnotizen (Historie der Kundenkontakte)
        /// </summary>
        public List<KontaktNotiz> KontaktHistorie { get; set; } = new List<KontaktNotiz>();

        /// <summary>
        /// Mutationshistorie für Änderungen an Kontaktdaten
        /// </summary>
        public List<MutationsHistorie> MutationsHistorie { get; set; } = new List<MutationsHistorie>();

        #endregion

        #region Konstruktoren

        /// <summary>
        /// Standardkonstruktor für einen neuen Kunden.
        /// </summary>
        public Kunde()
        {
        }

        /// <summary>
        /// Konstruktor mit allen Pflichtfeldern.
        /// </summary>
        /// <param name="anrede">Anrede</param>
        /// <param name="vorname">Vorname</param>
        /// <param name="nachname">Nachname</param>
        /// <param name="geburtsdatum">Geburtsdatum</param>
        /// <param name="geschlecht">Geschlecht</param>
        /// <param name="email">E-Mail-Adresse</param>
        /// <param name="status">Status (aktiv/passiv)</param>
        public Kunde(string anrede, string vorname, string nachname, DateTime geburtsdatum, string geschlecht, string email, bool status)
        {
            Anrede = anrede;
            Vorname = vorname;
            Nachname = nachname;
            Geburtsdatum = geburtsdatum;
            Geschlecht = geschlecht;
            Email = email;
            Status = status;
        }

        #endregion

        #region Methoden

        /// <summary>
        /// Fügt eine neue Kontaktnotiz zur Historie hinzu.
        /// </summary>
        /// <param name="notiz">Text der Notiz</param>
        /// <param name="autor">Autor der Notiz</param>
        public void AddKontaktNotiz(string notiz, string autor)
        {
            if (string.IsNullOrWhiteSpace(notiz))
                throw new ArgumentException("Notiz darf nicht leer sein.", nameof(notiz));

            KontaktHistorie.Add(new KontaktNotiz
            {
                Datum = DateTime.Now,
                Notiz = notiz,
                Autor = autor
            });
            GeaendertAm = DateTime.Now;
        }

        /// <summary>
        /// Löscht eine Kontaktnotiz aus der Historie.
        /// </summary>
        /// <param name="notiz">Die zu löschende Notiz</param>
        public void RemoveKontaktNotiz(KontaktNotiz notiz)
        {
            if (notiz != null && KontaktHistorie.Contains(notiz))
            {
                KontaktHistorie.Remove(notiz);
                GeaendertAm = DateTime.Now;
            }
        }

        /// <summary>
        /// Gibt eine Detailbeschreibung des Kunden zurück.
        /// </summary>
        /// <returns>Details des Kunden</returns>
        public override string GetDetails()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Kunde: {GetFullName()}");
            sb.AppendLine($"Titel: {Titel}");
            sb.AppendLine($"Geburtsdatum: {Geburtsdatum:dd.MM.yyyy}");
            sb.AppendLine($"Geschlecht: {Geschlecht}");
            sb.AppendLine($"E-Mail: {Email}");
            sb.AppendLine($"Telefon: {TelefonGeschaeft}");
            sb.AppendLine($"Mobile: {Mobiltelefon}");
            sb.AppendLine($"Status: {GetStatusText()}");
            sb.AppendLine($"Kontaktnotizen: {KontaktHistorie.Count}");
            return sb.ToString();
        }

        /// <summary>
        /// Prüft, ob alle Pflichtfelder gültig sind.
        /// </summary>
        /// <returns>True wenn gültig, sonst False</returns>
        public override bool IsValid()
        {
            return base.IsValid() && !string.IsNullOrWhiteSpace(Email);
        }

        /// <summary>
        /// Gibt eine Zeichenkette für die Listenanzeige zurück.
        /// </summary>
        /// <returns>String-Darstellung</returns>
        public override string ToString()
        {
            return $"{Nachname}, {Vorname} | {Email} | {GetStatusText()}";
        }

        #endregion
    }
}
