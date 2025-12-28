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
    public partial class hastaKayitol : Form
    {
        public hastaKayitol()
        {
            InitializeComponent();
        }

        private void btn_girisEkrani_Click(object sender, EventArgs e)
        {
            hastaGiris form = new hastaGiris();
            form.Show();
            this.Close();
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            txt_tc.Text = "";
            txt_ad.Text = "";
            txt_soyad.Text = "";
            txt_tel.Text = "";
            txt_sifre.Text = "";
        }

        private void btn_kayitOl_Click(object sender, EventArgs e)
        {
           
            if (txt_tc.Text == "" || txt_ad.Text == "" || txt_soyad.Text == "" ||txt_yas.Text == "" || cmb_cinsiyet.SelectedIndex == -1 ||txt_tel.Text == "" || txt_sifre.Text == "")
            {
                MessageBox.Show("Bütün Alanları Doldurunuz");
                return;
            }

            //isim ve soyismi birleştirip giriş tablosunda tutuyorum
            string kullaniciAdi = txt_ad.Text.Trim() + " " + txt_soyad.Text.Trim();
            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlCommand nesne2 = new SqlCommand(
                "INSERT INTO Tbl_Giris (kullaniciAdi, kullaniciSifre, kullaniciRol) " +
                "VALUES (@adi, @sifre, 'Hasta'); SELECT SCOPE_IDENTITY();",nesne1.baglan());

            nesne2.Parameters.AddWithValue("@adi", kullaniciAdi);
            nesne2.Parameters.AddWithValue("@sifre", txt_sifre.Text.Trim());

            int kullaniciId = Convert.ToInt32(nesne2.ExecuteScalar());

            //hasta tablosuna da ekliyorum
            SqlCommand nesne3 = new SqlCommand(
                "INSERT INTO Tbl_Hasta " +"(kullaniciId, hastaTc, hastaAd, hastaSoyad, hastaYas, hastaCinsiyet, hastaTel, hastaKayitTarihi) " +
                "VALUES (@kid, @tc, @ad, @soyad, @yas, @cinsiyet, @tel, @tarih)",nesne1.baglan());

            nesne3.Parameters.AddWithValue("@kid", kullaniciId);
            nesne3.Parameters.AddWithValue("@tc", txt_tc.Text.Trim());
            nesne3.Parameters.AddWithValue("@ad", txt_ad.Text.Trim());
            nesne3.Parameters.AddWithValue("@soyad", txt_soyad.Text.Trim());
            nesne3.Parameters.AddWithValue("@yas", Convert.ToInt32(txt_yas.Text));
            nesne3.Parameters.AddWithValue("@cinsiyet", cmb_cinsiyet.Text);
            nesne3.Parameters.AddWithValue("@tel", txt_tel.Text.Trim());
            nesne3.Parameters.AddWithValue("@tarih", DateTime.Now);

            nesne3.ExecuteNonQuery();
            MessageBox.Show("Kayıt Başarılı! Giriş Yapabilirsiniz.");
        }
    }
}
