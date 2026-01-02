using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;                    //sql kütüphanesi
using static FİNAL_PROJESİ.Form1;

namespace FİNAL_PROJESİ
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;     //formu ekranın ortasında açar.
            lbldurum.Text = "Renk Seçip Oyunu Başlat.";


            //sqlden en yüksek puana sahip ilk 5 kullanıcıyı puan tablosuna yazdırır.
            using (SqlConnection connection = new SqlConnection(connectionString))  //veritabanı bağlantısı
            {
                connection.Open();   //bağlantıyı açar

                string query = @"
        SELECT TOP 5                  
               k.username,
               p.puan
        FROM puanlar p
        INNER JOIN kullanicilar k ON p.kullanici_id = k.id
        ORDER BY p.puan DESC";

                // ilk 5 kayıtı alır 
                // ınner joinle kullanıcı adı ile puanı eşleştirir.
                //order by p.puan desc ile yüksekten düşüğe sıralar

               //altta ise veritabanındaki puan tablosundan kullanıcı adlarını ve paunlarını
               //okuyup puan tablosuna ekler.
                using (SqlCommand command = new SqlCommand(query, connection)) //sql çalışştıracak komut
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())    //satır satır okur
                    {
                        string username = reader["username"].ToString();
                        int puan = Convert.ToInt32(reader["puan"]);

                        lbxpuantablosu.Items.Add($"{username} - {puan} puan");
                        
                    }
                }
            }
                 

            // kullanıcının toplam puanını gösteren kod.
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT puan FROM puanlar WHERE kullanici_id = @kullanici_id"; // sqlden puanı alan kod

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@kullanici_id", UserSession.KullaniciID);

                    object result = command.ExecuteScalar();

                    if (result != null)           //puanı ekrana yazdıran kod
                    {
                        int puan1 = Convert.ToInt32(result);
                        lblTopPuan.Text = $"Puanın: {puan1}";
                    }
                    else                    
                    {
                        lblTopPuan.Text = "Puan bulunamadı";
                    }
                }
            }
        }
        string connectionString = @"Data Source=DESKTOP-M08AQQE;Initial Catalog=FinalProje;Integrated Security=True";

        int[] gizliSayi;                     //tanımlamalar
        int kalanHak;
        int puan;
        int puanDusme;
        bool isStarted = false;
        int bull;
        int cow;
        int basamak = 0;

        

        //sayı üretme fonksiyonu
        int[] SayiUret(int basamak)                        // basamak sayısı alınır ve rakam dizisi oluşturur.                 
        {
            Random rnd = new Random();                      // rastgele rakam oluşturur.
            int[] sayi = new int[basamak];                 // basamak sayısı kadar rakamla dizi oluşturur.

            for (int i = 0; i < basamak; i++)             // her basamak için rakam üretir.
            {
                int rakam;                                
                //kontrollü rakam üretme do while ile
                do
                {
                    rakam = rnd.Next(0, 10);       
                }
                while ((i == 0 && rakam == 0) || sayi.Contains(rakam));       
                     // başta sıfır olmayacak  ||   tekrar eden rakam olmayacak
                sayi[i] = rakam;     //uygun rakam bulunduğunda diziye atanır.
            }
            return sayi;     
        }

        // ekrandaki sayı butonlarına basıldığında çalışdan ortak click kodu
        private void RakamButon_Click(object sender, EventArgs e)            
        {
            Button btn = sender as Button;     //basılan butonu çağırır.

            // Maksimum basamak kadar yazılmasını sağlar.
            if (tbxsayi.Text.Length < gizliSayi.Length)
            {
                tbxsayi.Text += btn.Text;      //basılan butonu textboxa ekler.
            }
        }


        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnbaslat_Click(object sender, EventArgs e)
        {

            // renk seçim 
            if (rbtnyesil.Checked) 
            {
                basamak = 3;
                kalanHak = 10;
                puan = 10; 
                puanDusme = 1;
            }
            else if (rbtnsari.Checked)
            {
                basamak = 4;
                kalanHak = 10;
                puan = 40;
                puanDusme = 4;
            }
            else if (rbtnmavi.Checked)
            {
                basamak = 4;
                kalanHak = 7;
                puan = 49;
                puanDusme = 7;
            }
            else if (rbtnkirmizi.Checked)
            {
                basamak = 5;
                kalanHak = 10;
                puan = 100;
                puanDusme = 10;
            }
            else
            {

                lbldurum.Text = "Lütfen bir zorluk seçiniz.";
                return;                 // eğer renk seçilmemişse oyun başlamaz.
            } 
           
            gizliSayi = SayiUret(basamak);    //basamak sayısına göre sayı üretir.

            lblkalanhak.Text = "Kalan Hak: " + kalanHak.ToString();    //kalan hak etiketini günceller.
            lblpuan.Text = "PUAN: " + puan.ToString();  // puan etiketi güncellenir.
            tbxsayi.Clear();
            oldlist.Items.Clear();
            btntahmin.Enabled = true;
            lbldurum.Text = "Renk seçip oyunu başlatınız.";
            isStarted = true;   // oyunun başlama kodudur.
        }

        private void btntahmin_Click(object sender, EventArgs e)
        {
            if (isStarted == false)          // eğer oyun başlamamışsa aşağıdaki yazı yazar.
            {
                lbldurum.Text = "Oyunu Başlatmadın.Lütfen Başlat Tuşuna Bas.";
                return;
            }
            string guess = tbxsayi.Text.Trim(); // tbx'a girilen değeri alır ve tbxsayi boxundaki yazılanı string şekilde saklar.

            if (tbxsayi.Text.Length != gizliSayi.Length)   //basamak sayısı kontrolü
            {

                lbldurum.Text = "Basamak sayısı yanlış!"; 
                return;
            }

            if (kalanHak == 0)     // Kalan hak sıfırsa çalışmaması için
            {
                lbldurum.Text = "Bilemedin. Doğru Sayı: " + string.Join("", gizliSayi);
                return; 
            }

            int[] guessDigits = guess.Select(c => c - '0').ToArray(); // Girdiğimiz string şeklindeki sayıyı rakam rakam bölüyor.

            bull = 0;
            cow = 0;

            //bull ve cowları bir arttırma.
            for (int i = 0; i < basamak; i++)
            {
                if (guessDigits[i] == gizliSayi[i])      //girilen saayi ile gizli sayının aynı mı olduğuna bakar.         
                {
                    bull++;
                }
                else if (gizliSayi.Contains(guessDigits[i]))    //girilen sayının gizli sayı içerisinde var mı diye bakar.
                {
                    cow++;
                }
            }

            kalanHak--;    // yanlış tahminde hak düşer.

            lblkalanhak.Text = "Kalan Hak: " + kalanHak.ToString();   //kalan hak ve paunların anlık görünümünü gösterir.
            


            

            if (bull == basamak)            // tüm rakamlar doğru yerdeyse sayı bulunur ve oyun durur.
            {
                lbldurum.Text = "Tebrikler Sayıyı Doğru Buldun. Doğru Sayı: " + string.Join("", gizliSayi);
                isStarted = false;

                using (SqlConnection connection = new SqlConnection(connectionString))    //sql bağlantısı
                {
                    try     // try hata yakalamak için kullanılır.
                    {
                        connection.Open();

                        //aşağıdaki kod kullanıcının mevcut puanına yeni puanı ekler.
                        string query = "UPDATE puanlar SET puan = puan + @ekstrapuan WHERE kullanici_id = @kullanici_id;";

                        int kullanici_id = UserSession.KullaniciID;  //kullanıcının ıdsi alınır.

                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@kullanici_id", kullanici_id);
                            cmd.Parameters.AddWithValue("@ekstrapuan", puan);


                            
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0) { }
                            else { }
                        }
                    }
                    catch (Exception ex)   //hata yakalama kodu
                    {
                        MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                

                lbxpuantablosu.Items.Clear();     

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
        SELECT TOP 5 
               k.username,
               p.puan
        FROM puanlar p
        INNER JOIN kullanicilar k ON p.kullanici_id = k.id
        ORDER BY p.puan DESC";
                    //yukarısı puanlar tablosu ile kullanıcı tablosunu birleştirir. en yüksek beş puanı yazar.

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string username = reader["username"].ToString();
                            int puan = Convert.ToInt32(reader["puan"]);

                            lbxpuantablosu.Items.Add($"{username} - {puan} puan");    //puan tablosuna ekler.
                        }
                    }
                }
                
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT puan FROM puanlar WHERE kullanici_id = @kullanici_id";//giriş yapan kullanıcının puanını alır.

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@kullanici_id", UserSession.KullaniciID);

                        object result = command.ExecuteScalar();

                        if (result != null)           //kullanıcının puanı varsa toplam puan kısmına yazar yoksa bulunamadı der.
                        {
                            int puan1 = Convert.ToInt32(result);
                            lblTopPuan.Text = $"Puanın: {puan1}";
                        }
                        else
                        {
                            lblTopPuan.Text = "Puan bulunamadı";
                        }
                    }
                }


                tbxsayi.Clear(); //tahmin sonrası textboxı temizler.
                return;
            }
            else
            {
                if (bull > 0 && cow > 0)         // bul 1 ve cow 1 ise aşağıdaki yazı yazar.
                {
                    lbldurum.Text = $"{bull} sayının yeri doğru, {cow} Sayı doğru ama yeri yanlış. ";
                }
                else if (bull > 0 && cow == 0)        // bul 1 ve cow 0 ise aşağıdaki yazı yazar.
                {
                    lbldurum.Text = $"{bull} sayının yeri doğru.";
                }
                else if (bull == 0 && cow > 0)          // bul 0 ve cow 1 ise aşağıdaki yazı yazar.
                {
                    lbldurum.Text = $"{cow} sayı doğru ama yeri yanlış.";
                }
                else
                {
                    lbldurum.Text = $"Doğru sayı yok.";         //hiç doğru yoksa alttaki yazı yazar.
                }

                oldlist.Items.Insert(0, $"sayı: {tbxsayi.Text}  = +{bull}, -{cow}");    //her tahminden sonra tahminlerimizi listboxtta gösterir.

                tbxsayi.Clear(); // Tahmin sonrası textboxı temizler.
                tbxsayi.Focus(); //entera bastığımızda yeni tahmini yazmak için tıklamamıza gerek kalmadan textboxa yazdırır.
            }

            
            puan -= puanDusme;    //zorluğa göre puan düşer.
            lblpuan.Text = "PUAN: " + puan.ToString();

            // Kalan hak bitince oyunu bitiren kod
            if (kalanHak == 0)
            {

                lbldurum.Text = "Bilemedin Oyun bitti. Doğru Sayı: " + string.Join("", gizliSayi);
                isStarted = false;      //oyunu durdurur.
                tbxsayi.Clear();        //tbx temizlenir.
                btntahmin.Enabled = false;      // tahmin yapmayı engeller.
            }
        }

        private void btnbir_Click(object sender, EventArgs e)
        {

        }

        private void btnsil_Click(object sender, EventArgs e)      // ekrandaki sil butonuna basıldığında silmesi için.
        {
            if (tbxsayi.Text.Length > 0)
                tbxsayi.Text = tbxsayi.Text.Substring(0, tbxsayi.Text.Length - 1); 
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void quitbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

