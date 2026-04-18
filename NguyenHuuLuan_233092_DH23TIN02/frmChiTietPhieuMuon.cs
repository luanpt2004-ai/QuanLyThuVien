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
    public partial class frmChiTietPhieuMuon : Form
    {
        SqlConnection con;
        string pm;
        public frmChiTietPhieuMuon(string MaPM)
        {
            this.Dock = DockStyle.Fill;
            InitializeComponent();
            this.pm = MaPM;
        }

        void load_dgv()
        {
            string PhieuMuon = cboMaPM.Text;
            try
            {
                using (SqlConnection con = new SqlConnection(ChuoiKN.KN))
                {
                    con.Open();
                    string sql = @"SELECT CT.MACTPM as 'Mã CTPM', CT.MAPM as 'Mã Phiếu', S.TENSACH as 'Tên Sách', CT.MASACH as 'Mã Sách', CT.SOLUONG as 'Số lượng' FROM CHITIETPHIEUMUON CT 
                                JOIN SACH S ON CT.MASACH = S.MASACH where CT.MAPM = @PhieuMuon";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@PhieuMuon", PhieuMuon);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChiTietPhieuMuon.DataSource = dt;
                    dgvChiTietPhieuMuon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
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
                txtMaCTPM.Text = pm;
                string sqlPM = "SELECT MAPM FROM PHIEUMUON";
                SqlDataAdapter daPM = new SqlDataAdapter(sqlPM, con);
                DataTable dtPM = new DataTable();
                daPM.Fill(dtPM);
                cboMaPM.DataSource = dtPM;
                cboMaPM.DisplayMember = "MAPM";
                cboMaPM.ValueMember = "MAPM";

                string sqlSach = "SELECT MASACH, TENSACH FROM SACH WHERE SOLUONG > 0";
                SqlDataAdapter daSach = new SqlDataAdapter(sqlSach, con);
                DataTable dtSach = new DataTable();
                daSach.Fill(dtSach);

                cboMaSach.DataSource = dtSach;
                cboMaSach.DisplayMember = "MASACH"; 
                cboMaSach.ValueMember = "MASACH";   

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combobox: " + ex.Message);
            }
        }

        private string TaoMaCTPM(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string maMoi = "CT01";
            string sql = "SELECT MAX(CAST(SUBSTRING(MACTPM, 3, LEN(MACTPM)) AS INT)) FROM CHITIETPHIEUMUON";
            SqlCommand cmd = new SqlCommand(sql, connection);
            object ketQua = cmd.ExecuteScalar();

            if (ketQua != DBNull.Value && ketQua != null)
            {
                int soHienTai = Convert.ToInt32(ketQua);
                int soTiepTheo = soHienTai + 1;
                maMoi = "CT" + soTiepTheo.ToString("00");
            }
            return maMoi;
        }
        private void frmChiTietPhieuMuon_Load(object sender, EventArgs e)
        {
            load_dgv();
            load_Combobox();
            txtMaCTPM.ReadOnly = true;
            txtMaCTPM.BackColor = Color.LightGray;
            numSoLuong.Minimum = 1; 
        }

        private void dgvChiTietPhieuMuon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0 && i < dgvChiTietPhieuMuon.Rows.Count && !dgvChiTietPhieuMuon.Rows[i].IsNewRow)
            {
                txtMaCTPM.Text = Convert.ToString(dgvChiTietPhieuMuon.Rows[i].Cells[0].Value);
                cboMaPM.Text = Convert.ToString(dgvChiTietPhieuMuon.Rows[i].Cells[1].Value);
                txtTenSach.Text = Convert.ToString(dgvChiTietPhieuMuon.Rows[i].Cells[2].Value);
                if (dgvChiTietPhieuMuon.Rows[i].Cells[3].Value != DBNull.Value)
                {
                    cboMaSach.SelectedValue = dgvChiTietPhieuMuon.Rows[i].Cells[3].Value.ToString();
                }
                if (dgvChiTietPhieuMuon.Rows[i].Cells[4].Value != DBNull.Value)
                {
                    numSoLuong.Value = Convert.ToInt32(dgvChiTietPhieuMuon.Rows[i].Cells[4].Value);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string maCT = TaoMaCTPM(con);
                    string sql = "INSERT INTO CHITIETPHIEUMUON(MACTPM, MAPM, MASACH, SOLUONG) VALUES(@ma, @mapm, @masach, @soluong)";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ma", maCT);
                    cmd.Parameters.AddWithValue("@mapm", cboMaPM.SelectedValue);
                    cmd.Parameters.AddWithValue("@masach", cboMaSach.SelectedValue);
                    cmd.Parameters.AddWithValue("@soluong", numSoLuong.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm sách vào phiếu mượn thành công!");
                    load_dgv();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50000 || ex.Message.Contains("Số lượng sách không đủ"))
                    MessageBox.Show("Lỗi: Số lượng sách trong kho không đủ để mượn!", "Thông báo");
                else if (ex.Message.Contains("UQ_CTPM_SACH"))
                    MessageBox.Show("Cuốn sách này đã có trong phiếu mượn rồi!", "Thông báo");
                else
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCTPM.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa dòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (con = ChuoiKN.GetConnection())
                    {
                        con.Open();
                        string sql = "DELETE FROM CHITIETPHIEUMUON WHERE MACTPM = @ma";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@ma", txtMaCTPM.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Xóa thành công!");
                        load_dgv();
                        btnLamMoi_Click(null, null);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCTPM.Text)) return;

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE CHITIETPHIEUMUON SET MAPM = @mapm, MASACH = @masach, SOLUONG = @soluong WHERE MACTPM = @ma";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@ma", txtMaCTPM.Text);
                    cmd.Parameters.AddWithValue("@mapm", cboMaPM.SelectedValue);
                    cmd.Parameters.AddWithValue("@masach", cboMaSach.SelectedValue);
                    cmd.Parameters.AddWithValue("@soluong", numSoLuong.Value);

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
            txtMaCTPM.Text = "";
            numSoLuong.Value = 1;
            if (cboMaPM.Items.Count > 0) cboMaPM.SelectedIndex = 0;
            if (cboMaSach.Items.Count > 0) cboMaSach.SelectedIndex = 0;
            load_dgv();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInPhieuMuon_Click(object sender, EventArgs e)
        {
            string MaPM = cboMaPM.Text;
            if (cboMaPM.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu mượn!");
                return;
            }
            frmXuatPhieuMuon f = new frmXuatPhieuMuon(MaPM);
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

        }

        private void cboMaSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaSach.SelectedItem != null && cboMaSach.DataSource is DataTable)
            {
                DataRowView row = (DataRowView)cboMaSach.SelectedItem;
                txtTenSach.Text = row["TENSACH"].ToString();
            }
        }
    }
}
