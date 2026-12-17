namespace Quan_Ly_Sach {
    partial class Form_Thong_Ke {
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
            Title = new Label();
            Data_Grid_View = new DataGridView();
            Btt_Back = new Button();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Verdana", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = SystemColors.HotTrack;
            Title.Location = new Point(432, 20);
            Title.Name = "Title";
            Title.Size = new Size(232, 48);
            Title.TabIndex = 0;
            Title.Text = "Thống Kê";
            // 
            // Data_Grid_View
            // 
            Data_Grid_View.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Data_Grid_View.Location = new Point(12, 87);
            Data_Grid_View.Name = "Data_Grid_View";
            Data_Grid_View.RowHeadersWidth = 51;
            Data_Grid_View.Size = new Size(1078, 487);
            Data_Grid_View.TabIndex = 1;
            Data_Grid_View.DataBindingComplete += Doi_Ten;
            // 
            // Btt_Back
            // 
            Btt_Back.Font = new Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Back.ForeColor = Color.Red;
            Btt_Back.Location = new Point(924, 600);
            Btt_Back.Name = "Btt_Back";
            Btt_Back.Size = new Size(143, 41);
            Btt_Back.TabIndex = 2;
            Btt_Back.Text = "Back <--";
            Btt_Back.UseVisualStyleBackColor = true;
            Btt_Back.Click += Btt_Back_Click;
            // 
            // Form_Thong_Ke
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1102, 653);
            Controls.Add(Btt_Back);
            Controls.Add(Data_Grid_View);
            Controls.Add(Title);
            Name = "Form_Thong_Ke";
            Text = "Form_Thong_Ke";
            Load += Form_Thong_Ke_Load;
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private DataGridView Data_Grid_View;
        private Button Btt_Back;
    }
}