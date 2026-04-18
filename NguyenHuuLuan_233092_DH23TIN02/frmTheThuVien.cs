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
    public partial class frmTheThuVien : Form
    {
        SqlConnection con;
        public frmTheThuVien()
        {
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MATHE as 'Mã thẻ', MADG as 'Mã Độc giả', NGAYCAP as 'Ngày cấp', NGAYHETHAN as 'Ngày hết hạn', TRANGTHAI as 'Trạng thái' FROM THETHUVIEN";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTheTV.DataSource = dt;
                dgvTheTV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        void Load_CboMaDocGia()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MADG FROM DOCGIA ORDER BY MADG ASC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboMaDocGia.DataSource = dt;
                cboMaDocGia.DisplayMember = "MADG";
                cboMaDocGia.ValueMember = "MADG";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combobox mã độc giả: " + ex.Message);
            }
        }

        private string TaoMaThe(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string maMoi = "THE01";

            string sql = "SELECT MAX(CAST(SUBSTRING(MATHE, 4, LEN(MATHE)) AS INT)) FROM THETHUVIEN";
            SqlCommand cmd = new SqlCommand(sql, connection);
            object ketQua = cmd.ExecuteScalar();

            if (ketQua != DBNull.Value && ketQua != null)
            {
                int soHienTai = Convert.ToInt32(ketQua);
                int soTiepTheo = soHienTai + 1;
                maMoi = "THE" + soTiepTheo.ToString("00"); 
            }

            return maMoi;
        }

        bool KiemTraDocGiaCoThe(string madg, string mathe = "")
        {
            con = ChuoiKN.GetConnection();
            string sql = "SELECT COUNT(*) FROM THETHUVIEN WHERE MADG = '" + madg + "'";
            if (mathe != "")
            {
                sql += " AND MATHE <> '" + mathe + "'"; 
            }

            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows[0][0].ToString() != "0") return true; 
            return false;
        }
        private void frmTheThuVien_Load(object sender, EventArgs e)
        {
            Load_CboMaDocGia();

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("CON HAN");
            cboTrangThai.Items.Add("HET HAN");
            cboTrangThai.Items.Add("KHOA");
            cboTrangThai.SelectedIndex = 0;

            dtpkNgayCap.Format = DateTimePickerFormat.Custom;
            dtpkNgayCap.CustomFormat = "dd/MM/yyyy";

            dtpkNgayHetHan.Format = DateTimePickerFormat.Custom;
            dtpkNgayHetHan.CustomFormat = "dd/MM/yyyy";

            txtMaThe.ReadOnly = true;
            txtMaThe.BackColor = Color.LightGray;

            load_dgv();
        }

        

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string tk_mathe = txtMaThe.Text.Trim();
                string tk_madg = cboMaDocGia.Text.Trim();

                string sql = "SELECT MATHE as 'Mã thẻ', MADG as 'Mã Độc giả', NGAYCAP as 'Ngày cấp', NGAYHETHAN as 'Ngày hết hạn', TRANGTHAI as 'Trạng thái' FROM THETHUVIEN WHERE MATHE LIKE '%" + tk_mathe + "%' AND MADG LIKE '%" + tk_madg + "%'";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTheTV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboMaDocGia.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn mã độc giả!");
                return;
            }

            if (dtpkNgayHetHan.Value < dtpkNgayCap.Value)
            {
                MessageBox.Show("Ngày hết hạn phải lớn hơn hoặc bằng ngày cấp!");
                return;
            }

            string madg = cboMaDocGia.SelectedValue.ToString();
            if (KiemTraDocGiaCoThe(madg))
            {
                MessageBox.Show("Độc giả này đã có thẻ thư viện! (Mỗi người chỉ được 1 thẻ)");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string mathe = TaoMaThe(con);
                    string ngaycap = dtpkNgayCap.Value.ToString("yyyy-MM-dd");
                    string ngayhethan = dtpkNgayHetHan.Value.ToString("yyyy-MM-dd");
                    string trangthai = cboTrangThai.Text.Trim();

                    string sql = "INSERT INTO THETHUVIEN(MATHE, MADG, NGAYCAP, NGAYHETHAN, TRANGTHAI) VALUES(@mathe, @madg, @ngaycap, @ngayhethan, @trangthai)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@mathe", mathe);
                    cmd.Parameters.AddWithValue("@madg", madg);
                    cmd.Parameters.AddWithValue("@ngaycap", ngaycap);
                    cmd.Parameters.AddWithValue("@ngayhethan", ngayhethan);
                    cmd.Parameters.AddWithValue("@trangthai", trangthai);

                    int r = (int)cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        MessageBox.Show("Thêm thẻ thành công!");
                    }
                    load_dgv();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaThe.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 thẻ để cập nhật!");
                return;
            }

            if (dtpkNgayHetHan.Value < dtpkNgayCap.Value)
            {
                MessageBox.Show("Ngày hết hạn phải lớn hơn hoặc bằng ngày cấp!");
                return;
            }

            string madg = cboMaDocGia.SelectedValue.ToString();
            if (KiemTraDocGiaCoThe(madg, txtMaThe.Text))
            {
                MessageBox.Show("Độc giả này đã sở hữu một thẻ thư viện khác!");
                return;
            }

            try
            {
                con = ChuoiKN.GetConnection();
                con.Open();

                string sql = "UPDATE THETHUVIEN SET MADG = '" + madg + "', NGAYCAP = '" + dtpkNgayCap.Value.ToString("yyyy-MM-dd") + "', NGAYHETHAN = '" + dtpkNgayHetHan.Value.ToString("yyyy-MM-dd") + "', TRANGTHAI = N'" + cboTrangThai.Text + "' WHERE MATHE = '" + txtMaThe.Text + "'";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật thẻ thành công!");
                load_dgv();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaThe.Text))
            {
                MessageBox.Show("Hãy chọn 1 thẻ trong bảng để xóa!");
                return;
            }

            if (MessageBox.Show("Xóa thẻ này sẽ xóa TẤT CẢ lịch sử mượn trả liên quan. Bạn có chắc chắn muốn xóa hẳn không?",
                "Xác nhận xóa thẻ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (con = ChuoiKN.GetConnection())
                    {
                        con.Open();
                        string maThe = txtMaThe.Text.Trim();

                        string sql1 = "DELETE FROM CHITIETPHIEUMUON WHERE MAPM IN (SELECT MAPM FROM PHIEUMUON WHERE MATHE = '" + maThe + "')";
                        SqlCommand cmd1 = new SqlCommand(sql1, con);
                        cmd1.ExecuteNonQuery();

                        string sql2 = "DELETE FROM PHIEUTRA WHERE MAPM IN (SELECT MAPM FROM PHIEUMUON WHERE MATHE = '" + maThe + "')";
                        SqlCommand cmd2 = new SqlCommand(sql2, con);
                        cmd2.ExecuteNonQuery();

                        string sql3 = "DELETE FROM PHIEUMUON WHERE MATHE = '" + maThe + "'";
                        SqlCommand cmd3 = new SqlCommand(sql3, con);
                        cmd3.ExecuteNonQuery();

                        string sql4 = "DELETE FROM THETHUVIEN WHERE MATHE = '" + maThe + "'";
                        SqlCommand cmd4 = new SqlCommand(sql4, con);
                        cmd4.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa thẻ và toàn bộ dữ liệu liên quan thành công!");

                        btnLamMoiThe_Click(sender, e);
                        load_dgv();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa thẻ: " + ex.Message);
                }
            }
        }

        private void btnLamMoiThe_Click(object sender, EventArgs e)
        {
            txtMaThe.Text = "";

            if (cboMaDocGia.Items.Count > 0)
                cboMaDocGia.SelectedIndex = 0;

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            dtpkNgayCap.Value = DateTime.Now;
            dtpkNgayHetHan.Value = DateTime.Now.AddYears(1); 

            load_dgv();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTheTV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaThe.Text = dgvTheTV.Rows[i].Cells[0].Value.ToString();
                cboMaDocGia.Text = dgvTheTV.Rows[i].Cells[1].Value.ToString();

                if (dgvTheTV.Rows[i].Cells[2].Value != DBNull.Value)
                    dtpkNgayCap.Value = Convert.ToDateTime(dgvTheTV.Rows[i].Cells[2].Value);

                if (dgvTheTV.Rows[i].Cells[3].Value != DBNull.Value)
                    dtpkNgayHetHan.Value = Convert.ToDateTime(dgvTheTV.Rows[i].Cells[3].Value);

                cboTrangThai.Text = dgvTheTV.Rows[i].Cells[4].Value.ToString();
            }
        }
    }
}
