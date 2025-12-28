using Deneme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace deneme2
{
    public partial class sekretergiris : Form
    {
        public sekretergiris()
        {
            InitializeComponent();
         
        }
        SqlBaglanti nesne4 = new SqlBaglanti();
        private void btn_sekGiris_Click(object sender, EventArgs e)
        {
            if (txt_sekAd.Text == "" || txt_sekSifre.Text == "")
            {
                MessageBox.Show("Eksik bilgi girdiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SqlCommand giris = new SqlCommand("sp_SekreterGiris", nesne4.baglan());
            giris.CommandType = CommandType.StoredProcedure;

            giris.Parameters.AddWithValue("@KullaniciAdi", txt_sekAd.Text.Trim());
            giris.Parameters.AddWithValue("@Sifre", txt_sekSifre.Text.Trim());

            SqlDataReader nesne1 = giris.ExecuteReader();

            if (nesne1.Read())   
            {
                //Direkt sayfa açılır
                int klinikId = Convert.ToInt32(nesne1["klinikId"]);
                string klinikAdi = nesne1["KlinikAd"].ToString();
                //kullanıcıdan tekrar klinik istememek için

                sekreterekrani nesne2 = new sekreterekrani(klinikId,klinikAdi);   // sadece bu satırı değiştirdim
               

                sekreterekrani form =new sekreterekrani (klinikId, klinikAdi);
                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Yetkiniz yok! Sadece Sekreterler Giriş Yapabilir.",
                                "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_sekTemizle_Click(object sender, EventArgs e)
        {
            txt_sekAd.Text = "";
            txt_sekSifre.Text = "";
        }

        private void lbl_sekAd_Click(object sender, EventArgs e)
        {

        }

        private void sekretergiris_Load(object sender, EventArgs e)
        {
            
        }
    }
}
