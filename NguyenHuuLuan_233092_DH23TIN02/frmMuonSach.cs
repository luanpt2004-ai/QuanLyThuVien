using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace NguyenHuuLuan_233092_DH23TIN02
{
    public partial class frmMuonSach : Form
    {
        SqlConnection con;
        public frmMuonSach()
        {
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MAPM as 'Mã PM', MATHE as 'Mã Thẻ', MANV as 'Mã NV', NGAYMUON as 'Ngày Mượn', HANTRA as 'Hạn Trả' FROM PHIEUMUON";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPhieuMuon.DataSource = dt;
                dgvPhieuMuon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                Font fontChung = new Font("Times New Roman", 13);
                Font fontTieuDe = new Font("Times New Roman", 13, FontStyle.Bold); 
                dgvPhieuMuon.DefaultCellStyle.Font = fontChung;

                dgvPhieuMuon.EnableHeadersVisualStyles = false;
                DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
                headerStyle.Font = fontTieuDe; 
                headerStyle.BackColor = Color.White;
                headerStyle.ForeColor = Color.Black;
                headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; 

                dgvPhieuMuon.ColumnHeadersDefaultCellStyle = headerStyle;

                dgvPhieuMuon.ColumnHeadersHeight = 35;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }
        void load_Combobox()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                con.Open();
                string sqlThe = "SELECT MATHE FROM THETHUVIEN WHERE TRANGTHAI = N'CON HAN'";
                SqlDataAdapter daThe = new SqlDataAdapter(sqlThe, con);
                DataTable dtThe = new DataTable();
                daThe.Fill(dtThe);
                cboMaThe.DataSource = dtThe;
                cboMaThe.DisplayMember = "MATHE";
                cboMaThe.ValueMember = "MATHE";

                string sqlNV = "SELECT MANV, TENNV FROM NHANVIEN";
                SqlDataAdapter daNV = new SqlDataAdapter(sqlNV, con);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);
                cboMaNVPM.DataSource = dtNV;
                cboMaNVPM.DisplayMember = "MANV"; 
                cboMaNVPM.ValueMember = "MANV";

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combobox: " + ex.Message);
            }
        }

        private string TaoMaPM(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string maMoi = "PM01";
            string sql = "SELECT MAX(CAST(SUBSTRING(MAPM, 3, LEN(MAPM)) AS INT)) FROM PHIEUMUON";
            SqlCommand cmd = new SqlCommand(sql, connection);
            object ketQua = cmd.ExecuteScalar();

            if (ketQua != DBNull.Value && ketQua != null)
            {
                int soHienTai = Convert.ToInt32(ketQua);
                int soTiepTheo = soHienTai + 1;
                maMoi = "PM" + soTiepTheo.ToString("00");
            }
            return maMoi;
        }

        private void frmMuonSach_Load(object sender, EventArgs e)
        {
            load_dgv();
            load_Combobox();
            txtMaPM.ReadOnly = true; 
            txtMaPM.BackColor = Color.LightGray;

            dtpkNgayMuon.Value = DateTime.Now;
            dtpkHanTra.Value = DateTime.Now.AddDays(7); 
        }

        private void dgvPhieuMuon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhieuMuon.Rows[e.RowIndex];
                if (row.Cells[0].Value != null && row.Cells[0].Value != DBNull.Value)
                {
                    txtMaPM.Text = row.Cells[0].Value.ToString();
                    cboMaThe.Text = row.Cells[1].Value.ToString();
                    cboMaNVPM.Text = row.Cells[2].Value.ToString();
                    DateTime ngayMuon, hanTra;
                    if (DateTime.TryParse(row.Cells[3].Value.ToString(), out ngayMuon))
                    {
                        dtpkNgayMuon.Value = ngayMuon;
                    }

                    if (DateTime.TryParse(row.Cells[4].Value.ToString(), out hanTra))
                    {
                        dtpkHanTra.Value = hanTra;
                    }
                }
            }
        }

        private void btnThemSach_Click(object sender, EventArgs e)
        {
            if (dtpkHanTra.Value < dtpkNgayMuon.Value)
            {
                MessageBox.Show("Hạn trả không được nhỏ hơn ngày mượn!");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string maPM = TaoMaPM(con);
                    string sql = "INSERT INTO PHIEUMUON(MAPM, MATHE, MANV, NGAYMUON, HANTRA) VALUES(@ma, @mathe, @manv, @ngaymuon, @hantra)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ma", maPM);
                    cmd.Parameters.AddWithValue("@mathe", cboMaThe.SelectedValue);
                    cmd.Parameters.AddWithValue("@manv", cboMaNVPM.SelectedValue);
                    cmd.Parameters.AddWithValue("@ngaymuon", dtpkNgayMuon.Value);
                    cmd.Parameters.AddWithValue("@hantra", dtpkHanTra.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm phiếu mượn thành công!");
                    frmChiTietPhieuMuon f = new frmChiTietPhieuMuon(maPM);
                    Panel pnlChinh = (Panel)this.Parent;
                    if (pnlChinh != null)
                    {
                        f.TopLevel = false;
                        f.FormBorderStyle = FormBorderStyle.None;
                        f.Dock = DockStyle.Fill;

                        pnlChinh.Controls.Clear();
                        pnlChinh.Controls.Add(f);
                        f.Show();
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
            if (string.IsNullOrEmpty(txtMaPM.Text))
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần xóa!");
                return;
            }

            if (MessageBox.Show("Xóa phiếu mượn này sẽ xóa TẤT CẢ Chi tiết mượn và Phiếu trả liên quan. Bạn có chắc chắn không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (con = ChuoiKN.GetConnection())
                    {
                        con.Open();
                        string maPM = txtMaPM.Text.Trim();

                        string sqlXoaChiTiet = "DELETE FROM CHITIETPHIEUMUON WHERE MAPM = @ma";
                        SqlCommand cmd1 = new SqlCommand(sqlXoaChiTiet, con);
                        cmd1.Parameters.AddWithValue("@ma", maPM);
                        cmd1.ExecuteNonQuery();

                        string sqlXoaPhieuTra = "DELETE FROM PHIEUTRA WHERE MAPM = @ma";
                        SqlCommand cmd2 = new SqlCommand(sqlXoaPhieuTra, con);
                        cmd2.Parameters.AddWithValue("@ma", maPM);
                        cmd2.ExecuteNonQuery();

                        string sqlXoaPhieuMuon = "DELETE FROM PHIEUMUON WHERE MAPM = @ma";
                        SqlCommand cmd3 = new SqlCommand(sqlXoaPhieuMuon, con);
                        cmd3.Parameters.AddWithValue("@ma", maPM);
                        cmd3.ExecuteNonQuery();

                        MessageBox.Show("Xóa phiếu mượn và các dữ liệu liên quan thành công!");
                        load_dgv();
                        btnLamMoi_Click(null, null); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thực hiện xóa: " + ex.Message);
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPM.Text)) return;

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE PHIEUMUON SET MATHE = @mathe, MANV = @manv, NGAYMUON = @ngaymuon, HANTRA = @hantra WHERE MAPM = @ma";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ma", txtMaPM.Text);
                    cmd.Parameters.AddWithValue("@mathe", cboMaThe.SelectedValue);
                    cmd.Parameters.AddWithValue("@manv", cboMaNVPM.SelectedValue);
                    cmd.Parameters.AddWithValue("@ngaymuon", dtpkNgayMuon.Value);
                    cmd.Parameters.AddWithValue("@hantra", dtpkHanTra.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thành công!");
                    load_dgv();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPM.Text = "";
            cboMaThe.SelectedIndex = 0;
            cboMaNVPM.SelectedIndex = 0;
            dtpkNgayMuon.Value = DateTime.Now;
            dtpkHanTra.Value = DateTime.Now.AddDays(7);
            load_dgv();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}