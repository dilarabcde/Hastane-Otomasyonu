namespace deneme2
{
    partial class yonetici_ekrani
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gb_hasta = new System.Windows.Forms.GroupBox();
            this.btn_list = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_guncelle = new System.Windows.Forms.Button();
            this.btn_kaydet = new System.Windows.Forms.Button();
            this.txt_sikayet = new System.Windows.Forms.TextBox();
            this.txt_tel = new System.Windows.Forms.TextBox();
            this.cmb_cinsiyet = new System.Windows.Forms.ComboBox();
            this.txt_yas = new System.Windows.Forms.TextBox();
            this.txt_soyad = new System.Windows.Forms.TextBox();
            this.txt_ad = new System.Windows.Forms.TextBox();
            this.txt_tc = new System.Windows.Forms.TextBox();
            this.lbl_sikayet = new System.Windows.Forms.Label();
            this.lbl_tel = new System.Windows.Forms.Label();
            this.lbl_cinsiyet = new System.Windows.Forms.Label();
            this.lbl_yas = new System.Windows.Forms.Label();
            this.lbl_soyad = new System.Windows.Forms.Label();
            this.lbl_ad = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gb_doktor = new System.Windows.Forms.GroupBox();
            this.btn_listDok = new System.Windows.Forms.Button();
            this.btn_dokSil = new System.Windows.Forms.Button();
            this.btn_dokTemizle = new System.Windows.Forms.Button();
            this.btn_dokGuncelle = new System.Windows.Forms.Button();
            this.btn_dokKaydet = new System.Windows.Forms.Button();
            this.cmb_dokKlinik = new System.Windows.Forms.ComboBox();
            this.txt_dokTel = new System.Windows.Forms.TextBox();
            this.txt_dokSoyad = new System.Windows.Forms.TextBox();
            this.txt_dokAd = new System.Windows.Forms.TextBox();
            this.lbl_dokKlinik = new System.Windows.Forms.Label();
            this.lbl_dokTel = new System.Windows.Forms.Label();
            this.lbl_dokSoyad = new System.Windows.Forms.Label();
            this.lbl_dokAd = new System.Windows.Forms.Label();
            this.gb_sekreter = new System.Windows.Forms.GroupBox();
            this.btn_listSek = new System.Windows.Forms.Button();
            this.btn_sekSil = new System.Windows.Forms.Button();
            this.btn_sekTemizle = new System.Windows.Forms.Button();
            this.btn_sekGuncelle = new System.Windows.Forms.Button();
            this.btn_sekKaydet = new System.Windows.Forms.Button();
            this.cmb_sekKlinik = new System.Windows.Forms.ComboBox();
            this.txt_sekTel = new System.Windows.Forms.TextBox();
            this.txt_sekSoyad = new System.Windows.Forms.TextBox();
            this.txt_sekAd = new System.Windows.Forms.TextBox();
            this.lbl_sekKlinik = new System.Windows.Forms.Label();
            this.lbl_sekTel = new System.Windows.Forms.Label();
            this.lbl_sekSoyad = new System.Windows.Forms.Label();
            this.lbl_sekAd = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lbl_doktor = new System.Windows.Forms.Label();
            this.lbl_sekreter = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gb_hasta.SuspendLayout();
            this.gb_doktor.SuspendLayout();
            this.gb_sekreter.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(224, 603);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(899, 190);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // gb_hasta
            // 
            this.gb_hasta.Controls.Add(this.btn_list);
            this.gb_hasta.Controls.Add(this.btn_sil);
            this.gb_hasta.Controls.Add(this.btn_temizle);
            this.gb_hasta.Controls.Add(this.btn_guncelle);
            this.gb_hasta.Controls.Add(this.btn_kaydet);
            this.gb_hasta.Controls.Add(this.txt_sikayet);
            this.gb_hasta.Controls.Add(this.txt_tel);
            this.gb_hasta.Controls.Add(this.cmb_cinsiyet);
            this.gb_hasta.Controls.Add(this.txt_yas);
            this.gb_hasta.Controls.Add(this.txt_soyad);
            this.gb_hasta.Controls.Add(this.txt_ad);
            this.gb_hasta.Controls.Add(this.txt_tc);
            this.gb_hasta.Controls.Add(this.lbl_sikayet);
            this.gb_hasta.Controls.Add(this.lbl_tel);
            this.gb_hasta.Controls.Add(this.lbl_cinsiyet);
            this.gb_hasta.Controls.Add(this.lbl_yas);
            this.gb_hasta.Controls.Add(this.lbl_soyad);
            this.gb_hasta.Controls.Add(this.lbl_ad);
            this.gb_hasta.Controls.Add(this.label1);
            this.gb_hasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gb_hasta.Location = new System.Drawing.Point(77, 112);
            this.gb_hasta.Name = "gb_hasta";
            this.gb_hasta.Size = new System.Drawing.Size(338, 453);
            this.gb_hasta.TabIndex = 1;
            this.gb_hasta.TabStop = false;
            // 
            // btn_list
            // 
            this.btn_list.Location = new System.Drawing.Point(103, 292);
            this.btn_list.Name = "btn_list";
            this.btn_list.Size = new System.Drawing.Size(104, 33);
            this.btn_list.TabIndex = 18;
            this.btn_list.Text = "Listele";
            this.btn_list.UseVisualStyleBackColor = true;
            this.btn_list.Click += new System.EventHandler(this.btn_list_Click);
            // 
            // btn_sil
            // 
            this.btn_sil.Location = new System.Drawing.Point(197, 401);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(104, 34);
            this.btn_sil.TabIndex = 17;
            this.btn_sil.Text = "Sil";
            this.btn_sil.UseVisualStyleBackColor = true;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            // 
            // btn_temizle
            // 
            this.btn_temizle.Location = new System.Drawing.Point(31, 401);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(104, 34);
            this.btn_temizle.TabIndex = 16;
            this.btn_temizle.Text = "Temizle";
            this.btn_temizle.UseVisualStyleBackColor = true;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // btn_guncelle
            // 
            this.btn_guncelle.Location = new System.Drawing.Point(197, 341);
            this.btn_guncelle.Name = "btn_guncelle";
            this.btn_guncelle.Size = new System.Drawing.Size(104, 34);
            this.btn_guncelle.TabIndex = 15;
            this.btn_guncelle.Text = "Güncelle";
            this.btn_guncelle.UseVisualStyleBackColor = true;
            this.btn_guncelle.Click += new System.EventHandler(this.btn_guncelle_Click_1);
            // 
            // btn_kaydet
            // 
            this.btn_kaydet.Location = new System.Drawing.Point(31, 341);
            this.btn_kaydet.Name = "btn_kaydet";
            this.btn_kaydet.Size = new System.Drawing.Size(104, 34);
            this.btn_kaydet.TabIndex = 14;
            this.btn_kaydet.Text = "Kaydet";
            this.btn_kaydet.UseVisualStyleBackColor = true;
            this.btn_kaydet.Click += new System.EventHandler(this.btn_kaydet_Click);
            // 
            // txt_sikayet
            // 
            this.txt_sikayet.Location = new System.Drawing.Point(147, 236);
            this.txt_sikayet.Name = "txt_sikayet";
            this.txt_sikayet.Size = new System.Drawing.Size(185, 29);
            this.txt_sikayet.TabIndex = 13;
            // 
            // txt_tel
            // 
            this.txt_tel.Location = new System.Drawing.Point(147, 200);
            this.txt_tel.Name = "txt_tel";
            this.txt_tel.Size = new System.Drawing.Size(185, 29);
            this.txt_tel.TabIndex = 12;
            // 
            // cmb_cinsiyet
            // 
            this.cmb_cinsiyet.FormattingEnabled = true;
            this.cmb_cinsiyet.Items.AddRange(new object[] {
            "KADIN",
            "ERKEK"});
            this.cmb_cinsiyet.Location = new System.Drawing.Point(147, 162);
            this.cmb_cinsiyet.Name = "cmb_cinsiyet";
            this.cmb_cinsiyet.Size = new System.Drawing.Size(185, 32);
            this.cmb_cinsiyet.TabIndex = 11;
            // 
            // txt_yas
            // 
            this.txt_yas.Location = new System.Drawing.Point(147, 127);
            this.txt_yas.Name = "txt_yas";
            this.txt_yas.Size = new System.Drawing.Size(185, 29);
            this.txt_yas.TabIndex = 10;
            // 
            // txt_soyad
            // 
            this.txt_soyad.Location = new System.Drawing.Point(147, 92);
            this.txt_soyad.Name = "txt_soyad";
            this.txt_soyad.Size = new System.Drawing.Size(185, 29);
            this.txt_soyad.TabIndex = 9;
            // 
            // txt_ad
            // 
            this.txt_ad.Location = new System.Drawing.Point(147, 57);
            this.txt_ad.Name = "txt_ad";
            this.txt_ad.Size = new System.Drawing.Size(185, 29);
            this.txt_ad.TabIndex = 8;
            // 
            // txt_tc
            // 
            this.txt_tc.Location = new System.Drawing.Point(147, 22);
            this.txt_tc.Name = "txt_tc";
            this.txt_tc.Size = new System.Drawing.Size(185, 29);
            this.txt_tc.TabIndex = 7;
            // 
            // lbl_sikayet
            // 
            this.lbl_sikayet.AutoSize = true;
            this.lbl_sikayet.Location = new System.Drawing.Point(6, 242);
            this.lbl_sikayet.Name = "lbl_sikayet";
            this.lbl_sikayet.Size = new System.Drawing.Size(74, 24);
            this.lbl_sikayet.TabIndex = 6;
            this.lbl_sikayet.Text = "Şikayet:";
            // 
            // lbl_tel
            // 
            this.lbl_tel.AutoSize = true;
            this.lbl_tel.Location = new System.Drawing.Point(6, 205);
            this.lbl_tel.Name = "lbl_tel";
            this.lbl_tel.Size = new System.Drawing.Size(79, 24);
            this.lbl_tel.TabIndex = 5;
            this.lbl_tel.Text = "Telefon:";
            this.lbl_tel.Click += new System.EventHandler(this.label6_Click);
            // 
            // lbl_cinsiyet
            // 
            this.lbl_cinsiyet.AutoSize = true;
            this.lbl_cinsiyet.Location = new System.Drawing.Point(6, 171);
            this.lbl_cinsiyet.Name = "lbl_cinsiyet";
            this.lbl_cinsiyet.Size = new System.Drawing.Size(80, 24);
            this.lbl_cinsiyet.TabIndex = 4;
            this.lbl_cinsiyet.Text = "Cinsiyet:";
            // 
            // lbl_yas
            // 
            this.lbl_yas.AutoSize = true;
            this.lbl_yas.Location = new System.Drawing.Point(6, 133);
            this.lbl_yas.Name = "lbl_yas";
            this.lbl_yas.Size = new System.Drawing.Size(46, 24);
            this.lbl_yas.TabIndex = 3;
            this.lbl_yas.Text = "Yaş:";
            // 
            // lbl_soyad
            // 
            this.lbl_soyad.AutoSize = true;
            this.lbl_soyad.Location = new System.Drawing.Point(6, 98);
            this.lbl_soyad.Name = "lbl_soyad";
            this.lbl_soyad.Size = new System.Drawing.Size(68, 24);
            this.lbl_soyad.TabIndex = 2;
            this.lbl_soyad.Text = "Soyad:";
            // 
            // lbl_ad
            // 
            this.lbl_ad.AutoSize = true;
            this.lbl_ad.Location = new System.Drawing.Point(6, 63);
            this.lbl_ad.Name = "lbl_ad";
            this.lbl_ad.Size = new System.Drawing.Size(39, 24);
            this.lbl_ad.TabIndex = 1;
            this.lbl_ad.Text = "Ad:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "TC No:";
            // 
            // gb_doktor
            // 
            this.gb_doktor.Controls.Add(this.btn_listDok);
            this.gb_doktor.Controls.Add(this.btn_dokSil);
            this.gb_doktor.Controls.Add(this.btn_dokTemizle);
            this.gb_doktor.Controls.Add(this.btn_dokGuncelle);
            this.gb_doktor.Controls.Add(this.btn_dokKaydet);
            this.gb_doktor.Controls.Add(this.cmb_dokKlinik);
            this.gb_doktor.Controls.Add(this.txt_dokTel);
            this.gb_doktor.Controls.Add(this.txt_dokSoyad);
            this.gb_doktor.Controls.Add(this.txt_dokAd);
            this.gb_doktor.Controls.Add(this.lbl_dokKlinik);
            this.gb_doktor.Controls.Add(this.lbl_dokTel);
            this.gb_doktor.Controls.Add(this.lbl_dokSoyad);
            this.gb_doktor.Controls.Add(this.lbl_dokAd);
            this.gb_doktor.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gb_doktor.Location = new System.Drawing.Point(524, 112);
            this.gb_doktor.Name = "gb_doktor";
            this.gb_doktor.Size = new System.Drawing.Size(338, 453);
            this.gb_doktor.TabIndex = 2;
            this.gb_doktor.TabStop = false;
            this.gb_doktor.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // btn_listDok
            // 
            this.btn_listDok.Location = new System.Drawing.Point(116, 292);
            this.btn_listDok.Name = "btn_listDok";
            this.btn_listDok.Size = new System.Drawing.Size(104, 33);
            this.btn_listDok.TabIndex = 22;
            this.btn_listDok.Text = "Listele";
            this.btn_listDok.UseVisualStyleBackColor = true;
            this.btn_listDok.Click += new System.EventHandler(this.btn_listDok_Click);
            // 
            // btn_dokSil
            // 
            this.btn_dokSil.Location = new System.Drawing.Point(199, 401);
            this.btn_dokSil.Name = "btn_dokSil";
            this.btn_dokSil.Size = new System.Drawing.Size(104, 34);
            this.btn_dokSil.TabIndex = 21;
            this.btn_dokSil.Text = "Sil";
            this.btn_dokSil.UseVisualStyleBackColor = true;
            this.btn_dokSil.Click += new System.EventHandler(this.btn_dokSil_Click);
            // 
            // btn_dokTemizle
            // 
            this.btn_dokTemizle.Location = new System.Drawing.Point(33, 401);
            this.btn_dokTemizle.Name = "btn_dokTemizle";
            this.btn_dokTemizle.Size = new System.Drawing.Size(104, 34);
            this.btn_dokTemizle.TabIndex = 20;
            this.btn_dokTemizle.Text = "Temizle";
            this.btn_dokTemizle.UseVisualStyleBackColor = true;
            this.btn_dokTemizle.Click += new System.EventHandler(this.btn_dokTemizle_Click);
            // 
            // btn_dokGuncelle
            // 
            this.btn_dokGuncelle.Location = new System.Drawing.Point(199, 341);
            this.btn_dokGuncelle.Name = "btn_dokGuncelle";
            this.btn_dokGuncelle.Size = new System.Drawing.Size(104, 34);
            this.btn_dokGuncelle.TabIndex = 19;
            this.btn_dokGuncelle.Text = "Güncelle";
            this.btn_dokGuncelle.UseVisualStyleBackColor = true;
            this.btn_dokGuncelle.Click += new System.EventHandler(this.btn_dokGuncelle_Click);
            // 
            // btn_dokKaydet
            // 
            this.btn_dokKaydet.Location = new System.Drawing.Point(33, 341);
            this.btn_dokKaydet.Name = "btn_dokKaydet";
            this.btn_dokKaydet.Size = new System.Drawing.Size(104, 34);
            this.btn_dokKaydet.TabIndex = 18;
            this.btn_dokKaydet.Text = "Kaydet";
            this.btn_dokKaydet.UseVisualStyleBackColor = true;
            this.btn_dokKaydet.Click += new System.EventHandler(this.btn_dokKaydet_Click);
            // 
            // cmb_dokKlinik
            // 
            this.cmb_dokKlinik.FormattingEnabled = true;
            this.cmb_dokKlinik.Items.AddRange(new object[] {
            "Dahiliye",
            "KBB",
            "Cildiye",
            "Ortapedi",
            "Nöroloji"});
            this.cmb_dokKlinik.Location = new System.Drawing.Point(137, 127);
            this.cmb_dokKlinik.Name = "cmb_dokKlinik";
            this.cmb_dokKlinik.Size = new System.Drawing.Size(195, 32);
            this.cmb_dokKlinik.TabIndex = 7;
            // 
            // txt_dokTel
            // 
            this.txt_dokTel.Location = new System.Drawing.Point(137, 93);
            this.txt_dokTel.Name = "txt_dokTel";
            this.txt_dokTel.Size = new System.Drawing.Size(195, 29);
            this.txt_dokTel.TabIndex = 6;
            // 
            // txt_dokSoyad
            // 
            this.txt_dokSoyad.Location = new System.Drawing.Point(137, 60);
            this.txt_dokSoyad.Name = "txt_dokSoyad";
            this.txt_dokSoyad.Size = new System.Drawing.Size(195, 29);
            this.txt_dokSoyad.TabIndex = 5;
            // 
            // txt_dokAd
            // 
            this.txt_dokAd.Location = new System.Drawing.Point(137, 27);
            this.txt_dokAd.Name = "txt_dokAd";
            this.txt_dokAd.Size = new System.Drawing.Size(195, 29);
            this.txt_dokAd.TabIndex = 4;
            // 
            // lbl_dokKlinik
            // 
            this.lbl_dokKlinik.AutoSize = true;
            this.lbl_dokKlinik.Location = new System.Drawing.Point(6, 133);
            this.lbl_dokKlinik.Name = "lbl_dokKlinik";
            this.lbl_dokKlinik.Size = new System.Drawing.Size(59, 24);
            this.lbl_dokKlinik.TabIndex = 3;
            this.lbl_dokKlinik.Text = "Klinik:";
            // 
            // lbl_dokTel
            // 
            this.lbl_dokTel.AutoSize = true;
            this.lbl_dokTel.Location = new System.Drawing.Point(6, 98);
            this.lbl_dokTel.Name = "lbl_dokTel";
            this.lbl_dokTel.Size = new System.Drawing.Size(79, 24);
            this.lbl_dokTel.TabIndex = 2;
            this.lbl_dokTel.Text = "Telefon:";
            // 
            // lbl_dokSoyad
            // 
            this.lbl_dokSoyad.AutoSize = true;
            this.lbl_dokSoyad.Location = new System.Drawing.Point(6, 63);
            this.lbl_dokSoyad.Name = "lbl_dokSoyad";
            this.lbl_dokSoyad.Size = new System.Drawing.Size(68, 24);
            this.lbl_dokSoyad.TabIndex = 1;
            this.lbl_dokSoyad.Text = "Soyad:";
            // 
            // lbl_dokAd
            // 
            this.lbl_dokAd.AutoSize = true;
            this.lbl_dokAd.Location = new System.Drawing.Point(6, 27);
            this.lbl_dokAd.Name = "lbl_dokAd";
            this.lbl_dokAd.Size = new System.Drawing.Size(39, 24);
            this.lbl_dokAd.TabIndex = 0;
            this.lbl_dokAd.Text = "Ad:";
            // 
            // gb_sekreter
            // 
            this.gb_sekreter.Controls.Add(this.btn_listSek);
            this.gb_sekreter.Controls.Add(this.btn_sekSil);
            this.gb_sekreter.Controls.Add(this.btn_sekTemizle);
            this.gb_sekreter.Controls.Add(this.btn_sekGuncelle);
            this.gb_sekreter.Controls.Add(this.btn_sekKaydet);
            this.gb_sekreter.Controls.Add(this.cmb_sekKlinik);
            this.gb_sekreter.Controls.Add(this.txt_sekTel);
            this.gb_sekreter.Controls.Add(this.txt_sekSoyad);
            this.gb_sekreter.Controls.Add(this.txt_sekAd);
            this.gb_sekreter.Controls.Add(this.lbl_sekKlinik);
            this.gb_sekreter.Controls.Add(this.lbl_sekTel);
            this.gb_sekreter.Controls.Add(this.lbl_sekSoyad);
            this.gb_sekreter.Controls.Add(this.lbl_sekAd);
            this.gb_sekreter.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gb_sekreter.Location = new System.Drawing.Point(950, 112);
            this.gb_sekreter.Name = "gb_sekreter";
            this.gb_sekreter.Size = new System.Drawing.Size(338, 453);
            this.gb_sekreter.TabIndex = 3;
            this.gb_sekreter.TabStop = false;
            // 
            // btn_listSek
            // 
            this.btn_listSek.Location = new System.Drawing.Point(105, 292);
            this.btn_listSek.Name = "btn_listSek";
            this.btn_listSek.Size = new System.Drawing.Size(104, 33);
            this.btn_listSek.TabIndex = 22;
            this.btn_listSek.Text = "Listele";
            this.btn_listSek.UseVisualStyleBackColor = true;
            this.btn_listSek.Click += new System.EventHandler(this.btn_listSek_Click);
            // 
            // btn_sekSil
            // 
            this.btn_sekSil.Location = new System.Drawing.Point(204, 401);
            this.btn_sekSil.Name = "btn_sekSil";
            this.btn_sekSil.Size = new System.Drawing.Size(104, 34);
            this.btn_sekSil.TabIndex = 21;
            this.btn_sekSil.Text = "Sil";
            this.btn_sekSil.UseVisualStyleBackColor = true;
            this.btn_sekSil.Click += new System.EventHandler(this.btn_sekSil_Click);
            // 
            // btn_sekTemizle
            // 
            this.btn_sekTemizle.Location = new System.Drawing.Point(38, 401);
            this.btn_sekTemizle.Name = "btn_sekTemizle";
            this.btn_sekTemizle.Size = new System.Drawing.Size(104, 34);
            this.btn_sekTemizle.TabIndex = 20;
            this.btn_sekTemizle.Text = "Temizle";
            this.btn_sekTemizle.UseVisualStyleBackColor = true;
            this.btn_sekTemizle.Click += new System.EventHandler(this.btn_sekTemizle_Click);
            // 
            // btn_sekGuncelle
            // 
            this.btn_sekGuncelle.Location = new System.Drawing.Point(204, 341);
            this.btn_sekGuncelle.Name = "btn_sekGuncelle";
            this.btn_sekGuncelle.Size = new System.Drawing.Size(104, 34);
            this.btn_sekGuncelle.TabIndex = 19;
            this.btn_sekGuncelle.Text = "Güncelle";
            this.btn_sekGuncelle.UseVisualStyleBackColor = true;
            this.btn_sekGuncelle.Click += new System.EventHandler(this.btn_sekGuncelle_Click);
            // 
            // btn_sekKaydet
            // 
            this.btn_sekKaydet.Location = new System.Drawing.Point(38, 341);
            this.btn_sekKaydet.Name = "btn_sekKaydet";
            this.btn_sekKaydet.Size = new System.Drawing.Size(104, 34);
            this.btn_sekKaydet.TabIndex = 18;
            this.btn_sekKaydet.Text = "Kaydet";
            this.btn_sekKaydet.UseVisualStyleBackColor = true;
            this.btn_sekKaydet.Click += new System.EventHandler(this.btn_sekKaydet_Click);
            // 
            // cmb_sekKlinik
            // 
            this.cmb_sekKlinik.FormattingEnabled = true;
            this.cmb_sekKlinik.Items.AddRange(new object[] {
            "Dahiliye",
            "KBB",
            "Cildiye",
            "Ortapedi",
            "Nöroloji"});
            this.cmb_sekKlinik.Location = new System.Drawing.Point(137, 124);
            this.cmb_sekKlinik.Name = "cmb_sekKlinik";
            this.cmb_sekKlinik.Size = new System.Drawing.Size(195, 32);
            this.cmb_sekKlinik.TabIndex = 15;
            // 
            // txt_sekTel
            // 
            this.txt_sekTel.Location = new System.Drawing.Point(137, 90);
            this.txt_sekTel.Name = "txt_sekTel";
            this.txt_sekTel.Size = new System.Drawing.Size(195, 29);
            this.txt_sekTel.TabIndex = 14;
            // 
            // txt_sekSoyad
            // 
            this.txt_sekSoyad.Location = new System.Drawing.Point(137, 57);
            this.txt_sekSoyad.Name = "txt_sekSoyad";
            this.txt_sekSoyad.Size = new System.Drawing.Size(195, 29);
            this.txt_sekSoyad.TabIndex = 13;
            // 
            // txt_sekAd
            // 
            this.txt_sekAd.Location = new System.Drawing.Point(137, 24);
            this.txt_sekAd.Name = "txt_sekAd";
            this.txt_sekAd.Size = new System.Drawing.Size(195, 29);
            this.txt_sekAd.TabIndex = 12;
            // 
            // lbl_sekKlinik
            // 
            this.lbl_sekKlinik.AutoSize = true;
            this.lbl_sekKlinik.Location = new System.Drawing.Point(6, 130);
            this.lbl_sekKlinik.Name = "lbl_sekKlinik";
            this.lbl_sekKlinik.Size = new System.Drawing.Size(59, 24);
            this.lbl_sekKlinik.TabIndex = 11;
            this.lbl_sekKlinik.Text = "Klinik:";
            // 
            // lbl_sekTel
            // 
            this.lbl_sekTel.AutoSize = true;
            this.lbl_sekTel.Location = new System.Drawing.Point(6, 95);
            this.lbl_sekTel.Name = "lbl_sekTel";
            this.lbl_sekTel.Size = new System.Drawing.Size(79, 24);
            this.lbl_sekTel.TabIndex = 10;
            this.lbl_sekTel.Text = "Telefon:";
            // 
            // lbl_sekSoyad
            // 
            this.lbl_sekSoyad.AutoSize = true;
            this.lbl_sekSoyad.Location = new System.Drawing.Point(6, 60);
            this.lbl_sekSoyad.Name = "lbl_sekSoyad";
            this.lbl_sekSoyad.Size = new System.Drawing.Size(68, 24);
            this.lbl_sekSoyad.TabIndex = 9;
            this.lbl_sekSoyad.Text = "Soyad:";
            // 
            // lbl_sekAd
            // 
            this.lbl_sekAd.AutoSize = true;
            this.lbl_sekAd.Location = new System.Drawing.Point(6, 24);
            this.lbl_sekAd.Name = "lbl_sekAd";
            this.lbl_sekAd.Size = new System.Drawing.Size(39, 24);
            this.lbl_sekAd.TabIndex = 8;
            this.lbl_sekAd.Text = "Ad:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(175, 84);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(123, 25);
            this.label10.TabIndex = 4;
            this.label10.Text = "HASTALAR";
            // 
            // lbl_doktor
            // 
            this.lbl_doktor.AutoSize = true;
            this.lbl_doktor.Location = new System.Drawing.Point(635, 84);
            this.lbl_doktor.Name = "lbl_doktor";
            this.lbl_doktor.Size = new System.Drawing.Size(142, 25);
            this.lbl_doktor.TabIndex = 5;
            this.lbl_doktor.Text = "DOKTORLAR";
            // 
            // lbl_sekreter
            // 
            this.lbl_sekreter.AutoSize = true;
            this.lbl_sekreter.Location = new System.Drawing.Point(1050, 84);
            this.lbl_sekreter.Name = "lbl_sekreter";
            this.lbl_sekreter.Size = new System.Drawing.Size(166, 25);
            this.lbl_sekreter.TabIndex = 6;
            this.lbl_sekreter.Text = "SEKRETERLER";
            // 
            // yonetici_ekrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1344, 835);
            this.Controls.Add(this.lbl_sekreter);
            this.Controls.Add(this.lbl_doktor);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.gb_sekreter);
            this.Controls.Add(this.gb_doktor);
            this.Controls.Add(this.gb_hasta);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "yonetici_ekrani";
            this.Text = "Yönetiici_Ekranı";
            this.Load += new System.EventHandler(this.Yönetici_ekrani_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gb_hasta.ResumeLayout(false);
            this.gb_hasta.PerformLayout();
            this.gb_doktor.ResumeLayout(false);
            this.gb_doktor.PerformLayout();
            this.gb_sekreter.ResumeLayout(false);
            this.gb_sekreter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gb_hasta;
        private System.Windows.Forms.GroupBox gb_doktor;
        private System.Windows.Forms.GroupBox gb_sekreter;
        private System.Windows.Forms.TextBox txt_sikayet;
        private System.Windows.Forms.TextBox txt_tel;
        private System.Windows.Forms.ComboBox cmb_cinsiyet;
        private System.Windows.Forms.TextBox txt_yas;
        private System.Windows.Forms.TextBox txt_soyad;
        private System.Windows.Forms.TextBox txt_ad;
        private System.Windows.Forms.TextBox txt_tc;
        private System.Windows.Forms.Label lbl_sikayet;
        private System.Windows.Forms.Label lbl_tel;
        private System.Windows.Forms.Label lbl_cinsiyet;
        private System.Windows.Forms.Label lbl_yas;
        private System.Windows.Forms.Label lbl_soyad;
        private System.Windows.Forms.Label lbl_ad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_guncelle;
        private System.Windows.Forms.Button btn_kaydet;
        private System.Windows.Forms.ComboBox cmb_dokKlinik;
        private System.Windows.Forms.TextBox txt_dokTel;
        private System.Windows.Forms.TextBox txt_dokSoyad;
        private System.Windows.Forms.TextBox txt_dokAd;
        private System.Windows.Forms.Label lbl_dokKlinik;
        private System.Windows.Forms.Label lbl_dokTel;
        private System.Windows.Forms.Label lbl_dokSoyad;
        private System.Windows.Forms.Label lbl_dokAd;
        private System.Windows.Forms.Button btn_dokSil;
        private System.Windows.Forms.Button btn_dokTemizle;
        private System.Windows.Forms.Button btn_dokGuncelle;
        private System.Windows.Forms.Button btn_dokKaydet;
        private System.Windows.Forms.Button btn_sekSil;
        private System.Windows.Forms.Button btn_sekTemizle;
        private System.Windows.Forms.Button btn_sekGuncelle;
        private System.Windows.Forms.Button btn_sekKaydet;
        private System.Windows.Forms.ComboBox cmb_sekKlinik;
        private System.Windows.Forms.TextBox txt_sekTel;
        private System.Windows.Forms.TextBox txt_sekSoyad;
        private System.Windows.Forms.TextBox txt_sekAd;
        private System.Windows.Forms.Label lbl_sekKlinik;
        private System.Windows.Forms.Label lbl_sekTel;
        private System.Windows.Forms.Label lbl_sekSoyad;
        private System.Windows.Forms.Label lbl_sekAd;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbl_doktor;
        private System.Windows.Forms.Label lbl_sekreter;
        private System.Windows.Forms.Button btn_list;
        private System.Windows.Forms.Button btn_listDok;
        private System.Windows.Forms.Button btn_listSek;
    }
}