using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        private readonly BindingList<NhanVien> _dsNhanVien = new BindingList<NhanVien>();

        public Form1()
        {
            InitializeComponent();
            CauHinhForm();

            dgvNhanVien.DataSource = _dsNhanVien;
            _dsNhanVien.Add(new NhanVien
            {
                MSNV = "NV001",
                TenNV = "Nguyễn Thị Thu Hiền",
                LuongCB = 8500000
            });
        }

        private void CauHinhForm()
        {
            this.Text = "List View";
            this.ClientSize = new Size(515, 295);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            this.Controls.Remove(dgvNhanVien);
            this.Controls.Remove(btnThem);
            this.Controls.Remove(btnSua);
            this.Controls.Remove(btnXoa);
            this.Controls.Remove(btnDong);

            dgvNhanVien = new DataGridView
            {
                Location = new Point(14, 14),
                Size = new Size(392, 265),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = SystemColors.Window,
                RowHeadersWidth = 28
            };
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvNhanVien.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvNhanVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvNhanVien.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(NhanVien.MSNV),
                HeaderText = "MSNV",
                Width = 75
            });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(NhanVien.TenNV),
                HeaderText = "Tên NV",
                Width = 175
            });
            dgvNhanVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(NhanVien.LuongCB),
                HeaderText = "Lương CB",
                Width = 105
            });

            btnThem = new Button { Text = "Thêm", Location = new Point(418, 14), Size = new Size(82, 26) };
            btnSua = new Button { Text = "Sửa", Location = new Point(418, 46), Size = new Size(82, 26) };
            btnXoa = new Button { Text = "Xóa", Location = new Point(418, 78), Size = new Size(82, 26) };
            btnDong = new Button { Text = "Đóng", Location = new Point(418, 110), Size = new Size(82, 26) };

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnDong.Click += BtnDong_Click;

            this.Controls.AddRange(new Control[] { dgvNhanVien, btnThem, btnSua, btnXoa, btnDong });
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new FormNhanVien();
            if (frm.ShowDialog() == DialogResult.OK && frm.KetQua != null)
            {
                _dsNhanVien.Add(frm.KetQua);
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow?.DataBoundItem is not NhanVien selected)
            {
                MessageBox.Show("Chọn một dòng để sửa.", "Thông báo");
                return;
            }

            using var frm = new FormNhanVien(selected);
            if (frm.ShowDialog() == DialogResult.OK && frm.KetQua != null)
            {
                selected.MSNV = frm.KetQua.MSNV;
                selected.TenNV = frm.KetQua.TenNV;
                selected.LuongCB = frm.KetQua.LuongCB;
                dgvNhanVien.Refresh();
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow?.DataBoundItem is not NhanVien selected)
            {
                MessageBox.Show("Chọn một dòng để xóa.", "Thông báo");
                return;
            }

            if (MessageBox.Show($"Xóa nhân viên {selected.MSNV}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _dsNhanVien.Remove(selected);
            }
        }

        private void BtnDong_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }

    public class NhanVien
    {
        public string MSNV { get; set; } = string.Empty;
        public string TenNV { get; set; } = string.Empty;
        public decimal LuongCB { get; set; }
    }

    public class FormNhanVien : Form
    {
        private TextBox txtMSNV = null!;
        private TextBox txtTenNV = null!;
        private TextBox txtLuongCB = null!;
        private Button btnDongY = null!;
        private Button btnBoQua = null!;

        public NhanVien? KetQua { get; private set; }

        public FormNhanVien(NhanVien? nvSua = null)
        {
            BuildFormUi();

            if (nvSua != null)
            {
                txtMSNV.Text = nvSua.MSNV;
                txtTenNV.Text = nvSua.TenNV;
                txtLuongCB.Text = nvSua.LuongCB.ToString();
            }
        }

        private void BuildFormUi()
        {
            this.Text = "Nhân viên";
            this.ClientSize = new Size(375, 145);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            var lblMSNV = new Label { Text = "MSNV:", Location = new Point(20, 18), Size = new Size(105, 22), TextAlign = ContentAlignment.MiddleLeft };
            var lblTen = new Label { Text = "Tên nhân viên:", Location = new Point(20, 46), Size = new Size(105, 22), TextAlign = ContentAlignment.MiddleLeft };
            var lblLuong = new Label { Text = "Lương căn bản:", Location = new Point(20, 74), Size = new Size(105, 22), TextAlign = ContentAlignment.MiddleLeft };

            txtMSNV = new TextBox { Location = new Point(128, 16), Size = new Size(105, 22) };
            txtTenNV = new TextBox { Location = new Point(128, 44), Size = new Size(222, 22) };
            txtLuongCB = new TextBox { Location = new Point(128, 72), Size = new Size(105, 22) };

            btnDongY = new Button { Text = "Đồng ý", Location = new Point(55, 106), Size = new Size(98, 26) };
            btnBoQua = new Button { Text = "Bỏ qua", Location = new Point(182, 106), Size = new Size(98, 26) };

            btnDongY.Click += BtnDongY_Click;
            btnBoQua.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.AcceptButton = btnDongY;
            this.CancelButton = btnBoQua;

            this.Controls.AddRange(new Control[]
            {
                lblMSNV, lblTen, lblLuong,
                txtMSNV, txtTenNV, txtLuongCB,
                btnDongY, btnBoQua
            });
        }

        private void BtnDongY_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Nhập đầy đủ MSNV và Tên nhân viên.", "Thiếu thông tin");
                return;
            }

            if (!decimal.TryParse(txtLuongCB.Text.Trim(), out decimal luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số hợp lệ.", "Sai định dạng");
                return;
            }

            KetQua = new NhanVien
            {
                MSNV = txtMSNV.Text.Trim(),
                TenNV = txtTenNV.Text.Trim(),
                LuongCB = luong
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}