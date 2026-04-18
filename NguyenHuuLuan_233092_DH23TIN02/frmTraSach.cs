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
    public partial class frmTraSach : Form
    {
        SqlConnection con;
        public frmTraSach()
        {
            InitializeComponent();
        }

        void HienThiDuLieuDongHienTai()
        {
            if (dgvPhieuTra.Rows.Count > 0 && dgvPhieuTra.CurrentRow != null)
            {
                int i = dgvPhieuTra.CurrentRow.Index;
                if (dgvPhieuTra.Rows[i].Cells[1].Value != null)
                {
                    txtMaPM.Text = dgvPhieuTra.Rows[i].Cells[1].Value.ToString();

                    if (dgvPhieuTra.Rows[i].Cells[2].Value != DBNull.Value)
                        dtpkNgayTra.Value = Convert.ToDateTime(dgvPhieuTra.Rows[i].Cells[2].Value);

                    txtTrangThai.Text = dgvPhieuTra.Rows[i].Cells[3].Value.ToString();

                    txtMaPM.ReadOnly = true;
                    txtMaPM.BackColor = Color.LightGray;
                }
            }
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MAPT as 'Mã PT', MAPM as 'Mã Phiếu Mượn', NGAYTRA as 'Ngày trả', TRANGTHAI as 'Trạng thái' FROM PHIEUTRA ORDER BY MAPT ASC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPhieuTra.DataSource = dt;
                dgvPhieuTra.Columns[2].DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvPhieuTra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        bool KiemTraPhieuMuonTonTai(string mapm)
        {
            con = ChuoiKN.GetConnection();
            string sql = "SELECT COUNT(*) FROM PHIEUMUON WHERE MAPM = '" + mapm + "'";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows[0][0].ToString() != "0") return true;
            return false;
        }

        bool KiemTraDaTra(string mapm)
        {
            con = ChuoiKN.GetConnection();
            string sql = "SELECT COUNT(*) FROM PHIEUTRA WHERE MAPM = '" + mapm + "'";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows[0][0].ToString() != "0") return true;
            return false;
        }



        private void frmTraSach_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = ChuoiKN.GetConnection())
                {
                    connection.Open();
                    string sqlFix = "DROP TRIGGER IF EXISTS TRG_PT_LOG";
                    SqlCommand cmdFix = new SqlCommand(sqlFix, connection);
                    cmdFix.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch
            {
                
            }
            load_dgv();

            dtpkNgayTra.Format = DateTimePickerFormat.Custom;
            dtpkNgayTra.CustomFormat = "dd/MM/yyyy";

            txtTrangThai.ReadOnly = true;
            txtTrangThai.BackColor = Color.LightGray;
        }

        

        private void btnTraSach_Click(object sender, EventArgs e)
        {
            if (txtMaPM.Text == "")
            {
                MessageBox.Show("Vui lòng nhập Mã phiếu mượn cần trả!");
                return;
            }

            string mapm = txtMaPM.Text.Trim();

            if (!KiemTraPhieuMuonTonTai(mapm))
            {
                MessageBox.Show("Mã phiếu mượn này không tồn tại trong hệ thống!");
                return;
            }

            if (KiemTraDaTra(mapm))
            {
                MessageBox.Show("Phiếu mượn này đã được trả sách rồi! Vui lòng kiểm tra lại.");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string ngaytra = dtpkNgayTra.Value.ToString("yyyy-MM-dd");
                    mapm = txtMaPM.Text.Trim();
                    string sql = "INSERT INTO PHIEUTRA(MAPM, NGAYTRA, TRANGTHAI) VALUES(@mapm, @ngaytra, N'DUNG HAN')";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@mapm", mapm);
                    cmd.Parameters.AddWithValue("@ngaytra", ngaytra);

                    int r = cmd.ExecuteNonQuery();
                    if (r > 0)
                    {
                        MessageBox.Show("Trả sách thành công!");
                    }
                    load_dgv();
                    btnLamMoi_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trả sách: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            load_dgv();
            txtMaPM.Clear();
            txtTrangThai.Clear();
            dtpkNgayTra.Value = DateTime.Now;
            txtMaPM.ReadOnly = false;
            txtMaPM.BackColor = Color.White;
            txtMaPM.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPhieuTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                HienThiDuLieuDongHienTai();
            }
        }
    }
}
