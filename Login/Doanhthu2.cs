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
    public partial class Doanhthu2 : Form
    {
        public Doanhthu2()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void Thongtin_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);
            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {
                con = new SqlConnection(connectionString);
                con.Open();
                string query1 = "SELECT COUNT(*) FROM Hoadon";
                SqlCommand cmd1 = new SqlCommand(query1, con);


                int recordCount1 = (int)cmd1.ExecuteScalar();

                lbhoadon.Text = "" + recordCount1.ToString();


                string query2 = "SELECT COUNT(*) FROM Khachhang";
                SqlCommand cmd2 = new SqlCommand(query2, con);


                int recordCount2 = (int)cmd2.ExecuteScalar();


                lbkhachhang.Text = "" + recordCount2.ToString();
                string query3 = "SELECT SUM(thanhtien) FROM Hoadon";
                SqlCommand cmd3 = new SqlCommand(query3, con);
                object result = cmd3.ExecuteScalar();

                // Kiểm tra nếu result trả về null (trường hợp không có dữ liệu)
                if (result != DBNull.Value)
                {
                    int totalAmount = Convert.ToInt32(result);
                    lbtong.Text = " " + totalAmount.ToString() + " VND";
                }
                else
                {
                    lbtong.Text = "0 VND";
                }




                Hienthi2();

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }

        }
        public void Hienthi2()
        {
            string sqlSelect = "SELECT * FROM Khachhang"; // Chọn tất cả các dữ liệu từ bảng Hoadon
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                // Thêm các cột vào DataTable

                dt.Columns.Add("Tên Khách Hàng", typeof(string));
                dt.Columns.Add("Địa chỉ", typeof(string));
                dt.Columns.Add("Số điện thoại", typeof(string));
                dt.Columns.Add("Tiền mua", typeof(int));

                while (dr.Read())
                {

                    string tenkh = dr["Tenkh"].ToString();
                    string diachi = dr["diachi"].ToString();
                    string sdt = dr["sdt"].ToString();
                    int thanhTien = Convert.ToInt32(dr["sotienmua"]);

                    // Thêm dòng vào DataTable, bao gồm cả mã khách hàng
                    dt.Rows.Add(tenkh, diachi, sdt, thanhTien);
                }

                // Gán DataTable vào DataGridView
                tbdoanhthu.DataSource = dt;

                // Cài đặt lại kiểu hiển thị của DataGridView
                tbdoanhthu.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbdoanhthu.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbdoanhthu.EnableHeadersVisualStyles = false;

                tbdoanhthu.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold); // Font chữ Arial, cỡ 12, đậm


                tbdoanhthu.Columns["Tên Khách Hàng"].Width = 150;
                tbdoanhthu.Columns["Địa chỉ"].Width = 150;
                tbdoanhthu.Columns["Số điện thoại"].Width = 150;
                tbdoanhthu.Columns["Tiền mua"].Width = 150;

                tbdoanhthu.ScrollBars = ScrollBars.None;
                tbdoanhthu.AllowUserToAddRows = false;

                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Homenv homenv = new Homenv();
            homenv.Show();
            this.Hide();
            homenv.StartPosition = FormStartPosition.CenterScreen;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            Doanhthu2 home = new Doanhthu2();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Khachhang khachhang = new Khachhang();
            khachhang.StartPosition = FormStartPosition.CenterScreen;
            khachhang.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Hoadon hoadon = new Hoadon();
            hoadon.StartPosition = FormStartPosition.CenterScreen;
            hoadon.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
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

        private void sokhachhang_Click(object sender, EventArgs e)
        {
          
            Khachhang khachhang = new Khachhang();
         
             khachhang.StartPosition = FormStartPosition.CenterScreen;
              khachhang.Show();
             this.Hide();
        }

        private void sohoadon_Click(object sender, EventArgs e)
        {
            Hoadon hoadon = new Hoadon();
            hoadon.StartPosition = FormStartPosition.CenterScreen;
            hoadon.Show();
            this.Hide();
        }

        private void doanhthu_Click(object sender, EventArgs e)
        {
            Doanhthu2 home = new Doanhthu2();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            cbtt tt = new cbtt();
            tt.StartPosition = FormStartPosition.CenterScreen;
            tt.Show();
            this.Hide();
        }
    }
}
