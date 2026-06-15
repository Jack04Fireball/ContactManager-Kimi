using System;
using System.Drawing;
using System.Windows.Forms;
using ContactManager.Models;

namespace ContactManager.Forms
{
    /// <summary>
    /// Formular zum Hinzufügen einer neuen Kontaktnotiz für einen Kunden.
    /// </summary>
    public partial class KontaktNotizForm : Form
    {
        #region Felder

        private TextBox txtNotiz;
        private TextBox txtAutor;
        private ComboBox cmbKontaktArt;
        private Button btnSpeichern, btnAbbrechen;
        private Kunde _kunde;

        #endregion

        #region Eigenschaften

        /// <summary>
        /// Der eingegebene Notiztext.
        /// </summary>
        public string NotizText { get; private set; } = string.Empty;

        /// <summary>
        /// Der eingegebene Autor.
        /// </summary>
        public string Autor { get; private set; } = string.Empty;

        /// <summary>
        /// Die gewählte Kontaktart.
        /// </summary>
        public string KontaktArt { get; private set; } = "Telefon";

        #endregion

        #region Konstruktor

        /// <summary>
        /// Erstellt ein neues KontaktNotizForm.
        /// </summary>
        /// <param name="kunde">Der Kunde für den die Notiz erstellt wird</param>
        public KontaktNotizForm(Kunde kunde)
        {
            _kunde = kunde ?? throw new ArgumentNullException(nameof(kunde));
            InitializeComponent();
            Text = $"Kontaktnotiz für {kunde.GetFullName()}";
        }

        #endregion

        #region Initialisierung

        private void InitializeComponent()
        {
            Size = new Size(550, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblTitel = new Label
            {
                Text = "Neue Kontaktnotiz",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            var lblKunde = new Label
            {
                Text = $"Kunde: {_kunde.GetFullName()}",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(51, 102, 153),
                AutoSize = true,
                Location = new Point(20, 55)
            };

            var lblAutor = new Label
            {
                Text = "Autor:",
                AutoSize = true,
                Location = new Point(20, 90),
                Font = new Font("Segoe UI", 9)
            };

            txtAutor = new TextBox
            {
                Location = new Point(20, 115),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10)
            };

            var lblArt = new Label
            {
                Text = "Kontaktart:",
                AutoSize = true,
                Location = new Point(300, 90),
                Font = new Font("Segoe UI", 9)
            };

            cmbKontaktArt = new ComboBox
            {
                Location = new Point(300, 113),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbKontaktArt.Items.AddRange(new object[] { "Telefon", "E-Mail", "Meeting", "Video-Call", "Brief", "Sonstiges" });
            cmbKontaktArt.SelectedIndex = 0;

            var lblNotiz = new Label
            {
                Text = "Notiz:*",
                AutoSize = true,
                Location = new Point(20, 155),
                Font = new Font("Segoe UI", 9)
            };

            txtNotiz = new TextBox
            {
                Location = new Point(20, 180),
                Size = new Size(480, 120),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSpeichern = new Button
            {
                Text = "Speichern",
                Location = new Point(20, 320),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSpeichern.FlatAppearance.BorderSize = 0;
            btnSpeichern.Click += BtnSpeichern_Click;

            btnAbbrechen = new Button
            {
                Text = "Abbrechen",
                Location = new Point(150, 320),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(105, 105, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAbbrechen.FlatAppearance.BorderSize = 0;
            btnAbbrechen.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblTitel, lblKunde, lblAutor, txtAutor, lblArt, cmbKontaktArt, lblNotiz, txtNotiz, btnSpeichern, btnAbbrechen });
        }

        #endregion

        #region Event Handler

        private void BtnSpeichern_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNotiz.Text))
            {
                MessageBox.Show("Bitte geben Sie eine Notiz ein.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NotizText = txtNotiz.Text.Trim();
            Autor = txtAutor.Text.Trim();
            KontaktArt = cmbKontaktArt.SelectedItem?.ToString() ?? "Telefon";
            DialogResult = DialogResult.OK;
        }

        #endregion
    }
}
