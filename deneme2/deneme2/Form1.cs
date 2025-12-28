using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace deneme2
{
    public partial class Sayfa1 : Form
    {
       
        public Sayfa1()
        {
            InitializeComponent();
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void rb_yönetici_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_yonetici.Checked)
            {
                yonetici yg = new yonetici();   // sınıf adın bu
                yg.Show();
                this.Hide();
            }
        }

        private void rb_sekreter_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_sekreter.Checked)
                {
                sekretergiris form = new sekretergiris();
                form.Show();
                this.Hide();
                }
        }

        private void rb_doktor_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_doktor.Checked)
            { 
                doktorgiris frm = new doktorgiris();
                frm.Show();
                this.Hide();
            }
        }

        private void rb_hasta_CheckedChanged(object sender, EventArgs e)
        {

            if (rb_hasta.Checked)
            {
                hastaGiris frm = new hastaGiris();
                frm.Show();
                this.Hide();
            }
        }

        private void Sayfa1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
