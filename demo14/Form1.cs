namespace demo14
{
    public partial class Form1 : Form
    {
        bool bdrag = false;
        int oldX, oldY;
        public Form1()
        {
            InitializeComponent();
        }

        private void PILbutton_Click(object sender, EventArgs e)
        {
            //PILBox.Load(Filepathtextbox.Text);
            OpenFileDialog ofd = new OpenFileDialog();
            //ofd.ShowDialog();
            if (ofd.ShowDialog() == DialogResult.OK) PILBox.Load(ofd.FileName);

            //SaveFileDialog
        }

        private void PILBox_MouseDown(object sender, MouseEventArgs e)
        {
            //定义，可以开始拖动
            bdrag = true;
            oldX = e.X;
            oldY = e.Y;
        }

        private void PILBox_MouseMove(object sender, MouseEventArgs e)
        {
            //移动图片框 
            if (bdrag == true)
            {
                PILBox.Left += e.X - oldY;
                PILBox.Top += e.Y - oldY;
            }
        }

        private void PILBox_MouseUp(object sender, MouseEventArgs e)
        {
            //拖动结束
            bdrag = false;
        }
        private void PILBox_MouseWheel(object sender, MouseEventArgs e)
        {
            float factor;
            if (e.Delta > 0) factor = 1.2f; else factor = 0.8f;
            int oldW = PILBox.Width;
            int oldH = PILBox.Height;
            if ((int)(PILBox.Width * factor) < 10 || (int)(PILBox.Height * factor) < 10) return;
            PILBox.Width = (int)(PILBox.Width * factor);
            PILBox.Height = (int)(PILBox.Height * factor);
            PILBox.Left = PILBox.Left - (PILBox.Width - oldW) / 2;
            PILBox.Top = PILBox.Top - (PILBox.Height - oldH) / 2;
        }
        private void Largebutton_Click(object sender, EventArgs e)
        {
            float factor = 1.2f;
            int oldW = PILBox.Width;
            int oldH = PILBox.Height;

            PILBox.Width = (int)(PILBox.Width * factor);
            PILBox.Height = (int)(PILBox.Height * factor);

            PILBox.Left = PILBox.Left - (PILBox.Width - oldW) / 2;
            PILBox.Top = PILBox.Top - (PILBox.Height - oldH) / 2;
        }

        private void Minibutton_Click(object sender, EventArgs e)
        {
            float factor = 0.8f;
            int oldW = PILBox.Width;
            int oldH = PILBox.Height;
            if ((int)(PILBox.Width * factor) < 10 || (int)(PILBox.Height * factor) < 10) return;
            PILBox.Width = (int)(PILBox.Width * factor);
            PILBox.Height = (int)(PILBox.Height * factor);
            PILBox.Left = PILBox.Left - (PILBox.Width - oldW) / 2;
            PILBox.Top = PILBox.Top - (PILBox.Height - oldH) / 2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PILBox.MouseWheel += PILBox_MouseWheel;

        }
    }
}
