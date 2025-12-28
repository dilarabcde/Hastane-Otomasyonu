using Deneme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace deneme2
{
    public partial class yonetici_ekrani : Form
    {
        string tablo = "";
        int secilenSekreterId=0;
        public yonetici_ekrani()
        {
            InitializeComponent();
        }
        SqlBaglanti nesne4 = new SqlBaglanti();
        private void Yönetici_ekrani_Load(object sender, EventArgs e)
        {
            //Başka bi şekilde kullanıcıya kliniği seçtiremedim.
            SqlDataAdapter da = new SqlDataAdapter( "SELECT klinikId, KlinikAd FROM Tbl_Klinik", nesne4.baglan());

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmb_dokKlinik.DataSource = dt;
            cmb_dokKlinik.DisplayMember = "KlinikAd"; // Kullanıcı bunu görür
            cmb_dokKlinik.ValueMember = "klinikId";   // Arka planda bu gider
            cmb_dokKlinik.SelectedIndex = -1;          // Başta boş gelsin
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        //Hastanın girilmiş bilgilerini temizleme

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            txt_ad.Text = " ";
            txt_soyad.Text = " ";
            txt_tel.Text = " ";
            txt_tc.Text = " ";
            txt_yas.Text = " ";
            txt_sikayet.Text = " ";
            cmb_cinsiyet.Text = " ";
        }

        //Doktorun Girilmiş bilgilerini temizleme
        private void btn_dokTemizle_Click(object sender, EventArgs e)
        {
            txt_dokAd.Text = " ";
            txt_dokSoyad.Text = " ";
            txt_dokTel.Text = " ";
            cmb_dokKlinik.Text = " ";
        }

        //Sekreterin girilmiş bilgilerini temizleme

        private void btn_sekTemizle_Click(object sender, EventArgs e)
        {
            txt_sekAd.Text = " ";
            txt_sekSoyad.Text = " ";
            txt_sekTel.Text = " ";
            cmb_sekKlinik.Text = " ";
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            if (txt_tc.Text != "" && txt_ad.Text != "" &&
                txt_soyad.Text != "" && txt_yas.Text != "" &&
                cmb_cinsiyet.Text != "" && txt_tel.Text != "" && txt_sikayet.Text != "")
            {
                SqlConnection nesne9 = nesne4.baglan();

                SqlCommand nesne10 = new SqlCommand("dbo.kaydet", nesne9);
                nesne10.CommandType = CommandType.StoredProcedure;

                nesne10.Parameters.AddWithValue("@hastaTc", txt_tc.Text);
                nesne10.Parameters.AddWithValue("@hastaAd", txt_ad.Text);
                nesne10.Parameters.AddWithValue("@hastaSoyad", txt_soyad.Text);
                nesne10.Parameters.AddWithValue("@hastaTel", txt_tel.Text);
                nesne10.Parameters.AddWithValue("@hastaYas", int.Parse(txt_yas.Text));//yaşı sayıya çevirip spye parametre olarak gönderiyoruz
                nesne10.Parameters.AddWithValue("@hastaCinsiyet", cmb_cinsiyet.Text);
                nesne10.Parameters.AddWithValue("@hastaSikayet", txt_sikayet.Text);

                nesne10.ExecuteNonQuery();
                nesne9.Close();

                MessageBox.Show("Hasta Başarıyla Kaydedildi!");
            }
            else
            {
                MessageBox.Show("Lütfen Tüm Alanları Doldurunuz!");
            }
        }



        private void btn_dokKaydet_Click(object sender, EventArgs e)
        {
            if (txt_dokAd.Text != "" && txt_dokSoyad.Text != "" && txt_dokTel.Text != "" && cmb_dokKlinik.Text != "")
            {
                SqlConnection nesne9 = nesne4.baglan();

                SqlCommand nesne10 = new SqlCommand("dbo.doktoruKaydet", nesne9);
                nesne10.CommandType = CommandType.StoredProcedure;

                nesne10.Parameters.AddWithValue("@dokAd", txt_dokAd.Text);
                nesne10.Parameters.AddWithValue("@dokSoyad", txt_dokSoyad.Text);
                nesne10.Parameters.AddWithValue("@dokTel", txt_dokTel.Text);
                nesne10.Parameters.AddWithValue("@klinikId", Convert.ToInt32(cmb_dokKlinik.SelectedValue));

                nesne10.ExecuteNonQuery();
                nesne9.Close();

                MessageBox.Show("Doktor Başarıyla Kaydedildi!");

            }
            else
            {
                MessageBox.Show("Lütfen Tüm Alanları Doldurunuz!");
            }
        }

        private void btn_sekKaydet_Click(object sender, EventArgs e)
        {
            if (txt_sekAd.Text != "" && txt_sekSoyad.Text != "" && txt_sekTel.Text != "" && cmb_sekKlinik.Text != "")
            {
                SqlConnection nesne9 = nesne4.baglan();

                SqlCommand nesne10 = new SqlCommand("dbo.sekreteriKaydet", nesne9);
                nesne10.CommandType = CommandType.StoredProcedure;

                nesne10.Parameters.AddWithValue("@sekAd", txt_sekAd.Text);
                nesne10.Parameters.AddWithValue("@sekSoyad", txt_sekSoyad.Text);
                nesne10.Parameters.AddWithValue("@sekTel", txt_sekTel.Text);
                nesne10.Parameters.AddWithValue("@klinikId", Convert.ToInt32(cmb_sekKlinik.SelectedValue));

                nesne10.ExecuteNonQuery();
                nesne9.Close();

                MessageBox.Show("Sekreter Başarıyla Kaydedildi!");

            }
            else
            {
                MessageBox.Show("Lütfen Tüm Alanları Doldurunuz!");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {

            if (txt_tc.Text != "")
            {
                SqlCommand nesne12 = new SqlCommand("dbo.hastayiSil", nesne4.baglan());
                nesne12.CommandType = CommandType.StoredProcedure;
                nesne12.Parameters.AddWithValue("@hastaTc", txt_tc.Text);

                nesne12.ExecuteNonQuery();
                nesne4.baglan().Close();

                MessageBox.Show("Seçilen Kayıtlı Hasta Silindi!");

                txt_tc.Text = "";
                txt_ad.Text = "";
                txt_soyad.Text = "";
                txt_yas.Text = "";
                cmb_cinsiyet.Text = "";
                txt_tel.Text = "";
                txt_sikayet.Text = "";

            }
            else
            {
                MessageBox.Show("Bir Hasta Seçmediniz!");


            }
        }


        private void btn_dokSil_Click(object sender, EventArgs e)
        {

            if (txt_dokTel.Text != "")
            {
                SqlConnection nesne12 = nesne4.baglan();

                SqlCommand nesne13 = new SqlCommand("dbo.doktoruSil", nesne12);
                nesne13.CommandType = CommandType.StoredProcedure;
                nesne13.Parameters.AddWithValue("@doktorTel", txt_dokTel.Text);

                nesne13.ExecuteNonQuery();
                nesne12.Close();

                MessageBox.Show("Seçilen Kayıtlı Doktor Silindi!");

                txt_dokAd.Text = "";
                txt_dokSoyad.Text = "";
                txt_dokTel.Text = "";
                cmb_dokKlinik.SelectedIndex = -1;


            }
            else
            {
                MessageBox.Show("Bir Doktor Seçmediniz");


            }
        }
        private void btn_sekSil_Click(object sender, EventArgs e)
        {
            int satir;

            satir = dataGridView1.SelectedCells[0].RowIndex;

            int sekreterId = Convert.ToInt32(dataGridView1.Rows[satir].Cells[0].Value);

            SqlConnection nesne10 = nesne4.baglan();

            SqlCommand nesne14 = new SqlCommand("sekreteriSil", nesne10);
            nesne14.CommandType = CommandType.StoredProcedure;
            nesne14.Parameters.AddWithValue("@sekreterId", sekreterId);

            nesne14.ExecuteNonQuery();
            nesne10.Close();

            MessageBox.Show("Sekreter silindi");

            txt_sekAd.Text = "";
            txt_sekSoyad.Text = "";
            txt_sekTel.Text = "";
            cmb_sekKlinik.SelectedIndex = -1;
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_list_Click(object sender, EventArgs e)
        {
            tablo = "hasta";
            SqlDataAdapter nesne7 = new SqlDataAdapter("sp_HastaListele", nesne4.baglan());
            nesne7.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable nesne8 = new DataTable();
            nesne7.Fill(nesne8);

            dataGridView1.DataSource = nesne8;
        }

        private void btn_listDok_Click(object sender, EventArgs e)
        {
            tablo = "doktor";
            SqlDataAdapter nesne7 = new SqlDataAdapter("sp_doktorlariListele", nesne4.baglan());
            nesne7.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable nesne8 = new DataTable();
            nesne7.Fill(nesne8);

            dataGridView1.DataSource = nesne8;

        }

        private void btn_listSek_Click(object sender, EventArgs e)
        {
            tablo = "sekreter";
            SqlDataAdapter nesne7 = new SqlDataAdapter("sp_sekreterleriListele", nesne4.baglan());
            nesne7.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable nesne8 = new DataTable();
            nesne7.Fill(nesne8);

            dataGridView1.DataSource = nesne8;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int hucre = dataGridView1.SelectedCells[0].RowIndex;

            if (tablo == "hasta")
            {
                txt_tc.Text = dataGridView1.Rows[hucre].Cells[2].Value.ToString();
                txt_ad.Text = dataGridView1.Rows[hucre].Cells[4].Value.ToString();
                txt_soyad.Text = dataGridView1.Rows[hucre].Cells[5].Value.ToString();
                cmb_cinsiyet.Text = dataGridView1.Rows[hucre].Cells[6].Value.ToString();
                txt_yas.Text = dataGridView1.Rows[hucre].Cells[7].Value.ToString();
                txt_sikayet.Text = dataGridView1.Rows[hucre].Cells[8].Value.ToString();
                txt_tel.Text = dataGridView1.Rows[hucre].Cells[3].Value.ToString();
            }
            else if (tablo == "doktor")
            {
                txt_dokAd.Text = dataGridView1.Rows[hucre].Cells[3].Value.ToString();
                txt_dokSoyad.Text = dataGridView1.Rows[hucre].Cells[4].Value.ToString();
                txt_dokTel.Text = dataGridView1.Rows[hucre].Cells[5].Value.ToString();
                cmb_dokKlinik.Text = dataGridView1.Rows[hucre].Cells[2].Value.ToString();
            }
            else if (tablo == "sekreter")
            {
                if (e.RowIndex < 0) return;

                secilenSekreterId = Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex].Cells[0].Value
                );

                txt_sekTel.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txt_sekAd.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                txt_sekSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmb_sekKlinik.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells[2].Value;
            }
        }

        private void btn_guncelle_Click_1(object sender, EventArgs e)
        {
            if (txt_tc.Text != "")
            {
                SqlCommand nesne15 = new SqlCommand("hastaKaydiniGuncelle", nesne4.baglan());
                nesne15.CommandType = CommandType.StoredProcedure;

                nesne15.Parameters.AddWithValue("@hastaTc", txt_tc.Text);
                nesne15.Parameters.AddWithValue("@hastaAd", txt_ad.Text);
                nesne15.Parameters.AddWithValue("@hastaSoyad", txt_soyad.Text);
                nesne15.Parameters.AddWithValue("@hastaTel", txt_tel.Text);
                nesne15.Parameters.AddWithValue("@hastaYas", int.Parse(txt_yas.Text));
                nesne15.Parameters.AddWithValue("@hastaCinsiyet", cmb_cinsiyet.Text);
                nesne15.Parameters.AddWithValue("@hastaSikayet", txt_sikayet.Text);

                nesne15.ExecuteNonQuery();
                nesne4.baglan().Close();

                MessageBox.Show("Hasta Bilgileri Güncellendi!");
            }
            else
            {
                MessageBox.Show("Lütfen Güncellenecek Hastayı Seçin.");
            }
        }

        private void btn_dokGuncelle_Click(object sender, EventArgs e)
        {
            if (txt_dokAd.Text != "" && txt_dokSoyad.Text != "" && txt_dokTel.Text != "" && cmb_dokKlinik.Text != "")
            {
                SqlConnection nesne9 = nesne4.baglan();

                SqlCommand nesne10 = new SqlCommand("dbo.doktorKaydiniGuncelle", nesne9);
                nesne10.CommandType = CommandType.StoredProcedure;

                nesne10.Parameters.AddWithValue("@dokAd", txt_dokAd.Text);
                nesne10.Parameters.AddWithValue("@dokSoyad", txt_dokSoyad.Text);
                nesne10.Parameters.AddWithValue("@dokTel", txt_dokTel.Text);
                nesne10.Parameters.AddWithValue("@klinikId", Convert.ToInt32(cmb_dokKlinik.SelectedValue));

                nesne10.ExecuteNonQuery();
                nesne9.Close();

                MessageBox.Show("Doktor Başarıyla Güncellendi!");

            }
            else
            {
                MessageBox.Show("Lütfen Güncellemek İstediğiniz Doktoru Seçiniz!");
            }
        }

        private void btn_sekGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenSekreterId == 0)
            {
                MessageBox.Show("Önce listeden bir sekreter seç.");
                return;
            }

            SqlConnection nesne10 = nesne4.baglan();

            SqlCommand nesne12 = new SqlCommand("dbo.sekreterKaydiniGuncelle", nesne10);
            nesne12.CommandType = CommandType.StoredProcedure;

            nesne12.Parameters.AddWithValue("@sekreterId", secilenSekreterId);
            nesne12.Parameters.AddWithValue("@sekAd", txt_sekAd.Text);
            nesne12.Parameters.AddWithValue("@sekSoyad", txt_sekSoyad.Text);
            nesne12.Parameters.AddWithValue("@sekTel", txt_sekTel.Text);
            nesne12.Parameters.AddWithValue("@klinikId", Convert.ToInt32(cmb_sekKlinik.SelectedValue));

            int etkilenen = nesne12.ExecuteNonQuery();
            nesne10.Close();

            if (etkilenen > 0)
                MessageBox.Show("Sekreter güncellendi.");
            else
                MessageBox.Show("Güncellenmedi (ID bulunamadı).");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
    
