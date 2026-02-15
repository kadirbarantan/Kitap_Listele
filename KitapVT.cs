using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Kitap_Listele
{
    internal class KitapVT
    {
        SqlConnection baglanti=new SqlConnection(@"Data Source=DESKTOP-JKNOO9P\SQLEXPRESS;Initial Catalog=Kitap;Integrated Security=True;");

        public List<Kitap> Liste()
        {
            List<Kitap> ktp = new List<Kitap>();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from Kitap", baglanti);
            SqlDataReader reader = komut.ExecuteReader();
            while (reader.Read())
            {
                Kitap k = new Kitap();
                k.ID = Convert.ToInt32(reader[0].ToString());
                k.ADI = reader[1].ToString();
                k.YAZAR = reader[2].ToString();
                ktp.Add(k);
            }
            baglanti.Close();
            return ktp;
        }
        public void KitapEkle(Kitap kt)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into Kitap (adi,yazar) values (@p1,@p2)", baglanti);
            komut.Parameters.AddWithValue("@p1", kt.ADI);
            komut.Parameters.AddWithValue("@p2",kt.YAZAR);
            komut.ExecuteNonQuery();
            baglanti.Close() ;
            MessageBox.Show("Ekleme yapıldı.");
        }
    }
}
