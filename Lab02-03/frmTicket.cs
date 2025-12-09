using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_03
{
    public partial class frmTicket : Form
    {
        const int GIA_HANG1 = 30000;
        const int GIA_HANG2 = 40000;
        const int GIA_HANG3 = 50000;
        const int GIA_HANG4 = 80000;
        public frmTicket()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (Control c in groupBoxGhe.Controls)
            {
                if (c is Button)
                {
                    c.BackColor = Color.White;
                    c.Click += new EventHandler(btnGhe_Click);
                }
            }
        }

        private void btnGhe_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.Blue;
            }
            else if (btn.BackColor == Color.Blue)
            {
                btn.BackColor = Color.White;
            }
            else if (btn.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế đã được bán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private int TinhGiaVe(int soGhe)
        {
            if (soGhe <= 5) return GIA_HANG1;
            else if (soGhe <= 10) return GIA_HANG2;
            else if (soGhe <= 15) return GIA_HANG3;
            else return GIA_HANG4;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            double tongTien = 0;
            foreach (Control c in groupBoxGhe.Controls)
            {
                if (c is Button)
                {
                    Button btn = c as Button;
                    if (btn.BackColor == Color.Blue)
                    {
                        btn.BackColor = Color.Yellow;
                        int soGhe = int.Parse(btn.Text);
                        tongTien += TinhGiaVe(soGhe);
                    }
                }
            }

            lblThanhTien.Text = String.Format("{0:N0} VNĐ", tongTien);
            if (tongTien == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi thanh toán!");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (Control c in groupBoxGhe.Controls)
            {
                if (c is Button)
                {
                    Button btn = c as Button;
                    if (btn.BackColor == Color.Blue)
                    {
                        btn.BackColor = Color.White;
                    }
                }
            }
            lblThanhTien.Text = "0 VNĐ";
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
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