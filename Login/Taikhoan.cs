using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace Login
{
    public partial class Taikhoan : Form
    {
        public Taikhoan()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void txtluong_TextChanged(object sender, EventArgs e)
        {

        }

        private void Taikhoan_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1250, 800);
            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {
                con = new SqlConnection(connectionString);
                con.Open();
                Hienthi();
                Hienthi2();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }
        }

        public void Hienthi()
        {
            string sqlSelect = "SELECT * FROM Nhanvien ";
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

             
                dt.Columns.Add("Mã NV", typeof(string));
                dt.Columns.Add("Tên NV", typeof(string));
                
                dt.Columns.Add("Ngày Sinh", typeof(string));
                dt.Columns.Add("Lương", typeof(decimal));
                dt.Columns.Add("Chức Vụ", typeof(string));
                while (dr.Read())
                {
                    dt.Rows.Add(
                        dr["manv"].ToString(),
                        dr["tennv"].ToString(),
                        
                        Convert.ToDateTime(dr["ngaysinh"]).ToString("dd/MM/yyyy"), 
                        Convert.ToDecimal(dr["luong"]),
                        dr["Chucvu"].ToString()
                    );
                }

                tbnv.DataSource = dt;

                tbnv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbnv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbnv.EnableHeadersVisualStyles = false;
                tbnv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


                tbnv.Columns["Mã NV"].Width = 70;

                tbnv.Columns["Tên NV"].Width = 100;
                
                tbnv.Columns["Ngày sinh"].Width = 100;
                tbnv.Columns["Lương"].Width = 100;
                tbnv.Columns["Chức vụ"].Width = 100;



                tbnv.ScrollBars = ScrollBars.None;


                tbnv.AllowUserToAddRows = false;
              
                dr.Close();
               
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);


            }
        }
        public void Hienthi2()
        {
            string sqlSelect = "SELECT * FROM Taikhoan";
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                // Định nghĩa các cột trong DataTable
               
                dt.Columns.Add("Mã NV", typeof(string));
                dt.Columns.Add("Tên NV", typeof(string));
                dt.Columns.Add("Username", typeof(string));
                dt.Columns.Add("Password", typeof(string));


                // Duyệt qua các dòng dữ liệu và thêm vào DataTable
                while (dr.Read())
                {
                    dt.Rows.Add(
                        dr["manv"].ToString(),
                        dr["tennv"].ToString(),
                        dr["username"].ToString(),
                       dr["pass"].ToString()
                       
                        
                    );
                }

                
                tbtk.DataSource = dt;
                tbtk.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbtk.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbtk.EnableHeadersVisualStyles = false;
                tbtk.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


                tbtk.Columns["Mã NV"].Width = 70;

                tbtk.Columns["Tên NV"].Width = 100;

                tbtk.Columns["Username"].Width = 120;
                tbtk.Columns["Password"].Width = 120;
             



                tbtk.ScrollBars = ScrollBars.None;


                tbtk.AllowUserToAddRows = false;

                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);
            }
        }


        private void Taikhoan_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (con != null && con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        private bool IsExistingRecord(string column, string value)
        {
            string sqlCheck = $"SELECT COUNT(*) FROM Taikhoan WHERE {column} = @{column}";
            SqlCommand cmdCheck = new SqlCommand(sqlCheck, con);
            cmdCheck.Parameters.AddWithValue($"@{column}", value);

            int count = (int)cmdCheck.ExecuteScalar();
            return count > 0;
        }

        private void btnthem_Click(object sender, EventArgs e)
        {

            string ma = txtma.Text.Trim();

            if (IsExistingRecord("manv", txtma.Text))
            {
                MessageBox.Show("Nhân viên đã đăng kí tài khoản rồi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsExistingRecord("username", txttaikhoan.Text))
            {
                MessageBox.Show("Tên tài khoản này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
           // string ten = txttaikhoan.Text.Trim();
           // if (ten.Length != 15)
           // {
                //MessageBox.Show("Tên phải có đúng 15 ký tự.");
               // return;
         //   }

            // Nếu không có lỗi, tiến hành thêm dữ liệu
            string sqlThem = "INSERT INTO Taikhoan (username, pass, manv, tennv) VALUES (@username, @pass, @manv, @tennv)";
            SqlCommand cmdThem = new SqlCommand(sqlThem, con);

            cmdThem.Parameters.AddWithValue("@username", txttaikhoan.Text);
            cmdThem.Parameters.AddWithValue("@pass", txtmatkhau.Text);
            cmdThem.Parameters.AddWithValue("@manv", txtma.Text);
            cmdThem.Parameters.AddWithValue("@tennv", txtten.Text);

            cmdThem.ExecuteNonQuery();

         
            Hienthi2();
            MessageBox.Show("Thêm thành công!");
        }

        private void tbnv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbnv.Rows[e.RowIndex];

               
                txtma.Text = row.Cells[0].Value.ToString();  
                txtten.Text = row.Cells[1].Value.ToString();  
               
                txtma.Enabled = false;
                txtten.Enabled = false;

               

            }

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txttaikhoan.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.");
                return;
            }
            string sqlXoa = "DELETE FROM Taikhoan WHERE username = @username";
            SqlCommand cmdXoa = new SqlCommand(sqlXoa, con);
            cmdXoa.Parameters.AddWithValue("@username", txttaikhoan.Text);
            cmdXoa.ExecuteNonQuery();



            string sqlXoa2 = "DELETE FROM Nhanvien WHERE manv = @manv";
            SqlCommand cmdXoa2 = new SqlCommand(sqlXoa2, con);
            cmdXoa2.Parameters.AddWithValue("@manv", txtma.Text);
            cmdXoa2.ExecuteNonQuery();
            
            MessageBox.Show("Xóa thành công!");
        }

        private void tbtk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbtk.Rows[e.RowIndex];

                // Gán giá trị vào các TextBox
                txtma.Text = row.Cells[0].Value.ToString();
                txtten.Text = row.Cells[1].Value.ToString();
                txttaikhoan.Text = row.Cells[2].Value.ToString();
                txtmatkhau.Text = row.Cells[3].Value.ToString();
                txtma.Enabled = false;
                txtten.Enabled = false;
              



            }
        }

        private void btnlm_Click(object sender, EventArgs e)
        {
           
            
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txttaikhoan.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.");
                return;
            }

            // Câu lệnh SQL cập nhật sản phẩm
            string sqlSua = "UPDATE Taikhoan SET pass = @pass, manv = @manv , tennv = @tennv WHERE username = @username";
            SqlCommand cmd = new SqlCommand(sqlSua, con);

            // Thêm tham số vào câu lệnh SQL


            try

            {
                cmd.Parameters.AddWithValue("username", txttaikhoan.Text);
                cmd.Parameters.AddWithValue("pass", txtmatkhau.Text);
                cmd.Parameters.AddWithValue("manv", txtma.Text);
                cmd.Parameters.AddWithValue("tennv", txtten.Text);
                cmd.ExecuteNonQuery();
                Hienthi2();
                MessageBox.Show("Cập nhật thành công.");

            }
            catch (SqlException ex)
            {
                // Nếu có lỗi thì thông báo lỗi
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void tbtk_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Nhanvien nhanvien = new Nhanvien();
            nhanvien.Show();
            Hide();
        }

      

      
       

        private void tbnv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
            Nhacc cc = new Nhacc();
            cc.StartPosition = FormStartPosition.CenterScreen;
            cc.Show();
            Hide();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            Doanhthu home = new Doanhthu();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {
           
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

           
            if (result == DialogResult.Yes)
            {
               
                Form1 form1 = new Form1();

                
                form1.Show();
                this.Hide();  
            }
            else
            {
               
                return;
            }
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sqlTim = "SELECT * FROM Taikhoan WHERE username = @username"; // Câu lệnh SQL tìm kiếm sản phẩm theo MASP
            SqlCommand cmd = new SqlCommand(sqlTim, con);

            // Kiểm tra nếu TextBox tìm kiếm không rỗng
            if (!string.IsNullOrEmpty(txttim.Text))
            {
                cmd.Parameters.AddWithValue("@username", txttim.Text);  // Thêm tham số MASP vào câu lệnh SQL

                try
                {
                    SqlDataReader dr = cmd.ExecuteReader(); // Chỉ cần gọi ExecuteReader để đọc dữ liệu từ cơ sở dữ liệu
                    DataTable dt = new DataTable();
                    // Định nghĩa các cột trong DataTable

                    dt.Columns.Add("Mã NV", typeof(string));
                    dt.Columns.Add("Tên NV", typeof(string));
                    dt.Columns.Add("Username", typeof(string));
                    dt.Columns.Add("Password", typeof(string));


                    // Duyệt qua các dòng dữ liệu và thêm vào DataTable
                    while (dr.Read())
                    {
                        dt.Rows.Add(
                            dr["manv"].ToString(),
                            dr["tennv"].ToString(),
                            dr["username"].ToString(),
                            dr["pass"].ToString()


                        );
                    }


                    tbtk.DataSource = dt;
                    tbtk.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                    tbtk.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    tbtk.EnableHeadersVisualStyles = false;
                    tbtk.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


                    tbtk.Columns["Mã NV"].Width = 70;

                    tbtk.Columns["Tên NV"].Width = 100;

                    tbtk.Columns["Username"].Width = 120;
                    tbtk.Columns["Password"].Width = 120;




                    tbtk.ScrollBars = ScrollBars.None;


                    tbtk.AllowUserToAddRows = false;

                    dr.Close(); // Đảm bảo đóng SqlDataReader khi không cần thiết nữa
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message); // Thông báo lỗi nếu có lỗi trong quá trình thực thi
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm để tìm kiếm."); // Thông báo nếu TextBox tìm kiếm rỗng
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtma.Clear();
            txtten.Clear();
            txttaikhoan.Clear();
            txtmatkhau.Clear();
            Hienthi2();
        }
    }
}
