using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class Homeadmin : Form
    {
        public Homeadmin()
        {
            InitializeComponent();
        }
        private PictureBox pictureBox;
        private Timer timer;
        private int speed = 5;  // Tốc độ di chuyển

        private void Homeadmin_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1100, 800);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Doanhthu home = new Doanhthu();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void menunv_Click(object sender, EventArgs e)
        {
            Nhanvien nv = new Nhanvien();
            nv.StartPosition = FormStartPosition.CenterScreen;
            nv.Show();
            this.Hide(); //
        }

        private void menutaikhoan_Click(object sender, EventArgs e)
        {
            Taikhoan tk = new Taikhoan();
            tk.StartPosition = FormStartPosition.CenterScreen;
            tk.Show();
            Hide();
        }

        private void menusp_Click(object sender, EventArgs e)
        {
            Sanpham sp = new Sanpham();
            sp.StartPosition = FormStartPosition.CenterScreen;
            sp.Show();
            Hide();
        }

        private void menunhacc_Click(object sender, EventArgs e)
        {
            Nhacc cc = new Nhacc();
            cc.StartPosition = FormStartPosition.CenterScreen;
            cc.Show();
            Hide();
        }

        private void menuhome_Click(object sender, EventArgs e)
        {
            Homeadmin homead = new Homeadmin();
            homead.StartPosition = FormStartPosition.CenterScreen;
            homead.Show();
            this.Hide();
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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
