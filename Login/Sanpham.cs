using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace Login
{
    public partial class Sanpham : Form
    {
        public Sanpham()
        {
            InitializeComponent();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new PrintDocument();

            // Attach the event handler for the PrintPage event
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
        }

        SqlConnection con;
        private PrintPreviewDialog printPreviewDialog1;
        private PrintDocument printDocument1;
        private void Sanpham_Load(object sender, EventArgs e)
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
                dt.Columns.Add("Ngày nhập", typeof(string));
                while (dr.Read())
                {
                    dt.Rows.Add(
                        dr["masp"].ToString(),
                        dr["manhacc"].ToString(),
                        dr["tensp"].ToString(),
                        dr["loai"].ToString(),
                        Convert.ToDecimal(dr["soluong"]),
                        Convert.ToDecimal(dr["gia"]),
                       Convert.ToDateTime(dr["ngaynhap"]).ToString("dd/MM/yyyy")
                    );
                }

                // Đặt DataSource cho DataGridView
                tbsp.DataSource = dt;


                tbsp.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbsp.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbsp.EnableHeadersVisualStyles = false;
                tbsp.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

                tbsp.Columns["Mã sản phẩm"].Width = 120;
                tbsp.Columns["Mã nhà cc"].Width = 120;
                tbsp.Columns["Tên"].Width = 130;
                tbsp.Columns["Loại"].Width = 120;
                tbsp.Columns["Ngày nhập"].Width = 150;




                tbsp.ScrollBars = ScrollBars.None;
                tbsp.AllowUserToAddRows = false;

                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);


            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string sqlThem = "INSERT INTO Sanpham VALUES(@masp, @manhacc, @tensp, @loai, @soluong, @gia,@ngaynhap)";
            SqlCommand cmd = new SqlCommand(sqlThem, con);
            if (string.IsNullOrEmpty(txtma.Text) || string.IsNullOrEmpty(txtten.Text) ||
            string.IsNullOrEmpty(txtgia.Text) || string.IsNullOrEmpty(txtsl.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }

            int gia;
            int soluong;

            if (!int.TryParse(txtgia.Text, out gia))
            {
                MessageBox.Show("Giá phải là một số nguyên hợp lệ!");
                return;
            }

            if (!int.TryParse(txtsl.Text, out soluong))
            {
                MessageBox.Show("Số lượng phải là một số nguyên hợp lệ!");
                return;
            }
            //  if (soluong > 100)
            //{
            // MessageBox.Show("Số lượng không được vượt quá 100!");
            //return;
            // }

            cmd.Parameters.AddWithValue("masp", txtma.Text);
            cmd.Parameters.AddWithValue("manhacc", cbnhacc.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("tensp", txtten.Text);
            cmd.Parameters.AddWithValue("loai", cbcv.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@soluong", Convert.ToInt32(txtsl.Text));
            cmd.Parameters.AddWithValue("@gia", Convert.ToInt32(txtgia.Text));
            cmd.Parameters.AddWithValue("ngaynhap", datenm.Value);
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

                else if (ex.Number == 547)
                {
                    MessageBox.Show("Mã nhà cung cấp không tồn tại!");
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
            string sqlXoa = "DELETE FROM Sanpham WHERE masp = @masp";
            SqlCommand cmdXoa = new SqlCommand(sqlXoa, con);
            cmdXoa.Parameters.AddWithValue("@masp", txtma.Text);
            cmdXoa.ExecuteNonQuery();
            Hienthi();
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtma.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.");
                return;
            }
            if (string.IsNullOrEmpty(txtma.Text) || string.IsNullOrEmpty(txtten.Text) ||
          string.IsNullOrEmpty(txtgia.Text) || string.IsNullOrEmpty(txtsl.Text))
            {
                MessageBox.Show("Không được để trống các trường!");
                return;
            }

            int gia;
            int soluong;

            if (!int.TryParse(txtgia.Text, out gia))
            {
                MessageBox.Show("Giá phải là một số nguyên hợp lệ!");
                return;
            }

            if (!int.TryParse(txtsl.Text, out soluong))
            {
                MessageBox.Show("Số lượng phải là một số nguyên hợp lệ!");
                return;
            }
            //  if (soluong > 100)
            //{
            // MessageBox.Show("Số lượng không được vượt quá 100!");
            //return;
            // }


            string sqlSua = "UPDATE Sanpham SET manhacc = @manhacc , tensp = @tensp, loai = @loai,soluong = @soluong, gia = @gia ,ngaynhap = @ngaynhap WHERE masp = @masp";
            SqlCommand cmd = new SqlCommand(sqlSua, con);

            // Thêm tham số vào câu lệnh SQL
            cmd.Parameters.AddWithValue("masp", txtma.Text);
            cmd.Parameters.AddWithValue("manhacc", cbnhacc.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("tensp", txtten.Text);
            cmd.Parameters.AddWithValue("loai", cbcv.SelectedItem.ToString());

            cmd.Parameters.AddWithValue("@soluong", Convert.ToInt32(txtsl.Text));
            cmd.Parameters.AddWithValue("@gia", Convert.ToInt32(txtgia.Text));
            cmd.Parameters.AddWithValue("ngaynhap", datenm.Value);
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

                else if (ex.Number == 547)
                {
                    MessageBox.Show("Mã nhà cung cấp không tồn tại!");
                }
                else
                {
                    MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message);
                }
            }

        }

        private void tbsp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbsp.Rows[e.RowIndex];

                // Sử dụng chỉ mục cột thay vì tên cột (giả sử các cột ở vị trí 0, 1, 2...)
                txtma.Text = row.Cells[0].Value.ToString();  // Cột "manv" (Giả sử là cột 0)
                txtten.Text = row.Cells[2].Value.ToString();  // Cột "tennv" (Giả sử là cột 1)
                cbnhacc.SelectedItem = row.Cells[1].Value.ToString();  // Cột "diachi" (Giả sử là cột 2)
                cbcv.SelectedItem = row.Cells[3].Value.ToString();
                txtsl.Text = Convert.ToInt32(row.Cells[4].Value).ToString();
                txtgia.Text = Convert.ToInt32(row.Cells[5].Value).ToString();
                DateTime ngaynhap;
                if (DateTime.TryParse(row.Cells[6].Value.ToString(), out ngaynhap))
                {
                    datenm.Value = ngaynhap;
                }

            }

        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            string sqlTim = "SELECT* FROM Sanpham WHERE masp = @masp";
            SqlCommand cmd = new SqlCommand(sqlTim, con);
            cmd.Parameters.AddWithValue("masp", txttim.Text);
            cmd.ExecuteNonQuery();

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



                tbsp.ScrollBars = ScrollBars.Both;


                tbsp.AllowUserToAddRows = false;
                dr.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);


            }


        }

        private void btnlm_Click(object sender, EventArgs e)
        {
            txtma.Clear();
            txtten.Clear();
            txtgia.Clear();
            txtsl.Clear();
            txttim.Clear();
            cbcv.SelectedIndex = -1;
            cbnhacc.SelectedIndex = -1;
            Hienthi();
        }












        private void menuhome_Click_1(object sender, EventArgs e)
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
            this.Hide();
        }

        private void menutaikhoan_Click_1(object sender, EventArgs e)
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

        private void exit_Click_1(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Doanhthu home = new Doanhthu();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }

        private void menunhacc_Click_1(object sender, EventArgs e)
        {
            Nhacc cc = new Nhacc();
            cc.StartPosition = FormStartPosition.CenterScreen;
            cc.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sqlTim = "SELECT * FROM Sanpham WHERE masp = @masp"; // Câu lệnh SQL tìm kiếm sản phẩm theo MASP
            SqlCommand cmd = new SqlCommand(sqlTim, con);

            // Kiểm tra nếu TextBox tìm kiếm không rỗng
            if (!string.IsNullOrEmpty(txttim.Text))
            {
                cmd.Parameters.AddWithValue("@MASP", txttim.Text);  // Thêm tham số MASP vào câu lệnh SQL

                try
                {
                    SqlDataReader dr = cmd.ExecuteReader(); // Chỉ cần gọi ExecuteReader để đọc dữ liệu từ cơ sở dữ liệu
                    DataTable dt = new DataTable();

                    // Thêm các cột vào DataTable
                    dt.Columns.Add("Mã sản phẩm", typeof(string));
                    dt.Columns.Add("Mã nhà cc", typeof(string));
                    dt.Columns.Add("Tên", typeof(string));
                    dt.Columns.Add("Loại", typeof(string));
                    dt.Columns.Add("Số lượng", typeof(decimal));
                    dt.Columns.Add("Giá", typeof(decimal));
                    dt.Columns.Add("Ngày nhập", typeof(string));
                    // Đọc dữ liệu từ SqlDataReader và thêm vào DataTable
                    while (dr.Read())
                    {
                        dt.Rows.Add(
                            dr["masp"].ToString(),
                            dr["manhacc"].ToString(),
                            dr["tensp"].ToString(),
                            dr["loai"].ToString(),
                            Convert.ToDecimal(dr["soluong"]),
                            Convert.ToDecimal(dr["gia"]),
                             Convert.ToDateTime(dr["ngaynhap"]).ToString("dd/MM/yyyy")
                        );
                    }

                    // Đặt DataSource cho DataGridView
                    tbsp.DataSource = dt;

                    // Tùy chỉnh giao diện DataGridView
                    tbsp.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                    tbsp.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    tbsp.EnableHeadersVisualStyles = false;
                    tbsp.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

                    // Thiết lập chiều rộng cột

                    tbsp.Columns["Mã sản phẩm"].Width = 120;
                    tbsp.Columns["Mã nhà cc"].Width = 120;
                    tbsp.Columns["Tên"].Width = 130;
                    tbsp.Columns["Loại"].Width = 120;
                    tbsp.Columns["Ngày nhập"].Width = 150;


                    // Tùy chọn cuộn cho DataGridView
                    tbsp.ScrollBars = ScrollBars.None;

                    // Không cho phép thêm dòng mới vào DataGridView
                    tbsp.AllowUserToAddRows = false;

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

        private void btnin_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (tbsp.SelectedRows.Count > 0)
            {
                // Bind document cho PrintPreviewDialog
                printPreviewDialog1.Document = printDocument1;

                // Hiển thị hộp thoại xem trước bản in
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print(); // Tiến hành in nếu người dùng chọn OK
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in.");
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (tbsp.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn từ DataGridView.");
                return;
            }

            // In tiêu đề "Hóa đơn Nhập Hàng" ở giữa
            string title = "Hóa đơn Nhập Hàng";
            Font titleFont = new Font("Century Gothic", 30, FontStyle.Bold);
            SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
            float titleX = (e.PageBounds.Width - titleSize.Width) / 2;  // Căn giữa tiêu đề
            e.Graphics.DrawString(title, titleFont, Brushes.Red, titleX, 30);

            // Khởi tạo vị trí y bắt đầu cho các thông tin sau tiêu đề
            float yPos = 100;
            int rowCount = 0;  // Biến đếm số dòng đã in
            decimal totalAmount = 0;  // Biến để tính tổng tiền

            // Lặp qua các dòng đã chọn
            foreach (DataGridViewRow row in tbsp.SelectedRows)
            {
                // Kiểm tra nếu không còn đủ không gian trên trang
                if (yPos + 30 * 7 > e.PageBounds.Height)  // Kiểm tra nếu in hết các thông tin sẽ vượt quá trang
                {
                    e.HasMorePages = true;
                    return;
                }

                // In thông tin sản phẩm: Mã sản phẩm, Mã nhà cung cấp, Tên, Loại, Số lượng, Giá, Ngày nhập
                if (row.Cells[0].Value != null)
                {
                    e.Graphics.DrawString("Mã sản phẩm: " + row.Cells[0].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                if (row.Cells[1].Value != null)
                {
                    e.Graphics.DrawString("Mã nhà cung cấp: " + row.Cells[1].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                if (row.Cells[2].Value != null)
                {
                    e.Graphics.DrawString("Tên: " + row.Cells[2].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                if (row.Cells[3].Value != null)
                {
                    e.Graphics.DrawString("Loại: " + row.Cells[3].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                if (row.Cells[4].Value != null)
                {
                    e.Graphics.DrawString("Số lượng: " + row.Cells[4].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                if (row.Cells[5].Value != null)
                {
                    e.Graphics.DrawString("Giá: " + row.Cells[5].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                if (row.Cells[6].Value != null) // Giả sử cột 6 là "Ngày nhập"
                {
                    e.Graphics.DrawString("Ngày nhập: " + row.Cells[6].Value.ToString(), new Font("Century Gothic", 20, FontStyle.Bold), Brushes.Black, new PointF(100, yPos));
                    yPos += 30; // Tăng vị trí y sau khi in
                }

                // Tính tổng tiền (Giá * Số lượng)
                if (row.Cells[4].Value != null && row.Cells[5].Value != null)
                {
                    decimal quantity = Convert.ToDecimal(row.Cells[4].Value);
                    decimal price = Convert.ToDecimal(row.Cells[5].Value);
                    totalAmount += quantity * price;  // Cộng dồn vào tổng tiền
                }

                rowCount++;
                yPos += 20;
            }

            // In tổng tiền
            e.Graphics.DrawString("Tổng tiền: " + totalAmount.ToString("C"), new Font("Century Gothic", 30, FontStyle.Bold), Brushes.Red, new PointF(100, yPos));
            yPos += 40; // Tăng khoảng cách sau khi in tổng tiền

            // Kiểm tra để quyết định có tiếp tục in trang khác không
            if (rowCount == 0 || yPos <= e.PageBounds.Height)
            {
                e.HasMorePages = false;  // Dừng việc in tiếp
            }
            else
            {
                e.HasMorePages = true; // Tiếp tục in nếu còn nhiều dòng
            }



        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Doanhthu3 home = new Doanhthu3();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
        }
    }
    }

   
    

