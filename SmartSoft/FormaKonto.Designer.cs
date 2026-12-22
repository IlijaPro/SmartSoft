namespace SmartSoft
{
    partial class FormaKonto
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormaKonto));
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelUnos = new Panel();
            lblSifra = new Label();
            txtSifra = new TextBox();
            lblNaziv = new Label();
            txtNaziv = new TextBox();
            lblVrsta = new Label();
            cmbVrsta = new ComboBox();
            chkAktivan = new CheckBox();
            btnSacuvaj = new Button();
            btnOtkazi = new Button();
            panelZaglavlje.SuspendLayout();
            panelUnos.SuspendLayout();
            SuspendLayout();
            // 
            // panelZaglavlje
            // 
            panelZaglavlje.BackColor = Color.FromArgb(24, 32, 73);
            panelZaglavlje.Controls.Add(lblNaslov);
            panelZaglavlje.Controls.Add(lblOpis);
            panelZaglavlje.Dock = DockStyle.Top;
            panelZaglavlje.Location = new Point(0, 0);
            panelZaglavlje.Name = "panelZaglavlje";
            panelZaglavlje.Size = new Size(600, 125);
            panelZaglavlje.TabIndex = 1;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(28, 15);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(137, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Konto";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(32, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(530, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Podaci knjigovodstvenog konta.";
            // 
            // panelUnos
            // 
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblSifra);
            panelUnos.Controls.Add(txtSifra);
            panelUnos.Controls.Add(lblNaziv);
            panelUnos.Controls.Add(txtNaziv);
            panelUnos.Controls.Add(lblVrsta);
            panelUnos.Controls.Add(cmbVrsta);
            panelUnos.Controls.Add(chkAktivan);
            panelUnos.Controls.Add(btnSacuvaj);
            panelUnos.Controls.Add(btnOtkazi);
            panelUnos.Dock = DockStyle.Fill;
            panelUnos.Location = new Point(0, 125);
            panelUnos.Name = "panelUnos";
            panelUnos.Size = new Size(600, 495);
            panelUnos.TabIndex = 0;
            // 
            // lblSifra
            // 
            lblSifra.AutoSize = true;
            lblSifra.BackColor = Color.Transparent;
            lblSifra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSifra.ForeColor = Color.White;
            lblSifra.Location = new Point(100, 29);
            lblSifra.Name = "lblSifra";
            lblSifra.Size = new Size(99, 23);
            lblSifra.TabIndex = 0;
            lblSifra.Text = "Šifra konta";
            // 
            // txtSifra
            // 
            txtSifra.BackColor = Color.White;
            txtSifra.BorderStyle = BorderStyle.FixedSingle;
            txtSifra.Font = new Font("Segoe UI", 12F);
            txtSifra.ForeColor = Color.FromArgb(24, 32, 73);
            txtSifra.Location = new Point(36, 65);
            txtSifra.MaxLength = 20;
            txtSifra.Name = "txtSifra";
            txtSifra.PlaceholderText = "Unesite šifru konta";
            txtSifra.Size = new Size(528, 34);
            txtSifra.TabIndex = 0;
            // 
            // lblNaziv
            // 
            lblNaziv.AutoSize = true;
            lblNaziv.BackColor = Color.Transparent;
            lblNaziv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNaziv.ForeColor = Color.White;
            lblNaziv.Location = new Point(100, 120);
            lblNaziv.Name = "lblNaziv";
            lblNaziv.Size = new Size(105, 23);
            lblNaziv.TabIndex = 1;
            lblNaziv.Text = "Naziv konta";
            // 
            // txtNaziv
            // 
            txtNaziv.BackColor = Color.White;
            txtNaziv.BorderStyle = BorderStyle.FixedSingle;
            txtNaziv.Font = new Font("Segoe UI", 12F);
            txtNaziv.ForeColor = Color.FromArgb(24, 32, 73);
            txtNaziv.Location = new Point(36, 155);
            txtNaziv.MaxLength = 200;
            txtNaziv.Name = "txtNaziv";
            txtNaziv.PlaceholderText = "Unesite naziv konta";
            txtNaziv.Size = new Size(528, 34);
            txtNaziv.TabIndex = 1;
            // 
            // lblVrsta
            // 
            lblVrsta.AutoSize = true;
            lblVrsta.BackColor = Color.Transparent;
            lblVrsta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVrsta.ForeColor = Color.White;
            lblVrsta.Location = new Point(100, 209);
            lblVrsta.Name = "lblVrsta";
            lblVrsta.Size = new Size(101, 23);
            lblVrsta.TabIndex = 2;
            lblVrsta.Text = "Vrsta konta";
            // 
            // cmbVrsta
            // 
            cmbVrsta.BackColor = Color.White;
            cmbVrsta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVrsta.Font = new Font("Segoe UI", 12F);
            cmbVrsta.ForeColor = Color.FromArgb(24, 32, 73);
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Items.AddRange(new object[] { "Aktiva", "Pasiva", "Prihodi", "Rashodi", "Vanbilansna evidencija" });
            cmbVrsta.Location = new Point(36, 245);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(528, 36);
            cmbVrsta.TabIndex = 2;
            // 
            // chkAktivan
            // 
            chkAktivan.AutoSize = true;
            chkAktivan.BackColor = Color.Transparent;
            chkAktivan.Checked = true;
            chkAktivan.CheckState = CheckState.Checked;
            chkAktivan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkAktivan.ForeColor = Color.White;
            chkAktivan.Location = new Point(36, 315);
            chkAktivan.Name = "chkAktivan";
            chkAktivan.Size = new Size(146, 27);
            chkAktivan.TabIndex = 3;
            chkAktivan.Text = "Aktivan konto";
            chkAktivan.UseVisualStyleBackColor = false;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.BackColor = Color.White;
            btnSacuvaj.Cursor = Cursors.Hand;
            btnSacuvaj.FlatAppearance.BorderSize = 0;
            btnSacuvaj.FlatAppearance.MouseDownBackColor = Color.FromArgb(195, 210, 240);
            btnSacuvaj.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 230, 250);
            btnSacuvaj.FlatStyle = FlatStyle.Flat;
            btnSacuvaj.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSacuvaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnSacuvaj.Location = new Point(244, 405);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(150, 48);
            btnSacuvaj.TabIndex = 4;
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.UseVisualStyleBackColor = false;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnOtkazi
            // 
            btnOtkazi.BackColor = Color.FromArgb(24, 32, 73);
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.FlatAppearance.BorderColor = Color.FromArgb(220, 230, 250);
            btnOtkazi.FlatAppearance.MouseOverBackColor = Color.FromArgb(49, 67, 130);
            btnOtkazi.FlatStyle = FlatStyle.Flat;
            btnOtkazi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOtkazi.ForeColor = Color.White;
            btnOtkazi.Location = new Point(414, 405);
            btnOtkazi.Name = "btnOtkazi";
            btnOtkazi.Size = new Size(150, 48);
            btnOtkazi.TabIndex = 5;
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.UseVisualStyleBackColor = false;
            btnOtkazi.Click += btnOtkazi_Click;
            // 
            // FormaKonto
            // 
            AcceptButton = btnSacuvaj;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 32, 73);
            CancelButton = btnOtkazi;
            ClientSize = new Size(600, 620);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormaKonto";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "SmartSoft — Konto";
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelUnos.ResumeLayout(false);
            panelUnos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelUnos;
        private Label lblSifra;
        private TextBox txtSifra;
        private Label lblNaziv;
        private TextBox txtNaziv;
        private Label lblVrsta;
        private ComboBox cmbVrsta;
        private CheckBox chkAktivan;
        private Button btnSacuvaj;
        private Button btnOtkazi;
    }
}