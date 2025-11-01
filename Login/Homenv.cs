using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Microsoft.Data.SqlClient;
namespace Login
{
    public partial class Homenv : Form
    {
        public Homenv()
        {
            InitializeComponent();
        }
        SqlConnection con;

        public static string EmployeeName;

        public Homenv(string name)
        {
            InitializeComponent();
            EmployeeName = name; // Lưu tên nhân viên vào biến
        }
        private void Homenv_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);
            if (!string.IsNullOrEmpty(EmployeeName))
            {
                lbuser.Text = " " + EmployeeName;
            }
          
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Hoadon hoadon = new Hoadon();
            hoadon.StartPosition = FormStartPosition.CenterScreen;
            hoadon.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
            Homenv homenv = new Homenv();  
            homenv.Show();
            this.Hide();
            homenv.StartPosition = FormStartPosition.CenterScreen;
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Kiểm tra nếu người dùng chọn Yes
            if (result == DialogResult.Yes)
            {
                // Tạo một thể hiện của Form1
                Form1 form1 = new Form1();

                // Hiển thị Form1 và ẩn form hiện tại (có thể là form đăng nhập hoặc form chính khác)
                form1.Show();
                this.Hide();  // Ẩn form hiện tại
            }
            else
            {
                // Nếu người dùng chọn No, không làm gì và ở lại trong form hiện tại
                return;
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Doanhthu2 tt = new Doanhthu2();
            tt.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Khachhang khachhang = new Khachhang();
            khachhang.StartPosition = FormStartPosition.CenterScreen;
            khachhang.Show();
            this.Hide();
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            Doanhthu2 home = new Doanhthu2();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            cbtt tt = new cbtt();
            tt.StartPosition = FormStartPosition.CenterScreen;
            tt.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    
}
