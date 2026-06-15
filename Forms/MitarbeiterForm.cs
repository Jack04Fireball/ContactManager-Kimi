using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Models;
using ContactManager.Services;

namespace ContactManager.Forms
{
    /// <summary>
    /// Formular für die Verwaltung von Mitarbeitern (CRUD-Operationen).
    /// Ermöglicht Erstellen, Bearbeiten, Löschen und Anzeigen von Mitarbeitern.
    /// </summary>
    public partial class MitarbeiterForm : Form
    {
        #region Felder

        private DataStore _dataStore;
        private Mitarbeiter _aktuellerMitarbeiter;
        private ListBox lstMitarbeiter;
        private TextBox txtAnrede, txtVorname, txtNachname, txtAbteilung, txtAHV, txtWohnort, txtNationalitaet;
        private TextBox txtAdresse, txtPLZ, txtMobil, txtEmail, txtRolle, txtGeschaeftsadresse, txtTelefon;
        private DateTimePicker dtpGeburtsdatum, dtpEintritt, dtpAustritt;
        private CheckBox chkAustritt;
        private NumericUpDown numBeschaeftigungsgrad, numKaderstufe, numLehrjahre, numAktuellesLehrjahr;
        private ComboBox cmbStatus;
        private Button btnNeu, btnSpeichern, btnLoeschen, btnStatusAendern, btnSchliessen;
        private Label lblInfo, lblMitarbeiterNummer;
        private Panel pnlDetails, pnlListe;

        #endregion

        #region Konstruktoren

        /// <summary>
        /// Erstellt ein neues MitarbeiterForm für die Verwaltung aller Mitarbeiter.
        /// </summary>
        /// <param name="dataStore">Der DataStore</param>
        public MitarbeiterForm(DataStore dataStore)
        {
            _dataStore = dataStore;
            InitializeComponent();
            LadeMitarbeiter();
            FelderLeeren();
        }

        /// <summary>
        /// Erstellt ein neues MitarbeiterForm für die Bearbeitung eines bestimmten Mitarbeiters.
        /// </summary>
        /// <param name="dataStore">Der DataStore</param>
        /// <param name="mitarbeiter">Der zu bearbeitende Mitarbeiter</param>
        public MitarbeiterForm(DataStore dataStore, Mitarbeiter mitarbeiter)
        {
            _dataStore = dataStore;
            _aktuellerMitarbeiter = mitarbeiter;
            InitializeComponent();
            LadeMitarbeiter();
            MitarbeiterAnzeigen(mitarbeiter);
            lstMitarbeiter.SelectedItem = mitarbeiter;
        }

        #endregion

        #region Initialisierung

