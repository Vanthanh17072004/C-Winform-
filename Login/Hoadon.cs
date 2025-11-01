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
    public partial class Hoadon : Form
    {
        public Hoadon()
        {
            InitializeComponent();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDocument1 = new PrintDocument();

            // Attach the event handler for the PrintPage event
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
        }
        private PrintPreviewDialog printPreviewDialog1;
        private PrintDocument printDocument1;
        SqlConnection con;

        private void Hoadon_Load(object sender, EventArgs e)
        {

            this.Size = new Size(1300, 1000);
            string connectionString = @"Data Source=DESKTOP-66RTJSN\MSSQLSERVER01;Initial Catalog=Vattu;Integrated Security=True;Trust Server Certificate=True";
            try
            {
                con = new SqlConnection(connectionString);
                con.Open();
                Hienthi();
                Hienthi2();
                Hienthi3();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl" + ex.Message);
            }
        }
        public void Hienthi()
        {
            string sqlSelect = "SELECT * FROM Sanpham ";
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                // Định nghĩa các cột cho DataTable
                dt.Columns.Add("Mã sản phẩm", typeof(string));
                dt.Columns.Add("Tên", typeof(string));
              
                dt.Columns.Add("Số lượng", typeof(decimal));
                dt.Columns.Add("Giá", typeof(string));

                // Thêm dữ liệu vào DataTable
                while (dr.Read())
                {
                    dt.Rows.Add(
                        dr["masp"].ToString(),
                        dr["tensp"].ToString(),
                     
                        Convert.ToInt32(dr["soluong"]),
                        Convert.ToInt32(dr["gia"])
                    );
                }

                tbsp.DataSource = dt;
                tbsp.AllowUserToAddRows = false;
                // Đặt DataSource cho DataGridView
              


                tbsp.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbsp.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbsp.EnableHeadersVisualStyles = false;
                tbsp.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

                tbsp.Columns["Mã sản phẩm"].Width = 120;
                tbsp.Columns["Tên"].Width = 150;
           
                tbsp.Columns["Số lượng"].Width = 100;
                tbsp.Columns["Giá"].Width = 120;




                tbsp.ScrollBars = ScrollBars.None;
              

                tbsp.AllowUserToAddRows = false;
               

                dr.Close();

              
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);
            }
        }
        private int totalThanhTien = 0;

        public void Hienthi2()
        {
            string sqlSelect = "SELECT * FROM Hoadonct"; // Select data from the table
            SqlCommand cmd = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();

                // Add columns including thanhTien (calculated dynamically)
                dt.Columns.Add("Mã sản phẩm", typeof(string));
                dt.Columns.Add("Tên sản phẩm", typeof(string));
                dt.Columns.Add("Số lượng", typeof(int));
                dt.Columns.Add("Thành tiền", typeof(int)); // This column is calculated, not from DB

                // Reset totalThanhTien
                totalThanhTien = 0;

                while (dr.Read())
                {
                    int gia = Convert.ToInt32(dr["gia"]);
                    int soluong = Convert.ToInt32(dr["soluong"]);
                    int thanhTien = soluong * gia; // Dynamically calculate 'Thành tiền'

                    totalThanhTien += thanhTien; // Cộng dồn vào tổng 'Thành tiền'


                    dt.Rows.Add(
                        dr["masp"].ToString(),
                        dr["tensp"].ToString(),
                        soluong,
                        thanhTien // Display calculated 'Thành tiền'
                    );
                }
                tbtinh.DataSource = dt;
                tbtinh.AllowUserToAddRows = false;
               



                tbtinh.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbtinh.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbtinh.EnableHeadersVisualStyles = false;

                tbtinh.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);

                tbtinh.Columns["Mã sản phẩm"].Width = 100;
                tbtinh.Columns["Tên sản phẩm"].Width = 130;
                tbtinh.Columns["Số lượng"].Width = 80;
               
                tbtinh.Columns["Thành tiền"].Width = 130;




                tbtinh.ScrollBars = ScrollBars.None;


                tbtinh.AllowUserToAddRows = false;

               


                dr.Close();
              
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối csdl: " + ex.Message);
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

                // Thêm các cột vào DataTable
                dt.Columns.Add("Tên Khách Hàng", typeof(string));
                dt.Columns.Add("Ngày mua", typeof(string));
                dt.Columns.Add("Số điện thoại", typeof(string));
                dt.Columns.Add("Thành tiền", typeof(int));

                while (dr.Read())
                {
                    // Đọc thông tin từ bảng Hoadon
                    string tenkh = dr["tenkh"].ToString();
                    string ngaymua = dr["ngaymua"].ToString();
                    string sdt = dr["sdt"].ToString();
                    int thanhTien = Convert.ToInt32(dr["thanhtien"]);

                    // Thêm một dòng vào DataTable
                    dt.Rows.Add(tenkh, ngaymua, sdt, thanhTien);
                }

                tbdoanhthu.DataSource = dt;
                tbdoanhthu.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                tbdoanhthu.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                tbdoanhthu.EnableHeadersVisualStyles = false;


                tbdoanhthu.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold); // Font chữ Arial, cỡ 12, đậm




                tbdoanhthu.Columns["Tên Khách Hàng"].Width = 130;
                tbdoanhthu.Columns["Ngày mua"].Width = 130;
                tbdoanhthu.Columns["Số điện thoại"].Width = 120;
                tbdoanhthu.Columns["Thành tiền"].Width = 130;


                tbdoanhthu.ScrollBars = ScrollBars.None;
                tbdoanhthu.AllowUserToAddRows = false;
           
                dr.Close(); // Đóng SqlDataReader
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }



        private void tbsp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = tbsp.Rows[e.RowIndex];

                txtma.Text = row.Cells[0].Value.ToString();
                txtten.Text = row.Cells[1].Value.ToString();
                txtsoluong.Text = Convert.ToInt32(row.Cells[2].Value).ToString();
                txtgia.Text = Convert.ToInt32(row.Cells[3].Value).ToString();
                txtma.Enabled = false;
                txtten.Enabled = false;
                txtgia.Enabled = false;



            }
        }


        private void btnthem_Click(object sender, EventArgs e)
        {
            string tenkh = txtkhack.Text.Trim(); // Lấy tên khách hàng từ TextBox và loại bỏ khoảng trắng
            string ngaymua = datenm.Value.ToString("yyyy-MM-dd"); // Lấy ngày mua từ DateTimePicker (định dạng ngày theo kiểu yyyy-MM-dd)
            string sdt = txtdt.Text.Trim(); // Lấy số điện thoại từ TextBox

            // Kiểm tra các trường nhập không được để trống
            if (string.IsNullOrEmpty(tenkh) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Không được để trống thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return; // Thoát phương thức nếu có trường rỗng
            }
            if (!long.TryParse(txtdt.Text, out _) || txtdt.Text.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là một số và có độ dài 10 chữ số!");
                return;
            }
            // Tính toán thành tiền từ bảng chi tiết hóa đơn (Hoadonct)
            int thanhTien = 0;
            string sqlSelect = "SELECT * FROM Hoadonct"; // Chọn tất cả các dữ liệu từ Hoadonct
            SqlCommand cmdSelect = new SqlCommand(sqlSelect, con);

            try
            {
                SqlDataReader dr = cmdSelect.ExecuteReader();
                while (dr.Read())
                {
                    // Tính tổng thành tiền từ các sản phẩm trong Hoadonct
                    int gia = Convert.ToInt32(dr["gia"]);
                    int soluong = Convert.ToInt32(dr["soluong"]);
                    thanhTien += gia * soluong; // Tính tổng thành tiền cho hóa đơn
                }
                dr.Close(); // Đóng SqlDataReader sau khi lấy hết dữ liệu
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
                return;
            }

            // Chèn dữ liệu vào bảng Hoadon
            string sqlThemHoadon = "INSERT INTO Hoadon (tenkh, ngaymua, sdt, thanhtien) " +
                                   "VALUES(@tenkh, @ngaymua, @sdt, @thanhtien)";

            SqlCommand cmdInsertHoadon = new SqlCommand(sqlThemHoadon, con);
            cmdInsertHoadon.Parameters.AddWithValue("@tenkh", tenkh);
            cmdInsertHoadon.Parameters.AddWithValue("@ngaymua", ngaymua);
            cmdInsertHoadon.Parameters.AddWithValue("@sdt", sdt);
            cmdInsertHoadon.Parameters.AddWithValue("@thanhtien", thanhTien);

            try
            {
                cmdInsertHoadon.ExecuteNonQuery(); // Thực thi câu lệnh insert vào bảng Hoadon

                // Gọi lại phương thức Hienthi3 để hiển thị thông tin đã thêm vào bảng Hoadon
                Hienthi3();

                // Thông báo thành công
                MessageBox.Show("Thêm hóa đơn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu vào bảng Hoadon: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string masp = txtma.Text;
            string tensp = txtten.Text;
            int gia = Convert.ToInt32(txtgia.Text);
            int soluong = Convert.ToInt32(txtsoluong.Text);

            // Only insert the relevant fields into the database (no thanhTien)
            string sqlThem = "INSERT INTO Hoadonct (masp, tensp, gia, soluong) " +
                             "VALUES(@masp, @tensp, @gia, @soluong)";

            SqlCommand cmd = new SqlCommand(sqlThem, con);

            cmd.Parameters.AddWithValue("@masp", masp);
            cmd.Parameters.AddWithValue("@tensp", tensp);
            cmd.Parameters.AddWithValue("@gia", gia);
            cmd.Parameters.AddWithValue("@soluong", soluong);

            try
            {
                cmd.ExecuteNonQuery(); // Execute the insert query
                Hienthi2(); // Refresh the DataGridView to show updated data

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message);
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {

            // Kiểm tra xem có dòng nào được chọn không
            if (tbdoanhthu.SelectedRows.Count > 0)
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
            if (tbdoanhthu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn từ DataGridView.");
                return;
            }

            // Lấy dòng đã chọn từ DataGridView tbdoanhthu
            var row = tbdoanhthu.SelectedRows[0];

            // In tiêu đề "Hóa đơn Xuất hàng" ở giữa
            string title = "Siêu Thị MINI +";
            Font titleFont = new Font("Century Gothic", 30, FontStyle.Bold);
            SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
            float titleX = (e.PageBounds.Width - titleSize.Width) / 2; // Căn giữa tiêu đề
            e.Graphics.DrawString(title, titleFont, Brushes.Red, titleX, 30);

            int yPos = 100; // Vị trí dòng đầu tiên dưới tiêu đề

            // In thông tin khách hàng
            Font infoFont = new Font("Century Gothic", 20, FontStyle.Bold);
            if (row.Cells[0].Value != null)
            {
                e.Graphics.DrawString("Tên khách hàng: " + row.Cells[0].Value.ToString(), infoFont, Brushes.Black, new Point(100, yPos));
                yPos += 40;
            }
            if (row.Cells[1].Value != null)
            {
                e.Graphics.DrawString("Ngày mua: " + row.Cells[1].Value.ToString(), infoFont, Brushes.Black, new Point(100, yPos));
                yPos += 40;
            }
            if (row.Cells[2].Value != null)
            {
                e.Graphics.DrawString("Số điện thoại: " + row.Cells[2].Value.ToString(), infoFont, Brushes.Black, new Point(100, yPos));
                yPos += 40;
            }

            string mahoadonct = row.Cells[3].Value?.ToString();
            if (string.IsNullOrEmpty(mahoadonct))
            {
                MessageBox.Show("Không tìm thấy mã hóa đơn.");
                return;
            }

            yPos += 20; // Khoảng cách trước danh sách sản phẩm

            // In tiêu đề "Danh sách sản phẩm"
            e.Graphics.DrawString("Danh sách sản phẩm:", infoFont, Brushes.Black, new Point(100, yPos));
            yPos += 50; // Khoảng cách sau tiêu đề

            // In tiêu đề cột sản phẩm
            Font columnFont = new Font("Century Gothic", 18, FontStyle.Bold);
            e.Graphics.DrawString("Tên SP", columnFont, Brushes.Black, new Point(100, yPos));
            e.Graphics.DrawString("Số lượng", columnFont, Brushes.Black, new Point(300, yPos));
            e.Graphics.DrawString("Thành tiền", columnFont, Brushes.Black, new Point(500, yPos));
            yPos += 40; // Khoảng cách xuống dòng sản phẩm

            // Kẻ đường line dưới tiêu đề cột
            e.Graphics.DrawLine(Pens.Black, 100, yPos, 700, yPos);
            yPos += 10;

            // In các sản phẩm
            Font productFont = new Font("Century Gothic", 16, FontStyle.Regular);
            foreach (DataGridViewRow productRow in tbtinh.Rows)
            {
                if (productRow.IsNewRow) continue; // Bỏ dòng mới trống

                string tensp = productRow.Cells["Tên sản phẩm"].Value?.ToString() ?? "";
                int soluong = Convert.ToInt32(productRow.Cells["Số lượng"].Value ?? 0);
                int thanhTien = Convert.ToInt32(productRow.Cells["Thành tiền"].Value ?? 0);

                e.Graphics.DrawString(tensp, productFont, Brushes.Black, new Point(100, yPos));
                e.Graphics.DrawString(soluong.ToString(), productFont, Brushes.Black, new Point(300, yPos));
                e.Graphics.DrawString(thanhTien.ToString("C"), productFont, Brushes.Black, new Point(500, yPos));

                yPos += 30; // Khoảng cách giữa các sản phẩm
            }

            yPos += 20; // Khoảng cách trước tổng tiền

            // Tính tổng tiền
            decimal totalAmount = 0;
            foreach (DataGridViewRow productRow in tbtinh.Rows)
            {
                if (productRow.IsNewRow) continue;
                totalAmount += Convert.ToDecimal(productRow.Cells["Thành tiền"].Value ?? 0);
            }

            // In tổng tiền
            Font totalFont = new Font("Century Gothic", 24, FontStyle.Bold);
            string totalText = "Tổng tiền: " + totalAmount.ToString("C");
            SizeF totalSize = e.Graphics.MeasureString(totalText, totalFont);
            float totalX = (e.PageBounds.Width - totalSize.Width) / 2;
            e.Graphics.DrawString(totalText, totalFont, Brushes.Red, totalX, yPos);
        }

        private void tbsp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tbtinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
              
                string mahoadon = tbtinh.Rows[e.RowIndex].Cells[0].Value.ToString();

              
                string sqlXoa = "DELETE FROM Hoadonct WHERE masp = @masp";

               
                using (SqlCommand cmdXoa = new SqlCommand(sqlXoa, con))
                {
                   
                    cmdXoa.Parameters.AddWithValue("@masp", mahoadon);

                    try
                    {
                        // Thực thi câu lệnh xóa
                        cmdXoa.ExecuteNonQuery();
                      

                     
                        Hienthi2(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message);
                    }
                }
            }

            }

      
        private void label10_Click(object sender, EventArgs e)
        {
            
        }

       

        private void tbdoanhthu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
         
            if (e.RowIndex >= 0)  
            {
                string thanhTien = tbdoanhthu.Rows[e.RowIndex].Cells["Thành Tiền"].Value.ToString();

                
                label11.Text = "Tổng Tiền: " + thanhTien + " VND ";
            }

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            Homenv home = new Homenv();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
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
                    dt.Columns.Add("Tên", typeof(string));
                  
                    dt.Columns.Add("Số lượng", typeof(decimal));
                    dt.Columns.Add("Giá", typeof(string));

                    // Thêm dữ liệu vào DataTable
                    while (dr.Read())
                    {
                        dt.Rows.Add(
                            dr["masp"].ToString(),
                            dr["tensp"].ToString(),
                          
                            Convert.ToInt32(dr["soluong"]),
                            Convert.ToInt32(dr["gia"])
                        );
                    }

                    tbsp.DataSource = dt;
                    tbsp.AllowUserToAddRows = false;
                    // Đặt DataSource cho DataGridView



                    tbsp.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Teal;
                    tbsp.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    tbsp.EnableHeadersVisualStyles = false;
                    tbsp.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                    tbsp.Columns["Mã sản phẩm"].Width = 120;
                    tbsp.Columns["Tên"].Width = 150;

                    tbsp.Columns["Số lượng"].Width = 100;
                    tbsp.Columns["Giá"].Width = 120;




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

        private void button2_Click(object sender, EventArgs e)
        {
            txtma.Clear();
            txtten.Clear();
            txtgia.Clear();
            txtkhack.Clear();
           txtsoluong.Clear();
            txtdt.Clear();
          
            cbsp.SelectedIndex = -1;
            Hienthi();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Doanhthu2 home = new Doanhthu2();
            home.StartPosition = FormStartPosition.CenterScreen;
            home.Show();
            this.Hide();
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




