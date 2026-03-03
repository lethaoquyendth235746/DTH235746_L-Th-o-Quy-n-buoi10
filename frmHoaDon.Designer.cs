namespace QuanLyBanHang
{
    partial class frmHoaDon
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
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nhanvien = new DataGridViewTextBoxColumn();
            Khachhang = new DataGridViewTextBoxColumn();
            Ngaylap = new DataGridViewTextBoxColumn();
            Tongtien = new DataGridViewTextBoxColumn();
            Chitiet = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            btnLapHoaDon = new Button();
            btnInHoaDon = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnXuat = new Button();
            btnTimKiem = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Nhanvien, Khachhang, Ngaylap, Tongtien, Chitiet });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 23);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(915, 275);
            dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // Nhanvien
            // 
            Nhanvien.DataPropertyName = "HoVaNhanVien";
            Nhanvien.HeaderText = "Nhân viên";
            Nhanvien.MinimumWidth = 6;
            Nhanvien.Name = "Nhanvien";
            // 
            // Khachhang
            // 
            Khachhang.DataPropertyName = "HoVaTenKhachHang";
            Khachhang.HeaderText = "Khach hàng";
            Khachhang.MinimumWidth = 6;
            Khachhang.Name = "Khachhang";
            // 
            // Ngaylap
            // 
            Ngaylap.DataPropertyName = "NgayLap";
            Ngaylap.HeaderText = "Ngày lập";
            Ngaylap.MinimumWidth = 6;
            Ngaylap.Name = "Ngaylap";
            // 
            // Tongtien
            // 
            Tongtien.DataPropertyName = "TongTienHoaDon";
            Tongtien.HeaderText = "Tổng tiền";
            Tongtien.MinimumWidth = 6;
            Tongtien.Name = "Tongtien";
            // 
            // Chitiet
            // 
            Chitiet.DataPropertyName = "XemChiTiet";
            Chitiet.HeaderText = "Chi tiết";
            Chitiet.MinimumWidth = 6;
            Chitiet.Name = "Chitiet";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(12, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(921, 301);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hóa đơn";
            // 
            // btnLapHoaDon
            // 
            btnLapHoaDon.ForeColor = Color.Blue;
            btnLapHoaDon.Location = new Point(19, 336);
            btnLapHoaDon.Name = "btnLapHoaDon";
            btnLapHoaDon.Size = new Size(155, 29);
            btnLapHoaDon.TabIndex = 2;
            btnLapHoaDon.Text = "Lập hóa đơn mới";
            btnLapHoaDon.UseVisualStyleBackColor = true;
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(193, 336);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(117, 29);
            btnInHoaDon.TabIndex = 2;
            btnInHoaDon.Text = "In hóa đơn...";
            btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(316, 336);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(117, 29);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(439, 336);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(117, 29);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(562, 336);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(117, 29);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(808, 336);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(117, 29);
            btnXuat.TabIndex = 2;
            btnXuat.Text = "Xuất Excel...";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(685, 336);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(117, 29);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 450);
            Controls.Add(btnTimKiem);
            Controls.Add(btnXuat);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnLapHoaDon);
            Controls.Add(groupBox1);
            Name = "frmHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa đơn";
            Load += frmHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Button btnLapHoaDon;
        private Button btnInHoaDon;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnXuat;
        private Button btnTimKiem;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nhanvien;
        private DataGridViewTextBoxColumn Khachhang;
        private DataGridViewTextBoxColumn Ngaylap;
        private DataGridViewTextBoxColumn Tongtien;
        private DataGridViewTextBoxColumn Chitiet;
    }
}