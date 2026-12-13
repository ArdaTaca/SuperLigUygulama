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
namespace SuperLigUygulama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection("Data Source=DESKTOP-RNELQQI\\SQL2025;Initial Catalog=SuperLig;Integrated Security=True;TrustServerCertificate=True");
        void takımlarıGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * From TBLTAKIMLAR", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvTakimlar.DataSource = dt;
        }

        void fiksturGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "Select M.HAFTA, T1.AD as [Ev Sahibi], T2.AD as Deplasman, M.EVSAHIBIGOL, M.DEPLASMANGOL " +
                "From TBLMACLAR M " +
                "Join TBLTAKIMLAR T1 On M.EVSAHIBIID = T1.ID " +
                "Join TBLTAKIMLAR T2 On M.DEPLASMANID = T2.ID " +
                "Order By M.HAFTA", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvFikstur.DataSource = dt;
        }


        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtTakimAd.Text == "")
            {
                MessageBox.Show("Takım boş olamaz");
                return;

            }
            bgl.Open();
            SqlCommand komut = new SqlCommand("insert into TBLTAKIMLAR (AD) values (@p1)", bgl);
            komut.Parameters.AddWithValue("@p1", txtTakimAd.Text);
            komut.ExecuteNonQuery();
            bgl.Close();
            takımlarıGetir();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvTakimlar.CurrentRow.Cells[0].Value);
            bgl.Open();
            SqlCommand komut = new SqlCommand("Delete from TBLTAKIMLAR where ID=@p1", bgl);
            komut.Parameters.AddWithValue("@p1", id);
            komut.ExecuteNonQuery();
            bgl.Close();
            takımlarıGetir();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            takımlarıGetir();
            fiksturGetir();
        }

        private void btnFiksturOlustur_Click(object sender, EventArgs e)
        {
            List<int> takimlar = new List<int>();
            bgl.Open();
            SqlCommand komut = new SqlCommand("Select ID from TBLTAKIMLAR", bgl);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                takimlar.Add(Convert.ToInt32(dr[0]));
            }
            dr.Close();

            if (takimlar.Count < 2)

            {
                MessageBox.Show("En az 2 takım olmalıdır.");
                bgl.Close();
                return;
            }
            if (takimlar.Count % 2 == 1)
            {
                takimlar.Add(0);



            }
            // fiküstür temizle 

            SqlCommand temizle = new SqlCommand("Delete From TBLMACLAR", bgl);
            temizle.ExecuteNonQuery();

            // 4) Haftaları oluştur
            int n = takimlar.Count;
            for (int hafta = 1; hafta <= n - 1; hafta++)
            {
                for (int i = 0; i < n / 2; i++)
                {
                    int ev = takimlar[i];
                    int dep = takimlar[n - 1 - i];

                    // BAY ile eşleşen takım bu hafta oynamaz
                    if (ev == 0 || dep == 0)
                    {
                        continue;
                    }
                    SqlCommand ekle = new SqlCommand("Insert Into TBLMACLAR (HAFTA, EVSAHIBIID, DEPLASMANID) Values (@p1, @p2, @p3)", bgl);
                    ekle.Parameters.AddWithValue("@p1", hafta);
                    ekle.Parameters.AddWithValue("@p2", ev);
                    ekle.Parameters.AddWithValue("@p3", dep);
                    ekle.ExecuteNonQuery();
                } // iç for (maçlar) bitti

                // 5) Döndür: ilk takım sabit, sondaki takım 2. sıraya geçer
                int son = takimlar[n - 1];
                takimlar.RemoveAt(n - 1);
                takimlar.Insert(1, son);
            } // dış for (haftalar) bitti

            bgl.Close();
            fiksturGetir();
            MessageBox.Show("Fikstür oluşturuldu.");
        } // metot bitti

    }
            }
        