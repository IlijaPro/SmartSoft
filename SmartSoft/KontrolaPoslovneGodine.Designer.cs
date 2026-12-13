namespace SmartSoft
{
    partial class KontrolaPoslovneGodine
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
            panelUnos = new Panel();
            lblNovaGodina = new Label();
            numGodina = new NumericUpDown();
            btnDodajGodinu = new Button();
            btnIzaberiGodinu = new Button();
            lblNapomena = new Label();
            panelTabela = new Panel();
            tabelaGodine = new DataGridView();
            panelDno = new Panel();
            lblIzabranaGodina = new Label();
            panelZaglavlje.SuspendLayout();
            panelUnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGodina).BeginInit();
            panelTabela.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabelaGodine).BeginInit();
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
            lblNaslov.Size = new Size(334, 54);
            lblNaslov.TabIndex = 0;
            lblNaslov.Text = "Poslovne godine";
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
            lblOpis.Text = "Otvaranje poslovnih godina i izbor godine za rad.";
            // 
            // panelUnos
            // 
            panelUnos.AutoScroll = true;
            panelUnos.BackColor = Color.FromArgb(24, 32, 73);
            panelUnos.BackgroundImage = Properties.Resources.EKONOMSKA_POZADINA;
            panelUnos.BackgroundImageLayout = ImageLayout.Stretch;
            panelUnos.Controls.Add(lblNovaGodina);
            panelUnos.Controls.Add(numGodina);
            panelUnos.Controls.Add(btnDodajGodinu);
            panelUnos.Controls.Add(btnIzaberiGodinu);
            panelUnos.Controls.Add(lblNapomena);
            panelUnos.Dock = DockStyle.Top;
            panelUnos.Location = new Point(0, 125);
            panelUnos.Name = "panelUnos";
            panelUnos.Size = new Size(1000, 180);
            panelUnos.TabIndex = 0;
            // 
            // lblNovaGodina
            // 
            lblNovaGodina.AutoSize = true;
            lblNovaGodina.BackColor = Color.Transparent;
            lblNovaGodina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNovaGodina.ForeColor = Color.White;
            lblNovaGodina.Location = new Point(24, 15);
            lblNovaGodina.Name = "lblNovaGodina";
            lblNovaGodina.Size = new Size(188, 23);
            lblNovaGodina.TabIndex = 0;
            lblNovaGodina.Text = "Nova poslovna godina";
            // 
            // numGodina
            // 
            numGodina.BackColor = Color.White;
            numGodina.Font = new Font("Segoe UI", 12F);
            numGodina.ForeColor = Color.FromArgb(24, 32, 73);
            numGodina.Location = new Point(28, 50);
            numGodina.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numGodina.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numGodina.Name = "numGodina";
            numGodina.Size = new Size(180, 34);
            numGodina.TabIndex = 0;
            numGodina.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // btnDodajGodinu
            // 
            btnDodajGodinu.BackColor = Color.White;
            btnDodajGodinu.Cursor = Cursors.Hand;
            btnDodajGodinu.FlatAppearance.BorderSize = 0;
            btnDodajGodinu.FlatStyle = FlatStyle.Flat;
            btnDodajGodinu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDodajGodinu.ForeColor = Color.FromArgb(24, 32, 73);
            btnDodajGodinu.Location = new Point(230, 45);
            btnDodajGodinu.Name = "btnDodajGodinu";
            btnDodajGodinu.Size = new Size(190, 44);
            btnDodajGodinu.TabIndex = 1;
            btnDodajGodinu.Text = "Otvori novu godinu";
            btnDodajGodinu.UseVisualStyleBackColor = false;
            // 
            // btnIzaberiGodinu
            // 
            btnIzaberiGodinu.BackColor = Color.FromArgb(220, 230, 250);
            btnIzaberiGodinu.Cursor = Cursors.Hand;
            btnIzaberiGodinu.FlatAppearance.BorderSize = 0;
            btnIzaberiGodinu.FlatStyle = FlatStyle.Flat;
            btnIzaberiGodinu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIzaberiGodinu.ForeColor = Color.FromArgb(24, 32, 73);
            btnIzaberiGodinu.Location = new Point(440, 45);
            btnIzaberiGodinu.Name = "btnIzaberiGodinu";
            btnIzaberiGodinu.Size = new Size(240, 44);
            btnIzaberiGodinu.TabIndex = 2;
            btnIzaberiGodinu.Text = "Izaberi godinu za rad";
            btnIzaberiGodinu.UseVisualStyleBackColor = false;
            // 
            // lblNapomena
            // 
            lblNapomena.BackColor = Color.Transparent;
            lblNapomena.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNapomena.ForeColor = Color.White;
            lblNapomena.Location = new Point(28, 115);
            lblNapomena.Name = "lblNapomena";
            lblNapomena.Size = new Size(920, 50);
            lblNapomena.TabIndex = 3;
            lblNapomena.Text = "Otvaranjem godine formira se 12 mesečnih perioda.\r\nZa izbor godine za rad označite odgovarajući red u tabeli.";
            // 
            // panelTabela
            // 
            panelTabela.Controls.Add(tabelaGodine);
            panelTabela.Dock = DockStyle.Fill;
            panelTabela.Location = new Point(0, 305);
            panelTabela.Name = "panelTabela";
            panelTabela.Padding = new Padding(24, 16, 24, 16);
            panelTabela.Size = new Size(1000, 330);
            panelTabela.TabIndex = 1;
            // 
            // tabelaGodine
            // 
            tabelaGodine.AllowUserToAddRows = false;
            tabelaGodine.AllowUserToDeleteRows = false;
            tabelaGodine.AllowUserToResizeRows = false;
            tabelaGodine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaGodine.BackgroundColor = Color.White;
            tabelaGodine.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            tabelaGodine.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabelaGodine.ColumnHeadersHeight = 46;
            tabelaGodine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 50, 75);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(218, 228, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(24, 32, 73);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabelaGodine.DefaultCellStyle = dataGridViewCellStyle2;
            tabelaGodine.Dock = DockStyle.Fill;
            tabelaGodine.EnableHeadersVisualStyles = false;
            tabelaGodine.GridColor = Color.FromArgb(230, 234, 242);
            tabelaGodine.Location = new Point(24, 16);
            tabelaGodine.MultiSelect = false;
            tabelaGodine.Name = "tabelaGodine";
            tabelaGodine.ReadOnly = true;
            tabelaGodine.RowHeadersVisible = false;
            tabelaGodine.RowHeadersWidth = 51;
            tabelaGodine.RowTemplate.Height = 42;
            tabelaGodine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaGodine.Size = new Size(952, 298);
            tabelaGodine.TabIndex = 0;
            // 
            // panelDno
            // 
            panelDno.BackColor = Color.FromArgb(24, 32, 73);
            panelDno.Controls.Add(lblIzabranaGodina);
            panelDno.Dock = DockStyle.Bottom;
            panelDno.Location = new Point(0, 635);
            panelDno.Name = "panelDno";
            panelDno.Size = new Size(1000, 65);
            panelDno.TabIndex = 2;
            // 
            // lblIzabranaGodina
            // 
            lblIzabranaGodina.AutoSize = true;
            lblIzabranaGodina.BackColor = Color.Transparent;
            lblIzabranaGodina.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblIzabranaGodina.ForeColor = Color.White;
            lblIzabranaGodina.Location = new Point(24, 18);
            lblIzabranaGodina.Name = "lblIzabranaGodina";
            lblIzabranaGodina.Size = new Size(245, 25);
            lblIzabranaGodina.TabIndex = 0;
            lblIzabranaGodina.Text = "Izabrana godina za rad: —";
            // 
            // KontrolaPoslovneGodine
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            Controls.Add(panelTabela);
            Controls.Add(panelDno);
            Controls.Add(panelUnos);
            Controls.Add(panelZaglavlje);
            Font = new Font("Segoe UI", 10F);
            Name = "KontrolaPoslovneGodine";
            Size = new Size(1000, 700);
            panelZaglavlje.ResumeLayout(false);
            panelZaglavlje.PerformLayout();
            panelUnos.ResumeLayout(false);
            panelUnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGodina).EndInit();
            panelTabela.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabelaGodine).EndInit();
            panelDno.ResumeLayout(false);
            panelDno.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelZaglavlje;
        private Label lblNaslov;
        private Label lblOpis;
        private Panel panelUnos;
        private Label lblNovaGodina;
        private NumericUpDown numGodina;
        private Button btnDodajGodinu;
        private Button btnIzaberiGodinu;
        private Label lblNapomena;
        private Panel panelTabela;
        private DataGridView tabelaGodine;
        private DataGridViewTextBoxColumn kolonaGodina;
        private DataGridViewTextBoxColumn kolonaDatumOd;
        private DataGridViewTextBoxColumn kolonaDatumDo;
        private DataGridViewTextBoxColumn kolonaBrojPerioda;
        private Panel panelDno;
        private Label lblIzabranaGodina;
    }
}