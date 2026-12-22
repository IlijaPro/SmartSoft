namespace SmartSoft
{
    partial class KontrolaKontniPlan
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
            txtPretraga = new TextBox();
            lblPretraga = new Label();
            panelDugmad = new FlowLayoutPanel();
            btnDodaj = new Button();
            btnIzmeni = new Button();
            btnObrisi = new Button();
            panelTabela = new Panel();
            tabelaKonta = new DataGridView();
            panelDno = new Panel();
            lblBrojKonta = new Label();
            panelZaglavlje.SuspendLayout();
            panelAlati.SuspendLayout();
            panelDugmad.SuspendLayout();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaKonta).BeginInit();
            panelDno.SuspendLayout();
            SuspendLayout();
            // 
            // panelZaglavlje
            // 
            panelZaglavlje.BackColor = Color.FromArgb(24, 32, 73);
            panelZaglavlje.BackgroundImageLayout = ImageLayout.Stretch;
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
            lblNaslov.Size = new Size(241, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Kontni plan";
            // 
            // lblOpis
            // 
            lblOpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblOpis.BackColor = Color.Transparent;
            lblOpis.Font = new Font("Segoe UI", 10F);
            lblOpis.ForeColor = Color.FromArgb(220, 230, 250);
            lblOpis.Location = new Point(28, 80);
            lblOpis.Name = "lblOpis";
            lblOpis.Size = new Size(940, 30);
            lblOpis.TabIndex = 1;
            lblOpis.Text = "Pregled i uređivanje knjigovodstvenih konta.";
            // 
            // panelAlati
            // 
            panelAlati.BackColor = Color.White;
            panelAlati.Controls.Add(txtPretraga);
            panelAlati.Controls.Add(lblPretraga);
            panelAlati.Controls.Add(panelDugmad);
            panelAlati.Dock = DockStyle.Top;
            panelAlati.Location = new Point(0, 125);
            panelAlati.Name = "panelAlati";
            panelAlati.Size = new Size(1000, 110);
            panelAlati.TabIndex = 0;
            // 
            // txtPretraga
            // 
            txtPretraga.Font = new Font("Segoe UI", 11F);
            txtPretraga.Location = new Point(28, 48);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.PlaceholderText = "Šifra ili naziv konta";
            txtPretraga.Size = new Size(300, 32);
            txtPretraga.TabIndex = 0;
            txtPretraga.TextChanged += txtPretraga_TextChanged;
            // 
            // lblPretraga
            // 
            lblPretraga.AutoSize = true;
            lblPretraga.BackColor = Color.Transparent;
            lblPretraga.ForeColor = Color.FromArgb(24, 32, 73);
            lblPretraga.Location = new Point(24, 15);
            lblPretraga.Name = "lblPretraga";
            lblPretraga.Size = new Size(123, 23);
            lblPretraga.TabIndex = 1;
            lblPretraga.Text = "Pretraga konta";
            // 
            // panelDugmad
            // 
            panelDugmad.Controls.Add(btnDodaj);
            panelDugmad.Controls.Add(btnIzmeni);
            panelDugmad.Controls.Add(btnObrisi);
            panelDugmad.Dock = DockStyle.Right;
            panelDugmad.Location = new Point(570, 0);
            panelDugmad.Name = "panelDugmad";
            panelDugmad.Padding = new Padding(10, 40, 0, 0);
            panelDugmad.Size = new Size(430, 110);
            panelDugmad.TabIndex = 1;
            panelDugmad.WrapContents = false;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.FromArgb(24, 32, 73);
            btnDodaj.Cursor = Cursors.Hand;
            btnDodaj.FlatAppearance.BorderSize = 0;
            btnDodaj.FlatStyle = FlatStyle.Flat;
            btnDodaj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDodaj.ForeColor = Color.White;
            btnDodaj.Location = new Point(10, 40);
            btnDodaj.Margin = new Padding(0, 0, 10, 0);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(125, 44);
            btnDodaj.TabIndex = 0;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.BackColor = Color.FromArgb(232, 237, 248);
            btnIzmeni.Cursor = Cursors.Hand;
            btnIzmeni.FlatAppearance.BorderSize = 0;
            btnIzmeni.FlatStyle = FlatStyle.Flat;
            btnIzmeni.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIzmeni.ForeColor = Color.FromArgb(24, 32, 73);
            btnIzmeni.Location = new Point(145, 40);
            btnIzmeni.Margin = new Padding(0, 0, 10, 0);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(125, 44);
            btnIzmeni.TabIndex = 1;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = false;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.FromArgb(253, 235, 235);
            btnObrisi.Cursor = Cursors.Hand;
            btnObrisi.FlatAppearance.BorderSize = 0;
            btnObrisi.FlatStyle = FlatStyle.Flat;
            btnObrisi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnObrisi.ForeColor = Color.FromArgb(160, 40, 40);
            btnObrisi.Location = new Point(280, 40);
            btnObrisi.Margin = new Padding(0);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(125, 44);
            btnObrisi.TabIndex = 2;
            btnObrisi.Text = "Obriši";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaKonta);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 235);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 8);
            panelTabela.Size = new Size(1000, 367);
            panelTabela.TabIndex = 1;
            // 
            // tabelaKonta
            // 
            tabelaKonta.AllowUserToAddRows = false;
            tabelaKonta.AllowUserToDeleteRows = false;
            tabelaKonta.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 247, 252);
            tabelaKonta.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            tabelaKonta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaKonta.BackgroundColor = Color.White;
            tabelaKonta.BorderStyle = BorderStyle.None;
            tabelaKonta.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabelaKonta.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            tabelaKonta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            tabelaKonta.ColumnHeadersHeight = 46;
            tabelaKonta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            tabelaKonta.DefaultCellStyle = dataGridViewCellStyle3;
            tabelaKonta.Dock = DockStyle.Fill;
            tabelaKonta.EnableHeadersVisualStyles = false;
            tabelaKonta.GridColor = Color.FromArgb(230, 234, 242);
            tabelaKonta.Location = new Point(24, 16);
            tabelaKonta.MultiSelect = false;
            tabelaKonta.Name = "tabelaKonta";
            tabelaKonta.ReadOnly = true;
            tabelaKonta.RowHeadersVisible = false;
            tabelaKonta.RowHeadersWidth = 51;
            tabelaKonta.RowTemplate.Height = 42;
            tabelaKonta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaKonta.Size = new Size(952, 343);
            tabelaKonta.TabIndex = 0;
            // 
            // panelDno
            // 
            panelDno.Controls.Add(lblBrojKonta);
            panelDno.Dock = DockStyle.Bottom;
            panelDno.Location = new Point(0, 602);
            panelDno.Name = "panelDno";
            panelDno.Size = new Size(1000, 48);
            panelDno.TabIndex = 2;
            // 
            // lblBrojKonta
            // 
            lblBrojKonta.AutoSize = true;
            lblBrojKonta.BackColor = Color.Transparent;
            lblBrojKonta.ForeColor = Color.FromArgb(100, 110, 130);
            lblBrojKonta.Location = new Point(24, 10);
            lblBrojKonta.Name = "lblBrojKonta";
            lblBrojKonta.Size = new Size(189, 23);
            lblBrojKonta.TabIndex = 0;
            lblBrojKonta.Text = "Broj prikazanih konta: 0";
            // 
            // KontrolaKontniPlan
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelDno);
            Controls.Add(panelAlati);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaKontniPlan";
            Size = new Size(1000, 650);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelAlati.ResumeLayout(false);
            panelAlati.PerformLayout();
            panelDugmad.ResumeLayout(false);
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaKonta).EndInit();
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
        private FlowLayoutPanel panelDugmad;
        private Button btnDodaj;
        private Button btnIzmeni;
        private Button btnObrisi;
        private Panel panelTabela;
        private DataGridView tabelaKonta;
        private DataGridViewTextBoxColumn kolonaSifra;
        private DataGridViewTextBoxColumn kolonaNaziv;
        private DataGridViewTextBoxColumn kolonaVrsta;
        private DataGridViewCheckBoxColumn kolonaAktivan;
        private Panel panelDno;
        private Label lblBrojKonta;
    }
}