using System.Windows.Forms;
using System;

namespace NguyenHuuLuan_233092_DH23TIN02
{
    public partial class frmMenu : Form
    {
        private string userRole;
        public frmMenu()
        {
            InitializeComponent();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            PhanQuyen();
            MessageBox.Show(CurrentUser.vaitro, "Thông báo");
            this.WindowState = FormWindowState.Maximized;
        }

        private void PhanQuyen()
        {
            if (CurrentUser.vaitro == "NHANVIEN")
            {
                btnNhanVien.Visible = false;  
                btnNhatKyHT.Visible = false;
                btnBaoCaoTK.Visible = false;
                btnTheThuVien.Visible = false;
                btnTaiKhoan.Visible = false;    
            }
        }
        Form activeForm = null;
        public void OpenChildForm(Form childForm)
        {
            if (activeForm != null && activeForm.GetType() == childForm.GetType())
                return;

            if (activeForm != null) activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            palMain.Controls.Clear();
            palMain.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSach_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmSach());
        }

        private void btnTheThuVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTheThuVien());
        }

        private void btnMuonSach_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmMuonSach());
        }

        private void btnDocGia_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDocGia());
        }

        private void btnNhanVien_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }

        private void btnChiTietPM_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmChiTietPhieuMuon(""));
        }

        private void btnPhieuTra_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTraSach());
        }

        private void btnBaoCaoTK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBaoCaoThongKe());
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTaiKhoan());
        }

        private void btnXuatPM_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmXuatPhieuMuon(null));
        }

        private void btnNhatKyHT_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhatKyHeThong());
        }
    }
}