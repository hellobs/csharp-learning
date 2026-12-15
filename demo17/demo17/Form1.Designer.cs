namespace demo17
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvStudents = new DataGridView();
            sname = new DataGridViewTextBoxColumn();
            sex = new DataGridViewComboBoxColumn();
            age = new DataGridViewTextBoxColumn();
            hobby = new DataGridViewTextBoxColumn();
            grade = new DataGridViewTextBoxColumn();
            btnImport = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            btnModify = new Button();
            btnClear = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { sname, sex, age, hobby, grade });
            dgvStudents.Location = new Point(33, 88);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(814, 460);
            dgvStudents.TabIndex = 0;
            // 
            // sname
            // 
            sname.HeaderText = "姓名";
            sname.MinimumWidth = 8;
            sname.Name = "sname";
            sname.Width = 150;
            // 
            // sex
            // 
            sex.HeaderText = "性别";
            sex.Items.AddRange(new object[] { "男", "女" });
            sex.MinimumWidth = 8;
            sex.Name = "sex";
            sex.Resizable = DataGridViewTriState.True;
            sex.SortMode = DataGridViewColumnSortMode.Automatic;
            sex.Width = 150;
            // 
            // age
            // 
            age.HeaderText = "年龄";
            age.MinimumWidth = 8;
            age.Name = "age";
            age.Width = 150;
            // 
            // hobby
            // 
            hobby.HeaderText = "兴趣爱好";
            hobby.MinimumWidth = 8;
            hobby.Name = "hobby";
            hobby.Width = 150;
            // 
            // grade
            // 
            grade.HeaderText = "成绩";
            grade.MinimumWidth = 8;
            grade.Name = "grade";
            grade.Width = 150;
            // 
            // btnImport
            // 
            btnImport.Location = new Point(33, 21);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(112, 34);
            btnImport.TabIndex = 1;
            btnImport.Text = "导入";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(184, 21);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "新增";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(333, 21);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "删除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnModify
            // 
            btnModify.Location = new Point(484, 21);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(112, 34);
            btnModify.TabIndex = 4;
            btnModify.Text = "编辑";
            btnModify.UseVisualStyleBackColor = true;
            btnModify.Click += btnModify_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(761, 21);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 5;
            btnClear.Text = "清除";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(624, 21);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 6;
            btnSave.Text = "覆盖保存";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 593);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnModify);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(btnImport);
            Controls.Add(dgvStudents);
            Name = "Form1";
            Text = "学生信息管理系统";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvStudents;
        private Button btnImport;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnModify;
        private DataGridViewTextBoxColumn sname;
        private DataGridViewComboBoxColumn sex;
        private DataGridViewTextBoxColumn age;
        private DataGridViewTextBoxColumn hobby;
        private DataGridViewTextBoxColumn grade;
        private Button btnClear;
        private Button btnSave;
    }
}
