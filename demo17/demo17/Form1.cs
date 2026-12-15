using System.Windows.Forms.VisualStyles;
using System.IO;
namespace demo17
{
    public partial class Form1 : Form
    {
        string strPath = "";
        public Form1()
        {
            InitializeComponent();
        }
        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK) strPath = ofd.FileName;
            if (ofd.FileName == "") { MessageBox.Show("你未选择任何文件!"); return; }
            string[] strArr;
            strArr = File.ReadAllLines(ofd.FileName);
            for (int i = 0; i < strArr.Length; i++)
            {
                string[] temp = strArr[i].Split(',');
                dgvStudents.Rows.Add(temp[0], temp[1], temp[2], temp[3], temp[4]);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("你确认删除这条数据吗", "警告", MessageBoxButtons.YesNo) == DialogResult.No) return;
            dgvStudents.Rows.RemoveAt(dgvStudents.CurrentCell.RowIndex);
            dgv2txt();
        }
        private void dgv2txt()
        {
            StreamWriter sw = new StreamWriter(strPath, false);
            for (int i = 0; i < dgvStudents.Rows.Count - 1; i++)
            {
                string temp = "";
                int j;
                for (j = 0; j < dgvStudents.Rows[i].Cells.Count - 1; j++)
                    temp += dgvStudents.Rows[i].Cells[j].Value.ToString() + ",";
                temp += dgvStudents.Rows[i].Cells[j].Value.ToString();
                sw.WriteLine(temp);
            }
            sw.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAdd f2 = new frmAdd();
            //非模态窗口、模态窗口
            if (f2.ShowDialog() == DialogResult.OK)
            {
                //将新窗口学生的信息加入到表格，并写入文本文件
                dgvStudents.Rows.Add(f2.sname, f2.sex, f2.age.ToString(), f2.hobby, f2.grade.ToString());
                dgv2txt();
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            dgv2txt();
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            int i = dgvStudents.CurrentCell.RowIndex;
            frmAdd f3 = new frmAdd(dgvStudents.Rows[i].Cells[0].Value.ToString(),
                dgvStudents.Rows[i].Cells[1].Value.ToString(),
                dgvStudents.Rows[i].Cells[3].Value.ToString(),
                int.Parse(dgvStudents.Rows[i].Cells[2].Value.ToString()),
                double.Parse(dgvStudents.Rows[i].Cells[4].Value.ToString()));
            if (f3.ShowDialog() == DialogResult.OK)
            {
                dgvStudents.Rows[i].Cells[0].Value = f3.sname;
                dgvStudents.Rows[i].Cells[1].Value = f3.sex;
                dgvStudents.Rows[i].Cells[2].Value = f3.age.ToString();
                dgvStudents.Rows[i].Cells[3].Value = f3.hobby;
                dgvStudents.Rows[i].Cells[4].Value = f3.grade.ToString();
                dgv2txt();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvStudents.Rows.Clear();
        }
    }
}
