namespace SmartSoft
{
    public partial class FormaPrijava : Form
    {
        public FormaPrijava()
        {
            InitializeComponent();
            
        }

        private void btnPrikaziLozinku_Click(object? sender, EventArgs e)
        {
            txtLozinka.UseSystemPasswordChar =
                !txtLozinka.UseSystemPasswordChar;

            
        }
    }
}