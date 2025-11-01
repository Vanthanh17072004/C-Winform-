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
    public partial class Doanhthu3 : Form
    {
        public Doanhthu3()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void Doanhthu3_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);

            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {

                con = new SqlConnection(connectionString);
                con.Open();
                string query1 = "SELECT COUNT(*) FROM Sanpham";
                SqlCommand cmd1 = new SqlCommand(query1, con);


                int recordCount1 = (int)cmd1.ExecuteScalar();

                lbsp.Text = "" + recordCount1.ToString();


                DateTime expirationDate = new DateTime(2025, 4, 8);

                // Query to select houses with "ngaynhap" close to the expiration date
                string query2 = "SELECT COUNT(*) FROM Sanpham WHERE DATEDIFF(day, ngaynhap, @ExpirationDate) BETWEEN 0 AND 30";  

                using (SqlCommand cmd2 = new SqlCommand(query2, con))
                {
                    // Add expiration date parameter to avoid SQL injection
                    cmd2.Parameters.AddWithValue("@ExpirationDate", expirationDate);

                    // Execute query
                    int recordCount2 = (int)cmd2.ExecuteScalar();

                    // Display the result
                    lbhh.Text = recordCount2.ToString();

                }
                string query = @"
    SELECT TOP 1 tensp, soluong
    FROM Sanpham
    ORDER BY soluong DESC";  // Sắp xếp theo số lượng giảm dần

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Thực thi truy vấn và lấy kết quả
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy tên sản phẩm
                            string productName = reader["tensp"].ToString();

                            // Chỉ hiển thị tên sản phẩm có số lượng nhiều nhất
                            lbbc.Text = productName;
                        }
                        else
                        {
                            // Nếu không có sản phẩm nào trong bảng
                            lbbc.Text = "Không có sản phẩm nào trong bảng.";
                        }
                    }
                    string query3 = @"
    SELECT TOP 1 tensp, soluong
    FROM Sanpham
    ORDER BY soluong ASC";  // Sắp xếp theo số lượng tăng dần để lấy sản phẩm có số lượng ít nhất

                    using (SqlCommand cmd4 = new SqlCommand(query3, con))
                    {
                        // Thực thi truy vấn và lấy kết quả
                        using (SqlDataReader reader = cmd4.ExecuteReader())  // Sử dụng cmd4 ở đây
                        {
                            if (reader.Read())
                            {
                                // Lấy tên sản phẩm có số lượng ít nhất
                                string productName = reader["tensp"].ToString();

                                // Hiển thị tên sản phẩm có số lượng ít nhất
                                lbbi.Text = productName;
                            }
                            else
                            {
                                // Nếu không có sản phẩm nào trong bảng
                                lbbi.Text = "Không có sản phẩm nào trong bảng.";
                            }
                        }
                    }





                    Hienthi();
                    
                }
            }




            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }
        }
        public void Hienthi()
        {
            string sqlSelect = "SELECT * FROM Sanpham  ";
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();


                dt.Columns.Add("Mã sản phẩm", typeof(string));
                dt.Columns.Add("Mã nhà cc", typeof(string));
                dt.Columns.Add("Tên", typeof(string));
                dt.Columns.Add("Loại", typeof(string));
                dt.Columns.Add("Số lượng", typeof(decimal));
                dt.Columns.Add("Gía", typeof(decimal));

                while (dr.Read())
                {
                    dt.Rows.Add(
                        dr["masp"].ToString(),
                        dr["manhacc"].ToString(),
                        dr["tensp"].ToString(),
                        dr["loai"].ToString(),
                        Convert.ToDecimal(dr["soluong"]),
                        Convert.ToDecimal(dr["gia"])
                    );
                }

                // Đặt DataSource cho DataGridView
                tbsp.DataSource = dt;


                tbsp.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbsp.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbsp.EnableHeadersVisualStyles = false;
                tbsp.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


                tbsp.Columns["Mã sản phẩm"].Width = 130;
                tbsp.Columns["Mã nhà cc"].Width = 120;
                tbsp.Columns["Tên"].Width = 170;
                tbsp.Columns["Loại"].Width = 120;



                tbsp.ScrollBars = ScrollBars.None;


                tbsp.AllowUserToAddRows = false;
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);


            }
        }

        private void cbsp_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra nếu ComboBox có lựa chọn hợp lệ (không phải giá trị mặc định hoặc trống)
            if (cbsp.SelectedIndex != -1)
            {
                string sqlSelect = "SELECT * FROM Sanpham WHERE loai  = @loai";
                SqlCommand cmd = new SqlCommand(sqlSelect, con);

                // Lấy giá trị của lựa chọn trong ComboBox và truyền vào tham số @tensp
                cmd.Parameters.AddWithValue("@loai", cbsp.SelectedItem.ToString());

                try
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    DataTable dt = new DataTable();

                    // Định nghĩa các cột cho DataTable
                    dt.Columns.Add("Mã sản phẩm", typeof(string));
                    dt.Columns.Add("Mã nhà cc", typeof(string));
                    dt.Columns.Add("Tên", typeof(string));
                    dt.Columns.Add("Loại", typeof(string));
                    dt.Columns.Add("Số lượng", typeof(decimal));
                    dt.Columns.Add("Gía", typeof(decimal));

                    // Thêm dữ liệu vào DataTable
                    while (dr.Read())
                    {
                        dt.Rows.Add(
                       dr["masp"].ToString(),
                       dr["manhacc"].ToString(),
                       dr["tensp"].ToString(),
                       dr["loai"].ToString(),
                       Convert.ToDecimal(dr["soluong"]),
                       Convert.ToDecimal(dr["gia"])
                   );
                    }

                    tbsp.DataSource = dt;
                    tbsp.AllowUserToAddRows = false;
                    // Đặt DataSource cho DataGridView



                    tbsp.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                    tbsp.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    tbsp.EnableHeadersVisualStyles = false;
                    tbsp.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

                    tbsp.Columns["Mã sản phẩm"].Width = 130;
                    tbsp.Columns["Mã nhà cc"].Width = 120;
                    tbsp.Columns["Tên"].Width = 170;
                    tbsp.Columns["Loại"].Width = 120;




                    tbsp.ScrollBars = ScrollBars.None;


                    tbsp.AllowUserToAddRows = false;


                    dr.Close();
                }
                catch (SqlException ex)
                {
                    // Thông báo lỗi nếu có lỗi kết nối
                    MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hienthi();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Doanhthu home = new Doanhthu();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void menuhome_Click(object sender, EventArgs e)
        {
            Homeadmin homead = new Homeadmin();
            homead.StartPosition = FormStartPosition.CenterScreen;
            homead.Show();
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

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
