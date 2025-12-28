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
using System.Windows.Forms;



namespace deneme2
{
    public partial class yonetici : Form
    {

        public yonetici()
        {
            InitializeComponent();
        }

        //sql bağlantılarından

        SqlBaglanti nesne3 = new SqlBaglanti();
       
        private void yonetici_Load(object sender, EventArgs e)
        {

        }

        private void btn_girisYap_Click(object sender, EventArgs e)
        {
            if (txt_kullaniciAdi.Text == "" || txt_sifre.Text == "")
            {
                MessageBox.Show("Eksik bilgi girdiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SqlCommand giris = new SqlCommand("sp_YoneticiGiris", nesne3.baglan());
            giris.CommandType = CommandType.StoredProcedure;

            giris.Parameters.AddWithValue("@KullaniciAdi", txt_kullaniciAdi.Text.Trim());
            giris.Parameters.AddWithValue("@Sifre", txt_sifre.Text.Trim());

            SqlDataReader dr = giris.ExecuteReader();

            if (dr.Read())   // SP gerçekten bir yönetici döndürdüyse
            {
                // Mesaj yok, direkt yönlendiriyoruz!

                yonetici_ekrani y = new yonetici_ekrani();   // sadece bu satırı değiştirdim
                y.Show();

                this.Hide();   // giriş ekranını kapat/gizle
            }
            else
            {
                MessageBox.Show("Yetkiniz yok! Sadece yöneticiler giriş yapabilir.",
                                "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            txt_kullaniciAdi.Text = "";
            txt_sifre.Text = "";

        }
    }
}
