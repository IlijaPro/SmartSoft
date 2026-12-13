using SmartSoft.PristupPodacima;

namespace SmartSoft
{
    public partial class GlavnaForma : Form
    {
        public GlavnaForma()
        {
            InitializeComponent();

            try
            {
                KonekcijaBaze.ProveriKonekciju();

                MessageBox.Show(
                    "Povezivanje sa bazom SmartSoftBaza je uspešno.",
                    "Provera konekcije",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception greska)
            {
                MessageBox.Show(
                    greska.Message,
                    "Povezivanje nije uspelo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}