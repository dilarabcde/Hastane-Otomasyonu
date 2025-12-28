using Deneme;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace deneme2
{
    public partial class labaratuar : Form
    {
        int _doktorId;
        string _doktorAdi;
        int secilenTahlilId = 0;

        public labaratuar(int doktorId, string doktorAdi)
        {
            InitializeComponent();
            _doktorId = doktorId;
            _doktorAdi = doktorAdi;
        }

        private void labaratuar_Load(object sender, EventArgs e)
        {
            label1.Text = "Labaratuvar";
            label5.Text = "Dr. " + _doktorAdi;

            SqlBaglanti nesne1 = new SqlBaglanti();

            SqlDataAdapter nesne2 = new SqlDataAdapter( "SELECT t.tahliLid, t.tahlilAdi, t.aciklama, " +
            "h.hastaTc, h.hastaAd + ' ' + h.hastaSoyad AS AdSoyad " +
            "FROM Tbl_Tahlil t " +
            "INNER JOIN Tbl_Randevu r ON t.randevuId = r.randevuId " +
            "INNER JOIN Tbl_Hasta h ON r.hastaId = h.hastaId " +
            "LEFT JOIN Tbl_Sonuc s ON t.tahliLid = s.tahliLid " +
            "WHERE s.tahliLid IS NULL",nesne1.baglan());

            DataTable nesne3 = new DataTable();
            nesne2.Fill(nesne3);
            dataGridView1.DataSource = nesne3;
            //form açılırken gelen bilgiler
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];

            secilenTahlilId = Convert.ToInt32(satir.Cells["tahliLid"].Value);

            txt_tahlil.Text = satir.Cells["tahlilAdi"].Value.ToString();
            txt_tc.Text = satir.Cells["hastaTc"].Value.ToString();
            txt_adiSoyadi.Text = satir.Cells["AdSoyad"].Value.ToString();

            SqlBaglanti nesne1 = new SqlBaglanti();
            using (SqlConnection nesne2 = nesne1.baglan())
            {
                SqlCommand nesne3 = new SqlCommand("SELECT TOP 1 rontgen FROM Tbl_Rontgen WHERE tahliLid = @tid ORDER BY rontgenTarih DESC",nesne2);
                nesne3.Parameters.AddWithValue("@tid", secilenTahlilId);

                object sonuc = nesne3.ExecuteScalar();

                if (sonuc != null && sonuc != DBNull.Value)
                {
                    byte[] resim = (byte[])sonuc;
                    using (MemoryStream ms = new MemoryStream(resim))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
        }


        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            if (secilenTahlilId == 0)
            {
                MessageBox.Show("Tahlil seçiniz!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_sonuc.Text))
            {
                MessageBox.Show("Sonuç boş olamaz!");
                return;
            }

            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlConnection nesne2 = nesne1.baglan();

            try
            {
                SqlCommand nesne3 = new SqlCommand(
                    "INSERT INTO Tbl_Sonuc (tahliLid, doktorId, sonuc, sonucTarihi) " +
                    "VALUES (@tid, @did, @sonuc, @tarih)", nesne2);

                nesne3.Parameters.AddWithValue("@tid", secilenTahlilId);
                nesne3.Parameters.AddWithValue("@did", _doktorId);
                nesne3.Parameters.AddWithValue("@sonuc", txt_sonuc.Text.Trim());
                nesne3.Parameters.AddWithValue("@tarih", DateTime.Now);

                nesne3.ExecuteNonQuery();

                MessageBox.Show("Sonuç Kaydedildi!");
                labaratuar_Load(null, null);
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

        private void btn_rontgen_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen Listeden Bir Tahlil Seçiniz.");
                return;
            }

            int secilenTahlilId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["tahliLid"].Value);

            OpenFileDialog dosya = new OpenFileDialog();
            dosya.Filter = "Resim Dosyaları|*.jpg;*.png;*.jpeg";

            if (dosya.ShowDialog() != DialogResult.OK)
                return;

            byte[] resim = File.ReadAllBytes(dosya.FileName);
            using (MemoryStream ms = new MemoryStream(resim))//resşm hemen gelsin
            {
                pictureBox1.Image = Image.FromStream(ms);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }

            SqlBaglanti nesne1 = new SqlBaglanti();
            using (SqlConnection nesne2 = nesne1.baglan())
            {
                try
                {
                    SqlCommand nesne3 = new SqlCommand("SELECT COUNT(*) FROM Tbl_Labaratuar WHERE tahliLid = @tid",nesne2);
                    nesne3.Parameters.AddWithValue("@tid", secilenTahlilId);//lab kaydı

                    int varMi = (int)nesne3.ExecuteScalar();

                    if (varMi == 0)
                    {
                        SqlCommand nesne5 = new SqlCommand("INSERT INTO Tbl_Labaratuar (tahliLid, labDokId, tahlilDurum) " +
                        "VALUES (@tid, 4, 'Bekliyor')",nesne2);
                        nesne5.Parameters.AddWithValue("@tid", secilenTahlilId);
                        nesne5.ExecuteNonQuery();
                    }

                    SqlCommand nesne6 = new SqlCommand(
                        "INSERT INTO Tbl_Rontgen (tahliLid, rontgen, rontgenTarih) " +
                        "VALUES (@tid, @resim, @tarih)",nesne2);
                    nesne6.Parameters.AddWithValue("@tid", secilenTahlilId);
                    nesne6.Parameters.AddWithValue("@resim", resim);
                    nesne6.Parameters.AddWithValue("@tarih", DateTime.Now);
                    nesne6.ExecuteNonQuery();

                    SqlCommand nesne7 = new SqlCommand("UPDATE Tbl_Labaratuar SET tahlilDurum = 'Tamamlandı' WHERE tahliLid = @tid",nesne2);
                    nesne7.Parameters.AddWithValue("@tid", secilenTahlilId);
                    nesne7.ExecuteNonQuery();

                    MessageBox.Show("Röntgen Başarıyla Kaydedildi!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }


        private void btn_temizle_Click(object sender, EventArgs e)
        {
            txt_aciklama.Clear();
            txt_sonuc.Clear();
            cmb_tahlil.SelectedIndex = -1;
            pictureBox1.Image = null;
            txt_tc.Text = "";
            txt_adiSoyadi.Text = "";
            txt_tahlil.Text = "";
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Boş bırakabilirsin
        }
    }
}
