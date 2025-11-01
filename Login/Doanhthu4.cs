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
    public partial class Doanhthu4 : Form
    {
        public Doanhthu4()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void Doanhthu4_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);

            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {

                con = new SqlConnection(connectionString);
                con.Open();
                string query1 = "SELECT COUNT(*) FROM Vanchuyen WHERE trangthai = 'Da giao'";
                SqlCommand cmd1 = new SqlCommand(query1, con);


                int recordCount1 = (int)cmd1.ExecuteScalar();

                lbvc.Text = "" + recordCount1.ToString();

                string query = @"
    SELECT TOP 1 diachi
    FROM Vanchuyen
    ORDER BY diachi ASC";  // Sắp xếp theo số lượng tăng dần

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Thực thi truy vấn và lấy kết quả
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy tên sản phẩm
                            string productName = reader["diachi"].ToString();

                            // Chỉ hiển thị tên sản phẩm có số lượng nhiều nhất
                            lbtp.Text = productName;
                        }
                        else
                        {
                            // Nếu không có sản phẩm nào trong bảng
                            lbtp.Text = "Không có sản phẩm nào trong bảng.";
                        }
                    }


                }

    string query2 = @"
    SELECT TOP 1 phuongtien FROM Vanchuyen
    ORDER BY diachi ASC";  // Sắp xếp theo số lượng tăng dần

                using (SqlCommand cmd2 = new SqlCommand(query2, con))
                {
                    // Thực thi truy vấn và lấy kết quả
                    using (SqlDataReader reader = cmd2.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy tên sản phẩm
                            string productName2 = reader["phuongtien"].ToString();

                            // Chỉ hiển thị tên sản phẩm có số lượng nhiều nhất
                            lbphuongtien.Text = productName2;
                        }
                        else
                        {
                            // Nếu không có sản phẩm nào trong bảng
                            lbphuongtien.Text = "Không có sản phẩm nào trong bảng.";
                        }
                    }


                }



            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }





        }
    }
}


