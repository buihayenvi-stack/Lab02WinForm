using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_04
{
    public partial class frmQLTK : Form
    {
        public frmQLTK()
        {
            InitializeComponent();
        }

        private void btnThemCapNhat_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu (Validation)
            if (txtSoTK.Text == "" || txtTenKH.Text == "" || txtDiaChi.Text == "" || txtSoTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra số tiền có phải số không
            if (!decimal.TryParse(txtSoTien.Text, out decimal soTien))
            {
                MessageBox.Show("Số tiền phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra xem Số Tài Khoản đã tồn tại trong ListView chưa
            int index = GetAccountIndex(txtSoTK.Text);

            if (index == -1)
            {
                // === TRƯỜNG HỢP THÊM MỚI (Chưa tìm thấy STK) ===

                // Tạo một dòng mới (ListViewItem)
                ListViewItem item = new ListViewItem((lsvTaiKhoan.Items.Count + 1).ToString()); // Cột STT

                // Thêm các cột tiếp theo (SubItems)
                item.SubItems.Add(txtSoTK.Text);
                item.SubItems.Add(txtTenKH.Text);
                item.SubItems.Add(txtDiaChi.Text);
                item.SubItems.Add(txtSoTien.Text);

                // Đẩy dòng đó vào ListView
                lsvTaiKhoan.Items.Add(item);

                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo");
            }
            else
            {
                // === TRƯỜNG HỢP CẬP NHẬT (Đã tìm thấy STK tại dòng 'index') ===

                // Cập nhật lại các cột (SubItems) của dòng tìm thấy
                lsvTaiKhoan.Items[index].SubItems[1].Text = txtSoTK.Text; // (Thực ra ko cần dòng này vì STK giống nhau)
                lsvTaiKhoan.Items[index].SubItems[2].Text = txtTenKH.Text;
                lsvTaiKhoan.Items[index].SubItems[3].Text = txtDiaChi.Text;
                lsvTaiKhoan.Items[index].SubItems[4].Text = txtSoTien.Text;

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo");
            }

            // Tính lại tổng tiền sau khi thêm/sửa
            UpdateTongTien();

            // Xóa trắng các ô nhập liệu
            ResetInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Tìm vị trí dòng cần xóa dựa trên Số Tài Khoản
            int index = GetAccountIndex(txtSoTK.Text);

            if (index != -1)
            {
                // Tìm thấy -> Hỏi xác nhận
                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    lsvTaiKhoan.Items.RemoveAt(index);
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo");

                    // Cập nhật lại STT (nếu cần thiết cho đẹp)
                    for (int i = 0; i < lsvTaiKhoan.Items.Count; i++)
                    {
                        lsvTaiKhoan.Items[i].Text = (i + 1).ToString();
                    }

                    UpdateTongTien();
                    ResetInput();
                }
            }
            else
            {
                // Không tìm thấy
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lsvTaiKhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvTaiKhoan.SelectedItems.Count > 0)
            {
                // Lấy dòng đang chọn đầu tiên
                ListViewItem item = lsvTaiKhoan.SelectedItems[0];

                // Đổ dữ liệu từ các cột (SubItems) vào TextBox
                // item.Text là cột đầu tiên (STT), SubItems[1] là cột 2 (STK)...
                txtSoTK.Text = item.SubItems[1].Text;
                txtTenKH.Text = item.SubItems[2].Text;
                txtDiaChi.Text = item.SubItems[3].Text;
                txtSoTien.Text = item.SubItems[4].Text;
            }
        }
        // 4. HÀM PHỤ TRỢ: TÌM KIẾM SỐ TÀI KHOẢN TRONG LISTVIEW
        // Trả về vị trí (index) nếu thấy, trả về -1 nếu không thấy
        private int GetAccountIndex(string accountNum)
        {
            for (int i = 0; i < lsvTaiKhoan.Items.Count; i++)
            {
                // So sánh cột thứ 2 (index 1) là Mã Tài Khoản
                if (lsvTaiKhoan.Items[i].SubItems[1].Text == accountNum)
                {
                    return i;
                }
            }
            return -1;
        }

        // 5. HÀM PHỤ TRỢ: TÍNH TỔNG TIỀN
        private void UpdateTongTien()
        {
            decimal total = 0;
            foreach (ListViewItem item in lsvTaiKhoan.Items)
            {
                // Cột tiền là SubItems[4]
                decimal temp;
                if (decimal.TryParse(item.SubItems[4].Text, out temp))
                {
                    total += temp;
                }
            }
            txtTongTien.Text = total.ToString(); // Có thể format "N0" cho đẹp
        }

        // Hàm xóa trắng ô nhập
        private void ResetInput()
        {
            txtSoTK.Text = "";
            txtTenKH.Text = "";
            txtDiaChi.Text = "";
            txtSoTien.Text = "";
            txtSoTK.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}