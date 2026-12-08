using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo13
{
    public partial class Form1 : Form
    {
        private readonly Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void enter_Click(object sender, EventArgs e)
        {
            if (username_textbox.Text.Length != 11)
            {
                MessageBox.Show("非法：手机号不为11位");
                return;
            }
            if (username_textbox.Text != "12345678901")
            {
                MessageBox.Show("手机号错误");
                return;
            }
            if (textBox2.Text != "123456")
            {
                MessageBox.Show("密码错误");
                return;
            }
            //剩下的就只有成功的情况
            MessageBox.Show("登录成功!");
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("退出程序");
            Application.Exit();
        }

        private void btn_mouse_enter(object sender, EventArgs e)
        {
            int maxX = Math.Max(21, ClientSize.Width - btn.Width - 20);
            int maxY = Math.Max(21, ClientSize.Height - btn.Height - 20);
            btn.Left = rnd.Next(20, maxX);
            btn.Top = rnd.Next(20, maxY);
            exit.Focus();
        }

        private bool isnum(string x)
        {
            string pattern = "0123456789";
            return pattern.Contains(x) ? true : false;
        }

        private void username_textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            string x = e.KeyChar.ToString();
            if (!isnum(x) && e.KeyChar !='\b')
            {
                MessageBox.Show("非法键入");
                e.Handled = true;
            }
        }
    }
}
