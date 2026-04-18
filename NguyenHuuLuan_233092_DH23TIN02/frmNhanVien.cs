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
    public partial class frmNhanVien : Form
    {
        SqlConnection con;
        public frmNhanVien()
        {
            this.Dock = DockStyle.Fill;
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MANV as 'Mã NV', TENNV as 'Tên nhân viên', GIOITINH as 'Giới tính', NGAYSINH as 'Ngày sinh', SDT as 'Số điện thoại', DIACHI as 'Địa chỉ' FROM NHANVIEN";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDMNV.DataSource = dt;
                dgvDMNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        bool KiemTraTrungSDT(string sdt, string maNV = "")
        {
            con = ChuoiKN.GetConnection();
            string sql = "SELECT COUNT(*) FROM NHANVIEN WHERE SDT = '" + sdt + "'";
            if (maNV != "")
            {
                sql += " AND MANV <> '" + maNV + "'";
            }

            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows[0][0].ToString() != "0") return true; 
            return false;
        }

        private string TaoMaNv(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string maMoi = "NV01";
            string sql = "SELECT MAX(CAST(SUBSTRING(MANV, 3, LEN(MANV)) AS INT)) FROM NHANVIEN";
            SqlCommand cmd = new SqlCommand(sql, connection);
            object ketQua = cmd.ExecuteScalar();

            if (ketQua != DBNull.Value && ketQua != null)
            {
                int soHienTai = Convert.ToInt32(ketQua);
                int soTiepTheo = soHienTai + 1;
                maMoi = "NV" + soTiepTheo.ToString("00");
            }

            return maMoi;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            load_dgv();
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("NAM");
            cboGioiTinh.Items.Add("NU");
            cboGioiTinh.SelectedIndex = 0;

            dtpkNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpkNgaySinh.CustomFormat = "dd/MM/yyyy";

            txtMaNV.ReadOnly = true;
            txtMaNV.BackColor = Color.LightGray;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenNV.Text == "" || txtSDTNV.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên và SĐT!");
                return;
            }

            if (KiemTraTrungSDT(txtSDTNV.Text))
            {
                MessageBox.Show("Số điện thoại này đã được sử dụng bởi nhân viên khác!");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string MaNV = TaoMaNv(con);
                    string hoten = txtTenNV.Text.Trim();
                    string gt = cboGioiTinh.Text.Trim();
                    string ngaysinh = dtpkNgaySinh.Value.ToString("yyyy-MM-dd"); 
                    string dc = txtDiaChi.Text.Trim();
                    string sdt = txtSDTNV.Text.Trim();
                    string macv = "CV02";
                    string tentk = "admin";
                    string sql = "INSERT INTO NHANVIEN(MANV, TENNV, GIOITINH, NGAYSINH, DIACHI, SDT, MACV, TENTK) VALUES(@MaNV, @hoten, @gt, @ngaysinh, @dc, @sdt, @macv, @tentk)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@MaNV", MaNV);
                    cmd.Parameters.AddWithValue("@hoten", hoten);
                    cmd.Parameters.AddWithValue("@gt", gt);
                    cmd.Parameters.AddWithValue("@ngaysinh", ngaysinh);
                    cmd.Parameters.AddWithValue("@dc", dc);
                    cmd.Parameters.AddWithValue("@sdt", sdt);
                    cmd.Parameters.AddWithValue("@macv", macv);
                    cmd.Parameters.AddWithValue("@tentk", tentk);

                    int r = (int)cmd.ExecuteNonQuery();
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
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 nhân viên trong bảng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    con = ChuoiKN.GetConnection();
                    con.Open();
                    string sql = "DELETE FROM NHANVIEN WHERE MANV = '" + txtMaNV.Text + "'";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa xong!");
                    load_dgv();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message + "\n(Lưu ý: Nhân viên đang quản lý phiếu mượn/trả hoặc báo cáo thì không xóa được)");
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == "") return;

            if (KiemTraTrungSDT(txtSDTNV.Text, txtMaNV.Text))
            {
                MessageBox.Show("Số điện thoại này đã tồn tại ở một nhân viên khác!");
                return;
            }

            try
            {
                con = ChuoiKN.GetConnection();
                con.Open();
                string sql = "UPDATE NHANVIEN SET TENNV = N'" + txtTenNV.Text + "', GIOITINH = N'" + cboGioiTinh.Text + "', NGAYSINH = '" + dtpkNgaySinh.Value.ToString("yyyy-MM-dd") + "', DIACHI = N'" + txtDiaChi.Text + "', SDT = '" + txtSDTNV.Text + "' WHERE MANV = '" + txtMaNV.Text + "'";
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

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            txtSDTNV.Text = "";
            txtDiaChi.Text = "";

            if (cboGioiTinh.Items.Count > 0)
            {
                cboGioiTinh.SelectedIndex = 0;
            }
            dtpkNgaySinh.Value = DateTime.Now;
        }

        private void txtSDTNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                txtSDTNV.MaxLength = 10;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDMNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaNV.Text = dgvDMNV.Rows[i].Cells[0].Value.ToString();
                txtTenNV.Text = dgvDMNV.Rows[i].Cells[1].Value.ToString();
                cboGioiTinh.Text = dgvDMNV.Rows[i].Cells[2].Value.ToString();

                if (dgvDMNV.Rows[i].Cells[3].Value != DBNull.Value)
                {
                    dtpkNgaySinh.Value = Convert.ToDateTime(dgvDMNV.Rows[i].Cells[3].Value);
                }

                txtSDTNV.Text = dgvDMNV.Rows[i].Cells[4].Value.ToString();
                txtDiaChi.Text = dgvDMNV.Rows[i].Cells[5].Value.ToString();
            }
        }
    }
}
