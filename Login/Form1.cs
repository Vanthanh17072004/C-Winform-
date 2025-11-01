using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace Login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
          
            InitializeComponent();
            txtmk.PasswordChar = '*';
        }
       

        private void button2_Click(object sender, EventArgs e)
        {

            
            Nhanvien nv = new Nhanvien();
            nv.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();  // Thoát khỏi chương trình
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Taikhoan tk = new Taikhoan();

            tk.Show();
            this.Hide();
        }

        private void btndn_Click(object sender, EventArgs e)
        {
            if (cbcv.SelectedItem == null
                )
            {
                MessageBox.Show("Hãy chọn đối tượng!");
                return;
            }


            
            string username = txtdn.Text;
            string pass = txtmk.Text;
            string role = cbcv.SelectedItem.ToString();

            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd;
            SqlDataReader reader;

            try
            {
                conn.Open();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Hãy điền đầy đủ thông tin.");
                    return;
                }

                if (role == "Admin")
                {
                    if (username == "Admin" && pass == "123")
                    {

                        Homeadmin home = new Homeadmin();
                        home.Show();
                        this.Hide();
                        home.StartPosition = FormStartPosition.CenterScreen;
                        MessageBox.Show("Đăng nhập thành công với quyền Admin.");
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác");
                    }
                }
                else if (role == "Nhân viên")
                {

                    string sql = "SELECT * FROM Taikhoan WHERE username = @username AND pass = @pass";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@pass", pass);

                    reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string employeeName = reader["tennv"].ToString();

                        Homenv.EmployeeName = employeeName;


                        Homenv homenv = new Homenv();
                        homenv.Show();
                        this.Hide();
                        homenv.StartPosition = FormStartPosition.CenterScreen;
                        MessageBox.Show("Đăng nhập thành công với quyền Nhân viên.");
                    }
                   
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác");
                    }
                }
               

            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi kết nối cơ sở dữ liệu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // this.Size = new Size(1150, 800);
           
        }

        private void cbcv_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txtdn_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    }


