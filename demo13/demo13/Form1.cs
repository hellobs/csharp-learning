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
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void enter_Click(object sender, EventArgs e)
        {
            Console.WriteLine("hello");
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            
        }

        private void btn_mouse_enter(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int x = rnd.Next(100, this.Width - btn.Width);
            int y = rnd.Next(0, this.Height - btn.Height - 60);
            btn.Left = x;
            btn.Top = y;
        }
    }
}
