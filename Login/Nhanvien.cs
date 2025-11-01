using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace Login
{
    public partial class Nhanvien : Form
    {
        public Nhanvien()
        {
            InitializeComponent();
        }
        SqlConnection con;

        private void Nhanvien_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);

            String connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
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
            string sqlSelect = "SELECT * FROM Nhanvien";
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                // Thêm các cột vào DataTable
               
                dt.Columns.Add("Mã NV", typeof(string));
                dt.Columns.Add("Tên NV", typeof(string));
                dt.Columns.Add("Địa Chỉ", typeof(string));
                dt.Columns.Add("Ngày Sinh", typeof(string));
                dt.Columns.Add("Chức Vụ", typeof(string));
                dt.Columns.Add("Lương", typeof(decimal));
              dt.Columns.Add("Sđt", typeof(string));
                dt.Columns.Add("Số thứ tự", typeof(string));
                int stt = 0;
                
                for (int i = 0;i < dt.Rows.Count; i++)
                {

                    stt++;
                }
               
                
               
                // Đọc dữ liệu từ SqlDataReader và thêm vào DataTable
                while (dr.Read())
                {
                   
                    dt.Rows.Add(
                        
                        dr["manv"].ToString(),
                        dr["tennv"].ToString(),
                        dr["diachi"].ToString(),
                        Convert.ToDateTime(dr["ngaysinh"]).ToString("dd/MM/yyyy"),
                        dr["Chucvu"].ToString(),
                       Convert.ToDecimal(dr["luong"]),
                         dr["sdt"].ToString(),
                         stt

                    );
                }
                // Đặt DataSource cho DataGridView
                tbnhanvien.DataSource = dt;


                tbnhanvien.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbnhanvien.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbnhanvien.EnableHeadersVisualStyles = false;
                tbnhanvien.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


                tbnhanvien.Columns["Mã NV"].Width = 110;
               
                tbnhanvien.Columns["Tên NV"].Width = 130;
                tbnhanvien.Columns["Địa chỉ"].Width = 110;
                tbnhanvien.Columns["Ngày sinh"].Width = 110;
                tbnhanvien.Columns["Lương"].Width = 130;
                tbnhanvien.Columns["Sđt"].Width = 150;



                tbnhanvien.ScrollBars = ScrollBars.None;


                tbnhanvien.AllowUserToAddRows = false;




                tbnhanvien.DataSource = dt;
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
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


        private void Nhanvien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (con != null && con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

       
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void tbnhanvien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void btnthem_Click(object sender, EventArgs e)
        {
            string sqlThem = "INSERT INTO Nhanvien VALUES(@manv, @tennv, @diachi, @ngaysinh, @Chucvu,@luong,@sdt)";
            SqlCommand cmd = new SqlCommand(sqlThem, con);

            if (string.IsNullOrEmpty(txtma.Text) || string.IsNullOrEmpty(txtten.Text) || string.IsNullOrEmpty(txtsdt.Text) ||  cbcv.SelectedItem == null||
                string.IsNullOrEmpty(txtluong.Text) || string.IsNullOrEmpty(txtdiachi.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }
            if (!long.TryParse(txtsdt.Text, out _) || txtsdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }
            int luong;
          
            if (!int.TryParse(txtluong.Text, out luong))
            {
                MessageBox.Show("lương phải là một số nguyên hợp lệ!");
                return;
            }

            // if (luong < 100000)
            //  {
            //  MessageBox.Show("Số lượng không được vượt quá 100!");
            //  return;
            //  }
          
            cmd.Parameters.AddWithValue("manv", txtma.Text);
            cmd.Parameters.AddWithValue("tennv", txtten.Text);
            cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);
            cmd.Parameters.AddWithValue("ngaysinh", datens.Value);
            cmd.Parameters.AddWithValue("Chucvu", cbcv.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@luong", Convert.ToInt32(txtluong.Text));
            cmd.Parameters.AddWithValue("@sdt", txtsdt.Text);

            try
            {
                cmd.ExecuteNonQuery();
                Hienthi();
                MessageBox.Show("Thêm thành công!");

            }
            catch (SqlException ex)
            {

                if (ex.Number == 2627)
                {
                    MessageBox.Show("Mã đã tồn tại. Vui lòng nhập mã khác!");
                }

               
                else
                {
                    MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message);
                }
            }

         
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            
           
            if (string.IsNullOrEmpty(txtma.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.");
                return;
            }
            string sqlXoa = "DELETE FROM Nhanvien WHERE manv = @manv";
            SqlCommand cmdXoa = new SqlCommand(sqlXoa, con);
            cmdXoa.Parameters.AddWithValue("@manv", txtma.Text);

            string sqlXoa2 = "DELETE FROM Taikhoan WHERE username = @username";
            SqlCommand cmdXoa2 = new SqlCommand(sqlXoa2, con);
            cmdXoa2.Parameters.AddWithValue("@username", txttaikhoan.Text);
            cmdXoa2.ExecuteNonQuery();
            try
            {
                cmdXoa.ExecuteNonQuery();
                Hienthi();
                MessageBox.Show("Xóa thành công.");
            }
            catch (SqlException ex)
            {
                // Kiểm tra lỗi vi phạm khóa ngoại (mã lỗi 547)
              //  MessageBox.Show(ex.Number == 547 ? "Không thể xóa bởi nhân viên này vẫn còn tài khoản." : "Lỗi khi xóa: " + ex.Message);
            }
        }

        private void btnlm_Click(object sender, EventArgs e)
        {
            txtma.Clear();
            txtten.Clear();
            txtdiachi.Clear();
            txtluong.Clear();
            cbcv.SelectedIndex = -1;
            txtsdt.Clear();
            Hienthi();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtma.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.");
                return;
            }

           
            if (string.IsNullOrEmpty(txtma.Text) || string.IsNullOrEmpty(txtten.Text) || cbcv.SelectedItem == null ||
           string.IsNullOrEmpty(txtluong.Text) || string.IsNullOrEmpty(txtdiachi.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }
            int luong;
            if (!int.TryParse(txtluong.Text, out luong))
            {
                MessageBox.Show("lương phải là một số nguyên hợp lệ!");
                return;
            }

            if (!long.TryParse(txtsdt.Text, out _) || txtsdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }


            string sqlSua = "UPDATE Nhanvien SET tennv = @tennv, diachi = @diachi,ngaysinh = @ngaysinh,Chucvu = @chucvu ,luong = @luong,sdt=@sdt WHERE manv = @manv";
            SqlCommand cmd = new SqlCommand(sqlSua, con);


            

            try

            {
                cmd.Parameters.AddWithValue("manv", txtma.Text);
                cmd.Parameters.AddWithValue("tennv", txtten.Text);
                cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);
                cmd.Parameters.AddWithValue("ngaysinh", datens.Value);
                cmd.Parameters.AddWithValue("Chucvu", cbcv.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@luong", Convert.ToInt32(txtluong.Text));
                cmd.Parameters.AddWithValue("sdt", txtsdt.Text);



                try
                {
                    cmd.ExecuteNonQuery();
                    Hienthi();

                    MessageBox.Show("Cập nhật nhân viên thành công.");

                }
                catch (SqlException ex)
                {

                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("Mã đã tồn tại. Vui lòng nhập mã khác!");
                    }


                    else
                    {
                        MessageBox.Show("Lỗi khi sửa dữ liệu: " + ex.Message);
                    }
                }


            }
            catch (SqlException ex)
            {
               
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void tbnhanvien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbnhanvien.Rows[e.RowIndex];

              
                txtma.Text = row.Cells[0].Value.ToString();  
                txtten.Text = row.Cells[1].Value.ToString();  
                txtdiachi.Text = row.Cells[2].Value.ToString();  

                DateTime ngaySinh;
                if (DateTime.TryParse(row.Cells[3].Value.ToString(), out ngaySinh))  
                {
                    datens.Value = ngaySinh;
                }

                cbcv.SelectedItem = row.Cells[4].Value.ToString();  
                txtluong.Text = row.Cells[5].Value.ToString();
                txtsdt.Text = row.Cells[6].Value.ToString();
               

            }

        }

      

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Doanhthu home = new Doanhthu();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void btntimkiem_Click(object sender, EventArgs e)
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void label3_Click(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            string sqlTim = "SELECT * FROM Nhanvien WHERE manv LIKE '%' + @manv + '%'";
            SqlCommand cmd = new SqlCommand(sqlTim, con);

            if (!string.IsNullOrEmpty(txttim.Text))
            {
                cmd.Parameters.AddWithValue("@manv", txttim.Text);
            
            try
                {
                    SqlDataReader dr = cmd.ExecuteReader(); 
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Mã NV", typeof(string));
                    dt.Columns.Add("Tên NV", typeof(string));
                    dt.Columns.Add("Địa Chỉ", typeof(string));
                    dt.Columns.Add("Ngày Sinh", typeof(string));
                    dt.Columns.Add("Chức Vụ", typeof(string));
                    dt.Columns.Add("Lương", typeof(decimal));
                    dt.Columns.Add("Sđt", typeof(string));

                    // Đọc dữ liệu từ SqlDataReader và thêm vào DataTable
                    while (dr.Read()) 
                    {
                        dt.Rows.Add(
                            dr["manv"].ToString(),
                            dr["tennv"].ToString(),
                            dr["diachi"].ToString(),
                            Convert.ToDateTime(dr["ngaysinh"]).ToString("dd/MM/yyyy"),
                            dr["Chucvu"].ToString(),
                            Convert.ToDecimal(dr["luong"]),
                             dr["sdt"].ToString()// Chỉnh lại kiểu dữ liệu là decimal thay vì int
                        );
                    }
                    // Đặt DataSource cho DataGridView
                    tbnhanvien.DataSource = dt;


                    tbnhanvien.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                    tbnhanvien.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    tbnhanvien.EnableHeadersVisualStyles = false;
                    tbnhanvien.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


                    tbnhanvien.Columns["Mã NV"].Width = 110;

                    tbnhanvien.Columns["Tên NV"].Width = 130;
                    tbnhanvien.Columns["Địa chỉ"].Width = 110;
                    tbnhanvien.Columns["Ngày sinh"].Width = 110;
                    tbnhanvien.Columns["Lương"].Width = 130;
                    tbnhanvien.Columns["Sđt"].Width = 150;



                    tbnhanvien.ScrollBars = ScrollBars.None;


                    tbnhanvien.AllowUserToAddRows = false;




                    tbnhanvien.DataSource = dt;
                 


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

        private void tbtk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbtk.Rows[e.RowIndex];

                // Gán giá trị vào các TextBox
                txtma.Text = row.Cells[0].Value.ToString();
                txtten.Text = row.Cells[1].Value.ToString();
                txttaikhoan.Text = row.Cells[2].Value.ToString();
               




            }
        }
    }
    }
// Bắt các lỗi
// 1
//string ten = txtma.Text.Trim();
// if (ten.Length != 15)
// {
// MessageBox.Show("Tên phải có đúng 15 ký tự.");
// return;
//  }
// 2
//  if (soluong > 100)
//{
// MessageBox.Show("Số lượng không được vượt quá 100!");
//return;
// }
// 3
//   if (datens.Value > DateTime.Today.AddYears(-18))
// {
//   MessageBox.Show(
//     "Bạn chưa đủ tuổi đi làm
//   "Lỗi độ tuổi",
// MessageBoxButtons.OK,
// MessageBoxIcon.Error
// );
//datens.Focus();
//return;
//}
//  4
//  string Text = txtten.Text.Trim();

// Nếu chứa bất kỳ chữ số nào => lỗi
//  if (Regex.IsMatch(Text, @"\d"))
// {
//   MessageBox.Show("Tên chỉ được phép chứa ký tự chữ, không được nhập số.",
//   "Lỗi định dạng",
//    MessageBoxButtons.OK,
//  MessageBoxIcon.Error);
// txtten.Focus();
// return;
//   }