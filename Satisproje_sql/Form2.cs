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

namespace Satisproje_sql
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=SATIS_proje;Integrated Security=True");

        // Satışları tabloya doldurur
        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("Execute Projee", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Listele();

            //ürünleri çekme ("Ürün" yazısının yanındaki kutu: comboBox2)
            SqlCommand komut = new SqlCommand("Select * from URUNLER", bgl);
            SqlDataAdapter da1 = new SqlDataAdapter(komut);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            comboBox2.DisplayMember = "AD";
            comboBox2.ValueMember = "ID";
            comboBox2.DataSource = dt1;

            //müşterileri çekme ("Müşteriler" yazısının yanındaki kutu: comboBox1)
            SqlCommand komut2 = new SqlCommand("Select * from MUSTERİLER", bgl);
            SqlDataAdapter da2 = new SqlDataAdapter(komut2);
            DataTable dt2 = new DataTable();
            da2.Fill(dt2);
            comboBox1.DisplayMember = "ADSOYAD";
            comboBox1.ValueMember = "ID";
            comboBox1.DataSource = dt2;

            //firmaları çekme ("Firma" yazısının yanındaki kutu: comboBox3)
            SqlCommand komut3 = new SqlCommand("Select * from FIRMALAR", bgl);
            SqlDataAdapter da3 = new SqlDataAdapter(komut3);
            DataTable dt3 = new DataTable();
            da3.Fill(dt3);
            comboBox3.DisplayMember = "AD";
            comboBox3.ValueMember = "ID";
            comboBox3.DataSource = dt3;

            textBox1.Text = "1";   // adet varsayılan olarak 1
        }

        // Ürün seçilince fiyatı otomatik getir
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem is DataRowView urun)
                textBox2.Text = urun["SATISFIYAT"].ToString();
        }

        // KAYDET
        private void button1_Click(object sender, EventArgs e)
        {
            // Adet kontrolü: sayı mı, 0'dan büyük mü?
            if (!int.TryParse(textBox1.Text, out int adet) || adet < 1)
            {
                MessageBox.Show("Adet 1 veya daha büyük bir sayı olmalı.");
                return;
            }

            // Stok kontrolü
            DataRowView urun = (DataRowView)comboBox2.SelectedItem;
            int stok = Convert.ToInt32(urun["STOK"]);
            if (adet > stok)
            {
                MessageBox.Show("Stokta yeterli ürün yok! Stok: " + stok);
                return;
            }

            bgl.Open();
            SqlCommand komut = new SqlCommand(
                "INSERT INTO HAREKETLER (URUN, MUSTERI, FIRMA, ADET, FİYAT) VALUES (@urun, @musteri, @firma, @adet, @fiyat); " +
                "UPDATE URUNLER SET STOK = STOK - @adet WHERE ID = @urun", bgl);
            komut.Parameters.AddWithValue("@urun", comboBox2.SelectedValue);
            komut.Parameters.AddWithValue("@musteri", comboBox1.SelectedValue);
            komut.Parameters.AddWithValue("@firma", comboBox3.SelectedValue);
            komut.Parameters.AddWithValue("@adet", adet);
            komut.Parameters.AddWithValue("@fiyat", textBox2.Text);
            komut.ExecuteNonQuery();
            bgl.Close();

            urun["STOK"] = stok - adet;   // ekrandaki stok bilgisini de güncelle
            int toplam = adet * Convert.ToInt32(textBox2.Text);
            MessageBox.Show("Satış kaydedildi.\nToplam: " + toplam + " TL");
            Listele();
        }
    }
}
