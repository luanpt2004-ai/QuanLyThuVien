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
    public partial class frmTaiKhoan : Form
    {
        SqlConnection con;
        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT TENTK as 'Tên tài khoản', MATKHAU as 'Mật khẩu', VAITRO as 'Vai trò', TRANGTHAI as 'Trạng thái' FROM TAIKHOAN";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvThongTinTK.DataSource = dt;
                dgvThongTinTK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }
        bool KiemTraTrungTK(string tentk)
        {
            con = ChuoiKN.GetConnection();
            string sql = "SELECT COUNT(*) FROM TAIKHOAN WHERE TENTK = '" + tentk + "'";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows[0][0].ToString() != "0") return true; 
            return false;
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            load_dgv();
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("ADMIN");
            cboVaiTro.Items.Add("NHANVIEN");
            cboVaiTro.SelectedIndex = 0;

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("HOAT DONG");
            cboTrangThai.Items.Add("KHOA");
            cboTrangThai.SelectedIndex = 0;

            txtTenTK.ReadOnly = false;
            txtTenTK.BackColor = Color.White;
        }

       

        private void btnThemTK_Click(object sender, EventArgs e)
        {
            if (txtTenTK.Text == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên tài khoản và mật khẩu!");
                return;
            }

            if (KiemTraTrungTK(txtTenTK.Text.Trim()))
            {
                MessageBox.Show("Tên tài khoản này đã tồn tại. Vui lòng chọn tên khác!");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string tentk = txtTenTK.Text.Trim();
                    string matkhau = txtMatKhau.Text.Trim();
                    string vaitro = cboVaiTro.Text.Trim();
                    string trangthai = cboTrangThai.Text.Trim();

                    string sql = "INSERT INTO TAIKHOAN(TENTK, MATKHAU, VAITRO, TRANGTHAI) VALUES(@tentk, @matkhau, @vaitro, @trangthai)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@tentk", tentk);
                    cmd.Parameters.AddWithValue("@matkhau", matkhau);
                    cmd.Parameters.AddWithValue("@vaitro", vaitro);
                    cmd.Parameters.AddWithValue("@trangthai", trangthai);

                    int r = (int)cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        MessageBox.Show("Thêm tài khoản thành công!");
                    }
                    load_dgv();

                    txtTenTK.ReadOnly = true;
                    txtTenTK.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoaTK_Click(object sender, EventArgs e)
        {
            if (txtTenTK.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 tài khoản trong bảng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    con = ChuoiKN.GetConnection();
                    con.Open();
                    string sql = "DELETE FROM TAIKHOAN WHERE TENTK = '" + txtTenTK.Text + "'";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa xong!");

                    btnTaiKhoan_Click(sender, e);
                    load_dgv();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message + "\n(Lưu ý: Không thể xóa tài khoản đang gắn với Nhân Viên hoặc đã có ghi chú trong Nhật Ký Hệ Thống)");
                }
            }
        }

        private void btnCapNhatTK_Click(object sender, EventArgs e)
        {
            if (txtTenTK.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 tài khoản để cập nhật!");
                return;
            }

            if (txtMatKhau.Text == "")
            {
                MessageBox.Show("Mật khẩu không được để trống!");
                return;
            }

            try
            {
                con = ChuoiKN.GetConnection();
                con.Open();

                string sql = "UPDATE TAIKHOAN SET MATKHAU = '" + txtMatKhau.Text + "', VAITRO = '" + cboVaiTro.Text + "', TRANGTHAI = N'" + cboTrangThai.Text + "' WHERE TENTK = '" + txtTenTK.Text + "'";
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

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            txtTenTK.Text = "";
            txtMatKhau.Text = "";

            if (cboVaiTro.Items.Count > 0)
                cboVaiTro.SelectedIndex = 0;

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            txtTenTK.ReadOnly = false;
            txtTenTK.BackColor = Color.White;
        }

        private void btnThoat1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvThongTinTK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtTenTK.Text = dgvThongTinTK.Rows[i].Cells[0].Value.ToString();
                txtMatKhau.Text = dgvThongTinTK.Rows[i].Cells[1].Value.ToString();
                cboVaiTro.Text = dgvThongTinTK.Rows[i].Cells[2].Value.ToString();
                cboTrangThai.Text = dgvThongTinTK.Rows[i].Cells[3].Value.ToString();

                txtTenTK.ReadOnly = true;
                txtTenTK.BackColor = Color.LightGray;
            }
        }
    }
}
