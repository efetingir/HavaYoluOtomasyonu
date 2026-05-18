using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; 

namespace HavaYoluOtomasyonu
{
    public partial class Form1 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=EFETýNGýR\SQLEXPRESS;Initial Catalog=HavayoluuDB;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }
        private void BiletOnizlemeGuncelle()
        {
            lblBiletAdSoyad.Text = textBox1.Text.ToUpper() + " " + textBox2.Text.ToUpper();
            lblBiletRota.Text = comboBox1.Text + " >>> " + comboBox2.Text;
            lblBiletZaman.Text = dateTimePicker1.Value.ToShortDateString() + " | " + cmbSaat.Text;
            lblBiletFiyat.Text = textBox5.Text + " TL";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komutSehir = new SqlCommand("SELECT SehirAdi FROM Tbl_Sehirler", baglanti);
                SqlDataReader drSehir = komutSehir.ExecuteReader();
                while (drSehir.Read())
                {
                    comboBox1.Items.Add(drSehir["SehirAdi"].ToString()); 
                    comboBox2.Items.Add(drSehir["SehirAdi"].ToString()); 
                }
                drSehir.Close(); 
                SqlCommand komutUcak = new SqlCommand("SELECT ModelAdi FROM Tbl_Ucaklar", baglanti);
                SqlDataReader drUcak = komutUcak.ExecuteReader();
                while (drUcak.Read())
                {
                    comboBox3.Items.Add(drUcak["ModelAdi"].ToString()); 
                }
                drUcak.Close();

                baglanti.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler çekilirken hata oluþtu: " + ex.Message);
            }
            KoltuklariOlustur(150);
        }
        void KoltuklariOlustur(int toplamKoltukSayisi)
        {
            panelKoltuklar.Controls.Clear();
            panelKoltuklar.Padding = new Padding(10);

            for (int i = 1; i <= toplamKoltukSayisi; i++)
            {
                Button btn = new Button();
                btn.Text = i.ToString();
                btn.Size = new Size(50, 40);
                btn.BackColor = Color.LightGray;
                btn.Margin = new Padding(2);
                btn.Click += Koltuk_Click;

                panelKoltuklar.Controls.Add(btn);
                if (i % 3 == 0 && i % 6 != 0)
                {
                    Label koridor = new Label();
                    koridor.Width = 35;
                    koridor.Height = 40;
                    panelKoltuklar.Controls.Add(koridor);
                }
            }
        }
        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button secilenButon = (Button)sender;
            foreach (Control c in panelKoltuklar.Controls)
            {
                if (c is Button && c.BackColor == Color.Green)
                    c.BackColor = Color.LightGray;
            }
            secilenButon.BackColor = Color.Green;
            txtKoltukNo.Text = secilenButon.Text;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komutYolcu = new SqlCommand("INSERT INTO Tbl_Yolcular (YolcuID, Ad, Soyad, TC, Telefon) VALUES (@pID, @p1, @p2, @p3, @p4)", baglanti);
                komutYolcu.Parameters.AddWithValue("@pID", maskedTextBox1.Text);
                komutYolcu.Parameters.AddWithValue("@p1", textBox1.Text);  
                komutYolcu.Parameters.AddWithValue("@p2", textBox2.Text);  
                komutYolcu.Parameters.AddWithValue("@p3", maskedTextBox1.Text);  
                komutYolcu.Parameters.AddWithValue("@p4", maskedTextBox2.Text);  
                komutYolcu.ExecuteNonQuery();
                SqlCommand komutSefer = new SqlCommand("INSERT INTO Tbl_Seferler (UcakID, KalkisSehirID, VarisSehirID, Tarih, Saat, Fiyat) VALUES (@s1, @s2, @s3, @s4, @s5, @s6)", baglanti);

                komutSefer.Parameters.AddWithValue("@s1", comboBox3.SelectedIndex + 1); 
                komutSefer.Parameters.AddWithValue("@s2", comboBox1.SelectedIndex + 1); 
                komutSefer.Parameters.AddWithValue("@s3", comboBox2.SelectedIndex + 1); 
                komutSefer.Parameters.AddWithValue("@s4", dateTimePicker1.Value.ToString("yyyy-MM-dd")); 
                komutSefer.Parameters.AddWithValue("@s5", cmbSaat.SelectedItem.ToString()); 
                komutSefer.Parameters.AddWithValue("@s6", textBox5.Text); 

                komutSefer.ExecuteNonQuery();
                SqlCommand komutBilet = new SqlCommand("INSERT INTO Tbl_Biletler (SeferID, YolcuID, KoltukNo) VALUES (@b1, @b2, @b3)", baglanti);
                komutBilet.Parameters.AddWithValue("@b1", comboBox1.SelectedIndex + 1);
                komutBilet.Parameters.AddWithValue("@b2", maskedTextBox1.Text);
                komutBilet.Parameters.AddWithValue("@b3", txtKoltukNo.Text);
                komutBilet.ExecuteNonQuery();
                baglanti.Close();
                Listele();
                Temizle(); 
                MessageBox.Show("Bilet Kaydý Baþarýyla Veri Tabanýna Ýþlendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme sýrasýnda bir hata oluþtu: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiyatHesapla();
            BiletOnizlemeGuncelle();
        }
        private void FiyatHesapla()
        {
            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1) return;

            string kalkis = comboBox1.Text.Trim();
            string varis = comboBox2.Text.Trim();

            if (kalkis == varis)
            {
                textBox5.Text = "0";
                return;
            }

            int biletFiyati = 1000; 
            if ((kalkis == "Ýstanbul" && (varis == "Van" || varis == "Mardin" || varis == "Diyarbakýr" || varis == "Erzurum")) ||
                (varis == "Ýstanbul" && (kalkis == "Van" || kalkis == "Mardin" || kalkis == "Diyarbakýr" || kalkis == "Erzurum")))
            {
                biletFiyati = 3500;
            }
            else if ((kalkis == "Ýstanbul" && (varis == "Antalya" || varis == "Trabzon" || varis == "Gaziantep")) ||
                     (kalkis == "Ýzmir" && (varis == "Samsun" || varis == "Trabzon" || varis == "Erzurum")))
            {
                biletFiyati = 2800;
            }
            else if ((kalkis == "Ýstanbul" && varis == "Ankara") || (kalkis == "Ankara" && varis == "Ýzmir") || (kalkis == "Ýstanbul" && varis == "Ýzmir"))
            {
                biletFiyati = 1850;
            }
            else if ((kalkis == "Amasya" && (varis == "Tokat" || varis == "Samsun" || varis == "Giresun")) ||
                     (kalkis == "Samsun" && (varis == "Ordu" || varis == "Tokat" || varis == "Amasya")))
            {
                biletFiyati = 950;
            }
            else
            {
                biletFiyati = 1450;
            }
            textBox5.Text = biletFiyati.ToString();
        }
        private void Listele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Tbl_Seferler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste güncellenirken hata: " + ex.Message);
            }
        }
        private void Temizle()
        {
            textBox1.Clear(); 
            textBox2.Clear(); 
            maskedTextBox1.Clear(); 
            maskedTextBox2.Clear(); 
            textBox5.Text = "0"; 
            comboBox1.SelectedIndex = -1; 
            comboBox2.SelectedIndex = -1; 
            comboBox3.SelectedIndex = -1; 
            dateTimePicker1.Value = DateTime.Now;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiyatHesapla();
            BiletOnizlemeGuncelle();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                cmbSaat.Items.Clear(); 
                if (comboBox3.SelectedIndex != -1)
                {
                    int index = comboBox3.SelectedIndex;

                    for (int i = 0; i < 5; i++)
                    {
                        int saat = (8 + index + (i * 3)) % 24;
                        int dakika = (index * 5 + i * 10) % 60;

                        cmbSaat.Items.Add(saat.ToString("00") + ":" + dakika.ToString("00"));
                    }

                    cmbSaat.SelectedIndex = 0;
                }

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            BiletOnizlemeGuncelle();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            BiletOnizlemeGuncelle();
        }

        private void cmbSaat_SelectedIndexChanged(object sender, EventArgs e)
        {
            BiletOnizlemeGuncelle();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtKoltukNo_TextChanged(object sender, EventArgs e)
        {

        }
        
    }
}