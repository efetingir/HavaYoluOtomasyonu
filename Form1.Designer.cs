namespace HavaYoluOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            comboBox3 = new ComboBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox5 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            btnKaydet = new Button();
            dataGridView1 = new DataGridView();
            cmbSaat = new ComboBox();
            maskedTextBox1 = new MaskedTextBox();
            maskedTextBox2 = new MaskedTextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panel1 = new Panel();
            lblBiletFiyat = new Label();
            lblBiletZaman = new Label();
            lblBiletRota = new Label();
            lblBiletAdSoyad = new Label();
            panelKoltuklar = new FlowLayoutPanel();
            txtKoltukNo = new TextBox();
            label12 = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label11 = new Label();
            label5 = new Label();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // comboBox3
            // 
            comboBox3.BackColor = SystemColors.Info;
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(165, 65);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(151, 28);
            comboBox3.TabIndex = 0;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.Info;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(165, 129);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.BackColor = SystemColors.Info;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(165, 196);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 2;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // textBox5
            // 
            textBox5.Enabled = false;
            textBox5.ForeColor = Color.YellowGreen;
            textBox5.Location = new Point(165, 260);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(146, 384);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(101, 56);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 10;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(101, 114);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 11;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 56);
            label6.Name = "label6";
            label6.Size = new Size(35, 20);
            label6.TabIndex = 14;
            label6.Text = "Ad :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 117);
            label7.Name = "label7";
            label7.Size = new Size(57, 20);
            label7.TabIndex = 15;
            label7.Text = "Soyad :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(507, 227);
            label8.Name = "label8";
            label8.Size = new Size(0, 20);
            label8.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 253);
            label9.Name = "label9";
            label9.Size = new Size(89, 20);
            label9.TabIndex = 17;
            label9.Text = "Telefon No :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(25, 186);
            label10.Name = "label10";
            label10.Size = new Size(32, 20);
            label10.TabIndex = 18;
            label10.Text = "TC :";
            label10.Click += label10_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = SystemColors.GradientActiveCaption;
            btnKaydet.Location = new Point(869, 728);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(137, 61);
            btnKaydet.TabIndex = 19;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(28, 963);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(255, 80);
            dataGridView1.TabIndex = 20;
            // 
            // cmbSaat
            // 
            cmbSaat.BackColor = SystemColors.Info;
            cmbSaat.FormattingEnabled = true;
            cmbSaat.Location = new Point(165, 323);
            cmbSaat.Name = "cmbSaat";
            cmbSaat.Size = new Size(151, 28);
            cmbSaat.TabIndex = 23;
            cmbSaat.SelectedIndexChanged += cmbSaat_SelectedIndexChanged;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(101, 179);
            maskedTextBox1.Mask = "00000000000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(125, 27);
            maskedTextBox1.TabIndex = 24;
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Location = new Point(114, 250);
            maskedTextBox2.Mask = "(999) 000-0000";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(125, 27);
            maskedTextBox2.TabIndex = 25;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // panel1
            // 
            panel1.Controls.Add(lblBiletFiyat);
            panel1.Controls.Add(lblBiletZaman);
            panel1.Controls.Add(lblBiletRota);
            panel1.Controls.Add(lblBiletAdSoyad);
            panel1.ForeColor = Color.Red;
            panel1.Location = new Point(852, 37);
            panel1.Name = "panel1";
            panel1.Size = new Size(403, 178);
            panel1.TabIndex = 27;
            panel1.Paint += panel1_Paint;
            // 
            // lblBiletFiyat
            // 
            lblBiletFiyat.AutoSize = true;
            lblBiletFiyat.Location = new Point(17, 112);
            lblBiletFiyat.Name = "lblBiletFiyat";
            lblBiletFiyat.Size = new Size(47, 20);
            lblBiletFiyat.TabIndex = 3;
            lblBiletFiyat.Text = "Fiyat :";
            // 
            // lblBiletZaman
            // 
            lblBiletZaman.AutoSize = true;
            lblBiletZaman.Location = new Point(17, 78);
            lblBiletZaman.Name = "lblBiletZaman";
            lblBiletZaman.Size = new Size(99, 20);
            lblBiletZaman.TabIndex = 2;
            lblBiletZaman.Text = "Tarih ve Saat :";
            // 
            // lblBiletRota
            // 
            lblBiletRota.AutoSize = true;
            lblBiletRota.Location = new Point(17, 47);
            lblBiletRota.Name = "lblBiletRota";
            lblBiletRota.Size = new Size(91, 20);
            lblBiletRota.TabIndex = 1;
            lblBiletRota.Text = "Kalkış/Varış :";
            // 
            // lblBiletAdSoyad
            // 
            lblBiletAdSoyad.AutoSize = true;
            lblBiletAdSoyad.Location = new Point(17, 11);
            lblBiletAdSoyad.Name = "lblBiletAdSoyad";
            lblBiletAdSoyad.Size = new Size(82, 20);
            lblBiletAdSoyad.TabIndex = 0;
            lblBiletAdSoyad.Text = "Yolcu İsmi :";
            // 
            // panelKoltuklar
            // 
            panelKoltuklar.AutoScroll = true;
            panelKoltuklar.Location = new Point(827, 244);
            panelKoltuklar.Name = "panelKoltuklar";
            panelKoltuklar.Size = new Size(428, 350);
            panelKoltuklar.TabIndex = 28;
            // 
            // txtKoltukNo
            // 
            txtKoltukNo.Location = new Point(985, 637);
            txtKoltukNo.Name = "txtKoltukNo";
            txtKoltukNo.Size = new Size(125, 27);
            txtKoltukNo.TabIndex = 29;
            txtKoltukNo.TextChanged += txtKoltukNo_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(827, 637);
            label12.Name = "label12";
            label12.Size = new Size(125, 20);
            label12.TabIndex = 30;
            label12.Text = "Koltuk Numarası :";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(comboBox3);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cmbSaat);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Location = new Point(12, 22);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(426, 438);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            groupBox1.Text = "Uçuş Bilgileri";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 65);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 3;
            label1.Text = "Uçak Modeli :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 131);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 4;
            label2.Text = "Kalkış Yeri :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 199);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 5;
            label3.Text = "Varış Yeri :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 267);
            label4.Name = "label4";
            label4.Size = new Size(47, 20);
            label4.TabIndex = 7;
            label4.Text = "Fiyat :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(24, 326);
            label11.Name = "label11";
            label11.Size = new Size(45, 20);
            label11.TabIndex = 22;
            label11.Text = "Saat :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 389);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 9;
            label5.Text = "Tarih :";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Control;
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(maskedTextBox1);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(maskedTextBox2);
            groupBox2.Location = new Point(444, 22);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(356, 438);
            groupBox2.TabIndex = 32;
            groupBox2.TabStop = false;
            groupBox2.Text = "Yolcu Bilgileri";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 487);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(614, 242);
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1316, 1055);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label12);
            Controls.Add(txtKoltukNo);
            Controls.Add(panelKoltuklar);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(btnKaydet);
            Controls.Add(label8);
            Name = "Form1";
            Text = "Havayolu Otomasyon Sistemi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox5;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button btnKaydet;
        private DataGridView dataGridView1;
        private ComboBox cmbSaat;
        private MaskedTextBox maskedTextBox1;
        private MaskedTextBox maskedTextBox2;
        private ContextMenuStrip contextMenuStrip1;
        private Panel panel1;
        private Label lblBiletFiyat;
        private Label lblBiletZaman;
        private Label lblBiletRota;
        private Label lblBiletAdSoyad;
        private FlowLayoutPanel panelKoltuklar;
        private TextBox txtKoltukNo;
        private Label label12;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label11;
        private GroupBox groupBox2;
        private PictureBox pictureBox1;
    }
}
