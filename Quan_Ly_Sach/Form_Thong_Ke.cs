using Quan_Ly_Sach.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Quan_Ly_Sach {
    public partial class Form_Thong_Ke : Form {
        public Form_Thong_Ke() {
            InitializeComponent();
        }

        private void Form_Thong_Ke_Load(object sender, EventArgs e) {
            using (var db = new db_ad2549_baitapContext()) {
                var list = db.Saches.Select(s => new {
                    Nam_Xuat_Ban = s.Nam_Xuat_Ban,
                    Ma_Sach = s.Ma_Sach,
                    Ten_Sach = s.Ten_Sach,
                    Ma_Loai = s.Ma_Loai,
                    Ten_Loai = s.Ma_LoaiNavigation.Ten_Loai
                }).OrderByDescending(a => a.Nam_Xuat_Ban).ToList();
                Data_Grid_View.DataSource = list;
            }
        }

        private void Doi_Ten(object sender, DataGridViewBindingCompleteEventArgs e) {
            Data_Grid_View.Columns["Nam_Xuat_Ban"].HeaderText = "Năm Xuất Bản";
            Data_Grid_View.Columns["Ma_Sach"].HeaderText = "Mã Sách";
            Data_Grid_View.Columns["Ten_Sach"].HeaderText = "Tên Sách";
            Data_Grid_View.Columns["Ma_Loai"].HeaderText = "Mã Loại";
            Data_Grid_View.Columns["Ten_Loai"].HeaderText = "Tên Loại";
        }

        private void Btt_Back_Click(object sender, EventArgs e) {
            this.Close();
        }
    }
}
