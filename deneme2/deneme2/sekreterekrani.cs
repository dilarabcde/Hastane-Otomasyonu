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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace deneme2
{
    public partial class sekreterekrani : Form
    {
        int secilenRandevuId = 0;
        string tanimliKlinik;
        int klinikId;
        
        public sekreterekrani(int klinikId,string klinikAd)
        {
            InitializeComponent();
            tanimliKlinik = klinikAd;
            this.klinikId = klinikId;

           
        }
        SqlBaglanti nesne4 = new SqlBaglanti();
        private void button1_Click(object sender, EventArgs e)
        {
            //yönetici ekranında yaprığım şeyler

            SqlDataAdapter nesne7 = new SqlDataAdapter("sp_HastaListele", nesne4.baglan());
            nesne7.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable nesne8 = new DataTable();
            nesne7.Fill(nesne8);

            dataGridView1.DataSource = nesne8;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklanırsa çalışmasın
            if (e.RowIndex < 0)
                return;

            int satir = e.RowIndex;

            // 1️⃣ Randevu ID (silme işlemi için)
            secilenRandevuId = Convert.ToInt32(
                dataGridView1.Rows[satir].Cells[0].Value
            );

            // 2️⃣ Hasta TC (ekranda göstermek için)
            txt_tc.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
        }

        private void lbl_klinikAdi_Click(object sender, EventArgs e)
        {

        }

        private void sekreterekrani_Load(object sender, EventArgs e)//bunları komboboxa doktor isimleri gelsin diye yaptım.
        {
            // Klinik adını yaz
            lbl_klinikAdi.Text = "Klinik: " + tanimliKlinik;

            // ComboBox temizle
            cmb_doktorAdi.DataSource = null;
            cmb_doktorAdi.Items.Clear();

            SqlDataAdapter nesne1 = new SqlDataAdapter("kliniginDoktorlari",nesne4.baglan());

            nesne1.SelectCommand.CommandType = CommandType.StoredProcedure;
            nesne1.SelectCommand.Parameters.AddWithValue("@klinikId", klinikId);

            DataTable nesne2 = new DataTable();
            nesne1.Fill(nesne2);

            cmb_doktorAdi.DisplayMember = "doktorAdiSoyadi";
            cmb_doktorAdi.ValueMember = "doktorId";
            cmb_doktorAdi.DataSource = nesne2;
            cmb_doktorAdi.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_randevuyuKaydet_Click(object sender, EventArgs e)
        {
            // Hasta seçilmemişse
            if (txt_tc.Text == "")
            {
                MessageBox.Show("Lütfen Hastayı Seçin!");
                return;
            }

            // Doktor seçilmemişse
            if (cmb_doktorAdi.SelectedIndex == -1)
            {
                MessageBox.Show("Doktoru Seçmediniz");
                return;
            }

            try
            {
                SqlConnection nesne1 = nesne4.baglan();

                SqlCommand nesne2 = new SqlCommand("randevuyuKaydet", nesne1);
                nesne2.CommandType = CommandType.StoredProcedure;

                nesne2.Parameters.AddWithValue("@hastaTc", txt_tc.Text);
                nesne2.Parameters.AddWithValue("@doktorId", cmb_doktorAdi.SelectedValue);
                nesne2.Parameters.AddWithValue("@klinikId", klinikId);
                nesne2.Parameters.AddWithValue("@sikayet", txt_sikayet.Text);
                DateTime zaman =dateTimePicker1.Value.Date +dateTimePicker2.Value.TimeOfDay;

                nesne2.Parameters.AddWithValue("@randevuZamani", zaman);

                nesne2.ExecuteNonQuery();
                nesne1.Close();

                MessageBox.Show("Randevu Başarıyla Kaydedildi");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlDataAdapter nesne1 = new SqlDataAdapter("dbo.randevulariListele", nesne4.baglan());

            nesne1.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable nesne2 = new DataTable();
            nesne1.Fill(nesne2);

            dataGridView1.DataSource = nesne2;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (secilenRandevuId == 0)
            {
                MessageBox.Show("Lütfen Silinecek Randevuyu Seçiniz.");
                return;
            }

            SqlCommand nesne1 = new SqlCommand("sp_RandevuSil", nesne4.baglan());
            nesne1.CommandType = CommandType.StoredProcedure;
            nesne1.Parameters.AddWithValue("@randevuId", secilenRandevuId);

            nesne1.ExecuteNonQuery();

            MessageBox.Show("Randevu Silindi!");

            secilenRandevuId = 0;
        }
    }
}
