namespace Quan_Ly_Sach {
    partial class Form_Them_Sach {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            Combo_Box_The_Loai = new ComboBox();
            Text_Box_Nam_Xuat_Ban = new TextBox();
            Text_Box_Ten_Sach = new TextBox();
            The_Loai = new Label();
            Nam_Xuat_Ban = new Label();
            Ten_Sach = new Label();
            Title = new Label();
            Btt_Submit = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // Combo_Box_The_Loai
            // 
            Combo_Box_The_Loai.FormattingEnabled = true;
            Combo_Box_The_Loai.Location = new Point(287, 309);
            Combo_Box_The_Loai.Name = "Combo_Box_The_Loai";
            Combo_Box_The_Loai.Size = new Size(189, 28);
            Combo_Box_The_Loai.TabIndex = 21;
            // 
            // Text_Box_Nam_Xuat_Ban
            // 
            Text_Box_Nam_Xuat_Ban.Location = new Point(287, 234);
            Text_Box_Nam_Xuat_Ban.Name = "Text_Box_Nam_Xuat_Ban";
            Text_Box_Nam_Xuat_Ban.Size = new Size(189, 27);
            Text_Box_Nam_Xuat_Ban.TabIndex = 20;
            // 
            // Text_Box_Ten_Sach
            // 
            Text_Box_Ten_Sach.Location = new Point(287, 166);
            Text_Box_Ten_Sach.Name = "Text_Box_Ten_Sach";
            Text_Box_Ten_Sach.Size = new Size(189, 27);
            Text_Box_Ten_Sach.TabIndex = 19;
            // 
            // The_Loai
            // 
            The_Loai.AutoSize = true;
            The_Loai.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            The_Loai.Location = new Point(88, 312);
            The_Loai.Name = "The_Loai";
            The_Loai.Size = new Size(107, 25);
            The_Loai.TabIndex = 17;
            The_Loai.Text = "Thể Loại";
            // 
            // Nam_Xuat_Ban
            // 
            Nam_Xuat_Ban.AutoSize = true;
            Nam_Xuat_Ban.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nam_Xuat_Ban.Location = new Point(88, 236);
            Nam_Xuat_Ban.Name = "Nam_Xuat_Ban";
            Nam_Xuat_Ban.Size = new Size(167, 25);
            Nam_Xuat_Ban.TabIndex = 16;
            Nam_Xuat_Ban.Text = "Năm xuất bản";
            // 
            // Ten_Sach
            // 
            Ten_Sach.AutoSize = true;
            Ten_Sach.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Ten_Sach.Location = new Point(88, 168);
            Ten_Sach.Name = "Ten_Sach";
            Ten_Sach.Size = new Size(113, 25);
            Ten_Sach.TabIndex = 15;
            Ten_Sach.Text = "Tên Sách";
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Verdana", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.Location = new Point(143, 25);
            Title.Name = "Title";
            Title.Size = new Size(333, 45);
            Title.TabIndex = 22;
            Title.Text = "Thêm Sách Mới";
            // 
            // Btt_Submit
            // 
            Btt_Submit.Font = new Font("Stencil", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btt_Submit.Location = new Point(414, 372);
            Btt_Submit.Name = "Btt_Submit";
            Btt_Submit.Size = new Size(146, 41);
            Btt_Submit.TabIndex = 23;
            Btt_Submit.Text = "Submit";
            Btt_Submit.UseVisualStyleBackColor = true;
            Btt_Submit.Click += Btt_Submit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(57, 95);
            label1.Name = "label1";
            label1.Size = new Size(386, 25);
            label1.TabIndex = 24;
            label1.Text = "Nhập Thông Tin Sách Muốn Thêm";
            // 
            // Form_Them_Sach
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 455);
            Controls.Add(label1);
            Controls.Add(Btt_Submit);
            Controls.Add(Title);
            Controls.Add(Combo_Box_The_Loai);
            Controls.Add(Text_Box_Nam_Xuat_Ban);
            Controls.Add(Text_Box_Ten_Sach);
            Controls.Add(The_Loai);
            Controls.Add(Nam_Xuat_Ban);
            Controls.Add(Ten_Sach);
            Name = "Form_Them_Sach";
            Text = "Form_Them_Sach";
            Load += Form_Them_Sach_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox Combo_Box_The_Loai;
        private TextBox Text_Box_Nam_Xuat_Ban;
        private TextBox Text_Box_Ten_Sach;
        private Label The_Loai;
        private Label Nam_Xuat_Ban;
        private Label Ten_Sach;
        private Label Title;
        private Button Btt_Submit;
        private Label label1;
    }
}