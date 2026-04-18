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
    public partial class frmNhatKyHeThong : Form
    {
        SqlConnection con;
        public frmNhatKyHeThong()
        {
            InitializeComponent();
        }

        void load_dgv()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MANHATKY as 'Mã NK', TENTK as 'Tên tài khoản', TENBANG as 'Tên bảng', HANHDONG as 'Hành động', THOIGIAN as 'Thời gian' FROM NHATKYHETHONG ORDER BY MANHATKY ASC";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNhatKy.DataSource = dt;
                dgvNhatKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvNhatKy.Columns["Thời gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu nhật ký: " + ex.Message);
            }
        }

        private void frmNhatKyHeThong_Load(object sender, EventArgs e)
        {         
            load_dgv();
        }   
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
