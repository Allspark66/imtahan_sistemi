namespace imtahan_sistemi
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
                double Sdf1 = Convert.ToDouble(sdf1.Text);
                double Sdf2 = Convert.ToDouble(sdf2.Text);
                double Ff = Convert.ToDouble(ff.Text);
                double Seminar = Convert.ToDouble(seminar.Text);
                double Final = Convert.ToDouble(final.Text);

                if (Sdf1 > 10 || Sdf2 > 10 || Ff > 10 || Seminar > 20 || Final > 50)
                {
                    MessageBox.Show("Bal limitini keçmisiniz!\n(SDF1=10, SDF2=10, FF=10, Seminar=20, Final=50)");
                    return;
                }
                double netice = Sdf1 + Sdf2 + Ff + Seminar + Final;
                dataGridView1.Rows.Add(adsoyad.Text, nomre.Text, netice);

            }
            catch
            {
                MessageBox.Show("Zəhmət olmasa bütün xanaları düzgün doldurun!");
            }
        }

        private void sifirla_Click(object sender, EventArgs e)
        {

            sdf1.Clear();
            sdf2.Clear();
            ff.Clear();
            seminar.Clear();
            final.Clear();
            adsoyad.Clear();
            nomre.Clear();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("AdSoyad", "Ad və soyad");
            dataGridView1.Columns.Add("Nomre", "Tələbə nömrəsi");
            dataGridView1.Columns.Add("Netice", "Nəticə");
        }

        private void cixis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
