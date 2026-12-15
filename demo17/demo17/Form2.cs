using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo17
{
    public partial class frmAdd : Form
    {
        public string sname, sex, hobby;
        public int age;
        public double grade;
        public frmAdd()
        {
            InitializeComponent();
        }
        public frmAdd(string sname1, string sex1, string hobby1, int age1, double grade1)
        {
            InitializeComponent();
            sname= sname1;
            sex=sex1;
            hobby = hobby1;
            age=age1;
            grade=grade1;
            txtName.Text = sname;
            comboSex.Text = sex;
            txtAge.Text = age.ToString();
            txtHobby.Text = hobby;
            txtGrade.Text = grade.ToString();
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "") { MessageBox.Show("请输入学生姓名"); return; }
            else sname = txtName.Text;

            if (comboSex.Text == "") { MessageBox.Show("请输入性别"); return; }
            else sex = comboSex.Text;

            if (txtAge.Text == "") { MessageBox.Show("请输入学生姓名"); return; }
            else age = int.Parse(txtAge.Text);

            if (txtHobby.Text == "") { MessageBox.Show("请输入爱好"); return; }
            else hobby = txtHobby.Text;

            if (txtGrade.Text == "") { MessageBox.Show("请输入分数"); return; }
            else grade = double.Parse(txtGrade.Text);

            this.DialogResult = DialogResult.OK;

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
