using Deneme;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace deneme2
{
    public partial class hastaGiris : Form
    {
        public hastaGiris()
        {
            InitializeComponent();
        }

        private void btn_girisekKaydol_Click(object sender, EventArgs e)
        {
            hastaKayitol form = new hastaKayitol();
            form.Show();
            this.Close();
        }

        private void btn_giris_Click(object sender, EventArgs e)
        {
            if (txt_kulAd.Text == "" || txt_sifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz");
                return;
            }

            SqlBaglanti bag = new SqlBaglanti();
            SqlConnection con = bag.baglan();

            SqlCommand cmd = new SqlCommand("dbo.sp_HastaGiris", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Tc", txt_kulAd.Text.Trim());
            cmd.Parameters.AddWithValue("@Sifre", txt_sifre.Text.Trim());

            object sonuc = cmd.ExecuteScalar();

            if (sonuc != null)
            {
                // 🔴 EN KRİTİK SATIR: TC SQL'DEN ALINIYOR
                string tc = sonuc.ToString();

                Hasta frm = new Hasta(tc);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC veya şifre hatalı");
            }

            con.Close();
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            txt_kulAd.Text = "";
            txt_sifre.Text = "";
        }
    }
}
