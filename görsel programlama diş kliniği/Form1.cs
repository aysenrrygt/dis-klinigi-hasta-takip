namespace görsel_programlama_diş_kliniği
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Baglanti.Al())
                {
                    con.Open();
                    MessageBox.Show("Veritabanına bağlandı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
