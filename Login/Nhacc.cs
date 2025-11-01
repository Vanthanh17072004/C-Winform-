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
    public partial class Nhacc : Form
    {
        public Nhacc()
        {
            InitializeComponent();
        }
        SqlConnection con;
        private void btnthem_Click(object sender, EventArgs e)
        {
            string sqlThem = "INSERT INTO Nhacc VALUES(@manhacc, @tennhacc, @sdt, @diachi)";
            SqlCommand cmd = new SqlCommand(sqlThem, con);
            if (string.IsNullOrEmpty(txtma.Text) || string.IsNullOrEmpty(txtten.Text) || 
            string.IsNullOrEmpty(txtdiachi.Text) || string.IsNullOrEmpty(txtsdt.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }

            if (!long.TryParse(txtsdt.Text, out _) || txtsdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }


            cmd.Parameters.AddWithValue("manhacc", txtma.Text);
         
            cmd.Parameters.AddWithValue("tennhacc", txtten.Text);
            cmd.Parameters.AddWithValue("sdt", txtsdt.Text);
            cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);
         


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

        private void Nhacc_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1150, 800);
            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {
                con = new SqlConnection(connectionString);
                con.Open();
                Hienthi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }

        }
        public void Hienthi()
        {
            string sqlSelect = "SELECT * FROM Nhacc  ";
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();


                dt.Columns.Add("Mã nhà cc", typeof(string));
                dt.Columns.Add("Tên", typeof(string));
                dt.Columns.Add("Sđt", typeof(string));
                dt.Columns.Add("Địa chỉ", typeof(string));
              
                while (dr.Read())
                {
                    dt.Rows.Add(
                        dr["manhacc"].ToString(),
                        dr["tennhacc"].ToString(),
                        dr["sdt"].ToString(),
                        dr["diachi"].ToString()
                       


                    );
                }

                // Đặt DataSource cho DataGridView
                tbnhacc.DataSource = dt;


                tbnhacc.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbnhacc.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbnhacc.EnableHeadersVisualStyles = false;
                tbnhacc.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);


              
                tbnhacc.Columns["Mã nhà cc"].Width = 170;
               tbnhacc.Columns["Tên"].Width = 200;
                tbnhacc.Columns["Sđt"].Width = 170;
                tbnhacc.Columns["Địa chỉ"].Width = 200;
               





                tbnhacc.ScrollBars = ScrollBars.None;



                tbnhacc.AllowUserToAddRows = false;
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);


            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtma.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.");
                return;
            }

            string sqlXoa = "DELETE FROM Nhacc WHERE manhacc = @manhacc";
            SqlCommand cmdXoa = new SqlCommand(sqlXoa, con);
            cmdXoa.Parameters.AddWithValue("@manhacc", txtma.Text);

            try
            {
                cmdXoa.ExecuteNonQuery();
                Hienthi();
                MessageBox.Show("Xóa thành công.");
            }
            catch (SqlException ex)
            {
                // Kiểm tra lỗi vi phạm khóa ngoại (mã lỗi 547)
                MessageBox.Show(ex.Number == 547 ? "Không thể xóa. Có sản phẩm tham chiếu đến nhà cung cấp này." : "Lỗi khi xóa: " + ex.Message);
            }
        }

        private void tbnhacc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbnhacc.Rows[e.RowIndex];

                // Sử dụng chỉ mục cột thay vì tên cột (giả sử các cột ở vị trí 0, 1, 2...)
                txtma.Text = row.Cells[0].Value.ToString();  // Cột "manv" (Giả sử là cột 0)
                txtten.Text = row.Cells[1].Value.ToString();  // Cột "tennv" (Giả sử là cột 1)
                txtsdt.Text = row.Cells[2].Value.ToString();
                txtdiachi.Text = row.Cells[3].Value.ToString(); // Cột "diachi" (Giả sử là cột 2)
              
               


            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtma.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.");
                return;
            }
          


            string sqlSua = "UPDATE Nhacc SET tennhacc = @tennhacc, sdt = @sdt,diachi = @diachi  WHERE manhacc = @manhacc";
            SqlCommand cmd = new SqlCommand(sqlSua, con);
            if (string.IsNullOrEmpty(txtma.Text) || string.IsNullOrEmpty(txtten.Text) ||
          string.IsNullOrEmpty(txtdiachi.Text) || string.IsNullOrEmpty(txtsdt.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }

            if (!long.TryParse(txtsdt.Text, out _) || txtsdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }


            cmd.Parameters.AddWithValue("manhacc", txtma.Text);

            cmd.Parameters.AddWithValue("tennhacc", txtten.Text);
            cmd.Parameters.AddWithValue("sdt", txtsdt.Text);
            cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);
          

            try
            {
                cmd.ExecuteNonQuery();
                Hienthi();
                MessageBox.Show("Cập nhật thành công!");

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

        private void tbnhacc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void menusp_Click(object sender, EventArgs e)
        {
            Sanpham sp = new Sanpham();
            sp.StartPosition = FormStartPosition.CenterScreen;
            sp.Show();
            Hide();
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

        private void menuhome_Click(object sender, EventArgs e)
        {
            Homeadmin homead = new Homeadmin();
            homead.StartPosition = FormStartPosition.CenterScreen;
            homead.Show();
            this.Hide();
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

        private void menusp_Click_1(object sender, EventArgs e)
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

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string sqlTim = "SELECT * FROM Nhacc WHERE manhacc = @manhacc"; // Câu lệnh SQL tìm kiếm sản phẩm theo MASP
            SqlCommand cmd = new SqlCommand(sqlTim, con);

            // Kiểm tra nếu TextBox tìm kiếm không rỗng
            if (!string.IsNullOrEmpty(txttim.Text))
            {
                cmd.Parameters.AddWithValue("@manhacc", txttim.Text);  // Thêm tham số MASP vào câu lệnh SQL

                try
                {
                    SqlDataReader dr = cmd.ExecuteReader(); // Chỉ cần gọi ExecuteReader để đọc dữ liệu từ cơ sở dữ liệu
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Mã nhà cc", typeof(string));
                    dt.Columns.Add("Tên", typeof(string));
                    dt.Columns.Add("Sđt", typeof(string));
                    dt.Columns.Add("Địa chỉ", typeof(string));
                  

                    while (dr.Read())
                    {
                        dt.Rows.Add(
                            dr["manhacc"].ToString(),
                            dr["tennhacc"].ToString(),
                            dr["sdt"].ToString(),
                            dr["diachi"].ToString()
                         


                        );
                    }

                    // Đặt DataSource cho DataGridView
                    tbnhacc.DataSource = dt;


                    tbnhacc.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                    tbnhacc.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    tbnhacc.EnableHeadersVisualStyles = false;
                    tbnhacc.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);



                    tbnhacc.Columns["Mã nhà cc"].Width = 170;
                    tbnhacc.Columns["Tên"].Width = 200;
                    tbnhacc.Columns["Sđt"].Width = 170;
                    tbnhacc.Columns["Địa chỉ"].Width = 200;




                    tbnhacc.ScrollBars = ScrollBars.None;



                    tbnhacc.AllowUserToAddRows = false;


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

        private void btnlm_Click(object sender, EventArgs e)
        {
            txtma.Clear();
            txtten.Clear();
            txtdiachi.Clear();
            txtsdt.Clear();
            txttim.Clear();
           
            Hienthi();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    }
    

