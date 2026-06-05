namespace Bioskop
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.cmbBrojMesta = new System.Windows.Forms.ComboBox();
            this.tbTrajanje = new System.Windows.Forms.TextBox();
            this.btnIzadji = new System.Windows.Forms.Button();
            this.btnIzvrsi = new System.Windows.Forms.Button();
            this.mtbDatum = new System.Windows.Forms.MaskedTextBox();
            this.tbCenaKarte = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbFilm = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbKK = new System.Windows.Forms.CheckBox();
            this.cbNacosi = new System.Windows.Forms.CheckBox();
            this.cbVK = new System.Windows.Forms.CheckBox();
            this.cbSK = new System.Windows.Forms.CheckBox();
            this.cbMK = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbNestea = new System.Windows.Forms.RadioButton();
            this.rbFanta = new System.Windows.Forms.RadioButton();
            this.rbKola = new System.Windows.Forms.RadioButton();
            this.tbReziser = new System.Windows.Forms.TextBox();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbImePrezime = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbBrojMesta
            // 
            this.cmbBrojMesta.FormattingEnabled = true;
            this.cmbBrojMesta.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cmbBrojMesta.Location = new System.Drawing.Point(251, 282);
            this.cmbBrojMesta.Name = "cmbBrojMesta";
            this.cmbBrojMesta.Size = new System.Drawing.Size(75, 21);
            this.cmbBrojMesta.TabIndex = 46;
            this.cmbBrojMesta.Validating += new System.ComponentModel.CancelEventHandler(this.cmbBrojMesta_Validating);
            // 
            // tbTrajanje
            // 
            this.tbTrajanje.Location = new System.Drawing.Point(226, 467);
            this.tbTrajanje.Name = "tbTrajanje";
            this.tbTrajanje.ReadOnly = true;
            this.tbTrajanje.Size = new System.Drawing.Size(100, 20);
            this.tbTrajanje.TabIndex = 45;
            // 
            // btnIzadji
            // 
            this.btnIzadji.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIzadji.Location = new System.Drawing.Point(641, 366);
            this.btnIzadji.Name = "btnIzadji";
            this.btnIzadji.Size = new System.Drawing.Size(107, 52);
            this.btnIzadji.TabIndex = 44;
            this.btnIzadji.Text = "Izadji";
            this.btnIzadji.UseVisualStyleBackColor = true;
            this.btnIzadji.Click += new System.EventHandler(this.btnIzadji_Click);
            // 
            // btnIzvrsi
            // 
            this.btnIzvrsi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIzvrsi.Location = new System.Drawing.Point(447, 320);
            this.btnIzvrsi.Name = "btnIzvrsi";
            this.btnIzvrsi.Size = new System.Drawing.Size(107, 46);
            this.btnIzvrsi.TabIndex = 43;
            this.btnIzvrsi.Text = "Izvrši";
            this.btnIzvrsi.UseVisualStyleBackColor = true;
            this.btnIzvrsi.Click += new System.EventHandler(this.btnIzvrsi_Click);
            // 
            // mtbDatum
            // 
            this.mtbDatum.Location = new System.Drawing.Point(226, 224);
            this.mtbDatum.Mask = "00/00/0000";
            this.mtbDatum.Name = "mtbDatum";
            this.mtbDatum.Size = new System.Drawing.Size(100, 20);
            this.mtbDatum.TabIndex = 42;
            this.mtbDatum.ValidatingType = typeof(System.DateTime);
            this.mtbDatum.TypeValidationCompleted += new System.Windows.Forms.TypeValidationEventHandler(this.mtbDatum_TypeValidationCompleted);
            // 
            // tbCenaKarte
            // 
            this.tbCenaKarte.Location = new System.Drawing.Point(226, 348);
            this.tbCenaKarte.Name = "tbCenaKarte";
            this.tbCenaKarte.ReadOnly = true;
            this.tbCenaKarte.Size = new System.Drawing.Size(100, 20);
            this.tbCenaKarte.TabIndex = 41;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(75, 465);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 20);
            this.label6.TabIndex = 38;
            this.label6.Text = "Trajanje:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(75, 409);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 20);
            this.label5.TabIndex = 37;
            this.label5.Text = "Režiser:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(73, 346);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 20);
            this.label4.TabIndex = 36;
            this.label4.Text = "Cena karte:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(73, 283);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 20);
            this.label3.TabIndex = 35;
            this.label3.Text = "Broj mesta:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(75, 222);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 34;
            this.label2.Text = "Datum:";
            // 
            // cmbFilm
            // 
            this.cmbFilm.FormattingEnabled = true;
            this.cmbFilm.Items.AddRange(new object[] {
            "Mortal Kombat",
            "Čovek koji je prodao svoju kožu",
            "Duša",
            "Godzila protiv konga",
            "Niko"});
            this.cmbFilm.Location = new System.Drawing.Point(175, 157);
            this.cmbFilm.Name = "cmbFilm";
            this.cmbFilm.Size = new System.Drawing.Size(151, 21);
            this.cmbFilm.TabIndex = 33;
            this.cmbFilm.Validating += new System.ComponentModel.CancelEventHandler(this.cmbFilm_Validating);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(75, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 20);
            this.label1.TabIndex = 32;
            this.label1.Text = "Film:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbKK);
            this.groupBox1.Controls.Add(this.cbNacosi);
            this.groupBox1.Controls.Add(this.cbVK);
            this.groupBox1.Controls.Add(this.cbSK);
            this.groupBox1.Controls.Add(this.cbMK);
            this.groupBox1.Location = new System.Drawing.Point(401, 69);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(173, 193);
            this.groupBox1.TabIndex = 47;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hrana:";
            // 
            // cbKK
            // 
            this.cbKK.AutoSize = true;
            this.cbKK.Location = new System.Drawing.Point(6, 153);
            this.cbKK.Name = "cbKK";
            this.cbKK.Size = new System.Drawing.Size(57, 17);
            this.cbKK.TabIndex = 4;
            this.cbKK.Text = "Kit Ket";
            this.cbKK.UseVisualStyleBackColor = true;
            // 
            // cbNacosi
            // 
            this.cbNacosi.AutoSize = true;
            this.cbNacosi.Location = new System.Drawing.Point(6, 120);
            this.cbNacosi.Name = "cbNacosi";
            this.cbNacosi.Size = new System.Drawing.Size(59, 17);
            this.cbNacosi.TabIndex = 3;
            this.cbNacosi.Text = "Naćosi";
            this.cbNacosi.UseVisualStyleBackColor = true;
            // 
            // cbVK
            // 
            this.cbVK.AutoSize = true;
            this.cbVK.Location = new System.Drawing.Point(6, 88);
            this.cbVK.Name = "cbVK";
            this.cbVK.Size = new System.Drawing.Size(90, 17);
            this.cbVK.TabIndex = 2;
            this.cbVK.Text = "Velike kokice";
            this.cbVK.UseVisualStyleBackColor = true;
            // 
            // cbSK
            // 
            this.cbSK.AutoSize = true;
            this.cbSK.Location = new System.Drawing.Point(6, 56);
            this.cbSK.Name = "cbSK";
            this.cbSK.Size = new System.Drawing.Size(97, 17);
            this.cbSK.TabIndex = 1;
            this.cbSK.Text = "Srednje kokice";
            this.cbSK.UseVisualStyleBackColor = true;
            // 
            // cbMK
            // 
            this.cbMK.AutoSize = true;
            this.cbMK.Location = new System.Drawing.Point(6, 28);
            this.cbMK.Name = "cbMK";
            this.cbMK.Size = new System.Drawing.Size(84, 17);
            this.cbMK.TabIndex = 0;
            this.cbMK.Text = "Male kokice";
            this.cbMK.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbNestea);
            this.groupBox2.Controls.Add(this.rbFanta);
            this.groupBox2.Controls.Add(this.rbKola);
            this.groupBox2.Location = new System.Drawing.Point(620, 85);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(170, 181);
            this.groupBox2.TabIndex = 48;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Piće";
            // 
            // rbNestea
            // 
            this.rbNestea.AutoSize = true;
            this.rbNestea.Location = new System.Drawing.Point(6, 93);
            this.rbNestea.Name = "rbNestea";
            this.rbNestea.Size = new System.Drawing.Size(59, 17);
            this.rbNestea.TabIndex = 2;
            this.rbNestea.TabStop = true;
            this.rbNestea.Text = "Nestea";
            this.rbNestea.UseVisualStyleBackColor = true;
            // 
            // rbFanta
            // 
            this.rbFanta.AutoSize = true;
            this.rbFanta.Location = new System.Drawing.Point(7, 61);
            this.rbFanta.Name = "rbFanta";
            this.rbFanta.Size = new System.Drawing.Size(52, 17);
            this.rbFanta.TabIndex = 1;
            this.rbFanta.TabStop = true;
            this.rbFanta.Text = "Fanta";
            this.rbFanta.UseVisualStyleBackColor = true;
            // 
            // rbKola
            // 
            this.rbKola.AutoSize = true;
            this.rbKola.Location = new System.Drawing.Point(7, 28);
            this.rbKola.Name = "rbKola";
            this.rbKola.Size = new System.Drawing.Size(74, 17);
            this.rbKola.TabIndex = 0;
            this.rbKola.TabStop = true;
            this.rbKola.Text = "Koka Kola";
            this.rbKola.UseVisualStyleBackColor = true;
            // 
            // tbReziser
            // 
            this.tbReziser.Location = new System.Drawing.Point(226, 411);
            this.tbReziser.Name = "tbReziser";
            this.tbReziser.ReadOnly = true;
            this.tbReziser.Size = new System.Drawing.Size(100, 20);
            this.tbReziser.TabIndex = 49;
            // 
            // btnObrisi
            // 
            this.btnObrisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObrisi.Location = new System.Drawing.Point(447, 419);
            this.btnObrisi.Name = "btnObrisi";
            this.btnObrisi.Size = new System.Drawing.Size(107, 46);
            this.btnObrisi.TabIndex = 50;
            this.btnObrisi.Text = "Obriši";
            this.btnObrisi.UseVisualStyleBackColor = true;
            this.btnObrisi.Click += new System.EventHandler(this.btnObrisi_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(191, 23);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(201, 31);
            this.label7.TabIndex = 51;
            this.label7.Text = "Bioskop Boris ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(88, 518);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(249, 20);
            this.label8.TabIndex = 52;
            this.label8.Text = "Danila Medakovića 22, Zemun";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(433, 518);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(242, 20);
            this.label9.TabIndex = 53;
            this.label9.Text = "Kontakt telefon: 0621019468";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(75, 97);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(121, 20);
            this.label10.TabIndex = 54;
            this.label10.Text = "Ime i prezime:";
            // 
            // tbImePrezime
            // 
            this.tbImePrezime.Location = new System.Drawing.Point(226, 99);
            this.tbImePrezime.Name = "tbImePrezime";
            this.tbImePrezime.Size = new System.Drawing.Size(100, 20);
            this.tbImePrezime.TabIndex = 55;
            this.tbImePrezime.Validating += new System.ComponentModel.CancelEventHandler(this.tbImePrezime_Validating);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Bioskop.Properties.Resources.unnamed;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(819, 562);
            this.Controls.Add(this.tbImePrezime);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnObrisi);
            this.Controls.Add(this.tbReziser);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmbBrojMesta);
            this.Controls.Add(this.tbTrajanje);
            this.Controls.Add(this.btnIzadji);
            this.Controls.Add(this.btnIzvrsi);
            this.Controls.Add(this.mtbDatum);
            this.Controls.Add(this.tbCenaKarte);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbFilm);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Rezervacija1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbBrojMesta;
        private System.Windows.Forms.TextBox tbTrajanje;
        private System.Windows.Forms.Button btnIzadji;
        private System.Windows.Forms.Button btnIzvrsi;
        private System.Windows.Forms.MaskedTextBox mtbDatum;
        private System.Windows.Forms.TextBox tbCenaKarte;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbFilm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tbReziser;
        private System.Windows.Forms.CheckBox cbKK;
        private System.Windows.Forms.CheckBox cbNacosi;
        private System.Windows.Forms.CheckBox cbVK;
        private System.Windows.Forms.CheckBox cbSK;
        private System.Windows.Forms.CheckBox cbMK;
        private System.Windows.Forms.RadioButton rbNestea;
        private System.Windows.Forms.RadioButton rbFanta;
        private System.Windows.Forms.RadioButton rbKola;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbImePrezime;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

