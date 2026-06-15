using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Models;
using ContactManager.Services;

namespace ContactManager.Forms
{
    /// <summary>
    /// Formular für die Verwaltung von Kunden (CRUD-Operationen).
    /// Ermöglicht Erstellen, Bearbeiten, Löschen und Anzeigen von Kunden.
    /// </summary>
    public partial class KundeForm : Form
    {
        #region Felder

        private DataStore _dataStore;
        private Kunde _aktuellerKunde;
        private ListBox lstKunden;
        private TextBox txtAnrede, txtVorname, txtNachname, txtTitel, txtTelefon, txtMobil, txtEmail;
        private DateTimePicker dtpGeburtsdatum;
        private ComboBox cmbGeschlecht, cmbStatus;
        private Button btnNeu, btnSpeichern, btnLoeschen, btnStatusAendern, btnNotiz, btnSchliessen;
        private Label lblInfo;
        private Panel pnlDetails, pnlListe;
        private ListBox lstNotizen;

        #endregion

        #region Konstruktoren

        /// <summary>
        /// Erstellt ein neues KundeForm für die Verwaltung aller Kunden.
        /// </summary>
        /// <param name="dataStore">Der DataStore</param>
        public KundeForm(DataStore dataStore)
        {
            _dataStore = dataStore;
            InitializeComponent();
            LadeKunden();
            FelderLeeren();
        }

        /// <summary>
        /// Erstellt ein neues KundeForm für die Bearbeitung eines bestimmten Kunden.
        /// </summary>
        /// <param name="dataStore">Der DataStore</param>
        /// <param name="kunde">Der zu bearbeitende Kunde</param>
        public KundeForm(DataStore dataStore, Kunde kunde)
        {
            _dataStore = dataStore;
            _aktuellerKunde = kunde;
            InitializeComponent();
            LadeKunden();
            KundeAnzeigen(kunde);
            lstKunden.SelectedItem = kunde;
        }

        #endregion

        #region Initialisierung

        private void InitializeComponent()
        {
            Text = "Kundenverwaltung";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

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
                Text = "Kundenliste",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            lstKunden = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(290, 480),
                Font = new Font("Segoe UI", 9),
                IntegralHeight = false
            };
            lstKunden.SelectedIndexChanged += LstKunden_SelectedIndexChanged;
            lstKunden.DoubleClick += LstKunden_DoubleClick;

