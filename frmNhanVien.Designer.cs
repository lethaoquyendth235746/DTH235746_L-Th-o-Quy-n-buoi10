namespace QuanLyBanHang
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtHoVaTen = new TextBox();
            txtDienThoai = new TextBox();
            txtDiaChi = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnThoat = new Button();
            btnHuy = new Button();
            btnTimKiem = new Button();
            btnxuat = new Button();
            btnNhap = new Button();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            Tendangnhap = new DataGridViewTextBoxColumn();
            Quyenhan = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            cboQuyenHan = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 39);
            label1.Name = "label1";
            label1.Size = new Size(96, 20);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 78);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 0;
            label2.Text = "Điện thoại:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 116);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 0;
            label3.Text = "Địa chỉ:";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(106, 36);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(205, 27);
            txtHoVaTen.TabIndex = 1;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(106, 73);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(205, 27);
            txtDienThoai.TabIndex = 1;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(106, 113);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(205, 27);
            txtDiaChi.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(317, 39);
            label4.Name = "label4";
            label4.Size = new Size(130, 20);
            label4.TabIndex = 0;
            label4.Text = "Tên đăng nhập (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(354, 79);
            label5.Name = "label5";
            label5.Size = new Size(93, 20);
            label5.TabIndex = 0;
            label5.Text = "Mật khẩu (*):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(345, 116);
            label6.Name = "label6";
            label6.Size = new Size(102, 20);
            label6.TabIndex = 0;
            label6.Text = "Quyền hạn (*):";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(462, 39);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(205, 27);
            txtTenDangNhap.TabIndex = 1;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(462, 76);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(205, 27);
            txtMatKhau.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(682, 39);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm ";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(682, 109);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(682, 74);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(791, 39);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(791, 109);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(791, 74);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(918, 39);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnxuat
            // 
            btnxuat.Location = new Point(918, 109);
            btnxuat.Name = "btnxuat";
            btnxuat.Size = new Size(94, 29);
            btnxuat.TabIndex = 2;
            btnxuat.Text = "Xuất...";
            btnxuat.UseVisualStyleBackColor = true;
            btnxuat.Click += btnxuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(918, 74);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 2;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTen, DienThoai, DiaChi, Tendangnhap, Quyenhan });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 23);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1037, 270);
            dataGridView1.TabIndex = 3;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // HoVaTen
            // 
            HoVaTen.HeaderText = "Họ và tên";
            HoVaTen.MinimumWidth = 6;
            HoVaTen.Name = "HoVaTen";
            // 
            // DienThoai
            // 
            DienThoai.HeaderText = "Điện thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            // 
            // DiaChi
            // 
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            // 
            // Tendangnhap
            // 
            Tendangnhap.HeaderText = "Tên đăng nhập";
            Tendangnhap.MinimumWidth = 6;
            Tendangnhap.Name = "Tendangnhap";
            // 
            // Quyenhan
            // 
            Quyenhan.HeaderText = "Quyền hạn";
            Quyenhan.MinimumWidth = 6;
            Quyenhan.Name = "Quyenhan";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(12, 203);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1043, 296);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách nhân viên";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboQuyenHan);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(btnNhap);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnHuy);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(btnxuat);
            groupBox2.Controls.Add(txtHoVaTen);
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(txtTenDangNhap);
            groupBox2.Controls.Add(btnTimKiem);
            groupBox2.Controls.Add(txtDienThoai);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(txtMatKhau);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(txtDiaChi);
            groupBox2.Location = new Point(12, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1043, 184);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin nhân viên";
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboQuyenHan.Location = new Point(462, 113);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(205, 28);
            cboQuyenHan.TabIndex = 3;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1087, 511);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhanVien";
            Text = "frmNhanVien";
            Load += frmNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtHoVaTen;
        private TextBox txtDienThoai;
        private TextBox txtDiaChi;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnTimKiem;
        private Button btnxuat;
        private Button btnNhap;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn HoVaTen;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn Tendangnhap;
        private DataGridViewTextBoxColumn Quyenhan;
        private GroupBox groupBox2;
        private ComboBox cboQuyenHan;
    }
}