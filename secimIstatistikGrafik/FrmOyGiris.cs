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
    public partial class FrmOyGiris : Form
    {
        public FrmOyGiris()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-OD8JBL6\SQLEXPRESS;Initial Catalog=SU_Project;Integrated Security=True");
        private void FrmOyGiris_Load(object sender, EventArgs e)
        {

        }

        private void btnOyGrs_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Tbl_Secim (IlceAd,Aparti,Bparti,Cparti,Dparti,Eparti) VALUES (@P1,@P2,@P3,@P4,@P5,@P6)", baglanti);
            komut.Parameters.AddWithValue("@P1", txtIlce.Text);
            komut.Parameters.AddWithValue("@P2", txtAparti.Text);
            komut.Parameters.AddWithValue("@P3", txtBparti.Text);
            komut.Parameters.AddWithValue("@P4", txtCparti.Text);
            komut.Parameters.AddWithValue("@P5", txtDparti.Text);
            komut.Parameters.AddWithValue("@P6", txtEparti.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Oy Girişi Gerçekleşti");


        }

        private void btnGrafik_Click(object sender, EventArgs e)
        {
            FrmGrafikler frmgrafik = new FrmGrafikler();
            frmgrafik.Show();
        }
    }
}
