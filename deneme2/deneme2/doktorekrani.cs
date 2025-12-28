using Deneme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace deneme2
{
    
    public partial class doktorekrani : Form
    {
        //bunlar sonra lazım olack
        int _doktorId;
        int _klinikId;
        string _doktorAdi;
        string _klinikAdi;
        int _secilenRandevuId =-1;       
        string secilenTahlilAdi = "";
        SqlBaglanti nesne4 = new SqlBaglanti();
        public doktorekrani(int doktorId, int klinikId, string doktorAdi, string klinikAdi)
        {
            InitializeComponent();
            _doktorId = doktorId;
            _klinikId = klinikId;
            _doktorAdi = doktorAdi;
            _klinikAdi = klinikAdi;//dinamik olarak doktor sayfası açıldığında klinik ve doktor adı gelsin diye tanımlamalar
            this.Load += doktorekrani_Load;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lbl_doktorAd_Click(object sender, EventArgs e)
        {
            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlDataAdapter nesne2 = new SqlDataAdapter("sp_DoktorRandevular",nesne1.baglan());

            nesne2.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable nesne3 = new DataTable();
            nesne2.Fill(nesne3);
            dataGridView1.DataSource = nesne3;
        }

        private void doktorekrani_Load(object sender, EventArgs e)
        {
            lbl_klinikAd.Text = "Klinik: " + _klinikAdi;
            lbl_doktorAd.Text = "Dr. " + _doktorAdi;

            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlConnection nesne2 = nesne1.baglan();

            SqlDataAdapter nesne3 = new SqlDataAdapter(
                "SELECT r.randevuId, " +
                "h.hastaTc, " + 
                "h.hastaAd + ' ' + h.hastaSoyad AS hastaAdSoyad, " +
                "ISNULL(r.sikayet,'') AS hastaSikayet " +
                "FROM Tbl_Randevu r " +
                "INNER JOIN Tbl_Hasta h ON r.hastaId = h.hastaId " +
                "WHERE r.doktorId = @doktorId " +
                "AND r.randevuId NOT IN (SELECT randevuId FROM Tbl_Muayene)",nesne2);

            nesne3.SelectCommand.Parameters.AddWithValue("@doktorId", _doktorId);

            DataTable nesne5= new DataTable();
            nesne3.Fill(nesne5);
            dataGridView1.DataSource = nesne5;

            dataGridView1.Columns["hastaTc"].Visible = false;//gridde tc görünmesin zten textboxta yazıyo
            nesne2.Close();
        }

        private void btn_tahlilOlustur_Click(object sender, EventArgs e)
        {
            if (_secilenRandevuId == -1)
            {
                MessageBox.Show("Önce Randevu Seçiniz!");
                return;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Tahlil Seçiniz!");
                return;
            }
            SqlCommand nesne1 = new SqlCommand("INSERT INTO Tbl_Tahlil (randevuId, tahlilAdi) " +"VALUES (@randevuId, @tahlilAdi)",nesne4.baglan());

            nesne1.Parameters.AddWithValue("@randevuId", _secilenRandevuId);
            nesne1.Parameters.AddWithValue("@tahlilAdi", comboBox1.Text);
            nesne1.ExecuteNonQuery();

            MessageBox.Show("Tahlil İsteği Oluşturuldu!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //reçete oluşturma butonu ismini değiştirmeyi unutmuşum
            if (_secilenRandevuId == 0)
            {
                MessageBox.Show("Randevu Seçmediniz!");
                return;
            }
            if (txt_ilac.Text == "")
            {
                MessageBox.Show("İlaç Adı Girmediniz!");
                return;
            }
            SqlCommand nesne1 = new SqlCommand("INSERT INTO Tbl_Recete (randevuId, ilacAdi, ilacAciklama) " +"VALUES (@randevuId, @ilacAdi, @ilacAciklama)",nesne4.baglan());

            nesne1.Parameters.AddWithValue("@randevuId", _secilenRandevuId);
            nesne1.Parameters.AddWithValue("@ilacAdi", txt_ilac.Text);
            nesne1.Parameters.AddWithValue("@ilacAciklama", txt_ilacAciklama.Text);
            nesne1.ExecuteNonQuery();

            MessageBox.Show("Reçete Oluşturuldu!");
            txt_ilac.Text = "";
            txt_ilacAciklama.Text = "";
        }

        private void btn_randevulariListeli_Click(object sender, EventArgs e)
        {
            //muayeneyi kaydet butonu
            if (_secilenRandevuId <= 0)
            {
                MessageBox.Show("Bir Hasta Seçin!");
                return;
            }

            SqlBaglanti nesne1 = new SqlBaglanti();

            try
            {
                SqlCommand nesne2 = new SqlCommand("INSERT INTO Tbl_Muayene (randevuId, doktorId, teshis) " +"VALUES (@randevuId, @doktorId, @teshis)",
                    nesne1.baglan());

                nesne2.Parameters.AddWithValue("@randevuId", _secilenRandevuId);
                nesne2.Parameters.AddWithValue("@doktorId", _doktorId);
                nesne2.Parameters.AddWithValue("@teshis", txt_teshis.Text);

                nesne2.ExecuteNonQuery();

                MessageBox.Show("Muayene Kaydedildi, Yeni Hasta Listesi Yükleniyor..!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme Hatası: " + ex.Message);
                return;
            }
            finally
            {
                nesne1.baglan().Close();
            }
            
            txt_tc.Text = "";
            txt_ad.Text = "";
            txt_sikayet.Text = "";
            txt_teshis.Text = "";
            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";
            pictureBox1.Image = null;
            txt_ilac.Text = "";
            txt_ilacAciklama.Text = "";
            _secilenRandevuId = -1;
            doktorekrani_Load(null, null);//textboxları temizledim ve gridi yeniledim
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_secilenRandevuId == 0)
            {
                MessageBox.Show("Bir Randevu Seçmediniz!");
                return;
            }
            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlDataAdapter nesne2 = new SqlDataAdapter("SELECT " +"t.tahlilAdi, s.sonuc, s.sonucTarihi " +"FROM Tbl_Tahlil t " +
            "INNER JOIN Tbl_Sonuc s ON t.tahliLid = s.tahliLid " +"WHERE t.randevuId = @rid",nesne1.baglan());

            nesne2.SelectCommand.Parameters.AddWithValue("@rid", _secilenRandevuId);
            DataTable nesne3 = new DataTable();
            nesne2.Fill(nesne3);
            dataGridView2.DataSource = nesne3;
            nesne1.baglan().Close();
        }

        private void lbl_klinikAd_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

            txt_tc.Text = satir.Cells["hastaTc"].Value.ToString();
            txt_ad.Text = satir.Cells["hastaAdSoyad"].Value.ToString();
            txt_sikayet.Text = satir.Cells["hastaSikayet"].Value.ToString();

            _secilenRandevuId = Convert.ToInt32(satir.Cells["randevuId"].Value);
            // alt tarafları temizle
            dataGridView2.DataSource = null;
            pictureBox1.Image = null;
            comboBox1.Text = "";

            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlConnection nesne2 = nesne1.baglan();

            try
            {
                SqlCommand nesne3 = new SqlCommand("SELECT TOP 1 tahliLid, tahlilAdi FROM Tbl_Tahlil WHERE randevuId = @rid",nesne2);

                nesne3.Parameters.AddWithValue("@rid", _secilenRandevuId);

                SqlDataReader nesne5 = nesne3.ExecuteReader();

                if (nesne5.Read())
                {
                    int tahliLid = Convert.ToInt32(nesne5["tahliLid"]);
                    string tahlilAdi = nesne5["tahlilAdi"].ToString();

                    comboBox1.Text = tahlilAdi;
                    nesne5.Close();

                    // sonuçları getir
                    SqlDataAdapter nesne6 = new SqlDataAdapter("SELECT t.tahlilAdi, s.sonuc, s.sonucTarihi " +
                        "FROM Tbl_Tahlil t " +
                        "INNER JOIN Tbl_Sonuc s ON t.tahliLid = s.tahliLid " +
                        "WHERE t.randevuId = @rid",nesne2);

                    nesne6.SelectCommand.Parameters.AddWithValue("@rid", _secilenRandevuId);

                    DataTable nesne7 = new DataTable();
                    nesne6.Fill(nesne7);
                    dataGridView2.DataSource = nesne7;

                    // röntgen varsa göster
                    if (tahlilAdi == "Röntgen")
                    {
                        SqlCommand nesne8 = new SqlCommand("SELECT TOP 1 rontgen FROM Tbl_Rontgen WHERE tahliLid = @tid",nesne2);

                        nesne8.Parameters.AddWithValue("@tid", tahliLid);

                        object resimObj = nesne8.ExecuteScalar();

                        if (resimObj != null && resimObj != DBNull.Value)
                        {
                            byte[] resim = (byte[])resimObj;
                            MemoryStream ms = new MemoryStream(resim);
                            pictureBox1.Image = Image.FromStream(ms);
                            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                        }
                    }
                }
                else
                {
                    nesne5.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                nesne2.Close();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
