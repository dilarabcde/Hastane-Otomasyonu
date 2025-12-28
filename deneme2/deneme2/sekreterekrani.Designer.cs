namespace deneme2
{
    partial class sekreterekrani
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.button4 = new System.Windows.Forms.Button();
            this.btn_randevuyuKaydet = new System.Windows.Forms.Button();
            this.cmb_doktorAdi = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_saat = new System.Windows.Forms.Label();
            this.txt_tc = new System.Windows.Forms.TextBox();
            this.lbl_tarih = new System.Windows.Forms.Label();
            this.lbl_tc = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl_klinikAdi = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_sikayet = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_sikayet);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dateTimePicker2);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.btn_randevuyuKaydet);
            this.groupBox1.Controls.Add(this.cmb_doktorAdi);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lbl_saat);
            this.groupBox1.Controls.Add(this.txt_tc);
            this.groupBox1.Controls.Add(this.lbl_tarih);
            this.groupBox1.Controls.Add(this.lbl_tc);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(87, 176);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(565, 555);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hasta Randevu Oluştur";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePicker2.Location = new System.Drawing.Point(284, 204);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(170, 31);
            this.dateTimePicker2.TabIndex = 17;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(284, 142);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(170, 31);
            this.dateTimePicker1.TabIndex = 16;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(284, 482);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(212, 35);
            this.button4.TabIndex = 15;
            this.button4.Text = "Randevuyu Sil";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btn_randevuyuKaydet
            // 
            this.btn_randevuyuKaydet.Location = new System.Drawing.Point(60, 482);
            this.btn_randevuyuKaydet.Name = "btn_randevuyuKaydet";
            this.btn_randevuyuKaydet.Size = new System.Drawing.Size(208, 36);
            this.btn_randevuyuKaydet.TabIndex = 14;
            this.btn_randevuyuKaydet.Text = "Randevuyu Kaydet";
            this.btn_randevuyuKaydet.UseVisualStyleBackColor = true;
            this.btn_randevuyuKaydet.Click += new System.EventHandler(this.btn_randevuyuKaydet_Click);
            // 
            // cmb_doktorAdi
            // 
            this.cmb_doktorAdi.FormattingEnabled = true;
            this.cmb_doktorAdi.Location = new System.Drawing.Point(284, 266);
            this.cmb_doktorAdi.Name = "cmb_doktorAdi";
            this.cmb_doktorAdi.Size = new System.Drawing.Size(170, 33);
            this.cmb_doktorAdi.TabIndex = 13;
            this.cmb_doktorAdi.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(93, 274);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Doktor:";
            // 
            // lbl_saat
            // 
            this.lbl_saat.AutoSize = true;
            this.lbl_saat.Location = new System.Drawing.Point(112, 210);
            this.lbl_saat.Name = "lbl_saat";
            this.lbl_saat.Size = new System.Drawing.Size(62, 25);
            this.lbl_saat.TabIndex = 11;
            this.lbl_saat.Text = "Saat:";
            // 
            // txt_tc
            // 
            this.txt_tc.Location = new System.Drawing.Point(284, 75);
            this.txt_tc.Name = "txt_tc";
            this.txt_tc.Size = new System.Drawing.Size(170, 31);
            this.txt_tc.TabIndex = 6;
            // 
            // lbl_tarih
            // 
            this.lbl_tarih.AutoSize = true;
            this.lbl_tarih.Location = new System.Drawing.Point(107, 148);
            this.lbl_tarih.Name = "lbl_tarih";
            this.lbl_tarih.Size = new System.Drawing.Size(67, 25);
            this.lbl_tarih.TabIndex = 5;
            this.lbl_tarih.Text = "Tarih:";
            // 
            // lbl_tc
            // 
            this.lbl_tc.AutoSize = true;
            this.lbl_tc.Location = new System.Drawing.Point(128, 81);
            this.lbl_tc.Name = "lbl_tc";
            this.lbl_tc.Size = new System.Drawing.Size(46, 25);
            this.lbl_tc.TabIndex = 2;
            this.lbl_tc.Text = "TC:";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(284, 427);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(212, 37);
            this.button2.TabIndex = 1;
            this.button2.Text = "Randevuları Listele";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(60, 427);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(208, 37);
            this.button1.TabIndex = 0;
            this.button1.Text = "Hastaları Listele";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(764, 187);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(536, 544);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbl_klinikAdi
            // 
            this.lbl_klinikAdi.AutoSize = true;
            this.lbl_klinikAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_klinikAdi.Location = new System.Drawing.Point(304, 27);
            this.lbl_klinikAdi.Name = "lbl_klinikAdi";
            this.lbl_klinikAdi.Size = new System.Drawing.Size(279, 108);
            this.lbl_klinikAdi.TabIndex = 2;
            this.lbl_klinikAdi.Text = "Klinik";
            this.lbl_klinikAdi.Click += new System.EventHandler(this.lbl_klinikAdi_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 339);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 25);
            this.label2.TabIndex = 18;
            this.label2.Text = "Şikayet:";
            // 
            // txt_sikayet
            // 
            this.txt_sikayet.Location = new System.Drawing.Point(284, 336);
            this.txt_sikayet.Name = "txt_sikayet";
            this.txt_sikayet.Size = new System.Drawing.Size(170, 31);
            this.txt_sikayet.TabIndex = 19;
            // 
            // sekreterekrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1357, 826);
            this.Controls.Add(this.lbl_klinikAdi);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "sekreterekrani";
            this.Text = "sekreterekrani";
            this.Load += new System.EventHandler(this.sekreterekrani_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lbl_tc;
        private System.Windows.Forms.TextBox txt_tc;
        private System.Windows.Forms.Label lbl_tarih;
        private System.Windows.Forms.ComboBox cmb_doktorAdi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_saat;
        private System.Windows.Forms.Button btn_randevuyuKaydet;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label lbl_klinikAdi;
        private System.Windows.Forms.TextBox txt_sikayet;
        private System.Windows.Forms.Label label2;
    }
}