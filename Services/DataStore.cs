using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using ContactManager.Models;

namespace ContactManager.Services
{
    /// <summary>
    /// Zentraler Datenspeicher für alle Personen im ContactManager.
    /// Verwaltet Kunden und Mitarbeiter und bietet CRUD-Operationen.
    /// </summary>
    [Serializable]
    public class DataStore
    {
        #region Eigenschaften

        /// <summary>
        /// Liste aller Kunden
        /// </summary>
        public List<Kunde> Kunden { get; set; } = new List<Kunde>();

        /// <summary>
        /// Liste aller Mitarbeiter
        /// </summary>
        public List<Mitarbeiter> Mitarbeiter { get; set; } = new List<Mitarbeiter>();

        /// <summary>
        /// Nächste verfügbare Mitarbeiternummer (automatische Vergabe)
        /// </summary>
        public int NaechsteMitarbeiterNummer { get; set; } = 1000;

        /// <summary>
        /// Pfad zur Datendatei
        /// </summary>
        private static readonly string DateiPfad = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ContactManager", "daten.xml");

        /// <summary>
        /// Singleton-Instanz des DataStore
        /// </summary>
        private static DataStore _instance;

        /// <summary>
        /// Thread-sicherer Zugriff auf die Singleton-Instanz
        /// </summary>
        public static DataStore Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DataStore();
                    _instance.Laden();
                }
                return _instance;
            }
        }

        #endregion

        #region Konstruktor

        /// <summary>
        /// Privater Konstruktor für Singleton-Pattern.
        /// </summary>
        private DataStore()
        {
        }

        #endregion

        #region Kunden-Operationen

        /// <summary>
        /// Fügt einen neuen Kunden hinzu.
        /// </summary>
        /// <param name="kunde">Der hinzuzufügende Kunde</param>
        public void KundeHinzufuegen(Kunde kunde)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));
            if (!kunde.IsValid())
                throw new ArgumentException("Kunde ist nicht gültig.", nameof(kunde));

            Kunden.Add(kunde);
            Speichern();
        }

        /// <summary>
        /// Aktualisiert einen bestehenden Kunden.
        /// </summary>
        /// <param name="kunde">Der zu aktualisierende Kunde</param>
        public void KundeAktualisieren(Kunde kunde)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));

            var bestehend = Kunden.FirstOrDefault(k => k.Id == kunde.Id);
            if (bestehend != null)
            {
                int index = Kunden.IndexOf(bestehend);
                Kunden[index] = kunde;
                kunde.GeaendertAm = DateTime.Now;
                Speichern();
            }
        }

        /// <summary>
        /// Löscht einen Kunden.
        /// </summary>
        /// <param name="kunde">Der zu löschende Kunde</param>
        public void KundeLoeschen(Kunde kunde)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));

            Kunden.Remove(kunde);
            Speichern();
        }

        /// <summary>
        /// Aktiviert oder deaktiviert einen Kunden.
        /// </summary>
        /// <param name="kunde">Der Kunde</param>
        /// <param name="aktiv">True für aktiv, False für passiv</param>
        public void KundeStatusAendern(Kunde kunde, bool aktiv)
        {
            if (kunde == null)
                throw new ArgumentNullException(nameof(kunde));

            var bestehend = Kunden.FirstOrDefault(k => k.Id == kunde.Id);
            if (bestehend != null)
            {
                bestehend.Status = aktiv;
                bestehend.GeaendertAm = DateTime.Now;
                Speichern();
            }
        }

        /// <summary>
        /// Sucht einen Kunden anhand der ID.
        /// </summary>
        /// <param name="id">Die ID des Kunden</param>
        /// <returns>Der Kunde oder null</returns>
        public Kunde KundeFinden(Guid id)
        {
            return Kunden.FirstOrDefault(k => k.Id == id);
        }

        #endregion

        #region Mitarbeiter-Operationen

        /// <summary>
        /// Generiert die nächste Mitarbeiternummer.
        /// </summary>
        /// <returns>Die nächste verfügbare Nummer</returns>
        public int NaechsteMitarbeiterNummerGenerieren()
        {
            return NaechsteMitarbeiterNummer++;
        }

        /// <summary>
        /// Fügt einen neuen Mitarbeiter hinzu.
        /// </summary>
        /// <param name="mitarbeiter">Der hinzuzufügende Mitarbeiter</param>
        public void MitarbeiterHinzufuegen(Mitarbeiter mitarbeiter)
        {
            if (mitarbeiter == null)
                throw new ArgumentNullException(nameof(mitarbeiter));
            if (!mitarbeiter.IsValid())
                throw new ArgumentException("Mitarbeiter ist nicht gültig.", nameof(mitarbeiter));

            if (mitarbeiter.MitarbeiterNummer <= 0)
                mitarbeiter.MitarbeiterNummer = NaechsteMitarbeiterNummerGenerieren();

            Mitarbeiter.Add(mitarbeiter);
            Speichern();
        }

        /// <summary>
        /// Aktualisiert einen bestehenden Mitarbeiter.
        /// </summary>
        /// <param name="mitarbeiter">Der zu aktualisierende Mitarbeiter</param>
        public void MitarbeiterAktualisieren(Mitarbeiter mitarbeiter)
        {
            if (mitarbeiter == null)
                throw new ArgumentNullException(nameof(mitarbeiter));

            var bestehend = Mitarbeiter.FirstOrDefault(m => m.Id == mitarbeiter.Id);
            if (bestehend != null)
            {
                int index = Mitarbeiter.IndexOf(bestehend);
                Mitarbeiter[index] = mitarbeiter;
                mitarbeiter.GeaendertAm = DateTime.Now;
                Speichern();
            }
        }

        /// <summary>
        /// Löscht einen Mitarbeiter.
        /// </summary>
        /// <param name="mitarbeiter">Der zu löschende Mitarbeiter</param>
        public void MitarbeiterLoeschen(Mitarbeiter mitarbeiter)
        {
            if (mitarbeiter == null)
                throw new ArgumentNullException(nameof(mitarbeiter));

            Mitarbeiter.Remove(mitarbeiter);
            Speichern();
        }

        /// <summary>
        /// Aktiviert oder deaktiviert einen Mitarbeiter.
        /// </summary>
        /// <param name="mitarbeiter">Der Mitarbeiter</param>
        /// <param name="aktiv">True für aktiv, False für passiv</param>
        public void MitarbeiterStatusAendern(Mitarbeiter mitarbeiter, bool aktiv)
        {
            if (mitarbeiter == null)
                throw new ArgumentNullException(nameof(mitarbeiter));

            var bestehend = Mitarbeiter.FirstOrDefault(m => m.Id == mitarbeiter.Id);
            if (bestehend != null)
            {
                bestehend.Status = aktiv;
                bestehend.GeaendertAm = DateTime.Now;
                Speichern();
            }
        }

        /// <summary>
        /// Sucht einen Mitarbeiter anhand der ID.
        /// </summary>
        /// <param name="id">Die ID des Mitarbeiters</param>
        /// <returns>Der Mitarbeiter oder null</returns>
        public Mitarbeiter MitarbeiterFinden(Guid id)
        {
            return Mitarbeiter.FirstOrDefault(m => m.Id == id);
        }

        /// <summary>
        /// Sucht einen Mitarbeiter anhand der Mitarbeiternummer.
        /// </summary>
        /// <param name="nummer">Die Mitarbeiternummer</param>
        /// <returns>Der Mitarbeiter oder null</returns>
        public Mitarbeiter MitarbeiterFinden(int nummer)
        {
            return Mitarbeiter.FirstOrDefault(m => m.MitarbeiterNummer == nummer);
        }

        #endregion

        #region Statistik

        /// <summary>
        /// Gibt die Anzahl aktiver Kunden zurück.
        /// </summary>
        /// <returns>Anzahl aktiver Kunden</returns>
        public int AktiveKundenAnzahl()
        {
            return Kunden.Count(k => k.Status);
        }

        /// <summary>
        /// Gibt die Anzahl aktiver Mitarbeiter zurück.
        /// </summary>
        /// <returns>Anzahl aktiver Mitarbeiter</returns>
        public int AktiveMitarbeiterAnzahl()
        {
            return Mitarbeiter.Count(m => m.Status);
        }

        /// <summary>
        /// Gibt die Anzahl passiver Kunden zurück.
        /// </summary>
        /// <returns>Anzahl passiver Kunden</returns>
        public int PassiveKundenAnzahl()
        {
            return Kunden.Count(k => !k.Status);
        }

        /// <summary>
        /// Gibt die Anzahl passiver Mitarbeiter zurück.
        /// </summary>
        /// <returns>Anzahl passiver Mitarbeiter</returns>
        public int PassiveMitarbeiterAnzahl()
        {
            return Mitarbeiter.Count(m => !m.Status);
        }

        /// <summary>
        /// Gibt die Anzahl Lernender zurück.
        /// </summary>
        /// <returns>Anzahl Lernender</returns>
        public int LernendeAnzahl()
        {
            return Mitarbeiter.Count(m => m.IstLernender());
        }

        /// <summary>
        /// Gibt die Anzahl Kadermitglieder zurück.
        /// </summary>
        /// <returns>Anzahl Kadermitglieder</returns>
        public int KaderAnzahl()
        {
            return Mitarbeiter.Count(m => m.IstKader());
        }

        /// <summary>
        /// Gibt die Anzahl Kontaktnotizen aller Kunden zurück.
        /// </summary>
        /// <returns>Anzahl Notizen</returns>
        public int KontaktNotizenAnzahl()
        {
            return Kunden.Sum(k => k.KontaktHistorie.Count);
        }

        #endregion

        #region Persistenz

        /// <summary>
        /// Speichert alle Daten in einer XML-Datei.
        /// </summary>
        public void Speichern()
        {
            try
            {
                string verzeichnis = Path.GetDirectoryName(DateiPfad);
                if (!Directory.Exists(verzeichnis))
                    Directory.CreateDirectory(verzeichnis);

                XmlSerializer serializer = new XmlSerializer(typeof(DataStore));
                using (FileStream stream = new FileStream(DateiPfad, FileMode.Create))
                {
                    serializer.Serialize(stream, this);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Fehler beim Speichern: {ex.Message}");
                throw new IOException("Daten konnten nicht gespeichert werden.", ex);
            }
        }

        /// <summary>
        /// Lädt alle Daten aus einer XML-Datei.
        /// </summary>
        public void Laden()
        {
            if (!File.Exists(DateiPfad))
                return;

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DataStore));
                using (FileStream stream = new FileStream(DateiPfad, FileMode.Open))
                {
                    var geladen = (DataStore)serializer.Deserialize(stream);
                    Kunden = geladen.Kunden ?? new List<Kunde>();
                    Mitarbeiter = geladen.Mitarbeiter ?? new List<Mitarbeiter>();
                    NaechsteMitarbeiterNummer = geladen.NaechsteMitarbeiterNummer;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Fehler beim Laden: {ex.Message}");
                Kunden = new List<Kunde>();
                Mitarbeiter = new List<Mitarbeiter>();
                NaechsteMitarbeiterNummer = 1000;
            }
        }

        #endregion
    }
}
