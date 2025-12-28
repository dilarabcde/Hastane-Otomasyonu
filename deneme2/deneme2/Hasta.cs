using Deneme;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace deneme2
{
    public partial class Hasta : Form
    {
        string _hastaTc;

        public Hasta(string hastaTc)
        {
            InitializeComponent();

            _hastaTc = hastaTc;
            this.Load += Hasta_Load;
        }

        private void Hasta_Load(object sender, EventArgs e)
        {
            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlConnection nesne2 = nesne1.baglan();

            // ===== HASTA BİLGİLERİ =====
            SqlCommand nesne3 = new SqlCommand(
                "SELECT hastaTc, hastaAd, hastaSoyad, hastaTel, hastaYas, hastaCinsiyet " +
                "FROM Tbl_Hasta WHERE hastaTc = @tc", nesne2);

            nesne3.Parameters.AddWithValue("@tc", _hastaTc);

            SqlDataReader nesne5 = nesne3.ExecuteReader();
            if (nesne5.Read())
            {
                txt_tc.Text = nesne5["hastaTc"].ToString();
                txt_adSoyad.Text = nesne5["hastaAd"] + " " + nesne5["hastaSoyad"];
                txt_tel.Text = nesne5["hastaTel"].ToString();
                txt_yas.Text = nesne5["hastaYas"].ToString();
                txt_cinsiyet.Text = nesne5["hastaCinsiyet"].ToString();
            }
            nesne5.Close();

            // ===== RANDEVULAR =====
            SqlDataAdapter nesne6 = new SqlDataAdapter(
                "SELECT r.randevuZamanı AS Tarih, k.klinikAd AS Klinik, r.sikayet AS Şikayet " +
                "FROM Tbl_Randevu r " +
                "INNER JOIN Tbl_Hasta h ON r.hastaId = h.hastaId " +
                "INNER JOIN Tbl_Klinik k ON r.klinikId = k.klinikId " +
                "WHERE h.hastaTc = @tc", nesne2);

            nesne6.SelectCommand.Parameters.AddWithValue("@tc", _hastaTc);

            DataTable randevu7 = new DataTable();
            nesne6.Fill(randevu7);
            dtv_randevularim.DataSource = randevu7;

            // ===== MUAYENELER =====
            SqlDataAdapter nesne8 = new SqlDataAdapter(
                "SELECT m.muayeneId, m.teshis " +
                "FROM Tbl_Muayene m " +
                "INNER JOIN Tbl_Randevu r ON m.randevuId = r.randevuId " +
                "INNER JOIN Tbl_Hasta h ON r.hastaId = h.hastaId " +
                "WHERE h.hastaTc = @tc", nesne2);

            nesne8.SelectCommand.Parameters.AddWithValue("@tc", _hastaTc);

            DataTable nesne9 = new DataTable();
            nesne8.Fill(nesne9);
            dtv_muayenelerim.DataSource = nesne9;

            nesne2.Close();
        }

        private void dtv_muayenelerim_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int muayeneId = Convert.ToInt32(
                dtv_muayenelerim.Rows[e.RowIndex].Cells["muayeneId"].Value
            );

            SqlBaglanti bag = new SqlBaglanti();
            SqlConnection con = bag.baglan();

            try
            {
                // 1️⃣ MUAYENEDEN randevuId BUL
                SqlCommand cmdRandevu = new SqlCommand(
                    "SELECT randevuId FROM Tbl_Muayene WHERE muayeneId = @mid",
                    con
                );
                cmdRandevu.Parameters.AddWithValue("@mid", muayeneId);

                object rObj = cmdRandevu.ExecuteScalar();
                if (rObj == null)
                    return;

                int randevuId = Convert.ToInt32(rObj);

                // ===== REÇETELER =====
                SqlDataAdapter daRecete = new SqlDataAdapter(
                    "SELECT ilacAdi, ilacAciklama FROM Tbl_Recete WHERE randevuId = @rid",
                    con
                );
                daRecete.SelectCommand.Parameters.AddWithValue("@rid", randevuId);

                DataTable dtRecete = new DataTable();
                daRecete.Fill(dtRecete);

                dtv_recetelerim.AutoGenerateColumns = true;
                dtv_recetelerim.DataSource = dtRecete;

                // ===== SONUÇLAR =====
                SqlDataAdapter daSonuc = new SqlDataAdapter(
                    "SELECT t.tahlilAdi, s.sonuc, s.sonucTarihi " +
                    "FROM Tbl_Sonuc s " +
                    "INNER JOIN Tbl_Tahlil t ON s.tahliLid = t.tahliLid " +
                    "WHERE t.randevuId = @rid",
                    con
                );
                daSonuc.SelectCommand.Parameters.AddWithValue("@rid", randevuId);

                DataTable dtSonuc = new DataTable();
                daSonuc.Fill(dtSonuc);

                dtv_sonuclarim.AutoGenerateColumns = true;
                dtv_sonuclarim.DataSource = dtSonuc;

                // ===== RÖNTGEN =====
                pictureBox1.Image = null;

                SqlCommand cmdRontgen = new SqlCommand(
                    "SELECT TOP 1 r.rontgen " +
                    "FROM Tbl_Rontgen r " +
                    "INNER JOIN Tbl_Tahlil t ON r.tahliLid = t.tahliLid " +
                    "WHERE t.randevuId = @rid",
                    con
                );
                cmdRontgen.Parameters.AddWithValue("@rid", randevuId);

                object gelen = cmdRontgen.ExecuteScalar();

                if (gelen != null && gelen != DBNull.Value)
                {
                    byte[] resim = (byte[])gelen;
                    MemoryStream ms = new MemoryStream(resim);
                    pictureBox1.Image = Image.FromStream(ms);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

  

        private void dtv_recetelerim_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtv_sonuclarim_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