        private void InitializeComponent()
        {
            Text = "Mitarbeiterverwaltung";
            Size = new Size(1050, 750);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            // Linke Seite - Liste
            pnlListe = new Panel
            {
                Dock = DockStyle.Left,
                Width = 320,
                Padding = new Padding(10),
                BackColor = Color.White
            };

            var lblListe = new Label
            {
                Text = "Mitarbeiterliste",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            lstMitarbeiter = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(290, 580),
                Font = new Font("Segoe UI", 9),
                IntegralHeight = false
            };
            lstMitarbeiter.SelectedIndexChanged += LstMitarbeiter_SelectedIndexChanged;
            lstMitarbeiter.DoubleClick += LstMitarbeiter_DoubleClick;

            btnNeu = new Button
            {
                Text = "Neuer Mitarbeiter",
                Location = new Point(10, 630),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNeu.FlatAppearance.BorderSize = 0;
            btnNeu.Click += BtnNeu_Click;

            btnLoeschen = new Button
            {
                Text = "Löschen",
                Location = new Point(160, 630),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(205, 92, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLoeschen.FlatAppearance.BorderSize = 0;
            btnLoeschen.Click += BtnLoeschen_Click;

            pnlListe.Controls.AddRange(new Control[] { lblListe, lstMitarbeiter, btnNeu, btnLoeschen });

            // Rechte Seite - Details
            pnlDetails = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.White,
                AutoScroll = true
            };

            var lblDetails = new Label
            {
                Text = "Mitarbeiterdetails",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            lblMitarbeiterNummer = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 102, 153),
                AutoSize = true,
                Location = new Point(20, 35)
            };

            lblInfo = new Label
            {
                Text = "Wählen Sie einen Mitarbeiter aus oder erstellen Sie einen neuen.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 55)
            };

            int y = 90;
            int lblW = 140;
            int ctrlW = 200;

            txtAnrede = ErstelleTextBox("Anrede:", ref y, lblW, ctrlW);
            txtVorname = ErstelleTextBox("Vorname:*", ref y, lblW, ctrlW);
            txtNachname = ErstelleTextBox("Nachname:*", ref y, lblW, ctrlW);

            var lblGeb = new Label { Text = "Geburtsdatum:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            dtpGeburtsdatum = new DateTimePicker { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Format = DateTimePickerFormat.Short };
            y += 35;

            txtAbteilung = ErstelleTextBox("Abteilung:*", ref y, lblW, ctrlW);
            txtRolle = ErstelleTextBox("Rolle:*", ref y, lblW, ctrlW);
            txtAHV = ErstelleTextBox("AHV-Nummer:", ref y, lblW, ctrlW);

            txtAdresse = ErstelleTextBox("Adresse:", ref y, lblW, ctrlW);
            txtPLZ = ErstelleTextBox("PLZ:", ref y, lblW, ctrlW);
            txtWohnort = ErstelleTextBox("Wohnort:", ref y, lblW, ctrlW);
            txtNationalitaet = ErstelleTextBox("Nationalität:", ref y, lblW, ctrlW);

            txtTelefon = ErstelleTextBox("Telefon Geschäft:", ref y, lblW, ctrlW);
            txtMobil = ErstelleTextBox("Mobiltelefon:", ref y, lblW, ctrlW);
            txtEmail = ErstelleTextBox("E-Mail:", ref y, lblW, ctrlW);
            txtGeschaeftsadresse = ErstelleTextBox("Geschäftsadresse:", ref y, lblW, ctrlW);

            var lblEintritt = new Label { Text = "Eintrittsdatum:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            dtpEintritt = new DateTimePicker { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Format = DateTimePickerFormat.Short };
            y += 35;

            chkAustritt = new CheckBox { Text = "Austritt:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            dtpAustritt = new DateTimePicker { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Format = DateTimePickerFormat.Short, Enabled = false };
            chkAustritt.CheckedChanged += (s, e) => dtpAustritt.Enabled = chkAustritt.Checked;
            y += 35;

            var lblBesch = new Label { Text = "Beschäftigungsgrad:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            numBeschaeftigungsgrad = new NumericUpDown { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Minimum = 0, Maximum = 100, Value = 100 };
            y += 35;

            var lblKader = new Label { Text = "Kaderstufe (0-5):", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            numKaderstufe = new NumericUpDown { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Minimum = 0, Maximum = 5, Value = 0 };
            y += 35;

            var lblLehr = new Label { Text = "Lehrjahre:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            numLehrjahre = new NumericUpDown { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Minimum = 0, Maximum = 10, Value = 0 };
            numLehrjahre.ValueChanged += (s, e) => numAktuellesLehrjahr.Enabled = numLehrjahre.Value > 0;
            y += 35;

            var lblAktL = new Label { Text = "Aktuelles Lehrjahr:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            numAktuellesLehrjahr = new NumericUpDown { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Minimum = 1, Maximum = 10, Value = 1, Enabled = false };
            y += 35;

            var lblStatus = new Label { Text = "Status:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            cmbStatus = new ComboBox { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Aktiv", "Passiv" });
            cmbStatus.SelectedIndex = 0;
            y += 45;

            btnSpeichern = new Button
            {
                Text = "Speichern",
                Location = new Point(20, y),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSpeichern.FlatAppearance.BorderSize = 0;
            btnSpeichern.Click += BtnSpeichern_Click;

            btnStatusAendern = new Button
            {
                Text = "Status ändern",
                Location = new Point(150, y),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(218, 165, 32),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStatusAendern.FlatAppearance.BorderSize = 0;
            btnStatusAendern.Click += BtnStatusAendern_Click;

            btnSchliessen = new Button
            {
                Text = "Schliessen",
                Location = new Point(280, y),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSchliessen.FlatAppearance.BorderSize = 0;
            btnSchliessen.Click += (s, e) => Close();

            pnlDetails.Controls.AddRange(new Control[] {
                lblDetails, lblMitarbeiterNummer, lblInfo,
                lblGeb, dtpGeburtsdatum, lblEintritt, dtpEintritt, chkAustritt, dtpAustritt,
                lblBesch, numBeschaeftigungsgrad, lblKader, numKaderstufe, lblLehr, numLehrjahre, lblAktL, numAktuellesLehrjahr,
                lblStatus, cmbStatus,
                btnSpeichern, btnStatusAendern, btnSchliessen
            });

            pnlDetails.Controls.AddRange(new Control[] { txtAnrede, txtVorname, txtNachname, txtAbteilung, txtRolle, txtAHV, txtAdresse, txtPLZ, txtWohnort, txtNationalitaet, txtTelefon, txtMobil, txtEmail, txtGeschaeftsadresse });

            // Labels
            string[] labels = { "Anrede:", "Vorname:*", "Nachname:*", "Abteilung:*", "Rolle:*", "AHV-Nummer:", "Adresse:", "PLZ:", "Wohnort:", "Nationalität:", "Telefon Geschäft:", "Mobiltelefon:", "E-Mail:", "Geschäftsadresse:" };
            int ly = 90;
            foreach (var l in labels)
            {
                pnlDetails.Controls.Add(new Label { Text = l, Location = new Point(20, ly), Width = lblW, Font = new Font("Segoe UI", 9) });
                ly += 35;
            }

            Controls.Add(pnlDetails);
            Controls.Add(pnlListe);
        }

        private TextBox ErstelleTextBox(string label, ref int y, int lblW, int ctrlW)
        {
            var txt = new TextBox
            {
                Location = new Point(20 + lblW + 5, y - 2),
                Width = ctrlW,
                Font = new Font("Segoe UI", 9)
            };
            y += 35;
            return txt;
        }

        #endregion

        #region Daten laden

        private void LadeMitarbeiter()
        {
            lstMitarbeiter.Items.Clear();
            var mitarbeiter = _dataStore.Mitarbeiter.OrderBy(m => m.Nachname).ThenBy(m => m.Vorname).ToList();
            foreach (var m in mitarbeiter) lstMitarbeiter.Items.Add(m);
            lblInfo.Text = $"{_dataStore.Mitarbeiter.Count} Mitarbeiter gespeichert.";
        }

        private void MitarbeiterAnzeigen(Mitarbeiter m)
        {
            if (m == null)
            {
                FelderLeeren();
                return;
            }

            _aktuellerMitarbeiter = m;
            lblMitarbeiterNummer.Text = $"Mitarbeiternummer: {m.MitarbeiterNummer}";
            txtAnrede.Text = m.Anrede;
            txtVorname.Text = m.Vorname;
            txtNachname.Text = m.Nachname;
            dtpGeburtsdatum.Value = m.Geburtsdatum;
            txtAbteilung.Text = m.Abteilung;
            txtRolle.Text = m.Rolle;
            txtAHV.Text = m.AHVNummer;
            txtAdresse.Text = m.Adresse;
            txtPLZ.Text = m.PLZ;
            txtWohnort.Text = m.Wohnort;
            txtNationalitaet.Text = m.Nationalitaet;
            txtTelefon.Text = m.TelefonGeschaeft;
            txtMobil.Text = m.Mobiltelefon;
            txtEmail.Text = m.Email;
            txtGeschaeftsadresse.Text = m.Geschaeftsadresse;
            dtpEintritt.Value = m.Eintrittsdatum;
            chkAustritt.Checked = m.Austrittsdatum.HasValue;
            if (m.Austrittsdatum.HasValue) dtpAustritt.Value = m.Austrittsdatum.Value;
            dtpAustritt.Enabled = m.Austrittsdatum.HasValue;
            numBeschaeftigungsgrad.Value = m.Beschaeftigungsgrad;
            numKaderstufe.Value = m.Kaderstufe;
            numLehrjahre.Value = m.Lehrjahre;
            numAktuellesLehrjahr.Enabled = m.IstLernender();
            if (m.AktuellesLehrjahr.HasValue) numAktuellesLehrjahr.Value = m.AktuellesLehrjahr.Value;
            cmbStatus.SelectedIndex = m.Status ? 0 : 1;

            lblInfo.Text = $"Mitarbeiter seit {m.ErstelltAm:dd.MM.yyyy} | Letzte Änderung: {m.GeaendertAm:dd.MM.yyyy HH:mm}";
        }

        private void FelderLeeren()
        {
            _aktuellerMitarbeiter = null;
            lblMitarbeiterNummer.Text = "Neuer Mitarbeiter (Nummer wird automatisch vergeben)";
            txtAnrede.Clear();
            txtVorname.Clear();
            txtNachname.Clear();
            dtpGeburtsdatum.Value = DateTime.Now.AddYears(-30);
            txtAbteilung.Clear();
            txtRolle.Clear();
            txtAHV.Clear();
            txtAdresse.Clear();
            txtPLZ.Clear();
            txtWohnort.Clear();
            txtNationalitaet.Clear();
            txtTelefon.Clear();
            txtMobil.Clear();
            txtEmail.Clear();
            txtGeschaeftsadresse.Clear();
            dtpEintritt.Value = DateTime.Now;
            chkAustritt.Checked = false;
            dtpAustritt.Enabled = false;
            numBeschaeftigungsgrad.Value = 100;
            numKaderstufe.Value = 0;
            numLehrjahre.Value = 0;
            numAktuellesLehrjahr.Value = 1;
            numAktuellesLehrjahr.Enabled = false;
            cmbStatus.SelectedIndex = 0;
            lblInfo.Text = "Neuen Mitarbeiter erstellen. Pflichtfelder sind mit * markiert.";
        }

        #endregion

        #region Event Handler

        private void LstMitarbeiter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMitarbeiter.SelectedItem is Mitarbeiter m) MitarbeiterAnzeigen(m);
        }

        private void LstMitarbeiter_DoubleClick(object sender, EventArgs e)
        {
            if (lstMitarbeiter.SelectedItem is Mitarbeiter m) MitarbeiterAnzeigen(m);
        }

        private void BtnNeu_Click(object sender, EventArgs e)
        {
            FelderLeeren();
            lstMitarbeiter.ClearSelected();
        }

        private void BtnSpeichern_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVorname.Text) || string.IsNullOrWhiteSpace(txtNachname.Text))
                {
                    MessageBox.Show("Vorname und Nachname sind Pflichtfelder.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtAbteilung.Text) || string.IsNullOrWhiteSpace(txtRolle.Text))
                {
                    MessageBox.Show("Abteilung und Rolle sind Pflichtfelder.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_aktuellerMitarbeiter == null)
                {
                    var mitarbeiter = new Mitarbeiter
                    {
                        Anrede = txtAnrede.Text.Trim(),
                        Vorname = txtVorname.Text.Trim(),
                        Nachname = txtNachname.Text.Trim(),
                        Geburtsdatum = dtpGeburtsdatum.Value,
                        Abteilung = txtAbteilung.Text.Trim(),
                        Rolle = txtRolle.Text.Trim(),
                        AHVNummer = txtAHV.Text.Trim(),
                        Adresse = txtAdresse.Text.Trim(),
                        PLZ = txtPLZ.Text.Trim(),
                        Wohnort = txtWohnort.Text.Trim(),
                        Nationalitaet = txtNationalitaet.Text.Trim(),
                        TelefonGeschaeft = txtTelefon.Text.Trim(),
                        Mobiltelefon = txtMobil.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Geschaeftsadresse = txtGeschaeftsadresse.Text.Trim(),
                        Eintrittsdatum = dtpEintritt.Value,
                        Austrittsdatum = chkAustritt.Checked ? dtpAustritt.Value : (DateTime?)null,
                        Beschaeftigungsgrad = (int)numBeschaeftigungsgrad.Value,
                        Kaderstufe = (int)numKaderstufe.Value,
                        Lehrjahre = (int)numLehrjahre.Value,
                        AktuellesLehrjahr = numLehrjahre.Value > 0 ? (int)numAktuellesLehrjahr.Value : (int?)null,
                        Status = cmbStatus.SelectedIndex == 0
                    };
                    _dataStore.MitarbeiterHinzufuegen(mitarbeiter);
                    MessageBox.Show($"Mitarbeiter erfolgreich erstellt mit Nummer {mitarbeiter.MitarbeiterNummer}.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _aktuellerMitarbeiter.Anrede = txtAnrede.Text.Trim();
                    _aktuellerMitarbeiter.Vorname = txtVorname.Text.Trim();
                    _aktuellerMitarbeiter.Nachname = txtNachname.Text.Trim();
                    _aktuellerMitarbeiter.Geburtsdatum = dtpGeburtsdatum.Value;
                    _aktuellerMitarbeiter.Abteilung = txtAbteilung.Text.Trim();
                    _aktuellerMitarbeiter.Rolle = txtRolle.Text.Trim();
                    _aktuellerMitarbeiter.AHVNummer = txtAHV.Text.Trim();
                    _aktuellerMitarbeiter.Adresse = txtAdresse.Text.Trim();
                    _aktuellerMitarbeiter.PLZ = txtPLZ.Text.Trim();
                    _aktuellerMitarbeiter.Wohnort = txtWohnort.Text.Trim();
                    _aktuellerMitarbeiter.Nationalitaet = txtNationalitaet.Text.Trim();
                    _aktuellerMitarbeiter.TelefonGeschaeft = txtTelefon.Text.Trim();
                    _aktuellerMitarbeiter.Mobiltelefon = txtMobil.Text.Trim();
                    _aktuellerMitarbeiter.Email = txtEmail.Text.Trim();
                    _aktuellerMitarbeiter.Geschaeftsadresse = txtGeschaeftsadresse.Text.Trim();
                    _aktuellerMitarbeiter.Eintrittsdatum = dtpEintritt.Value;
                    _aktuellerMitarbeiter.Austrittsdatum = chkAustritt.Checked ? dtpAustritt.Value : (DateTime?)null;
                    _aktuellerMitarbeiter.Beschaeftigungsgrad = (int)numBeschaeftigungsgrad.Value;
                    _aktuellerMitarbeiter.Kaderstufe = (int)numKaderstufe.Value;
                    _aktuellerMitarbeiter.Lehrjahre = (int)numLehrjahre.Value;
                    _aktuellerMitarbeiter.AktuellesLehrjahr = numLehrjahre.Value > 0 ? (int)numAktuellesLehrjahr.Value : (int?)null;
                    _aktuellerMitarbeiter.Status = cmbStatus.SelectedIndex == 0;
                    _dataStore.MitarbeiterAktualisieren(_aktuellerMitarbeiter);
                    MessageBox.Show("Mitarbeiter erfolgreich aktualisiert.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LadeMitarbeiter();
                if (_aktuellerMitarbeiter != null) lstMitarbeiter.SelectedItem = _aktuellerMitarbeiter;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoeschen_Click(object sender, EventArgs e)
        {
            if (_aktuellerMitarbeiter == null)
            {
                MessageBox.Show("Bitte wählen Sie einen Mitarbeiter aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Möchten Sie den Mitarbeiter '{_aktuellerMitarbeiter.GetFullName()}' (Nr. {_aktuellerMitarbeiter.MitarbeiterNummer}) wirklich löschen?", "Löschen bestätigen",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _dataStore.MitarbeiterLoeschen(_aktuellerMitarbeiter);
                    FelderLeeren();
                    LadeMitarbeiter();
                    MessageBox.Show("Mitarbeiter wurde gelöscht.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnStatusAendern_Click(object sender, EventArgs e)
        {
            if (_aktuellerMitarbeiter == null)
            {
                MessageBox.Show("Bitte wählen Sie einen Mitarbeiter aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool neuerStatus = !_aktuellerMitarbeiter.Status;
            string statusText = neuerStatus ? "aktiv" : "passiv";

            if (MessageBox.Show($"Mitarbeiter-Status auf '{statusText}' ändern?", "Status ändern",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _dataStore.MitarbeiterStatusAendern(_aktuellerMitarbeiter, neuerStatus);
                    MitarbeiterAnzeigen(_aktuellerMitarbeiter);
                    LadeMitarbeiter();
                    MessageBox.Show($"Status geändert auf {statusText}.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion
    }
}
