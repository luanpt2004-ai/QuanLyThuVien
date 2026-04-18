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
    public partial class frmSach : Form
    {
        SqlConnection con;
        public frmSach()
        {
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT S.MASACH as 'Mã sách', S.TENSACH as 'Tên sách', S.TACGIA as 'Tác giả', S.NXB as 'Nhà xuất bản', S.NAMXB as 'Năm xuất bản', S.SOLUONG as 'Số lượng', L.TENLS as 'Loại sách' FROM SACH S JOIN THELOAISACH L ON S.MALS = L.MALS";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTTSach.DataSource = dt;
                dgvTTSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        void Load_CboLoaiSach()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT * FROM THELOAISACH";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboLoaiSach.DataSource = dt;
                cboLoaiSach.DisplayMember = "TENLS"; 
                cboLoaiSach.ValueMember = "MALS";   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combobox loại sách: " + ex.Message);
            }
        }

        void Load_CboNamXB()
        {
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear; i > 1900; i--)
            {
                cboNamXB.Items.Add(i.ToString());
            }
            if (cboNamXB.Items.Count > 0)
                cboNamXB.SelectedIndex = 0;
        }

        private string TaoMaSach(SqlConnection connection)
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();

            string maMoi = "S01";
            string sql = "SELECT MAX(CAST(SUBSTRING(MASACH, 2, LEN(MASACH)) AS INT)) FROM SACH";
            SqlCommand cmd = new SqlCommand(sql, connection);
            object ketQua = cmd.ExecuteScalar();

            if (ketQua != DBNull.Value && ketQua != null)
            {
                int soHienTai = Convert.ToInt32(ketQua);
                int soTiepTheo = soHienTai + 1;
                maMoi = "S" + soTiepTheo.ToString("00"); 
            }

            return maMoi;
        }
        private void frmSach_Load(object sender, EventArgs e)
        {
            Load_CboLoaiSach();
            Load_CboNamXB();
            load_dgv();
            txtMaSach.ReadOnly = true;
            txtMaSach.BackColor = Color.LightGray;
        }

        private void dgvTTSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaSach.Text = dgvTTSach.Rows[i].Cells[0].Value.ToString();
                txtTenSach.Text = dgvTTSach.Rows[i].Cells[1].Value.ToString();
                txtTacGia.Text = dgvTTSach.Rows[i].Cells[2].Value.ToString();
                txtNhaXB.Text = dgvTTSach.Rows[i].Cells[3].Value.ToString();
                cboNamXB.Text = dgvTTSach.Rows[i].Cells[4].Value.ToString();
                txtSoLuong.Text = dgvTTSach.Rows[i].Cells[5].Value.ToString();
                cboLoaiSach.Text = dgvTTSach.Rows[i].Cells[6].Value.ToString(); 
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenSach.Text == "" || txtSoLuong.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên sách và số lượng!");
                return;
            }
            int soluong = 0;
            if (!int.TryParse(txtSoLuong.Text, out soluong) || soluong < 0)
            {
                MessageBox.Show("Số lượng sách phải là số nguyên lớn hơn hoặc bằng 0!");
                return;
            }

            try
            {
                using (con = ChuoiKN.GetConnection())
                {
                    con.Open();
                    string MaSach = TaoMaSach(con); 
                    string tensach = txtTenSach.Text.Trim();
                    string tacgia = txtTacGia.Text.Trim();
                    string nxb = txtNhaXB.Text.Trim();
                    string namxb = cboNamXB.Text.Trim();
                    string mals = cboLoaiSach.SelectedValue.ToString();

                    string sql = "INSERT INTO SACH(MASACH, TENSACH, TACGIA, NXB, NAMXB, SOLUONG, MALS) VALUES(@MaSach, @tensach, @tacgia, @nxb, @namxb, @soluong, @mals)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@MaSach", MaSach);
                    cmd.Parameters.AddWithValue("@tensach", tensach);
                    cmd.Parameters.AddWithValue("@tacgia", tacgia);
                    cmd.Parameters.AddWithValue("@nxb", nxb);
                    cmd.Parameters.AddWithValue("@namxb", namxb);
                    cmd.Parameters.AddWithValue("@soluong", soluong);
                    cmd.Parameters.AddWithValue("@mals", mals);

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
            if (txtMaSach.Text == "")
            {
                MessageBox.Show("Hãy chọn 1 quyển sách trong bảng để xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa sách này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    con = ChuoiKN.GetConnection();
                    con.Open();
                    string sql = "DELETE FROM SACH WHERE MASACH = '" + txtMaSach.Text + "'";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa xong!");
                    load_dgv();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message + "\n(Lưu ý: Sách đã được lập phiếu mượn thì không thể xóa)");
                }
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text == "") return;

            int soluong = 0;
            if (!int.TryParse(txtSoLuong.Text, out soluong) || soluong < 0)
            {
                MessageBox.Show("Số lượng sách phải là số nguyên lớn hơn hoặc bằng 0!");
                return;
            }

            try
            {
                con = ChuoiKN.GetConnection();
                con.Open();
                string mals = cboLoaiSach.SelectedValue.ToString();
                string sql = "UPDATE SACH SET TENSACH = N'" + txtTenSach.Text + "', TACGIA = N'" + txtTacGia.Text + "', NXB = N'" + txtNhaXB.Text + "', NAMXB = " + cboNamXB.Text + ", SOLUONG = " + soluong + ", MALS = '" + mals + "' WHERE MASACH = '" + txtMaSach.Text + "'";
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

        private void btnSach_Click(object sender, EventArgs e)
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtTacGia.Text = "";
            txtNhaXB.Text = "";
            txtSoLuong.Text = "";

            if (cboNamXB.Items.Count > 0)
                cboNamXB.SelectedIndex = 0;

            if (cboLoaiSach.Items.Count > 0)
                cboLoaiSach.SelectedIndex = 0;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
