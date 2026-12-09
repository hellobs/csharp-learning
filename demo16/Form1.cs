using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace demo16
{
    public partial class Form1 : Form
    {
        private Image[] frames = new Image[17];
        private int index;

        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < frames.Length; i++)
                frames[i] = Image.FromFile(Application.StartupPath + "\\gifs\\" + i + ".gif");
            pictureBox1.Image = frames[0];
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            index = (index + 1) % frames.Length;
            pictureBox1.Image = frames[index];
        }
    }
}
