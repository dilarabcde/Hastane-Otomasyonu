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
    
    public partial class doktorgiris : Form
    {
        
        public doktorgiris()
        {
            InitializeComponent();
           
        }
        SqlBaglanti nesne4 = new SqlBaglanti();
        private void btn_dokTemizle_Click(object sender, EventArgs e)
        {
            txt_dokKulAd.Text = "";
            txt_dokSifre.Text = "";
        }

        private void btn_dokGiris_Click(object sender, EventArgs e)
        {
            if (txt_dokKulAd.Text == "" || txt_dokSifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre giriniz");
                return;
            }

            SqlBaglanti nesne1 = new SqlBaglanti();
            SqlConnection nesne2 = nesne1.baglan();

            try
            {
                SqlCommand nesne3 = new SqlCommand("sp_DoktorGiris", nesne2);
                nesne3.CommandType = CommandType.StoredProcedure;

                nesne3.Parameters.AddWithValue("@KullaniciAdi", txt_dokKulAd.Text.Trim());
                nesne3.Parameters.AddWithValue("@Sifre", txt_dokSifre.Text.Trim());

                SqlDataReader nesne5 = nesne3.ExecuteReader();

                if (nesne5.Read())
                {
                    int doktorId = Convert.ToInt32(nesne5["doktorId"]);
                    string rol = nesne5["kullaniciRol"].ToString();
                    int klinikId = Convert.ToInt32(nesne5["klinikId"]);


                    string doktorAdi =nesne5["doktorAd"].ToString() + " " +nesne5["doktorSoyad"].ToString();

                    string klinikAdi = nesne5["klinikAd"].ToString();


                    nesne5.Close();
                    nesne2.Close();

                    if (klinikAdi == "Labaratuar")
                    {
                        labaratuar sayfa = new labaratuar(doktorId, doktorAdi);
                        sayfa.Show();
                    }
                    else
                    {
                        // Laboratuar değilse normal doktor ekranını açsın
                        doktorekrani sayfa = new doktorekrani(doktorId, klinikId, doktorAdi, klinikAdi);
                        sayfa.Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (nesne2.State == System.Data.ConnectionState.Open)
                    nesne2.Close();
            }
        }

        private void doktorgiris_Load(object sender, EventArgs e)
        {
            
        }

        private void txt_dokKulAd_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
