using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class frmQLSV : Form
    {
        public frmQLSV()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Các code khởi tạo cũ của bạn (ví dụ: combobox khoa)
            if (cmb_khoa.Items.Count > 0) cmb_khoa.SelectedIndex = 0;

            // NẾU CÓ LÀM CHỨC NĂNG LỌC: Khởi tạo ComboBox Lọc
            if (cmb_LocKhoa.Items.Count == 0) // Kiểm tra để tránh thêm trùng nếu load lại
            {
                cmb_LocKhoa.Items.Add("Tất cả");
                cmb_LocKhoa.Items.Add("CNTT");
                cmb_LocKhoa.Items.Add("QTKD");
                cmb_LocKhoa.Items.Add("NNA");
                // ... thêm các khoa khác nếu cần
                cmb_LocKhoa.SelectedIndex = 0;
            }

            // --- BẮT ĐẦU THÊM 10 DÒNG DỮ LIỆU MẪU TẠI ĐÂY ---
            // Cấu trúc: Mã SV, Họ Tên, Giới Tính, Điểm TB, Khoa
            dgv_students.Rows.Add("SV001", "Nguyễn Văn An", "Nam", "8.5", "CNTT");
            dgv_students.Rows.Add("SV002", "Trần Thị Bình", "Nữ", "7.2", "QTKD");
            dgv_students.Rows.Add("SV003", "Lê Hoàng Cường", "Nam", "6.8", "CNTT");
            dgv_students.Rows.Add("SV004", "Phạm Mỹ Dung", "Nữ", "9.1", "NNA");
            dgv_students.Rows.Add("SV005", "Hoàng Đức Dũng", "Nam", "5.5", "CNTT");
            dgv_students.Rows.Add("SV006", "Vũ Thị Thu Hà", "Nữ", "8.0", "QTKD");
            dgv_students.Rows.Add("SV007", "Đặng Quang Huy", "Nam", "7.9", "CNTT");
            dgv_students.Rows.Add("SV008", "Bùi Phương Lan", "Nữ", "6.5", "QTKD");
            dgv_students.Rows.Add("SV009", "Ngô Tuấn Kiệt", "Nam", "8.8", "CNTT");
            dgv_students.Rows.Add("SV010", "Lý Thị Mai", "Nữ", "7.4", "NNA");
            // --- KẾT THÚC THÊM DỮ LIỆU MẪU ---

            // Khởi tạo ComboBox Xếp Loại
            cmb_XepLoai.Items.Add("Tất cả");
            cmb_XepLoai.Items.Add("Giỏi");      // >= 8.0
            cmb_XepLoai.Items.Add("Khá");       // >= 6.5 và < 8.0
            cmb_XepLoai.Items.Add("Trung Bình");// >= 5.0 và < 6.5
            cmb_XepLoai.Items.Add("Yếu");       // < 5.0

            cmb_XepLoai.SelectedIndex = 0; // Mặc định chọn Tất cả

            // QUAN TRỌNG: Gọi hàm cập nhật thống kê để hiện số lượng Nam/Nữ ngay lập tức
            UpdateStudentCounts();
        }

        private int GetSelectedRow(string studentId)
        {
            for (int i = 0; i < dgv_students.Rows.Count; i++)
            {
                var val = dgv_students.Rows[i].Cells[0].Value;
                if (val != null && val.ToString() == studentId)
                {
                    return i;
                }
            }
            return -1;
        }

        private void InsertUpdate(int selectedRow)
        {
            dgv_students.Rows[selectedRow].Cells[0].Value = txt_ma.Text;
            dgv_students.Rows[selectedRow].Cells[1].Value = txt_hoten.Text;
            dgv_students.Rows[selectedRow].Cells[2].Value = rb_nu.Checked ? "Nữ" : "Nam";
            dgv_students.Rows[selectedRow].Cells[3].Value =
            float.Parse(txt_diem.Text).ToString();
            dgv_students.Rows[selectedRow].Cells[4].Value = cmb_khoa.Text;
        }

        private void btn_Up_Click(object sender, EventArgs e)
        {
            try
            {
                if (txt_ma.Text == "" || txt_hoten.Text == "" || txt_diem.Text == "")
                {
                    throw new Exception("Vui lòng nhập đầy đủ thông tin sinh viên.");
                }
                int selectedRow = GetSelectedRow(txt_ma.Text);
                if (selectedRow == -1)
                {
                    selectedRow = dgv_students.Rows.Add();
                    InsertUpdate(selectedRow);
                    MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    InsertUpdate(selectedRow);
                    MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                UpdateStudentCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_De_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra xem người dùng có chọn dòng nào không
                // Nếu số dòng được chọn bằng 0 thì báo lỗi
                if (dgv_students.SelectedRows.Count == 0)
                {
                    throw new Exception("Vui lòng chọn dòng cần xóa trên danh sách!");
                }

                // 2. Lấy vị trí (Index) của dòng đang chọn đầu tiên
                int selectedIndex = dgv_students.SelectedRows[0].Index;

                // Lấy đối tượng dòng để xử lý
                DataGridViewRow row = dgv_students.Rows[selectedIndex];

                // [Phòng ngừa] Nếu người dùng click vào dòng trống cuối cùng (dòng new row)
                if (row.IsNewRow)
                {
                    MessageBox.Show("Dòng này không có dữ liệu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Lấy thông tin Mã SV (cột 0) và Tên (cột 1) để hiện thông báo xác nhận cho rõ ràng
                string maSV = row.Cells[0].Value.ToString();
                string tenSV = row.Cells[1].Value.ToString();

                // 4. Hiện hộp thoại hỏi
                DialogResult dr = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sinh viên: {tenSV} (Mã: {maSV}) không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    // 5. Thực hiện xóa dòng tại vị trí đã lấy
                    dgv_students.Rows.RemoveAt(selectedIndex);

                    // 6. Cập nhật lại Textbox đếm số lượng Nam/Nữ (Hàm đã viết ở bài trước)
                    UpdateStudentCounts();

                    // 7. Xóa trắng các ô nhập liệu (để tránh nhầm lẫn)
                    txt_ma.Text = "";
                    txt_hoten.Text = "";
                    txt_diem.Text = "";
                    cmb_khoa.SelectedIndex = 0;

                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateStudentCounts()
        {
            int namCount = 0;
            int nuCount = 0;

            // Duyệt qua tất cả các dòng trong DataGridView
            foreach (DataGridViewRow row in dgv_students.Rows)
            {
                // Kiểm tra dòng không rỗng và không phải là dòng mới chưa commit
                // Thêm điều kiện: && row.Visible == true
                if (row.Cells[0].Value != null && row.Visible == true)
                {
                    string gioiTinh = row.Cells[2].Value.ToString();

                    if (gioiTinh == "Nam")
                        namCount++;
                    else if (gioiTinh == "Nữ")
                        nuCount++;
                }
            }

            // Gán kết quả vào TextBox
            txt_numNam.Text = namCount.ToString();

            // Nếu bạn có TextBox hiển thị số Nữ thì gán luôn (ví dụ: txt_numNu)
            txt_numNu.Text = nuCount.ToString();
        }
        private void txt_numNam_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgv_students_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_students_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu click vào dòng hợp lệ
            if (e.RowIndex >= 0 && e.RowIndex < dgv_students.Rows.Count - 1) // Trừ 1 nếu dòng cuối là dòng trống (allowUserToAddRows)
            {
                DataGridViewRow row = dgv_students.Rows[e.RowIndex];

                if (row.Cells[0].Value != null)
                {
                    txt_ma.Text = row.Cells[0].Value.ToString();
                    txt_hoten.Text = row.Cells[1].Value.ToString();

                    string gioitinh = row.Cells[2].Value.ToString();
                    if (gioitinh == "Nữ") rb_nu.Checked = true;
                    else rb_nam.Checked = true; // Giả sử bạn có rb_nam

                    txt_diem.Text = row.Cells[3].Value.ToString();
                    cmb_khoa.Text = row.Cells[4].Value.ToString();
                }
            }
        }

        private void cmb_LocKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            try
            {
                // Lấy giá trị khoa đang được chọn để lọc
                string selectedKhoa = cmb_LocKhoa.SelectedItem.ToString();

                // Duyệt qua từng dòng trong DataGridView
                foreach (DataGridViewRow row in dgv_students.Rows)
                {
                    // Bỏ qua dòng trống cuối cùng (dòng NewRow)
                    if (row.IsNewRow) continue;

                    // Lấy giá trị Khoa của dòng hiện tại (Cột index 4 như code cũ của bạn)
                    // Lưu ý: Đảm bảo row.Cells[4] có dữ liệu để tránh lỗi Null
                    string khoaCuaSinhVien = row.Cells[4].Value != null ? row.Cells[4].Value.ToString() : "";

                    // LOGIC LỌC:
                    // Nếu chọn "Tất cả" HOẶC Khoa của SV trùng với Khoa đang chọn -> Hiện
                    if (selectedKhoa == "Tất cả" || khoaCuaSinhVien == selectedKhoa)
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        // Ngược lại -> Ẩn
                        row.Visible = false;
                    }
                }

                // Cập nhật lại số lượng sau khi lọc (chỉ đếm những dòng đang hiện)
                UpdateStudentCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message);
            }*/
            FilterStudentList();
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy từ khóa tìm kiếm và chuyển về chữ thường để so sánh
                // .Trim() để cắt khoảng trắng thừa 2 đầu
                string tuKhoa = txt_Search.Text.Trim().ToLower();

                // 2. Duyệt qua từng dòng trong DataGridView
                foreach (DataGridViewRow row in dgv_students.Rows)
                {
                    // Bỏ qua dòng mới (dòng trống cuối cùng)
                    if (row.IsNewRow) continue;

                    // Lấy giá trị tên sinh viên ở cột thứ 2 (index = 1)
                    string tenSV = row.Cells[1].Value != null ? row.Cells[1].Value.ToString().ToLower() : "";

                    // 3. Kiểm tra: Tên sinh viên có CHỨA từ khóa không?
                    if (tenSV.Contains(tuKhoa))
                    {
                        row.Visible = true; // Có chứa -> Hiện
                    }
                    else
                    {
                        row.Visible = false; // Không chứa -> Ẩn
                    }
                }

                // 4. Cập nhật lại số lượng sinh viên (Nam/Nữ) đang hiển thị
                UpdateStudentCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void FilterStudentList()
        {
            try
            {
                // 1. Lấy tất cả điều kiện từ giao diện
                string tuKhoa = txt_Search.Text.Trim().ToLower();

                string selectedKhoa = "Tất cả";
                if (cmb_LocKhoa.SelectedItem != null)
                    selectedKhoa = cmb_LocKhoa.SelectedItem.ToString();

                string selectedXepLoai = "Tất cả";
                if (cmb_XepLoai.SelectedItem != null)
                    selectedXepLoai = cmb_XepLoai.SelectedItem.ToString();

                // 2. Duyệt qua DataGridView
                foreach (DataGridViewRow row in dgv_students.Rows)
                {
                    if (row.IsNewRow) continue; // Bỏ qua dòng trống

                    // Lấy dữ liệu của dòng hiện tại
                    string tenSV = row.Cells[1].Value != null ? row.Cells[1].Value.ToString().ToLower() : "";
                    string khoaSV = row.Cells[4].Value != null ? row.Cells[4].Value.ToString() : "";
                    string diemString = row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : "0";

                    float diemSV = 0;
                    float.TryParse(diemString, out diemSV);

                    // Tính xếp loại của sinh viên này
                    string xepLoaiSV = GetXepLoaiHocLuc(diemSV);

                    // 3. KIỂM TRA ĐIỀU KIỆN (Logic AND)

                    // Điều kiện 1: Tên (Chứa từ khóa)
                    bool matchTen = tenSV.Contains(tuKhoa);

                    // Điều kiện 2: Khoa (Chọn Tất cả hoặc Trùng khớp)
                    bool matchKhoa = (selectedKhoa == "Tất cả" || khoaSV == selectedKhoa);

                    // Điều kiện 3: Xếp loại (Chọn Tất cả hoặc Trùng khớp)
                    bool matchXepLoai = (selectedXepLoai == "Tất cả" || xepLoaiSV == selectedXepLoai);

                    // 4. Quyết định Ẩn/Hiện
                    if (matchTen && matchKhoa && matchXepLoai)
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }

                // Cập nhật lại số lượng sau khi lọc
                UpdateStudentCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc dữ liệu: " + ex.Message);
            }
        }
        private string GetXepLoaiHocLuc(float diem)
        {
            if (diem >= 8) return "Giỏi";
            if (diem >= 6.5) return "Khá";
            if (diem >= 5) return "Trung Bình";
            return "Yếu";
        }

        private void cmb_XepLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterStudentList();
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            FilterStudentList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}