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
    public partial class frmXuatPhieuMuon : Form
    {
        SqlConnection con;
        string Mapm;
        public frmXuatPhieuMuon(string Mapm)
        {
            this.Mapm = Mapm;
            InitializeComponent();
        }
        private void LoadComboBoxPhieuMuon()
        {
            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT MAPM FROM PHIEUMUON";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboMaPM.DataSource = dt;
                cboMaPM.DisplayMember = "MAPM"; 
                cboMaPM.ValueMember = "MAPM";   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách phiếu mượn: " + ex.Message);
            }
        }

        private void frmXuatPhieuMuon_Load(object sender, EventArgs e)
        {
            LoadComboBoxPhieuMuon();
            if (!string.IsNullOrEmpty(Mapm))
            {
                cboMaPM.SelectedValue = Mapm;
                btnInKetQua_Click(sender, e);
            }

            this.rptXuatPM.RefreshReport();
        }

        private void btnInKetQua_Click(object sender, EventArgs e)
        {
            if (cboMaPM.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một mã phiếu mượn!");
                return;
            }

            string maPhieuChon = cboMaPM.SelectedValue.ToString();

            try
            {
                con = ChuoiKN.GetConnection();
                string sql = "SELECT DG.HOTENDG, PM.MAPM, DG.MADG, S.MASACH, S.TENSACH, CT.SOLUONG, PM.NGAYMUON, PM.HANTRA, ISNULL(PT.TRANGTHAI, N'DANG MUON') AS TRANGTHAI FROM DOCGIA DG JOIN THETHUVIEN THE ON DG.MADG = THE.MADG JOIN PHIEUMUON PM ON THE.MATHE = PM.MATHE JOIN CHITIETPHIEUMUON CT ON PM.MAPM = CT.MAPM JOIN SACH S ON CT.MASACH = S.MASACH LEFT JOIN PHIEUTRA PT ON PM.MAPM = PT.MAPM WHERE PM.MAPM = @MAPM";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@MAPM", maPhieuChon);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu cho phiếu mượn này!", "Thông báo");
                    return;
                }
                rptXuatPM.LocalReport.ReportPath = "rptXuatPhieuMuon.rdlc";
                ReportDataSource rds = new ReportDataSource("XuatPhieuMuon", dt);
                rptXuatPM.LocalReport.DataSources.Clear();
                rptXuatPM.LocalReport.DataSources.Add(rds);
                rptXuatPM.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
