namespace Quan_Ly_Sach {
    partial class Form1 {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            Title = new Label();
            Data_Grid_View = new DataGridView();
            Thong_Tin_Sach = new Label();
            Ma_Sach = new Label();
            Ten_Sach = new Label();
            Nam_Xuat_Ban = new Label();
            The_Loai = new Label();
            Btt_Them = new Button();
            Btt_Sua = new Button();
            Btt_Xoa = new Button();
            Text_Box_Ma_Sach = new TextBox();
            Text_Box_Ten_Sach = new TextBox();
            Text_Box_Nam_Xuat_Ban = new TextBox();
            Combo_Box_The_Loai = new ComboBox();
            Btt_Tim = new Button();
            Btt_Thong_Ke = new Button();
            Tong_Sach = new Label();
            Text_Box_So_Sach = new TextBox();
            Btt_Lam_Moi = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.BackColor = SystemColors.ButtonFace;
            Title.Font = new Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = SystemColors.HotTrack;
            Title.Location = new Point(316, 45);
            Title.Name = "Title";
            Title.Size = new Size(564, 48);
            Title.TabIndex = 0;
            Title.Text = "Quản Lý Thông Tin Sách";
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(440, 154);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(734, 416);
            Data_Grid_View.TabIndex = 1;
            Data_Grid_View.CellClick += dataGridView1_CellContentClick;
            Data_Grid_View.DataBindingComplete += Doi_Ten;
            // 
            // Thong_Tin_Sach
            // 
            Thong_Tin_Sach.AutoSize = true;
            Thong_Tin_Sach.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Thong_Tin_Sach.Location = new Point(22, 168);
            Thong_Tin_Sach.Name = "Thong_Tin_Sach";
            Thong_Tin_Sach.Size = new Size(184, 25);
            Thong_Tin_Sach.TabIndex = 2;
            Thong_Tin_Sach.Text = "Thông Tin Sách";
            // 
            // Ma_Sach
            // 
            Ma_Sach.AutoSize = true;
            Ma_Sach.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Ma_Sach.Location = new Point(22, 229);
            Ma_Sach.Name = "Ma_Sach";
            Ma_Sach.Size = new Size(104, 25);
            Ma_Sach.TabIndex = 3;
            Ma_Sach.Text = "Mã Sách";
            // 
            // Ten_Sach
            // 
            Ten_Sach.AutoSize = true;
            Ten_Sach.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Ten_Sach.Location = new Point(22, 308);
            Ten_Sach.Name = "Ten_Sach";
            Ten_Sach.Size = new Size(113, 25);
            Ten_Sach.TabIndex = 4;
            Ten_Sach.Text = "Tên Sách";
            // 
            // Nam_Xuat_Ban
            // 
            Nam_Xuat_Ban.AutoSize = true;
            Nam_Xuat_Ban.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nam_Xuat_Ban.Location = new Point(22, 376);
            Nam_Xuat_Ban.Name = "Nam_Xuat_Ban";
            Nam_Xuat_Ban.Size = new Size(167, 25);
            Nam_Xuat_Ban.TabIndex = 5;
            Nam_Xuat_Ban.Text = "Năm xuất bản";
            // 
            // The_Loai
            // 
            The_Loai.AutoSize = true;
            The_Loai.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            The_Loai.Location = new Point(22, 452);
            The_Loai.Name = "The_Loai";
            The_Loai.Size = new Size(107, 25);
            The_Loai.TabIndex = 6;
            The_Loai.Text = "Thể Loại";
            // 
            // Btt_Them
            // 
            Btt_Them.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold);
            Btt_Them.Location = new Point(12, 541);
            Btt_Them.Name = "Btt_Them";
            Btt_Them.Size = new Size(94, 29);
            Btt_Them.TabIndex = 7;
            Btt_Them.Text = "Thêm";
            Btt_Them.UseVisualStyleBackColor = true;
            Btt_Them.Click += Btt_Them_Click;
            // 
            // Btt_Sua
            // 
            Btt_Sua.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold);
            Btt_Sua.Location = new Point(112, 541);
            Btt_Sua.Name = "Btt_Sua";
            Btt_Sua.Size = new Size(94, 29);
            Btt_Sua.TabIndex = 8;
            Btt_Sua.Text = "Sửa";
            Btt_Sua.UseVisualStyleBackColor = true;
            Btt_Sua.Click += Btt_Sua_Click;
            // 
            // Btt_Xoa
            // 
            Btt_Xoa.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold);
            Btt_Xoa.Location = new Point(221, 541);
            Btt_Xoa.Name = "Btt_Xoa";
            Btt_Xoa.Size = new Size(94, 29);
            Btt_Xoa.TabIndex = 9;
            Btt_Xoa.Text = "Xóa";
            Btt_Xoa.UseVisualStyleBackColor = true;
            Btt_Xoa.Click += Btt_Xoa_Click;
            // 
            // Text_Box_Ma_Sach
            // 
            Text_Box_Ma_Sach.Location = new Point(221, 227);
            Text_Box_Ma_Sach.Name = "Text_Box_Ma_Sach";
            Text_Box_Ma_Sach.Size = new Size(189, 27);
            Text_Box_Ma_Sach.TabIndex = 10;
            // 
            // Text_Box_Ten_Sach
            // 
            Text_Box_Ten_Sach.Location = new Point(221, 306);
            Text_Box_Ten_Sach.Name = "Text_Box_Ten_Sach";
            Text_Box_Ten_Sach.Size = new Size(189, 27);
            Text_Box_Ten_Sach.TabIndex = 11;
            // 
            // Text_Box_Nam_Xuat_Ban
            // 
            Text_Box_Nam_Xuat_Ban.Location = new Point(221, 374);
            Text_Box_Nam_Xuat_Ban.Name = "Text_Box_Nam_Xuat_Ban";
            Text_Box_Nam_Xuat_Ban.Size = new Size(189, 27);
            Text_Box_Nam_Xuat_Ban.TabIndex = 12;
            // 
            // Combo_Box_The_Loai
            // 
            Combo_Box_The_Loai.FormattingEnabled = true;
            Combo_Box_The_Loai.Location = new Point(221, 449);
            Combo_Box_The_Loai.Name = "Combo_Box_The_Loai";
            Combo_Box_The_Loai.Size = new Size(189, 28);
            Combo_Box_The_Loai.TabIndex = 13;
            // 
            // Btt_Tim
            // 
            Btt_Tim.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold);
            Btt_Tim.Location = new Point(331, 541);
            Btt_Tim.Name = "Btt_Tim";
            Btt_Tim.Size = new Size(94, 29);
            Btt_Tim.TabIndex = 14;
            Btt_Tim.Text = "Tìm";
            Btt_Tim.UseVisualStyleBackColor = true;
            Btt_Tim.Click += Btt_Tim_Click;
            // 
            // Btt_Thong_Ke
            // 
            Btt_Thong_Ke.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Thong_Ke.Location = new Point(1, 1);
            Btt_Thong_Ke.Name = "Btt_Thong_Ke";
            Btt_Thong_Ke.Size = new Size(257, 44);
            Btt_Thong_Ke.TabIndex = 15;
            Btt_Thong_Ke.Text = "Thống Kê (Ctrl  + P)";
            Btt_Thong_Ke.UseVisualStyleBackColor = true;
            Btt_Thong_Ke.Click += Btt_Thong_Ke_Click;
            // 
            // Tong_Sach
            // 
            Tong_Sach.AutoSize = true;
            Tong_Sach.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Tong_Sach.Location = new Point(808, 582);
            Tong_Sach.Name = "Tong_Sach";
            Tong_Sach.Size = new Size(134, 25);
            Tong_Sach.TabIndex = 16;
            Tong_Sach.Text = "Tổng sách:";
            // 
            // Text_Box_So_Sach
            // 
            Text_Box_So_Sach.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Text_Box_So_Sach.Location = new Point(948, 580);
            Text_Box_So_Sach.Name = "Text_Box_So_Sach";
            Text_Box_So_Sach.ReadOnly = true;
            Text_Box_So_Sach.Size = new Size(140, 29);
            Text_Box_So_Sach.TabIndex = 18;
            // 
            // Btt_Lam_Moi
            // 
            Btt_Lam_Moi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Lam_Moi.Location = new Point(980, 100);
            Btt_Lam_Moi.Name = "Btt_Lam_Moi";
            Btt_Lam_Moi.Size = new Size(180, 36);
            Btt_Lam_Moi.TabIndex = 19;
            Btt_Lam_Moi.Text = "🔄 Làm Mới";
            Btt_Lam_Moi.UseVisualStyleBackColor = true;
            Btt_Lam_Moi.Click += Btt_Lam_Moi_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 616);
            Controls.Add(Btt_Lam_Moi);
            Controls.Add(Text_Box_So_Sach);
            Controls.Add(Tong_Sach);
            Controls.Add(Btt_Thong_Ke);
            Controls.Add(Btt_Tim);
            Controls.Add(Combo_Box_The_Loai);
            Controls.Add(Text_Box_Nam_Xuat_Ban);
            Controls.Add(Text_Box_Ten_Sach);
            Controls.Add(Text_Box_Ma_Sach);
            Controls.Add(Btt_Xoa);
            Controls.Add(Btt_Sua);
            Controls.Add(Btt_Them);
            Controls.Add(The_Loai);
            Controls.Add(Nam_Xuat_Ban);
            Controls.Add(Ten_Sach);
            Controls.Add(Ma_Sach);
            Controls.Add(Thong_Tin_Sach);
            Controls.Add(Data_Grid_View);
            Controls.Add(Title);
            KeyPreview = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            KeyDown += Key_Ctrl_P;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private DataGridView Data_Grid_View;
        private Label Thong_Tin_Sach;
        private Label Ma_Sach;
        private Label Ten_Sach;
        private Label Nam_Xuat_Ban;
        private Label The_Loai;
        private Button Btt_Them;
        private Button Btt_Sua;
        private Button Btt_Xoa;
        private TextBox Text_Box_Ma_Sach;
        private TextBox Text_Box_Ten_Sach;
        private TextBox Text_Box_Nam_Xuat_Ban;
        private ComboBox Combo_Box_The_Loai;
        private Button Btt_Tim;
        private Button Btt_Thong_Ke;
        private Label Tong_Sach;
        private TextBox Text_Box_So_Sach;
        private Button Btt_Lam_Moi;
    }
}
