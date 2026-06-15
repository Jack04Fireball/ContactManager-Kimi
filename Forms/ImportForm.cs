using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using ContactManager.Services;

namespace ContactManager.Forms
{
    /// <summary>
    /// Formular zum Importieren von Kontakten aus CSV- oder VCard-Dateien.
    /// </summary>
    public partial class ImportForm : Form
    {
        #region Felder

        private DataStore _dataStore;
        private ImportService _importService;
        private RadioButton rbKunden, rbMitarbeiter;
        private RadioButton rbCsv, rbVCard;
        private TextBox txtDateipfad;
        private Button btnDurchsuchen, btnImportieren, btnSchliessen;
        private Label lblErgebnis;

        #endregion

        #region Konstruktor

        /// <summary>
        /// Erstellt ein neues ImportForm.
        /// </summary>
        /// <param name="dataStore">Der DataStore</param>
        /// <param name="importService">Der ImportService</param>
        public ImportForm(DataStore dataStore, ImportService importService)
        {
            _dataStore = dataStore;
            _importService = importService;
            InitializeComponent();
        }

        #endregion

        #region Initialisierung

        private void InitializeComponent()
        {
            Text = "Kontakte importieren";
            Size = new Size(650, 450);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTitel = new Label
            {
                Text = "Kontakte importieren",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Typ-Gruppe
            var grpTyp = new GroupBox
            {
                Text = "Import-Typ",
                Location = new Point(20, 60),
                Size = new Size(280, 80),
                Font = new Font("Segoe UI", 10)
            };

            rbKunden = new RadioButton
            {
                Text = "Kunden",
                Location = new Point(15, 30),
                Checked = true,
                AutoSize = true
            };

            rbMitarbeiter = new RadioButton
            {
                Text = "Mitarbeiter",
                Location = new Point(15, 55),
                AutoSize = true
            };

            grpTyp.Controls.AddRange(new Control[] { rbKunden, rbMitarbeiter });

            // Format-Gruppe
            var grpFormat = new GroupBox
            {
                Text = "Dateiformat",
                Location = new Point(320, 60),
                Size = new Size(280, 80),
                Font = new Font("Segoe UI", 10)
            };

            rbCsv = new RadioButton
            {
                Text = "CSV-Datei",
                Location = new Point(15, 30),
                Checked = true,
                AutoSize = true
            };

            rbVCard = new RadioButton
            {
                Text = "VCard-Datei (.vcf)",
                Location = new Point(15, 55),
                AutoSize = true
            };

            grpFormat.Controls.AddRange(new Control[] { rbCsv, rbVCard });

            // Dateiauswahl
            var lblDatei = new Label
            {
                Text = "Datei auswählen:",
                AutoSize = true,
                Location = new Point(20, 160),
                Font = new Font("Segoe UI", 9)
            };

            txtDateipfad = new TextBox
            {
                Location = new Point(20, 185),
                Size = new Size(480, 25),
                Font = new Font("Segoe UI", 10),
                ReadOnly = true,
                BackColor = Color.WhiteSmoke
            };

            btnDurchsuchen = new Button
            {
                Text = "Durchsuchen...",
                Location = new Point(510, 183),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(51, 102, 153),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDurchsuchen.FlatAppearance.BorderSize = 0;
            btnDurchsuchen.Click += BtnDurchsuchen_Click;

            // Format-Hinweise
            var lblHinweis = new Label
            {
                Text = "CSV-Format für Kunden: Anrede,Vorname,Nachname,Geburtsdatum,Geschlecht,Titel,Telefon,Mobil,Email,Status\n\n" +
                       "CSV-Format für Mitarbeiter: Anrede,Vorname,Nachname,Geburtsdatum,Geschlecht,Abteilung,Rolle,Telefon,Mobil,Email,Status,Eintrittsdatum\n\n" +
                       "VCard: Standard vCard 3.0 Format (.vcf)",
                Location = new Point(20, 230),
                Size = new Size(600, 80),
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray
            };

            lblErgebnis = new Label
            {
                Text = "",
                AutoSize = true,
                Location = new Point(20, 330),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnImportieren = new Button
            {
                Text = "Importieren",
                Location = new Point(20, 370),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnImportieren.FlatAppearance.BorderSize = 0;
            btnImportieren.Click += BtnImportieren_Click;

            btnSchliessen = new Button
            {
                Text = "Schliessen",
                Location = new Point(150, 370),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSchliessen.FlatAppearance.BorderSize = 0;
            btnSchliessen.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblTitel, grpTyp, grpFormat, lblDatei, txtDateipfad, btnDurchsuchen, lblHinweis, lblErgebnis, btnImportieren, btnSchliessen });
        }

        #endregion

        #region Event Handler

        private void BtnDurchsuchen_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Datei auswählen";
                if (rbCsv.Checked)
                {
                    dlg.Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*";
                    dlg.DefaultExt = "csv";
                }
                else
                {
                    dlg.Filter = "VCard-Dateien (*.vcf)|*.vcf|Alle Dateien (*.*)|*.*";
                    dlg.DefaultExt = "vcf";
                }

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtDateipfad.Text = dlg.FileName;
                }
            }
        }

        private void BtnImportieren_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDateipfad.Text) || !File.Exists(txtDateipfad.Text))
            {
                MessageBox.Show("Bitte wählen Sie eine gültige Datei aus.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int importiert = 0;

                if (rbCsv.Checked)
                {
                    if (rbKunden.Checked)
                    {
                        var kunden = _importService.ImportiereKundenAusCsv(txtDateipfad.Text);
                        importiert = kunden.Count;
                    }
                    else
                    {
                        var mitarbeiter = _importService.ImportiereMitarbeiterAusCsv(txtDateipfad.Text);
                        importiert = mitarbeiter.Count;
                    }
                }
                else
                {
                    // VCard nur für Kunden unterstützt
                    if (rbMitarbeiter.Checked)
                    {
                        MessageBox.Show("VCard-Import ist nur für Kunden verfügbar.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    var kunden = _importService.ImportiereAusVCard(txtDateipfad.Text);
                    importiert = kunden.Count;
                }

                lblErgebnis.Text = $"{importiert} Einträge erfolgreich importiert!";
                lblErgebnis.ForeColor = Color.FromArgb(46, 139, 87);
                MessageBox.Show($"{importiert} Einträge wurden erfolgreich importiert.", "Import abgeschlossen", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblErgebnis.Text = "Import fehlgeschlagen!";
                lblErgebnis.ForeColor = Color.FromArgb(205, 92, 92);
                MessageBox.Show($"Fehler beim Import: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
