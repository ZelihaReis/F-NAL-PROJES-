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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace FİNAL_PROJESİ
{
    public partial class kayıtol : Form
    {
        public kayıtol()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;    //formun ortada durmasını sağlar.
        }

        

        private void button1_Click(object sender, EventArgs e)    //kayıt olma ekranındaki giriş yap butonu clicki
        {                                                         //butona bastığında giriş ekranına(form1) geçer ve bu formu gizler.
            Form1 giris = new Form1();
            giris.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)   //Kayıt olurken mail geçerli değilse kayıt olmaz ve uyarı verir.
        {
            if (!EmailGecerliMi(tbxemail.Text))
            {
                MessageBox.Show("Geçerli bir email adresi giriniz.");
                return;
            }


            string ad = tbxad.Text;
            string soyad = tbxsoyad.Text;
            string kullaniciadi = tbxkullaniciadi.Text;
            string telefon = tbxtelefon.Text;
            string email = tbxemail.Text;
            string sifre = tbxsifre.Text;
            string hashedSifre;

            
            //ŞİFREYİ GİZLEME KODU
            // SHA256 algoritması ile
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(sifre);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                // Hash'i stringe çevir
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // hex formatında
                }
                hashedSifre = sb.ToString();

                // Artık hashedSifre'i veritabanına kaydedebilirsin
                Console.WriteLine(hashedSifre);
            }


           
            
            
            // girilen bilgileri veritabanına işler.
            string connectionString = @"Data Source=DESKTOP-M08AQQE;Initial Catalog=FinalProje;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {

                    connection.Open();


                    string query = "INSERT INTO kullanicilar (ad, soyad, username, telefon_no, email, sifre) " +
                                   "VALUES (@ad, @soyad, @username, @telefon_no, @email, @sifre)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@ad", ad);
                        command.Parameters.AddWithValue("@soyad", soyad);
                        command.Parameters.AddWithValue("@username", kullaniciadi);
                        command.Parameters.AddWithValue("@telefon_no", telefon);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@sifre", hashedSifre);
                        

                        // Sorguyu çalıştırıyoruz
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Kullanici başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Form1 giris = new Form1();
                            giris.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Hasta eklenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

     
        
        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e) //telefon textboxına sadece rakam girilmesini sağlar.
        {
         
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        

        bool EmailGecerliMi(string email)    //mail kontrolü
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }


}
}
