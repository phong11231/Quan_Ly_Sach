using Quan_Ly_Sach.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Quan_Ly_Sach {
    public partial class Form_Them_Sach : Form {
        public Form_Them_Sach() {
            InitializeComponent();
        }

        private void Btt_Submit_Click(object sender, EventArgs e) {
            if (!Check_Null())
                return;
            string ten_sach = Text_Box_Ten_Sach.Text.Trim();
            int nam_xuat_ban = int.Parse(Text_Box_Nam_Xuat_Ban.Text.Trim());
            string loai_sach = Combo_Box_The_Loai.SelectedItem.ToString();
            using(var db = new db_ad2549_baitapContext()) {
                var loai = db.Loai_Saches.FirstOrDefault(s => s.Ten_Loai == loai_sach);
                if(loai == null) {
                    MessageBox.Show("Không tồn tại loại sách này", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int ma_loai = loai.Ma_Loai;
                int max = db.Saches
                    .Select(a => a.Ma_Sach).ToList()
                    .Select(s => int.Parse(s.Substring(2))).DefaultIfEmpty(0).Max();
                var tung_tu = loai_sach.Split(" ");
                string ky_tu = tung_tu[0][0].ToString() + tung_tu[1][0].ToString();
                string ma_sach = ky_tu + (max + 1).ToString("D4");
                db.Saches.Add(new Sach {
                    Ma_Sach = ma_sach,
                    Ten_Sach = ten_sach,
                    Nam_Xuat_Ban = nam_xuat_ban,
                    Ma_Loai = ma_loai
                });
                db.SaveChanges();
                MessageBox.Show("Thêm thành công cuốn sách " +
                    $"\n Tên sách: {ten_sach}" +
                    $"\n Năm xuất bản: {nam_xuat_ban}" +
                    $"\n Thể loại: {loai_sach}", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }

        }

        private bool Check_Null() {
            if (string.IsNullOrWhiteSpace(Text_Box_Ten_Sach.Text.Trim())) {
                MessageBox.Show("Vui lòng nhập tên sách", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(Text_Box_Nam_Xuat_Ban.Text.Trim(), out int nam_xuat_ban)) {
                MessageBox.Show("Vui lòng nhập năm xuất bản hợp lệ", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (Combo_Box_The_Loai.SelectedItem == null) {
                MessageBox.Show("Vui lòng chọn thể loại", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void Form_Them_Sach_Load(object sender, EventArgs e) {
            using(var db = new db_ad2549_baitapContext()) {
                var list = db.Loai_Saches.Select(s => s.Ten_Loai).ToList();
                foreach(var i in list) {
                    Combo_Box_The_Loai.Items.Add(i);
                }
            }

        }
    }
}
