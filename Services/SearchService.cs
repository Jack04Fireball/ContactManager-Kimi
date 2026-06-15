using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ContactManager.Models;

namespace ContactManager.Services
{
    /// <summary>
    /// Service für Suchfunktionen im ContactManager.
    /// Bietet verschiedene Suchmöglichkeiten über Kunden und Mitarbeiter.
    /// </summary>
    public class SearchService
    {
        #region Eigenschaften

        private readonly DataStore _dataStore;

        #endregion

        #region Konstruktor

        /// <summary>
        /// Erstellt eine neue Instanz des SearchService.
        /// </summary>
        /// <param name="dataStore">Der zu verwendende DataStore</param>
        public SearchService(DataStore dataStore)
        {
            _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        }

        #endregion

        #region Kunden-Suche

        /// <summary>
        /// Sucht Kunden nach Vorname, Nachname oder Teilnamen.
        /// </summary>
        /// <param name="suchbegriff">Der Suchbegriff</param>
        /// <returns>Liste gefundener Kunden</returns>
        public List<Kunde> KundenSuchen(string suchbegriff)
        {
            if (string.IsNullOrWhiteSpace(suchbegriff))
                return _dataStore.Kunden.ToList();

            string begriff = suchbegriff.ToLower();
            return _dataStore.Kunden.Where(k =>
                k.Vorname.ToLower().Contains(begriff) ||
                k.Nachname.ToLower().Contains(begriff) ||
                k.Email.ToLower().Contains(begriff) ||
                k.Titel.ToLower().Contains(begriff))
                .ToList();
        }

        /// <summary>
        /// Sucht Kunden anhand des Geburtsdatums.
        /// </summary>
        /// <param name="geburtsdatum">Das gesuchte Geburtsdatum</param>
        /// <returns>Liste gefundener Kunden</returns>
        public List<Kunde> KundenSuchen(DateTime geburtsdatum)
        {
            return _dataStore.Kunden.Where(k =>
                k.Geburtsdatum.Date == geburtsdatum.Date)
                .ToList();
        }

        /// <summary>
        /// Sucht Kunden anhand des Status.
        /// </summary>
        /// <param name="aktiv">True für aktiv, False für passiv</param>
        /// <returns>Liste gefundener Kunden</returns>
        public List<Kunde> KundenNachStatus(bool aktiv)
        {
            return _dataStore.Kunden.Where(k => k.Status == aktiv).ToList();
        }

        /// <summary>
        /// Sucht Kunden mit Kontaktnotizen.
        /// </summary>
        /// <returns>Liste der Kunden mit mindestens einer Notiz</returns>
        public List<Kunde> KundenMitKontaktNotizen()
        {
            return _dataStore.Kunden.Where(k => k.KontaktHistorie.Any()).ToList();
        }

        #endregion

        #region Mitarbeiter-Suche

        /// <summary>
        /// Sucht Mitarbeiter nach Vorname, Nachname oder Teilnamen.
        /// </summary>
        /// <param name="suchbegriff">Der Suchbegriff</param>
        /// <returns>Liste gefundener Mitarbeiter</returns>
        public List<Mitarbeiter> MitarbeiterSuchen(string suchbegriff)
        {
            if (string.IsNullOrWhiteSpace(suchbegriff))
                return _dataStore.Mitarbeiter.ToList();

            string begriff = suchbegriff.ToLower();
            return _dataStore.Mitarbeiter.Where(m =>
                m.Vorname.ToLower().Contains(begriff) ||
                m.Nachname.ToLower().Contains(begriff) ||
                m.Abteilung.ToLower().Contains(begriff) ||
                m.Rolle.ToLower().Contains(begriff) ||
                m.Email.ToLower().Contains(begriff) ||
                m.MitarbeiterNummer.ToString().Contains(begriff))
                .ToList();
        }

        /// <summary>
        /// Sucht Mitarbeiter anhand der Mitarbeiternummer.
        /// </summary>
        /// <param name="nummer">Die Mitarbeiternummer</param>
        /// <returns>Liste gefundener Mitarbeiter</returns>
        public List<Mitarbeiter> MitarbeiterSuchen(int nummer)
        {
            return _dataStore.Mitarbeiter.Where(m => m.MitarbeiterNummer == nummer).ToList();
        }

        /// <summary>
        /// Sucht Mitarbeiter anhand des Geburtsdatums.
        /// </summary>
        /// <param name="geburtsdatum">Das gesuchte Geburtsdatum</param>
        /// <returns>Liste gefundener Mitarbeiter</returns>
        public List<Mitarbeiter> MitarbeiterSuchen(DateTime geburtsdatum)
        {
            return _dataStore.Mitarbeiter.Where(m =>
                m.Geburtsdatum.Date == geburtsdatum.Date)
                .ToList();
        }

        /// <summary>
        /// Sucht Mitarbeiter nach Abteilung.
        /// </summary>
        /// <param name="abteilung">Die Abteilung</param>
        /// <returns>Liste gefundener Mitarbeiter</returns>
        public List<Mitarbeiter> MitarbeiterNachAbteilung(string abteilung)
        {
            if (string.IsNullOrWhiteSpace(abteilung))
                return _dataStore.Mitarbeiter.ToList();

            return _dataStore.Mitarbeiter.Where(m =>
                m.Abteilung.ToLower().Contains(abteilung.ToLower()))
                .ToList();
        }

        /// <summary>
        /// Sucht Mitarbeiter anhand des Status.
        /// </summary>
        /// <param name="aktiv">True für aktiv, False für passiv</param>
        /// <returns>Liste gefundener Mitarbeiter</returns>
        public List<Mitarbeiter> MitarbeiterNachStatus(bool aktiv)
        {
            return _dataStore.Mitarbeiter.Where(m => m.Status == aktiv).ToList();
        }

        #endregion

        #region Kombinierte Suche

        /// <summary>
        /// Sucht sowohl Kunden als auch Mitarbeiter nach einem Suchbegriff.
        /// </summary>
        /// <param name="suchbegriff">Der Suchbegriff</param>
        /// <returns>Tupel mit Kunden- und Mitarbeiter-Listen</returns>
        public (List<Kunde> Kunden, List<Mitarbeiter> Mitarbeiter) AlleSuchen(string suchbegriff)
        {
            return (KundenSuchen(suchbegriff), MitarbeiterSuchen(suchbegriff));
        }

        #endregion
    }
}
