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
    public partial class Doanhthu : Form
    {
        public Doanhthu()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void Home_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);
            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {
                con = new SqlConnection(connectionString);
                con.Open();
                string query1 = "SELECT COUNT(*) FROM Nhanvien";
                SqlCommand cmd1 = new SqlCommand(query1, con);

                
                int recordCount1 = (int)cmd1.ExecuteScalar();

                lbnhanvien.Text = "" + recordCount1.ToString();

                
                string query2 = "SELECT COUNT(*) FROM Taikhoan";
                SqlCommand cmd2 = new SqlCommand(query2, con);

                
                int recordCount2 = (int)cmd2.ExecuteScalar();

                
                lbtaikhoan.Text = "" + recordCount2.ToString();

               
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
                string query4 = "SELECT * FROM Nhacc WHERE tennhacc LIKE 's%'";
                SqlCommand cmd4 = new SqlCommand(query2, con);


                int recordCount4 = (int)cmd4.ExecuteScalar();


                lbnhacc.Text = "" + recordCount4.ToString();






                Hienthi3();

                }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }
        }

        public void Hienthi3()
        {
            string sqlSelect = "SELECT * FROM Hoadon"; // Chọn tất cả các dữ liệu từ bảng Hoadon
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                
                dt.Columns.Add("Tên Khách Hàng", typeof(string));
                dt.Columns.Add("Ngày mua", typeof(string));
                dt.Columns.Add("Số điện thoại", typeof(string));
                dt.Columns.Add("Thành tiền", typeof(int));

                while (dr.Read())
                {
                  
                    string tenkh = dr["tenkh"].ToString();
                    string ngaymua = dr["ngaymua"].ToString();
                    string sdt = dr["sdt"].ToString();
                    int thanhTien = Convert.ToInt32(dr["thanhtien"]);

                    dt.Rows.Add(tenkh, ngaymua, sdt, thanhTien);
                }

              
                tbhoadon.DataSource = dt;
                tbhoadon.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbhoadon.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White; 
                tbhoadon.EnableHeadersVisualStyles = false;
                
   
                tbhoadon.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold); // Font chữ Arial, cỡ 12, đậm

            


                tbhoadon.Columns["Tên Khách Hàng"].Width = 170;
                tbhoadon.Columns["Ngày mua"].Width = 150;
                tbhoadon.Columns["Số điện thoại"].Width = 130;
                tbhoadon.Columns["Thành tiền"].Width = 170;

               
                tbhoadon.ScrollBars = ScrollBars.None;
                tbhoadon.AllowUserToAddRows = false;
                dr.Close(); 
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }






        private void label1_Click(object sender, EventArgs e)
        {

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
           Nhacc cc= new Nhacc();
            cc.StartPosition = FormStartPosition.CenterScreen;
            cc.Show();
            Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Doanhthu home = new Doanhthu();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
           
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

        private void btntimkiem_Click(object sender, EventArgs e)
        {

            string sqlTim = "SELECT * FROM Hoadon WHERE ngaymua BETWEEN @ngayBatDau AND @ngayKetThuc";

            SqlCommand cmd = new SqlCommand(sqlTim, con);

            // Thêm tham số cho ngày bắt đầu và ngày kết thúc từ DateTimePickers
            cmd.Parameters.AddWithValue("@ngayBatDau", date1.Value); // Tham số ngày bắt đầu
            cmd.Parameters.AddWithValue("@ngayKetThuc", date2.Value); // Tham số ngày kết thúc

          

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();


                dt.Columns.Add("Tên Khách Hàng", typeof(string));
                dt.Columns.Add("Ngày mua", typeof(string));
                dt.Columns.Add("Số điện thoại", typeof(string));
                dt.Columns.Add("Thành tiền", typeof(int));

                while (dr.Read())
                {

                    string tenkh = dr["tenkh"].ToString();
                    string ngaymua = dr["ngaymua"].ToString();
                    string sdt = dr["sdt"].ToString();
                    int thanhTien = Convert.ToInt32(dr["thanhtien"]);

                    dt.Rows.Add(tenkh, ngaymua, sdt, thanhTien);
                }


                tbhoadon.DataSource = dt;
                tbhoadon.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbhoadon.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbhoadon.EnableHeadersVisualStyles = false;


                tbhoadon.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold); // Font chữ Arial, cỡ 12, đậm




                tbhoadon.Columns["Tên Khách Hàng"].Width = 170;
                tbhoadon.Columns["Ngày mua"].Width = 150;
                tbhoadon.Columns["Số điện thoại"].Width = 130;
                tbhoadon.Columns["Thành tiền"].Width = 170;


                tbhoadon.ScrollBars = ScrollBars.None;
                tbhoadon.AllowUserToAddRows = false;
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            date1.Value = DateTime.Now;  // Cập nhật về ngày hiện tại
            date2.Value = DateTime.Now;
            Hienthi3();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (tbhoadon.SelectedRows.Count > 0)
            {
                // Lấy mã hóa đơn từ ô đầu tiên trong dòng đã chọn (giả sử cột mã hóa đơn là cột 0)
                string mahoadon = tbhoadon.SelectedRows[0].Cells[0].Value.ToString();

                // Tạo câu lệnh SQL để xóa dữ liệu
                string sqlXoa = "DELETE FROM Hoadon WHERE tenkh = @tenkh";
                SqlCommand cmdXoa = new SqlCommand(sqlXoa, con);
                cmdXoa.Parameters.AddWithValue("@tenkh", mahoadon);

                try
                {
                    // Mở kết nối, nếu chưa mở
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Thực thi câu lệnh SQL
                    cmdXoa.ExecuteNonQuery();

                    // Cập nhật lại giao diện sau khi xóa
                    Hienthi3();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    // Hiển thị thông báo lỗi nếu có lỗi xảy ra
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally
                {
                    // Đảm bảo kết nối được đóng
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.");
            }

        }

        private void tbhoadon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbhoadon.Rows[e.RowIndex];
               





            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Doanhthu3 home = new Doanhthu3();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void sonhanvien_Click(object sender, EventArgs e)
        {

            Nhanvien nv = new Nhanvien();
            nv.StartPosition = FormStartPosition.CenterScreen;
            nv.Show();
            this.Hide(); //
        }

        private void sonhacc_Click(object sender, EventArgs e)
        {
            Nhacc cc = new Nhacc();
            cc.StartPosition = FormStartPosition.CenterScreen;
            cc.Show();
            Hide();
        }

        private void sotaikhoan_Click(object sender, EventArgs e)
        {
            Taikhoan tk = new Taikhoan();
            tk.StartPosition = FormStartPosition.CenterScreen;
            tk.Show();
            Hide();
        }
    }
}
