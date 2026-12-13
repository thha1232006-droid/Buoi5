namespace Buoi5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            label3 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            btnLocDat = new Button();
            dgvSinhVien = new DataGridView();
            lblTrangThai = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // label1
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(111, 9);
            label1.Name = "label1";
            label1.Size = new Size(642, 38);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ SINH VIÊN - EF CORE (CRUD ĐẦY ĐỦ)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 85);
            label2.Name = "label2";
            label2.Size = new Size(70, 25);
            label2.TabIndex = 1;
            label2.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(111, 82);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(371, 31);
            txtHoTen.TabIndex = 2;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(628, 82);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(150, 31);
            txtDiem.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(552, 85);
            label3.Name = "label3";
            label3.Size = new Size(58, 25);
            label3.TabIndex = 4;
            label3.Text = "Điểm:";
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(12, 142);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(101, 74);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.Location = new Point(155, 142);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(101, 74);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.Location = new Point(297, 143);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(101, 73);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnTaiLai
            // 
            this.btnTaiLai.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.btnTaiLai.Location = new Point(451, 142);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new Size(147, 74);
            this.btnTaiLai.TabIndex = 9;
            this.btnTaiLai.Text = "Tải lại danh sách";
            this.btnTaiLai.UseVisualStyleBackColor = true;
            // 
            // btnLocDat
            // 
            btnLocDat.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLocDat.Location = new Point(646, 143);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(147, 73);
            btnLocDat.TabIndex = 10;
            btnLocDat.Text = "Lọc SV đạt (LINQ)";
            btnLocDat.UseVisualStyleBackColor = true;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(12, 238);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 62;
            dgvSinhVien.Size = new Size(781, 239);
            dgvSinhVien.TabIndex = 11;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(24, 499);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(84, 25);
            lblTrangThai.TabIndex = 12;
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // lblTieuDe
            // 
            this.AutoScaleDimensions = new SizeF(10F, 25F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(835, 545);
            this.Controls.Add(lblTrangThai);
            this.Controls.Add(dgvSinhVien);
            this.Controls.Add(btnLocDat);
            this.Controls.Add(btnTaiLai);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnSua);
            this.Controls.Add(btnThem);
            this.Controls.Add(label3);
            this.Controls.Add(txtDiem);
            this.Controls.Add(txtHoTen);
            this.Controls.Add(label2);
            this.Controls.Add(label1);
            this.Name = "lblTieuDe";
            this.Text = "QUẢN LÝ SINH VIÊN - EF CORE (CRUD)";
            this.Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private Label label3;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button button4;
        private Button btnTaiLai;
        private Button btnLocDat;
        private DataGridView dgvSinhVien;
        private Label lblTrangThai;
    }
}
