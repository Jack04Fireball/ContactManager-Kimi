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
    /// Formular für die Suche nach Kunden und Mitarbeitern.
    /// Unterstützt verschiedene Suchkriterien und zeigt Ergebnisse an.
    /// </summary>
    public partial class SuchForm : Form
    {
        #region Felder

        private DataStore _dataStore;
        private SearchService _searchService;
        private TextBox txtSuchbegriff;
        private DateTimePicker dtpGeburtsdatum;
        private CheckBox chkNachGeburtsdatum;
        private ComboBox cmbTyp;
        private ListBox lstErgebnisse;
        private Label lblErgebnis;
        private Button btnSuchen, btnSchliessen;

        #endregion

        #region Konstruktor

        /// <summary>
        /// Erstellt eine neue Instanz des SuchForm.
        /// </summary>
        /// <param name="dataStore">Der DataStore</param>
        /// <param name="searchService">Der SearchService</param>
        public SuchForm(DataStore dataStore, SearchService searchService)
        {
            _dataStore = dataStore;
            _searchService = searchService;
            InitializeComponent();
        }

        #endregion

        #region Initialisierung

        private void InitializeComponent()
        {
            Text = "Suche";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            var lblTitel = new Label
            {
                Text = "Kunden & Mitarbeiter suchen",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var lblSuchbegriff = new Label
            {
                Text = "Suchbegriff (Name, Vorname, E-Mail, Abteilung, Rolle):",
                AutoSize = true,
                Location = new Point(20, 60),
                Font = new Font("Segoe UI", 9)
            };

            txtSuchbegriff = new TextBox
            {
                Location = new Point(20, 85),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtSuchbegriff.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Suchen(); };

            var lblTyp = new Label
            {
                Text = "Typ:",
                AutoSize = true,
                Location = new Point(340, 60),
                Font = new Font("Segoe UI", 9)
            };

            cmbTyp = new ComboBox
            {
                Location = new Point(340, 83),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbTyp.Items.AddRange(new object[] { "Alle", "Nur Kunden", "Nur Mitarbeiter" });
            cmbTyp.SelectedIndex = 0;

            chkNachGeburtsdatum = new CheckBox
            {
                Text = "Nach Geburtsdatum suchen:",
                Location = new Point(20, 120),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            dtpGeburtsdatum = new DateTimePicker
            {
                Location = new Point(220, 117),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Enabled = false
            };
            chkNachGeburtsdatum.CheckedChanged += (s, e) => dtpGeburtsdatum.Enabled = chkNachGeburtsdatum.Checked;

            btnSuchen = new Button
            {
                Text = "🔍 Suchen",
                Location = new Point(20, 160),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(51, 102, 153),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSuchen.FlatAppearance.BorderSize = 0;
            btnSuchen.Click += (s, e) => Suchen();

            lblErgebnis = new Label
            {
                Text = "Ergebnisse:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 220)
            };

            lstErgebnisse = new ListBox
            {
                Location = new Point(20, 250),
                Size = new Size(740, 280),
                Font = new Font("Segoe UI", 10),
                IntegralHeight = false
            };
            lstErgebnisse.DoubleClick += LstErgebnisse_DoubleClick;

            btnSchliessen = new Button
            {
                Text = "Schliessen",
                Location = new Point(640, 160),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSchliessen.FlatAppearance.BorderSize = 0;
            btnSchliessen.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblTitel, lblSuchbegriff, txtSuchbegriff, lblTyp, cmbTyp, chkNachGeburtsdatum, dtpGeburtsdatum, btnSuchen, lblErgebnis, lstErgebnisse, btnSchliessen });
        }

        #endregion

        #region Suche

        private void Suchen()
        {
            lstErgebnisse.Items.Clear();
            int gefunden = 0;

            try
            {
                if (chkNachGeburtsdatum.Checked)
                {
                    var datum = dtpGeburtsdatum.Value;

                    if (cmbTyp.SelectedIndex == 0 || cmbTyp.SelectedIndex == 1)
                    {
                        var kunden = _searchService.KundenSuchen(datum);
                        foreach (var k in kunden)
                        {
                            lstErgebnisse.Items.Add($"[KUNDE] {k.GetFullName()} | Geb: {k.Geburtsdatum:dd.MM.yyyy} | {k.Email} | {k.GetStatusText()}");
                            gefunden++;
                        }
                    }

                    if (cmbTyp.SelectedIndex == 0 || cmbTyp.SelectedIndex == 2)
                    {
                        var mitarbeiter = _searchService.MitarbeiterSuchen(datum);
                        foreach (var m in mitarbeiter)
                        {
                            lstErgebnisse.Items.Add($"[MITARBEITER] {m.GetFullName()} | Geb: {m.Geburtsdatum:dd.MM.yyyy} | Nr: {m.MitarbeiterNummer} | {m.GetStatusText()}");
                            gefunden++;
                        }
                    }
                }
                else
                {
                    string begriff = txtSuchbegriff.Text.Trim();

                    if (cmbTyp.SelectedIndex == 0 || cmbTyp.SelectedIndex == 1)
                    {
                        var kunden = _searchService.KundenSuchen(begriff);
                        foreach (var k in kunden)
                        {
                            lstErgebnisse.Items.Add($"[KUNDE] {k.GetFullName()} | Geb: {k.Geburtsdatum:dd.MM.yyyy} | {k.Email} | {k.GetStatusText()}");
                            gefunden++;
                        }
                    }

                    if (cmbTyp.SelectedIndex == 0 || cmbTyp.SelectedIndex == 2)
                    {
                        var mitarbeiter = _searchService.MitarbeiterSuchen(begriff);
                        foreach (var m in mitarbeiter)
                        {
                            lstErgebnisse.Items.Add($"[MITARBEITER] {m.GetFullName()} | Nr: {m.MitarbeiterNummer} | {m.Abteilung} | {m.Rolle} | {m.GetStatusText()}");
                            gefunden++;
                        }
                    }
                }

                lblErgebnis.Text = $"Ergebnisse: {gefunden} Einträge gefunden";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler bei der Suche: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LstErgebnisse_DoubleClick(object sender, EventArgs e)
        {
            if (lstErgebnisse.SelectedItem == null) return;

            string text = lstErgebnisse.SelectedItem.ToString();
            if (text.StartsWith("[KUNDE]"))
            {
                var kunde = _dataStore.Kunden.FirstOrDefault(k => text.Contains(k.GetFullName()));
                if (kunde != null)
                {
                    using var form = new KundeForm(_dataStore, kunde);
                    form.ShowDialog(this);
                    Suchen();
                }
            }
            else if (text.StartsWith("[MITARBEITER]"))
            {
                var mitarbeiter = _dataStore.Mitarbeiter.FirstOrDefault(m => text.Contains(m.GetFullName()));
                if (mitarbeiter != null)
                {
                    using var form = new MitarbeiterForm(_dataStore, mitarbeiter);
                    form.ShowDialog(this);
                    Suchen();
                }
            }
        }

        #endregion
    }
}
