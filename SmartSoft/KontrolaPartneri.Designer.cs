namespace SmartSoft
{
    partial class KontrolaPartneri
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelZaglavlje = new Panel();
            lblNaslov = new Label();
            lblOpis = new Label();
            panelAlati = new Panel();
            btnDodaj = new Button();
            lblPretraga = new Label();
            btnIzmeni = new Button();
            txtPretraga = new TextBox();
            btnObrisi = new Button();
            lblVrsta = new Label();
            cmbVrsta = new ComboBox();
            panelTabela = new Panel();
            tabelaPartneri = new DataGridView();
            panelDno = new Panel();
            lblBrojPartnera = new Label();
            panelZaglavlje.SuspendLayout();
            panelAlati.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaPartneri).BeginInit();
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
            panelZaglavlje.Size = new Size(1100, 125);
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
            lblNaslov.Size = new Size(345, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Poslovni partneri";
            // 
            // lblOpis
            // 
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(700, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Pregled kupaca i dobavljača.";
            // 
            // panelAlati
            // 
            panelAlati.BackColor = Color.FromArgb(24, 32, 73);
            panelAlati.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelAlati.BackgroundImageLayout = ImageLayout.Stretch;
            panelAlati.Controls.Add(btnDodaj);
            panelAlati.Controls.Add(lblPretraga);
            panelAlati.Controls.Add(btnIzmeni);
            panelAlati.Controls.Add(txtPretraga);
            panelAlati.Controls.Add(btnObrisi);
            panelAlati.Controls.Add(lblVrsta);
            panelAlati.Controls.Add(cmbVrsta);
            panelAlati.Dock = DockStyle.Top;
            panelAlati.Location = new Point(0, 125);
            panelAlati.Name = "panelAlati";
            panelAlati.Size = new Size(1100, 170);
            panelAlati.TabIndex = 0;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.White;
            btnDodaj.Cursor = Cursors.Hand;
            btnDodaj.FlatAppearance.BorderSize = 0;
            btnDodaj.FlatStyle = FlatStyle.Flat;
            btnDodaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDodaj.ForeColor = Color.FromArgb(24, 32, 73);
            btnDodaj.Location = new Point(245, 105);
            btnDodaj.Margin = new Padding(0, 0, 12, 0);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(177, 44);
            btnDodaj.TabIndex = 3;
            btnDodaj.Text = "Dodaj partnera";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // lblPretraga
            // 
            lblPretraga.AutoSize = true;
            lblPretraga.BackColor = Color.Transparent;
            lblPretraga.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPretraga.ForeColor = Color.White;
            lblPretraga.Location = new Point(160, 15);
            lblPretraga.Name = "lblPretraga";
            lblPretraga.Size = new Size(153, 23);
            lblPretraga.TabIndex = 0;
            lblPretraga.Text = "Pretraga partnera";
            // 
            // btnIzmeni
            // 
            btnIzmeni.BackColor = Color.FromArgb(220, 230, 250);
            btnIzmeni.Cursor = Cursors.Hand;
            btnIzmeni.FlatAppearance.BorderSize = 0;
            btnIzmeni.FlatStyle = FlatStyle.Flat;
            btnIzmeni.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIzmeni.ForeColor = Color.FromArgb(24, 32, 73);
            btnIzmeni.Location = new Point(490, 105);
            btnIzmeni.Margin = new Padding(0, 0, 12, 0);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(192, 44);
            btnIzmeni.TabIndex = 1;
            btnIzmeni.Text = "Izmeni partnera";
            btnIzmeni.UseVisualStyleBackColor = false;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // txtPretraga
            // 
            txtPretraga.BackColor = Color.White;
            txtPretraga.Font = new Font("Segoe UI", 11F);
            txtPretraga.ForeColor = Color.FromArgb(24, 32, 73);
            txtPretraga.Location = new Point(160, 48);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.PlaceholderText = "Šifra, naziv ili PIB";
            txtPretraga.Size = new Size(330, 32);
            txtPretraga.TabIndex = 0;
            txtPretraga.TextChanged += txtPretraga_TextChanged;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.FromArgb(253, 235, 235);
            btnObrisi.Cursor = Cursors.Hand;
            btnObrisi.FlatAppearance.BorderSize = 0;
            btnObrisi.FlatStyle = FlatStyle.Flat;
            btnObrisi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnObrisi.ForeColor = Color.FromArgb(160, 40, 40);
            btnObrisi.Location = new Point(744, 105);
            btnObrisi.Margin = new Padding(0);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(188, 44);
            btnObrisi.TabIndex = 2;
            btnObrisi.Text = "Obriši partnera";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // lblVrsta
            // 
            lblVrsta.AutoSize = true;
            lblVrsta.BackColor = Color.Transparent;
            lblVrsta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVrsta.ForeColor = Color.White;
            lblVrsta.Location = new Point(588, 15);
            lblVrsta.Name = "lblVrsta";
            lblVrsta.Size = new Size(124, 23);
            lblVrsta.TabIndex = 1;
            lblVrsta.Text = "Vrsta partnera";
            // 
            // cmbVrsta
            // 
            cmbVrsta.BackColor = Color.White;
            cmbVrsta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVrsta.Font = new Font("Segoe UI", 11F);
            cmbVrsta.ForeColor = Color.FromArgb(24, 32, 73);
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Items.AddRange(new object[] { "Svi partneri", "Kupci", "Dobavljači", "Kupci i dobavljači" });
            cmbVrsta.Location = new Point(588, 48);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(240, 33);
            cmbVrsta.TabIndex = 1;
            cmbVrsta.SelectedIndexChanged += cmbVrsta_SelectedIndexChanged;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaPartneri);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 295);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 8);
            panelTabela.Size = new Size(1100, 357);
            panelTabela.TabIndex = 1;
            // 
            // tabelaPartneri
            // 
            tabelaPartneri.AllowUserToAddRows = false;
            tabelaPartneri.AllowUserToDeleteRows = false;
            tabelaPartneri.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 252);
            tabelaPartneri.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            tabelaPartneri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaPartneri.BackgroundColor = Color.White;
            tabelaPartneri.BorderStyle = BorderStyle.None;
            tabelaPartneri.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabelaPartneri.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            tabelaPartneri.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            tabelaPartneri.ColumnHeadersHeight = 46;
            tabelaPartneri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            tabelaPartneri.DefaultCellStyle = dataGridViewCellStyle3;
            tabelaPartneri.Dock = DockStyle.Fill;
            tabelaPartneri.EnableHeadersVisualStyles = false;
            tabelaPartneri.GridColor = Color.FromArgb(230, 234, 242);
            tabelaPartneri.Location = new Point(24, 16);
            tabelaPartneri.MultiSelect = false;
            tabelaPartneri.Name = "tabelaPartneri";
            tabelaPartneri.ReadOnly = true;
            tabelaPartneri.RowHeadersVisible = false;
            tabelaPartneri.RowHeadersWidth = 51;
            tabelaPartneri.RowTemplate.Height = 42;
            tabelaPartneri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaPartneri.Size = new Size(1052, 333);
            tabelaPartneri.TabIndex = 0;
            // 
            // panelDno
            // 
            panelDno.Controls.Add(lblBrojPartnera);
            panelDno.Dock = DockStyle.Bottom;
            panelDno.Location = new Point(0, 652);
            panelDno.Name = "panelDno";
            panelDno.Size = new Size(1100, 48);
            panelDno.TabIndex = 2;
            // 
            // lblBrojPartnera
            // 
            lblBrojPartnera.AutoSize = true;
            lblBrojPartnera.BackColor = Color.Transparent;
            lblBrojPartnera.ForeColor = Color.FromArgb(100, 110, 130);
            lblBrojPartnera.Location = new Point(24, 10);
            lblBrojPartnera.Name = "lblBrojPartnera";
            lblBrojPartnera.Size = new Size(211, 23);
            lblBrojPartnera.TabIndex = 0;
            lblBrojPartnera.Text = "Broj prikazanih partnera: 0";
            // 
            // KontrolaPartneri
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelDno);
            Controls.Add(panelAlati);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaPartneri";
            Size = new Size(1100, 700);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelAlati.ResumeLayout(false);
            panelAlati.PerformLayout();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaPartneri).EndInit();
            panelDno.ResumeLayout(false);
            panelDno.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelAlati;
        private Label lblPretraga;
        private TextBox txtPretraga;
        private Label lblVrsta;
        private ComboBox cmbVrsta;
        private Button btnIzmeni;
        private Button btnObrisi;
        private Panel panelTabela;
        private DataGridView tabelaPartneri;
        private DataGridViewTextBoxColumn kolonaSifra;
        private DataGridViewTextBoxColumn kolonaNaziv;
        private DataGridViewTextBoxColumn kolonaPIB;
        private DataGridViewTextBoxColumn kolonaVrsta;
        private DataGridViewTextBoxColumn kolonaMesto;
        private Panel panelDno;
        private Label lblBrojPartnera;
        private Button btnDodaj;
    }
}