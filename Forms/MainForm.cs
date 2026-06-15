using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ContactManager.Forms;
using ContactManager.Models;
using ContactManager.Services;

namespace ContactManager
{
    /// <summary>
    /// Hauptfenster des ContactManager.
    /// Bietet Navigation zu allen Funktionen und ein Dashboard mit Übersicht.
    /// </summary>
    public partial class MainForm : Form
    {
        #region Felder

        private DataStore _dataStore;
        private SearchService _searchService;
        private ImportService _importService;
        private Label lblTitel;
        private Label lblDashboard;
        private Button btnKunden;
        private Button btnMitarbeiter;
        private Button btnSuche;
        private Button btnDashboard;
        private Button btnImport;
        private Button btnBeenden;
        private ListBox lstKunden;
        private ListBox lstMitarbeiter;
        private Panel pnlDashboard;
        private Panel pnlNavigation;
        private Panel pnlContent;
        private Label lblStatus;

        #endregion

        #region Konstruktor

        /// <summary>
        /// Erstellt eine neue Instanz des Hauptfensters.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _dataStore = DataStore.Instance;
            _searchService = new SearchService(_dataStore);
            _importService = new ImportService(_dataStore);
            AktualisiereDashboard();
        }

        #endregion

        #region Initialisierung

        private void InitializeComponent()
        {
            Text = "Contact Manager - Semesterprojekt";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 10);

