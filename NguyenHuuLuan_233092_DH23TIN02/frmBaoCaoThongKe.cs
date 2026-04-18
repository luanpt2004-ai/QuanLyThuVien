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
using Microsoft.Reporting.WinForms;

namespace NguyenHuuLuan_233092_DH23TIN02
{
    public partial class frmBaoCaoThongKe : Form
    {
        public frmBaoCaoThongKe()
        {
            InitializeComponent();
        }

        private void Load_CboMaBaoCao()
        {
            SqlConnection KetNoi = ChuoiKN.GetConnection();

            string sql = "SELECT MABC FROM BAOCAO";

            SqlDataAdapter da = new SqlDataAdapter(sql, KetNoi);

            DataSet dsBC = new DataSet();
            da.Fill(dsBC);

            cboMaBaoCao.DataSource = dsBC.Tables[0];
            cboMaBaoCao.DisplayMember = "MABC";
            cboMaBaoCao.ValueMember = "MABC";
        }

        private void frmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            Load_CboMaBaoCao();
            this.rpvBCTKTV.RefreshReport();
        }

        private void btnInKetQua_Click(object sender, EventArgs e)
        {
            if (cboMaBaoCao.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Mã Báo Cáo!");
                return;
            }
            dsBaoCaoThongKe dsBC = new dsBaoCaoThongKe();
            SqlConnection KetNoi = ChuoiKN.GetConnection();
            string query = "SELECT B.MABC, N.MANV, N.TENNV, B.THANG, B.NAM, B.TONGMUON, B.TONGTRA, B.SACHDANGMUON FROM BAOCAO B JOIN NHANVIEN N ON B.MANV = N.MANV WHERE B.MABC = @MABC";
            SqlCommand command = new SqlCommand(query, KetNoi);
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@MABC", cboMaBaoCao.SelectedValue.ToString());

            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = command;
            da.Fill(dsBC, dsBC.Tables[0].TableName);
            ReportDataSource rpd = new ReportDataSource("HienThiBCTK", dsBC.Tables[0]);

            this.rpvBCTKTV.LocalReport.DataSources.Clear();
            this.rpvBCTKTV.LocalReport.ReportPath = "rptBaoCaoThongKe.rdlc";

            this.rpvBCTKTV.LocalReport.DataSources.Add(rpd);

            this.rpvBCTKTV.RefreshReport();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
