using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_01
{
    public partial class frmMayTinh : Form
    {
        public frmMayTinh()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt_Number1.Text);
                float number2 = float.Parse(txt_Number2.Text);
                float result = number1 + number2;
                txt_Answer.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input format. Please enter numeric values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt_Number1.Text);
                float number2 = float.Parse(txt_Number2.Text);
                float result = number1 - number2;
                txt_Answer.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input format. Please enter numeric values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt_Number1.Text);
                float number2 = float.Parse(txt_Number2.Text);
                float result = number1 * number2;
                txt_Answer.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input format. Please enter numeric values.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Parse dữ liệu
                float number1 = float.Parse(txt_Number1.Text);
                float number2 = float.Parse(txt_Number2.Text);

                // 2. TỰ KIỂM TRA VÀ NÉM LỖI
                // Nếu số chia là 0, ta chủ động kích hoạt lỗi DivideByZeroException
                if (number2 == 0)
                {
                    throw new DivideByZeroException();
                }

                // 3. Tính toán (Code sẽ không chạy tới đây nếu đã throw lỗi ở trên)
                float result = number1 / number2;
                txt_Answer.Text = result.ToString();
            }
            catch (FormatException)
            {
                // Bắt lỗi nhập chữ
                MessageBox.Show("Vui lòng nhập số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DivideByZeroException)
            {
                // Bắt lỗi chia cho 0 (do ta vừa ném xuống từ lệnh throw)
                MessageBox.Show("Không thể chia cho 0", "Lỗi toán học", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Bắt các lỗi khác (nếu có)
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}