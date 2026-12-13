namespace SmartSoft
{
    partial class KontrolaPeriodi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelIzbor = new Panel();
            lblGodina = new Label();
            cmbGodina = new ComboBox();
            btnPrikazi = new Button();
            btnZakljucaj = new Button();
            btnPonovoOtvori = new Button();
            panelTabela = new Panel();
            tabelaPeriodi = new DataGridView();
            panelDno = new Panel();
            lblNapomena = new Label();
            panelZaglavlje.SuspendLayout();
            panelIzbor.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaPeriodi).BeginInit();
            panelDno.SuspendLayout();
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
            panelZaglavlje.Size = new Size(1000, 125);
            panelZaglavlje.TabIndex = 3;
            // 
            // lblNaslov
            // 
            lblNaslov.AutoSize = true;
            lblNaslov.BackColor = Color.Transparent;
            lblNaslov.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.White;
            lblNaslov.Location = new Point(24, 15);
            lblNaslov.Name = "lblNaslov";
            lblNaslov.Size = new Size(326, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Poslovni periodi";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(930, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Pregled, zaključavanje i ponovno otvaranje poslovnih perioda.";
            // 
            // panelIzbor
            // 
            panelIzbor.AutoScroll = true;
            panelIzbor.BackColor = Color.FromArgb(24, 32, 73);
            panelIzbor.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelIzbor.BackgroundImageLayout = ImageLayout.Stretch;
            panelIzbor.Controls.Add(lblGodina);
            panelIzbor.Controls.Add(cmbGodina);
            panelIzbor.Controls.Add(btnPrikazi);
            panelIzbor.Controls.Add(btnZakljucaj);
            panelIzbor.Controls.Add(btnPonovoOtvori);
            panelIzbor.Dock = DockStyle.Top;
            panelIzbor.Location = new Point(0, 125);
            panelIzbor.Name = "panelIzbor";
            panelIzbor.Size = new Size(1000, 185);
            panelIzbor.TabIndex = 0;
            // 
            // lblGodina
            // 
            lblGodina.AutoSize = true;
            lblGodina.BackColor = Color.Transparent;
            lblGodina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGodina.ForeColor = Color.White;
            lblGodina.Location = new Point(24, 15);
            lblGodina.Name = "lblGodina";
            lblGodina.Size = new Size(140, 23);
            lblGodina.TabIndex = 0;
            lblGodina.Text = "Poslovna godina";
            // 
            // cmbGodina
            // 
            cmbGodina.BackColor = Color.White;
            cmbGodina.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGodina.ForeColor = Color.FromArgb(24, 32, 73);
            cmbGodina.FormattingEnabled = true;
            cmbGodina.Location = new Point(28, 48);
            cmbGodina.Name = "cmbGodina";
            cmbGodina.Size = new Size(250, 31);
            cmbGodina.TabIndex = 0;
            // 
            // btnPrikazi
            // 
            btnPrikazi.BackColor = Color.White;
            btnPrikazi.Cursor = Cursors.Hand;
            btnPrikazi.FlatAppearance.BorderSize = 0;
            btnPrikazi.FlatStyle = FlatStyle.Flat;
            btnPrikazi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrikazi.ForeColor = Color.FromArgb(24, 32, 73);
            btnPrikazi.Location = new Point(300, 43);
            btnPrikazi.Name = "btnPrikazi";
            btnPrikazi.Size = new Size(150, 42);
            btnPrikazi.TabIndex = 1;
            btnPrikazi.Text = "Prikaži";
            btnPrikazi.UseVisualStyleBackColor = false;
            // 
            // btnZakljucaj
            // 
            btnZakljucaj.BackColor = Color.FromArgb(255, 237, 205);
            btnZakljucaj.Cursor = Cursors.Hand;
            btnZakljucaj.FlatAppearance.BorderSize = 0;
            btnZakljucaj.FlatStyle = FlatStyle.Flat;
            btnZakljucaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnZakljucaj.ForeColor = Color.FromArgb(125, 75, 10);
            btnZakljucaj.Location = new Point(28, 115);
            btnZakljucaj.Name = "btnZakljucaj";
            btnZakljucaj.Size = new Size(210, 44);
            btnZakljucaj.TabIndex = 2;
            btnZakljucaj.Text = "Zaključaj period";
            btnZakljucaj.UseVisualStyleBackColor = false;
            // 
            // btnPonovoOtvori
            // 
            btnPonovoOtvori.BackColor = Color.FromArgb(220, 230, 250);
            btnPonovoOtvori.Cursor = Cursors.Hand;
            btnPonovoOtvori.FlatAppearance.BorderSize = 0;
            btnPonovoOtvori.FlatStyle = FlatStyle.Flat;
            btnPonovoOtvori.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPonovoOtvori.ForeColor = Color.FromArgb(24, 32, 73);
            btnPonovoOtvori.Location = new Point(260, 115);
            btnPonovoOtvori.Name = "btnPonovoOtvori";
            btnPonovoOtvori.Size = new Size(210, 44);
            btnPonovoOtvori.TabIndex = 3;
            btnPonovoOtvori.Text = "Ponovo otvori";
            btnPonovoOtvori.UseVisualStyleBackColor = false;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaPeriodi);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 310);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1000, 350);
            panelTabela.TabIndex = 1;
            // 
            // tabelaPeriodi
            // 
            tabelaPeriodi.AllowUserToAddRows = false;
            tabelaPeriodi.AllowUserToDeleteRows = false;
            tabelaPeriodi.AllowUserToResizeRows = false;
            tabelaPeriodi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaPeriodi.BackgroundColor = Color.White;
            tabelaPeriodi.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            tabelaPeriodi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaPeriodi.ColumnHeadersHeight = 46;
            tabelaPeriodi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelaPeriodi.DefaultCellStyle = dataGridViewCellStyle2;
            tabelaPeriodi.Dock = DockStyle.Fill;
            tabelaPeriodi.EnableHeadersVisualStyles = false;
            tabelaPeriodi.GridColor = Color.FromArgb(230, 234, 242);
            tabelaPeriodi.Location = new Point(24, 16);
            tabelaPeriodi.MultiSelect = false;
            tabelaPeriodi.Name = "tabelaPeriodi";
            tabelaPeriodi.ReadOnly = true;
            tabelaPeriodi.RowHeadersVisible = false;
            tabelaPeriodi.RowHeadersWidth = 51;
            tabelaPeriodi.RowTemplate.Height = 42;
            tabelaPeriodi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaPeriodi.Size = new Size(952, 318);
            tabelaPeriodi.TabIndex = 0;
            // 
            // panelDno
            // 
            panelDno.BackColor = Color.FromArgb(24, 32, 73);
            panelDno.Controls.Add(lblNapomena);
            panelDno.Dock = DockStyle.Bottom;
            panelDno.Location = new Point(0, 660);
            panelDno.Name = "panelDno";
            panelDno.Size = new Size(1000, 90);
            panelDno.TabIndex = 2;
            // 
            // lblNapomena
            // 
            lblNapomena.BackColor = Color.Transparent;
            lblNapomena.Dock = DockStyle.Fill;
            lblNapomena.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNapomena.ForeColor = Color.White;
            lblNapomena.Location = new Point(0, 0);
            lblNapomena.Name = "lblNapomena";
            lblNapomena.Padding = new Padding(24, 12, 24, 8);
            lblNapomena.Size = new Size(1000, 90);
            lblNapomena.TabIndex = 0;
            lblNapomena.Text = "U zaključanom periodu nisu dozvoljena nova knjiženja ni storniranja.\r\nPonovno otvaranje dostupno je samo ovlašćenom korisniku.";
            // 
            // KontrolaPeriodi
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelDno);
            Controls.Add(panelIzbor);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaPeriodi";
            Size = new Size(1000, 750);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelIzbor.ResumeLayout(false);
            panelIzbor.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaPeriodi).EndInit();
            panelDno.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelIzbor;
        private Label lblGodina;
        private ComboBox cmbGodina;
        private Button btnPrikazi;
        private Button btnZakljucaj;
        private Button btnPonovoOtvori;
        private Panel panelTabela;
        private DataGridView tabelaPeriodi;
        private DataGridViewTextBoxColumn kolonaNaziv;
        private DataGridViewTextBoxColumn kolonaDatumOd;
        private DataGridViewTextBoxColumn kolonaDatumDo;
        private DataGridViewTextBoxColumn kolonaStatus;
        private Panel panelDno;
        private Label lblNapomena;
    }
}