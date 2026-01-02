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
using System.Security.Cryptography; // SHA256 için

namespace FİNAL_PROJESİ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public static class UserSession     // bu kısım kullanıcın girdiği bilgileri formlar arasında saklar(uygulama boyunca kalır)
        {
            public static int KullaniciID { get; set; }
            public static string KullaniciAdi { get; set; }
            public static string KullaniciSoyadi { get; set; }
            public static string username { get; set; }
        }

        private string Hashle(string sifre)      // şifreyi gizlemek için sha256 ile yazılan kod
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(sifre);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }


        //kullanıcı adı ve şifrelenmiş parolayı veritabanı ile eşitler ve giriş yaptırır.
        private void button3_Click(object sender, EventArgs e)  
        {
            string username = tbxkullaniciadi.Text;
            string passwd = tbxsifre.Text;

            // Girilen şifreyi gizler.
            string hashedPassword = Hashle(passwd);

            string connectionString = @"Data Source=DESKTOP-M08AQQE;Initial Catalog=FinalProje;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT id, ad, soyad, username FROM kullanicilar WHERE username = @username AND sifre = @password";
                    //üstte kullanıcı adı ve şifreyi kontrol eder.
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword); // hashlenmiş şifreyi kullan

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                UserSession.KullaniciID = Convert.ToInt32(reader["id"]);      //burada kullanıcının bilg. oyun boyunca saklanır.
                                UserSession.KullaniciAdi = reader["ad"].ToString();
                                UserSession.KullaniciSoyadi = reader["soyad"].ToString();
                                UserSession.username = reader["username"].ToString();

                                MessageBox.Show($"Giriş başarılı! Hoş geldiniz, {UserSession.KullaniciAdi} {UserSession.KullaniciSoyadi}.",
                                                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                Form2 form2 = new Form2();
                                form2.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)    //kayıt ol tuşunun(giriş ekranındaki) click olayıdır
        {                                                                   //kayıt ola basılınca kayıt olma formuna geçer diğer formu gizler.
            kayıtol kayıtsekme = new kayıtol();
            kayıtsekme.Show();
            this.Hide();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)   // form1 kapanırsa programda kapanır.
        {
            Application.Exit();
        }
    }
}
