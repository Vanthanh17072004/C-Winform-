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
    public partial class Khachhang : Form
    {
        public Khachhang()
        {
            InitializeComponent();
        }
        SqlConnection con;

        private void Khachhang_Load(object sender, EventArgs e)
        {

            this.Size = new Size(1300, 1000);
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


                tbdoanhthu.DataSource = dt;
                tbdoanhthu.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbdoanhthu.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbdoanhthu.EnableHeadersVisualStyles = false;


                tbdoanhthu.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold); // Font chữ Arial, cỡ 12, đậm




                tbdoanhthu.Columns["Tên Khách Hàng"].Width = 130;
                tbdoanhthu.Columns["Ngày mua"].Width =120;
                tbdoanhthu.Columns["Số điện thoại"].Width = 120;
                tbdoanhthu.Columns["Thành tiền"].Width = 120;


                tbdoanhthu.ScrollBars = ScrollBars.None;
                tbdoanhthu.AllowUserToAddRows = false;
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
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
                    dt.Rows.Add( tenkh, diachi, sdt, thanhTien);
                }

                // Gán DataTable vào DataGridView
                tbhoadon.DataSource = dt;

                // Cài đặt lại kiểu hiển thị của DataGridView
                tbhoadon.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbhoadon.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbhoadon.EnableHeadersVisualStyles = false;

                tbhoadon.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold); // Font chữ Arial, cỡ 12, đậm

               
                tbhoadon.Columns["Tên Khách Hàng"].Width = 130;
                tbhoadon.Columns["Địa chỉ"].Width = 120;
                tbhoadon.Columns["Số điện thoại"].Width = 120;
                tbhoadon.Columns["Tiền mua"].Width = 120;

                tbhoadon.ScrollBars = ScrollBars.None;
                tbhoadon.AllowUserToAddRows = false;

                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }
        private void btnthem_Click(object sender, EventArgs e)
        {
            string sqlThem = "INSERT INTO Khachhang VALUES( @Tenkh, @sdt , @diachi, @sotienmua)";
            SqlCommand cmd = new SqlCommand(sqlThem, con);

            if ( string.IsNullOrEmpty(txtten.Text) || string.IsNullOrEmpty(txtsdt.Text) || string.IsNullOrEmpty(txttienmua.Text) ||
                string.IsNullOrEmpty(txtdiachi.Text) )
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }
            int luong;
            if (!int.TryParse(txttienmua.Text, out luong))
            {
                MessageBox.Show("lương phải là một số nguyên hợp lệ!");
                return;
            }
            if (!long.TryParse(txtsdt.Text, out _) || txtsdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }
            // bắt lỗi trùng khi để khóa chính tự tăng
            string sqlCheck = "SELECT COUNT(*) FROM Khachhang WHERE tenkh = @tenkh AND sdt=@sdt AND diachi=@diachi ";
            using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, con))
            {
                cmdCheck.Parameters.AddWithValue("@tenkh", txtten.Text);
                cmdCheck.Parameters.AddWithValue("@sdt", txtsdt.Text);

                cmdCheck.Parameters.AddWithValue("@diachi", txtdiachi.Text);
                int count = (int)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Khách hàng đã được thêm được giao!");
                    return;
                }
            }

            cmd.Parameters.AddWithValue("Tenkh", txtten.Text);
            cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);
           
            cmd.Parameters.AddWithValue("@sotienmua", Convert.ToInt32(txttienmua.Text));
            cmd.Parameters.AddWithValue("@sdt", txtsdt.Text);


            try
            {
                cmd.ExecuteNonQuery();
                Hienthi2();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tbdoanhthu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = tbdoanhthu.Rows[e.RowIndex];

           
                txtten.Text = row.Cells[0].Value.ToString();
               
                txtsdt.Text = row.Cells[2].Value.ToString();
                txttienmua.Text = Convert.ToInt32(row.Cells[3].Value).ToString();
                txtsdt.Enabled = false;
                txtten.Enabled = false;
                txttienmua.Enabled = false;


            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Homenv home = new Homenv();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Hoadon hoadon = new Hoadon();
            hoadon.StartPosition = FormStartPosition.CenterScreen;
            hoadon.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Khachhang khachhang = new Khachhang();
            khachhang.StartPosition = FormStartPosition.CenterScreen;
            khachhang.Show();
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {

        }

        private void btnlm_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Doanhthu2 home = new Doanhthu2();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtten.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để xóa.");
                return;
            }
            string sqlXoa = "DELETE FROM Khachhang WHERE tenkh = @tenkh";
            SqlCommand cmdXoa = new SqlCommand(sqlXoa, con);
            cmdXoa.Parameters.AddWithValue("@tenkh", txtten.Text);
            cmdXoa.ExecuteNonQuery();
            Hienthi2();
        }

        private void tbhoadon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbhoadon.Rows[e.RowIndex];


                txtten.Text = row.Cells[0].Value.ToString();
                txtdiachi.Text = row.Cells[1].Value.ToString();

                txtsdt.Text = row.Cells[2].Value.ToString();
                txttienmua.Text = row.Cells[3].Value.ToString();
                txtsdt.Enabled = true;
                txtten.Enabled = true;
                txttienmua.Enabled = true;

            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtten.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.");
                return;
            }

           
            string sqlThem = "UPDATE Khachhang SET sdt = @sdt ,diachi = @diachi , sotienmua = @sotienmua  WHERE Tenkh = @Tenkh";
            SqlCommand cmd = new SqlCommand(sqlThem, con);

            if (string.IsNullOrEmpty(txtten.Text) || string.IsNullOrEmpty(txtsdt.Text) || string.IsNullOrEmpty(txttienmua.Text) ||
                string.IsNullOrEmpty(txtdiachi.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }
            int luong;
            if (!int.TryParse(txttienmua.Text, out luong))
            {
                MessageBox.Show("lương phải là một số nguyên hợp lệ!");
                return;
            }
            if (!long.TryParse(txtsdt.Text, out _) || txtsdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }
           

            cmd.Parameters.AddWithValue("Tenkh", txtten.Text);
            cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);

            cmd.Parameters.AddWithValue("@sotienmua", Convert.ToInt32(txttienmua.Text));
            cmd.Parameters.AddWithValue("@sdt", txtsdt.Text);


            try
            {
                cmd.ExecuteNonQuery();
                Hienthi2();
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

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            cbtt tt = new cbtt();
            tt.StartPosition = FormStartPosition.CenterScreen;
            tt.Show();
            this.Hide();
        }
    }
}