            btnNeu = new Button
            {
                Text = "Neuer Kunde",
                Location = new Point(10, 530),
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
                Location = new Point(160, 530),
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(205, 92, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLoeschen.FlatAppearance.BorderSize = 0;
            btnLoeschen.Click += BtnLoeschen_Click;

            pnlListe.Controls.AddRange(new Control[] { lblListe, lstKunden, btnNeu, btnLoeschen });

            // Rechte Seite - Details
            pnlDetails = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.White
            };

            var lblDetails = new Label
            {
                Text = "Kundendetails",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            lblInfo = new Label
            {
                Text = "Wählen Sie einen Kunden aus oder erstellen Sie einen neuen.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 35)
            };

            int y = 70;
            int lblW = 130;
            int ctrlW = 250;

            txtAnrede = ErstelleTextBox("Anrede:", ref y, lblW, ctrlW);
            txtVorname = ErstelleTextBox("Vorname:*", ref y, lblW, ctrlW);
            txtNachname = ErstelleTextBox("Nachname:*", ref y, lblW, ctrlW);
            txtTitel = ErstelleTextBox("Titel:", ref y, lblW, ctrlW);

            var lblGeb = new Label { Text = "Geburtsdatum:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            dtpGeburtsdatum = new DateTimePicker { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, Format = DateTimePickerFormat.Short };
            y += 35;

            var lblGeschl = new Label { Text = "Geschlecht:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            cmbGeschlecht = new ComboBox { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, DropDownStyle = ComboBoxStyle.DropDown };
            cmbGeschlecht.Items.AddRange(new object[] { "Männlich", "Weiblich", "Divers", "Nicht angegeben" });
            y += 35;

            txtTelefon = ErstelleTextBox("Telefon Geschäft:", ref y, lblW, ctrlW);
            txtMobil = ErstelleTextBox("Mobiltelefon:", ref y, lblW, ctrlW);
            txtEmail = ErstelleTextBox("E-Mail:*", ref y, lblW, ctrlW);

            var lblStatus = new Label { Text = "Status:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9) };
            cmbStatus = new ComboBox { Location = new Point(20 + lblW + 5, y - 2), Width = ctrlW, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Aktiv", "Passiv" });
            cmbStatus.SelectedIndex = 0;
            y += 35;

            // Kontaktnotizen
            var lblNotizen = new Label { Text = "Kontaktnotizen:", Location = new Point(20, y), Width = lblW, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            y += 25;

            lstNotizen = new ListBox
            {
                Location = new Point(20, y),
                Size = new Size(380, 100),
                Font = new Font("Segoe UI", 8),
                IntegralHeight = false
            };
            y += 105;

            btnNotiz = new Button
            {
                Text = "Notiz hinzufügen",
                Location = new Point(20, y),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNotiz.FlatAppearance.BorderSize = 0;
            btnNotiz.Click += BtnNotiz_Click;
            y += 40;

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
                lblDetails, lblInfo,
                lblGeb, dtpGeburtsdatum, lblGeschl, cmbGeschlecht, lblStatus, cmbStatus,
                lblNotizen, lstNotizen,
                btnSpeichern, btnStatusAendern, btnSchliessen, btnNotiz
            });

            pnlDetails.Controls.AddRange(new Control[] { txtAnrede, txtVorname, txtNachname, txtTitel, txtTelefon, txtMobil, txtEmail });

            // Labels für TextBoxen
            pnlDetails.Controls.Add(new Label { Text = "Anrede:", Location = new Point(20, 70), Width = lblW, Font = new Font("Segoe UI", 9) });
            pnlDetails.Controls.Add(new Label { Text = "Vorname:*", Location = new Point(20, 105), Width = lblW, Font = new Font("Segoe UI", 9) });
            pnlDetails.Controls.Add(new Label { Text = "Nachname:*", Location = new Point(20, 140), Width = lblW, Font = new Font("Segoe UI", 9) });
            pnlDetails.Controls.Add(new Label { Text = "Titel:", Location = new Point(20, 175), Width = lblW, Font = new Font("Segoe UI", 9) });
            pnlDetails.Controls.Add(new Label { Text = "Telefon Geschäft:", Location = new Point(20, 280), Width = lblW, Font = new Font("Segoe UI", 9) });
            pnlDetails.Controls.Add(new Label { Text = "Mobiltelefon:", Location = new Point(20, 315), Width = lblW, Font = new Font("Segoe UI", 9) });
            pnlDetails.Controls.Add(new Label { Text = "E-Mail:*", Location = new Point(20, 350), Width = lblW, Font = new Font("Segoe UI", 9) });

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

        private void LadeKunden()
        {
            lstKunden.Items.Clear();
            var kunden = _dataStore.Kunden.OrderBy(k => k.Nachname).ThenBy(k => k.Vorname).ToList();
            foreach (var k in kunden) lstKunden.Items.Add(k);
            lblInfo.Text = $"{_dataStore.Kunden.Count} Kunden gespeichert.";
        }

        private void KundeAnzeigen(Kunde kunde)
        {
            if (kunde == null)
            {
                FelderLeeren();
                return;
            }

            _aktuellerKunde = kunde;
            txtAnrede.Text = kunde.Anrede;
            txtVorname.Text = kunde.Vorname;
            txtNachname.Text = kunde.Nachname;
            txtTitel.Text = kunde.Titel;
            dtpGeburtsdatum.Value = kunde.Geburtsdatum;
            cmbGeschlecht.Text = kunde.Geschlecht;
            txtTelefon.Text = kunde.TelefonGeschaeft;
            txtMobil.Text = kunde.Mobiltelefon;
            txtEmail.Text = kunde.Email;
            cmbStatus.SelectedIndex = kunde.Status ? 0 : 1;

            lstNotizen.Items.Clear();
            foreach (var n in kunde.KontaktHistorie.OrderByDescending(n => n.Datum))
                lstNotizen.Items.Add(n);

            lblInfo.Text = $"Kunde seit {kunde.ErstelltAm:dd.MM.yyyy} | Letzte Änderung: {kunde.GeaendertAm:dd.MM.yyyy HH:mm}";
        }

        private void FelderLeeren()
        {
            _aktuellerKunde = null;
            txtAnrede.Clear();
            txtVorname.Clear();
            txtNachname.Clear();
            txtTitel.Clear();
            dtpGeburtsdatum.Value = DateTime.Now.AddYears(-30);
            cmbGeschlecht.SelectedIndex = -1;
            txtTelefon.Clear();
            txtMobil.Clear();
            txtEmail.Clear();
            cmbStatus.SelectedIndex = 0;
            lstNotizen.Items.Clear();
            lblInfo.Text = "Neuen Kunden erstellen. Pflichtfelder sind mit * markiert.";
        }

        #endregion

        #region Event Handler

        private void LstKunden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstKunden.SelectedItem is Kunde k) KundeAnzeigen(k);
        }

        private void LstKunden_DoubleClick(object sender, EventArgs e)
        {
            if (lstKunden.SelectedItem is Kunde k) KundeAnzeigen(k);
        }

        private void BtnNeu_Click(object sender, EventArgs e)
        {
            FelderLeeren();
            lstKunden.ClearSelected();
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
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("E-Mail ist ein Pflichtfeld.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_aktuellerKunde == null)
                {
                    var kunde = new Kunde
                    {
                        Anrede = txtAnrede.Text.Trim(),
                        Vorname = txtVorname.Text.Trim(),
                        Nachname = txtNachname.Text.Trim(),
                        Titel = txtTitel.Text.Trim(),
                        Geburtsdatum = dtpGeburtsdatum.Value,
                        Geschlecht = cmbGeschlecht.Text,
                        TelefonGeschaeft = txtTelefon.Text.Trim(),
                        Mobiltelefon = txtMobil.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Status = cmbStatus.SelectedIndex == 0
                    };
                    _dataStore.KundeHinzufuegen(kunde);
                    MessageBox.Show("Kunde erfolgreich erstellt.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _aktuellerKunde.Anrede = txtAnrede.Text.Trim();
                    _aktuellerKunde.Vorname = txtVorname.Text.Trim();
                    _aktuellerKunde.Nachname = txtNachname.Text.Trim();
                    _aktuellerKunde.Titel = txtTitel.Text.Trim();
                    _aktuellerKunde.Geburtsdatum = dtpGeburtsdatum.Value;
                    _aktuellerKunde.Geschlecht = cmbGeschlecht.Text;
                    _aktuellerKunde.TelefonGeschaeft = txtTelefon.Text.Trim();
                    _aktuellerKunde.Mobiltelefon = txtMobil.Text.Trim();
                    _aktuellerKunde.Email = txtEmail.Text.Trim();
                    _aktuellerKunde.Status = cmbStatus.SelectedIndex == 0;
                    _dataStore.KundeAktualisieren(_aktuellerKunde);
                    MessageBox.Show("Kunde erfolgreich aktualisiert.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LadeKunden();
                if (_aktuellerKunde != null) lstKunden.SelectedItem = _aktuellerKunde;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoeschen_Click(object sender, EventArgs e)
        {
            if (_aktuellerKunde == null)
            {
                MessageBox.Show("Bitte wählen Sie einen Kunden aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Möchten Sie den Kunden '{_aktuellerKunde.GetFullName()}' wirklich löschen?", "Löschen bestätigen",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _dataStore.KundeLoeschen(_aktuellerKunde);
                    FelderLeeren();
                    LadeKunden();
                    MessageBox.Show("Kunde wurde gelöscht.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnStatusAendern_Click(object sender, EventArgs e)
        {
            if (_aktuellerKunde == null)
            {
                MessageBox.Show("Bitte wählen Sie einen Kunden aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool neuerStatus = !_aktuellerKunde.Status;
            string statusText = neuerStatus ? "aktiv" : "passiv";

            if (MessageBox.Show($"Kunden-Status auf '{statusText}' ändern?", "Status ändern",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _dataStore.KundeStatusAendern(_aktuellerKunde, neuerStatus);
                    KundeAnzeigen(_aktuellerKunde);
                    LadeKunden();
                    MessageBox.Show($"Status geändert auf {statusText}.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnNotiz_Click(object sender, EventArgs e)
        {
            if (_aktuellerKunde == null)
            {
                MessageBox.Show("Bitte wählen Sie einen Kunden aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new KontaktNotizForm(_aktuellerKunde))
            {
                if (form.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(form.NotizText))
                {
                    _aktuellerKunde.AddKontaktNotiz(form.NotizText, form.Autor);
                    _dataStore.KundeAktualisieren(_aktuellerKunde);
                    KundeAnzeigen(_aktuellerKunde);
                    MessageBox.Show("Notiz hinzugefügt.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        #endregion
    }
}
