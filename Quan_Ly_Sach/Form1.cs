using Quan_Ly_Sach.Models;
using System.Text;

namespace Quan_Ly_Sach {
    public partial class Form1 : Form {

        Dictionary<string, string> list_xoa = new Dictionary<string, string>();

        //private bool day_la_btt_tim = false;
        public Form1() {
            InitializeComponent();
        }


        private void Hien_View(db_ad2549_baitapContext db) {
            Data_Grid_View.DataSource = db.Saches.Select(s => new {
                Ma_Sach = s.Ma_Sach,
                Ten_Sach = s.Ten_Sach,
                Nam_Xuat_Ban = s.Nam_Xuat_Ban,
                The_Loai = s.Ma_LoaiNavigation.Ten_Loai
            }).ToList();
            Text_Box_So_Sach.Text = db.Saches.Count().ToString() + " (Quyển)";

        }

        private void Reset() {
            Data_Grid_View.ClearSelection();
            Text_Box_Ma_Sach.Text = "";
            Text_Box_Nam_Xuat_Ban.Text = "";
            Text_Box_Ten_Sach.Text = "";
            Combo_Box_The_Loai.SelectedIndex = 0;
        }
        private void Form1_Load(object sender, EventArgs e) {
            using (var db = new db_ad2549_baitapContext()) {
                var combo_ten_loai = db.Loai_Saches.Select(s => s.Ten_Loai).ToList();
                combo_ten_loai.Insert(0, "Tất cả");
                Combo_Box_The_Loai.DataSource = combo_ten_loai;


                Hien_View(db);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) {
            if (Data_Grid_View.CurrentRow == null)
                return;
            Text_Box_Ma_Sach.Text = Data_Grid_View.CurrentRow.Cells["Ma_Sach"].Value.ToString();
            Text_Box_Ten_Sach.Text = Data_Grid_View.CurrentRow.Cells["Ten_Sach"].Value.ToString();
            Text_Box_Nam_Xuat_Ban.Text = Data_Grid_View.CurrentRow.Cells["Nam_Xuat_Ban"].Value.ToString();
            Combo_Box_The_Loai.SelectedItem = Data_Grid_View.CurrentRow.Cells["The_Loai"].Value.ToString();
        }

        private void Btt_Them_Click(object sender, EventArgs e) {
            (new Form_Them_Sach()).ShowDialog();
            using (var db = new db_ad2549_baitapContext()) {
                Hien_View(db);
            }
            Reset();
        }




        private void Btt_Xoa_Click(object sender, EventArgs e) {
            if (Data_Grid_View.SelectedRows.Count == 0) {
                MessageBox.Show("Vui lòng chọn những cuốn sách bạn muốn xóa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            foreach (DataGridViewRow r in Data_Grid_View.SelectedRows) {
                string ma_sach = r.Cells["Ma_Sach"].Value.ToString();
                string ten_sach = r.Cells["Ten_Sach"].Value.ToString();
                list_xoa[ma_sach] = ten_sach;
            }

            StringBuilder thong_bao = new StringBuilder();
            thong_bao.AppendLine("Bạn chắc chắn muốn xóa ?");
            foreach (var i in list_xoa) {
                thong_bao.AppendLine($"Mã sách: {i.Key} - Tên sách: {i.Value}");
            }
            if (MessageBox.Show($"{thong_bao}", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) {
                list_xoa.Clear();
                return;
            }
            //================
            using (var db = new db_ad2549_baitapContext()) {
                foreach (var i in list_xoa) {
                    var s = db.Saches.FirstOrDefault(s => s.Ma_Sach == i.Key);
                    if (s == null) {
                        MessageBox.Show($"Không tìm thấy cuốn: Mã sách: {i.Key} - Tên sách: {i.Value}", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        list_xoa.Clear();
                        return;
                    }
                    db.Remove(s);
                }
                db.SaveChanges();
                MessageBox.Show($"Đã xóa thành công {list_xoa.Count} cuốn sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                list_xoa.Clear();
                Hien_View(db);
                Reset();
            }



        }

        private void Btt_Sua_Click(object sender, EventArgs e) {
            if (Data_Grid_View.CurrentRow == null) {
                MessageBox.Show("Vui lòng chọn cuốn sách muốn sửa", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Data_Grid_View.SelectedRows.Count > 1) {
                MessageBox.Show("Chỉ sửa được 1 lần/1 cuốn sách", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var db = new db_ad2549_baitapContext()) {
                string ma_sach = Data_Grid_View.CurrentRow.Cells["Ma_Sach"].Value.ToString();
                var sach = db.Saches.FirstOrDefault(s => s.Ma_Sach == ma_sach);
                if (sach == null) {
                    MessageBox.Show("Không tìm thấy sách");
                    return;
                }
                string ten_sach = Text_Box_Ten_Sach.Text.Trim();
                if (!int.TryParse(Text_Box_Nam_Xuat_Ban.Text.Trim(), out int nam_xuat_ban)) {
                    MessageBox.Show("Vui lòng nhập năm xuất bản hợp lệ (Là số nguyên)", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string the_loai = Combo_Box_The_Loai.SelectedItem.ToString();
                StringBuilder thong_tin = new StringBuilder();
                thong_tin.AppendLine($"Bạn chắc chắn muốn sửa cuốn {ma_sach} thành:");
                thong_tin.AppendLine($"Tên sách: {ten_sach}");
                thong_tin.AppendLine($"Năm xuất bản: {nam_xuat_ban}");
                thong_tin.AppendLine($"Thể loại: {the_loai}");
                if (MessageBox.Show($"{thong_tin}", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) {
                    return;
                }
                sach.Ten_Sach = ten_sach;
                sach.Nam_Xuat_Ban = nam_xuat_ban;
                var loai = db.Loai_Saches.FirstOrDefault(s => s.Ten_Loai == the_loai);
                if (loai == null) {
                    MessageBox.Show("Không tìm thấy loại sách này", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                sach.Ma_Loai = loai.Ma_Loai;
                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hien_View(db);
                Reset();
            }
        }



        private void Btt_Tim_Click(object sender, EventArgs e) {

            using (var db = new db_ad2549_baitapContext()) {
                IQueryable<Sach> q = db.Saches;
                if (!string.IsNullOrWhiteSpace(Text_Box_Ma_Sach.Text.Trim())) {
                    q = q.Where(s => s.Ma_Sach.Contains(Text_Box_Ma_Sach.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(Text_Box_Ten_Sach.Text.Trim())) {
                    q = q.Where(s => s.Ten_Sach.Contains(Text_Box_Ten_Sach.Text.Trim()));
                }
                if (!string.IsNullOrWhiteSpace(Text_Box_Nam_Xuat_Ban.Text.Trim())) {
                    if (!int.TryParse(Text_Box_Nam_Xuat_Ban.Text.Trim(), out int nam_xuat_ban)) {
                        MessageBox.Show("Vui lòng nhập năm xuất bản hợp lệ", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Text_Box_Nam_Xuat_Ban.Text = "";
                        Text_Box_Nam_Xuat_Ban.Focus();
                        return;
                    }
                    q = q.Where(s => s.Nam_Xuat_Ban == nam_xuat_ban);
                }
                if (Combo_Box_The_Loai.SelectedIndex > 0) {
                    var loai = db.Loai_Saches
                        .FirstOrDefault(s => s.Ten_Loai == Combo_Box_The_Loai.SelectedItem.ToString());
                    if (loai == null) {
                        MessageBox.Show("Không có loại sách này", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    q = q.Where(s => s.Ma_Loai == loai.Ma_Loai);
                }
                var list = q.Select(s => new {
                    Ma_Sach = s.Ma_Sach,
                    Ten_Sach = s.Ten_Sach,
                    Nam_Xuat_Ban = s.Nam_Xuat_Ban,
                    The_Loai = s.Ma_LoaiNavigation.Ten_Loai
                }).ToList();
                if (list.Count == 0) {
                    MessageBox.Show("Không tìm thấy sách", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Reset();
                    return;
                }
                Data_Grid_View.DataSource = list;
                Text_Box_So_Sach.Text = list.Count.ToString() + " (Quyển)";
            }
        }

        private void Btt_Thong_Ke_Click(object sender, EventArgs e) {
            (new Form_Thong_Ke()).ShowDialog();
        }

        private void Key_Ctrl_P(object sender, KeyEventArgs e) {
            if (e.Control && e.KeyCode == Keys.P)
                (new Form_Thong_Ke()).ShowDialog();
        }

        private void Btt_Lam_Moi_Click(object sender, EventArgs e) {
            Reset();
            using (var db = new db_ad2549_baitapContext()) {
                Hien_View(db);
            }
        }

        private void Doi_Ten(object sender, DataGridViewBindingCompleteEventArgs e) {
            Data_Grid_View.Columns["Ma_Sach"].HeaderText = "Mã sách";
            Data_Grid_View.Columns["Nam_Xuat_Ban"].HeaderText = "Năm xuất bản";
            Data_Grid_View.Columns["Ten_Sach"].HeaderText = "Tên sách";
            Data_Grid_View.Columns["The_Loai"].HeaderText = "Thể Loại";
        }
    }
}
