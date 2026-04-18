using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NguyenHuuLuan_233092_DH23TIN02
{
    public partial class frmDocGia : Form
    {
        SqlConnection con;
        public frmDocGia()
        {
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MADG as 'Mã DG', HOTENDG as 'Họ tên', GIOITINH as 'Giới tính', NGAYSINH as 'Ngày sinh', DIACHI as 'Địa chỉ', SDT as 'Số điện thoại' FROM DOCGIA";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTTDocGia.DataSource = dt;
                dgvTTDocGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        bool KiemTraTrungSDT(string sdt, string maDG = "")
        {
            con = ChuoiKN.GetConnection();
            string sql = "SELECT COUNT(*) FROM DOCGIA WHERE SDT = '" + sdt + "'";
            if (maDG != "")
            {
                sql += " AND MADG <> '" + maDG + "'";
            }

            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows[0][0].ToString() != "0") return true; 
            return false;
        }
        private string TaoMaDg(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string maMoi = "DG01";

            string sql = "SELECT MAX(CAST(SUBSTRING(MADG, 3, LEN(MADG)) AS INT)) FROM DOCGIA";
            SqlCommand cmd = new SqlCommand(sql, connection);
            object ketQua = cmd.ExecuteScalar();

            if (ketQua != DBNull.Value && ketQua != null)
            {
                int soHienTai = Convert.ToInt32(ketQua);
                int soTiepTheo = soHienTai + 1;
                maMoi = "DG" + soTiepTheo.ToString("00");
            }

            return maMoi;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenDG.Text == "" || txtSDT.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên và SĐT!");
                return;
            }
            if (KiemTraTrungSDT(txtSDT.Text))
            {
                MessageBox.Show("Số điện thoại này đã được sử dụng bởi độc giả khác!");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {            
                    con.Open();
                    string MaDG = TaoMaDg(con);
                    string hoten = txtTenDG.Text.Trim();
                    string gt = cboGioiTinh.Text.Trim();
                    string ngaysinh = dtpNgaySinh.Value.ToString();
                    string dc = txtDiaChi.Text.Trim();
                    string sdt = txtSDT.Text.Trim();
                    string sql = "INSERT INTO DOCGIA(MADG, HOTENDG, GIOITINH, NGAYSINH, DIACHI, SDT) VALUES(@MaDG, @hoten, @gt, @ngaysinh, @dc, @sdt)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@MaDG", MaDG);
                    cmd.Parameters.AddWithValue("@hoten", hoten);
                    cmd.Parameters.AddWithValue("@gt", gt);
                    cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
                    cmd.Parameters.AddWithValue("@dc", dc);
                    cmd.Parameters.AddWithValue("@sdt", sdt);
                   int r= (int)cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        MessageBox.Show("Thêm thành công!");
                    }
                    load_dgv();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaDG.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 độc giả trong bảng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa độc giả này và TẤT CẢ dữ liệu liên quan (Phiếu trả, Phiếu mượn, Thẻ) không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    con = ChuoiKN.GetConnection();
                    con.Open();
                    string maDG = txtMaDG.Text.Trim();

                    string sqlXoaCTPM = "DELETE FROM CHITIETPHIEUMUON WHERE MAPM IN (SELECT MAPM FROM PHIEUMUON WHERE MATHE IN (SELECT MATHE FROM THETHUVIEN WHERE MADG = '" + maDG + "'))";
                    SqlCommand cmd1 = new SqlCommand(sqlXoaCTPM, con);
                    cmd1.ExecuteNonQuery();

                    string sqlXoaPT = "DELETE FROM PHIEUTRA WHERE MAPM IN (SELECT MAPM FROM PHIEUMUON WHERE MATHE IN (SELECT MATHE FROM THETHUVIEN WHERE MADG = '" + maDG + "'))";
                    SqlCommand cmdMoi = new SqlCommand(sqlXoaPT, con);
                    cmdMoi.ExecuteNonQuery();

                    string sqlXoaPM = "DELETE FROM PHIEUMUON WHERE MATHE IN (SELECT MATHE FROM THETHUVIEN WHERE MADG = '" + maDG + "')";
                    SqlCommand cmd2 = new SqlCommand(sqlXoaPM, con);
                    cmd2.ExecuteNonQuery();

                    string sqlXoaThe = "DELETE FROM THETHUVIEN WHERE MADG = '" + maDG + "'";
                    SqlCommand cmd3 = new SqlCommand(sqlXoaThe, con);
                    cmd3.ExecuteNonQuery();

                    string sqlXoaDG = "DELETE FROM DOCGIA WHERE MADG = '" + maDG + "'";
                    SqlCommand cmd4 = new SqlCommand(sqlXoaDG, con);
                    cmd4.ExecuteNonQuery();

                    MessageBox.Show("Đã xóa xong toàn bộ thông tin độc giả!");
                    load_dgv();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaDG.Text == "") return;

            if (KiemTraTrungSDT(txtSDT.Text, txtMaDG.Text))
            {
                MessageBox.Show("Số điện thoại này đã tồn tại ở một độc giả khác!");
                return;
            }

            try
            {
                con = ChuoiKN.GetConnection();
                con.Open();
                string sql = "UPDATE DOCGIA SET HOTENDG = N'" + txtTenDG.Text + "', GIOITINH = N'" + cboGioiTinh.Text + "', NGAYSINH = '" + dtpNgaySinh.Value.ToString("yyyy-MM-dd") + "', DIACHI = N'" + txtDiaChi.Text + "', SDT = '" + txtSDT.Text + "' WHERE MADG = '" + txtMaDG.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật thành công!");
                load_dgv();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvTTDocGia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaDG.Text = dgvTTDocGia.Rows[i].Cells[0].Value.ToString();
                txtTenDG.Text = dgvTTDocGia.Rows[i].Cells[1].Value.ToString();
                cboGioiTinh.Text = dgvTTDocGia.Rows[i].Cells[2].Value.ToString();

                if (dgvTTDocGia.Rows[i].Cells[3].Value != DBNull.Value)
                {
                    dtpNgaySinh.Value = Convert.ToDateTime(dgvTTDocGia.Rows[i].Cells[3].Value);
                }

                txtDiaChi.Text = dgvTTDocGia.Rows[i].Cells[4].Value.ToString();
                txtSDT.Text = dgvTTDocGia.Rows[i].Cells[5].Value.ToString();
            }
        }

        private void frmDocGia_Load(object sender, EventArgs e)
        {
            load_dgv();
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("NAM");
            cboGioiTinh.Items.Add("NU");
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            txtMaDG.ReadOnly = true;
            txtMaDG.BackColor = Color.LightGray;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaDG.Text = " ";
            txtDiaChi.Text = " ";
            txtSDT.Text = " ";
            txtTenDG.Text = " ";
            cboGioiTinh.Text = " ";

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
