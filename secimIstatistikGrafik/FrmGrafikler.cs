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


namespace secimIstatistikGrafik
{
    public partial class FrmGrafikler : Form
    {
        public FrmGrafikler()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-OD8JBL6\SQLEXPRESS;Initial Catalog=SU_Project;Integrated Security=True");

        //ilçe adlarını comcobox çekme

        private void FrmGrafikler_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT IlceAd from Tbl_Secim", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0]);
            }
            baglanti.Close();

            // grafige toplam sonuçları getirme

            baglanti.Open();
            SqlCommand komut1 = new SqlCommand("SELECT SUM(Aparti) ,SUM(Bparti) ,SUM(Cparti) ,SUM(Dparti) ,SUM(Eparti) from Tbl_Secim", baglanti);
            SqlDataReader dr2 = komut1.ExecuteReader();
            while( dr2.Read())
            {
                chart1.Series["Partiler"].Points.AddXY("A Parti", dr2[0]);
                chart1.Series["Partiler"].Points.AddXY("B Parti", dr2[1]);
                chart1.Series["Partiler"].Points.AddXY("C Parti", dr2[2]);
                chart1.Series["Partiler"].Points.AddXY("D Parti", dr2[3]);
                chart1.Series["Partiler"].Points.AddXY("E Parti", dr2[4]); 
            }
            baglanti.Close();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            int[] oylar = { int.Parse(lblA.Text), int.Parse(lblB.Text), int.Parse(lblC.Text), int.Parse(lblD.Text), int.Parse(lblE.Text) };
            string[] partiler = { "Parti A", "Parti B", "Parti C", "Parti D", "Parti E" };

            int maxIndex = 0;

            for (int i = 1; i < oylar.Length; i++)
            {
                if (oylar[i] > oylar[maxIndex])
                    maxIndex = i;
            }

            lbl.Text = partiler[maxIndex];


            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select * from Tbl_Secim where IlceAd=@P1", baglanti);
            komut2.Parameters.AddWithValue("@P1", comboBox1.Text);
            SqlDataReader dr = komut2.ExecuteReader();
            while (dr.Read())
            {
                progressBar1.Value = int.Parse(dr[2].ToString());
                progressBar2.Value = int.Parse(dr[3].ToString());
                progressBar3.Value = int.Parse(dr[4].ToString());
                progressBar4.Value = int.Parse(dr[5].ToString());
                progressBar5.Value = int.Parse(dr[6].ToString());

                lblA.Text = dr[2].ToString();
                lblB.Text = dr[3].ToString();
                lblC.Text = dr[4].ToString();
                lblD.Text = dr[5].ToString();
                lblE.Text = dr[6].ToString();
                
                

            }
            baglanti.Close();
        }
    }
}