            // Navigation Panel
            pnlNavigation = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(51, 102, 153),
                Padding = new Padding(15)
            };

            lblTitel = new Label
            {
                Text = "Contact Manager",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            btnKunden = new Button
            {
                Text = "📋 Kunden verwalten",
                Size = new Size(180, 45),
                Location = new Point(20, 80),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnKunden.FlatAppearance.BorderSize = 0;
            btnKunden.Click += (s, e) => OeffneKundenVerwaltung();

            btnMitarbeiter = new Button
            {
                Text = "👤 Mitarbeiter verwalten",
                Size = new Size(180, 45),
                Location = new Point(20, 140),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnMitarbeiter.FlatAppearance.BorderSize = 0;
            btnMitarbeiter.Click += (s, e) => OeffneMitarbeiterVerwaltung();

            btnSuche = new Button
            {
                Text = "🔍 Suche",
                Size = new Size(180, 45),
                Location = new Point(20, 200),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnSuche.FlatAppearance.BorderSize = 0;
            btnSuche.Click += (s, e) => OeffneSuche();

            btnDashboard = new Button
            {
                Text = "📊 Dashboard",
                Size = new Size(180, 45),
                Location = new Point(20, 260),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.Click += (s, e) => AktualisiereDashboard();

            btnImport = new Button
            {
                Text = "📁 Import",
                Size = new Size(180, 45),
                Location = new Point(20, 320),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += (s, e) => OeffneImport();

            btnBeenden = new Button
            {
                Text = "❌ Beenden",
                Size = new Size(180, 45),
                Location = new Point(20, 580),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(180, 70, 70),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnBeenden.FlatAppearance.BorderSize = 0;
            btnBeenden.Click += (s, e) => Application.Exit();

            pnlNavigation.Controls.AddRange(new Control[] { lblTitel, btnKunden, btnMitarbeiter, btnSuche, btnDashboard, btnImport, btnBeenden });

            // Content Panel
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            lblDashboard = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            pnlDashboard = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(800, 400),
                BackColor = Color.White
            };

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 25,
                BackColor = Color.FromArgb(240, 240, 240),
                Text = "Bereit",
                Padding = new Padding(10, 3, 0, 0)
            };

            pnlContent.Controls.Add(lblDashboard);
            pnlContent.Controls.Add(pnlDashboard);

            Controls.Add(pnlContent);
            Controls.Add(pnlNavigation);
            Controls.Add(lblStatus);

            FormClosing += MainForm_FormClosing;
        }

        #endregion

        #region Event Handler

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                _dataStore.Speichern();
                lblStatus.Text = "Daten gespeichert.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Navigation

        private void OeffneKundenVerwaltung()
        {
            using (var form = new KundeForm(_dataStore))
            {
                form.ShowDialog(this);
                AktualisiereDashboard();
            }
        }

        private void OeffneMitarbeiterVerwaltung()
        {
            using (var form = new MitarbeiterForm(_dataStore))
            {
                form.ShowDialog(this);
                AktualisiereDashboard();
            }
        }

        private void OeffneSuche()
        {
            using (var form = new SuchForm(_dataStore, _searchService))
            {
                form.ShowDialog(this);
            }
        }

        private void OeffneImport()
        {
            using (var form = new ImportForm(_dataStore, _importService))
            {
                form.ShowDialog(this);
                AktualisiereDashboard();
            }
        }

        #endregion

        #region Dashboard

        private void AktualisiereDashboard()
        {
            pnlDashboard.Controls.Clear();
            int y = 0;
            int x = 0;

            var karten = new (string titel, string wert, Color farbe)[]
            {
                ("Kunden (aktiv)", _dataStore.AktiveKundenAnzahl().ToString(), Color.FromArgb(46, 139, 87)),
                ("Kunden (passiv)", _dataStore.PassiveKundenAnzahl().ToString(), Color.FromArgb(205, 92, 92)),
                ("Mitarbeiter (aktiv)", _dataStore.AktiveMitarbeiterAnzahl().ToString(), Color.FromArgb(51, 102, 153)),
                ("Mitarbeiter (passiv)", _dataStore.PassiveMitarbeiterAnzahl().ToString(), Color.FromArgb(205, 92, 92)),
                ("Lernende", _dataStore.LernendeAnzahl().ToString(), Color.FromArgb(218, 165, 32)),
                ("Kader", _dataStore.KaderAnzahl().ToString(), Color.FromArgb(128, 0, 128)),
                ("Kontaktnotizen", _dataStore.KontaktNotizenAnzahl().ToString(), Color.FromArgb(70, 130, 180)),
                ("Nächste Mitarb.-Nr.", _dataStore.NaechsteMitarbeiterNummer.ToString(), Color.FromArgb(105, 105, 105))
            };

            foreach (var karte in karten)
            {
                var pnl = new Panel
                {
                    Size = new Size(180, 90),
                    Location = new Point(x, y),
                    BackColor = karte.farbe,
                    Padding = new Padding(10)
                };

                var lblTitel = new Label
                {
                    Text = karte.titel,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(10, 10)
                };

                var lblWert = new Label
                {
                    Text = karte.wert,
                    Font = new Font("Segoe UI", 24, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(10, 35)
                };

                pnl.Controls.Add(lblTitel);
                pnl.Controls.Add(lblWert);
                pnlDashboard.Controls.Add(pnl);

                x += 200;
                if (x > 600) { x = 0; y += 110; }
            }

            // Letzte Kunden
            var lblLetzte = new Label
            {
                Text = "Letzte Kunden:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, y + 20)
            };
            pnlDashboard.Controls.Add(lblLetzte);

            lstKunden = new ListBox
            {
                Location = new Point(0, y + 50),
                Size = new Size(380, 150),
                Font = new Font("Segoe UI", 9)
            };
            lstKunden.DoubleClick += (s, e) =>
            {
                if (lstKunden.SelectedItem is Kunde k)
                {
                    using var form = new KundeForm(_dataStore, k);
                    form.ShowDialog(this);
                    AktualisiereDashboard();
                }
            };

            var letzteKunden = _dataStore.Kunden.OrderByDescending(k => k.GeaendertAm).Take(5).ToList();
            foreach (var k in letzteKunden) lstKunden.Items.Add(k);

            pnlDashboard.Controls.Add(lstKunden);

            // Letzte Mitarbeiter
            var lblMitarb = new Label
            {
                Text = "Letzte Mitarbeiter:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(400, y + 20)
            };
            pnlDashboard.Controls.Add(lblMitarb);

            lstMitarbeiter = new ListBox
            {
                Location = new Point(400, y + 50),
                Size = new Size(380, 150),
                Font = new Font("Segoe UI", 9)
            };
            lstMitarbeiter.DoubleClick += (s, e) =>
            {
                if (lstMitarbeiter.SelectedItem is Mitarbeiter m)
                {
                    using var form = new MitarbeiterForm(_dataStore, m);
                    form.ShowDialog(this);
                    AktualisiereDashboard();
                }
            };

            var letzteMitarbeiter = _dataStore.Mitarbeiter.OrderByDescending(m => m.GeaendertAm).Take(5).ToList();
            foreach (var m in letzteMitarbeiter) lstMitarbeiter.Items.Add(m);

            pnlDashboard.Controls.Add(lstMitarbeiter);

            lblStatus.Text = $"Dashboard aktualisiert: {DateTime.Now:HH:mm:ss}";
        }

        #endregion
    }
}
