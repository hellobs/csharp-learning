namespace demo17
{
    partial class frmAdd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            txtName = new TextBox();
            txtHobby = new TextBox();
            txtAge = new TextBox();
            txtGrade = new TextBox();
            comboSex = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 49);
            label1.Name = "label1";
            label1.Size = new Size(46, 24);
            label1.TabIndex = 0;
            label1.Text = "姓名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 115);
            label2.Name = "label2";
            label2.Size = new Size(46, 24);
            label2.TabIndex = 1;
            label2.Text = "性别";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 183);
            label3.Name = "label3";
            label3.Size = new Size(46, 24);
            label3.TabIndex = 2;
            label3.Text = "年龄";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(44, 249);
            label4.Name = "label4";
            label4.Size = new Size(46, 24);
            label4.TabIndex = 3;
            label4.Text = "爱好";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 319);
            label5.Name = "label5";
            label5.Size = new Size(46, 24);
            label5.TabIndex = 4;
            label5.Text = "成绩";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(210, 380);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(112, 34);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "确认";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(45, 380);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "取消";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(129, 46);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 30);
            txtName.TabIndex = 7;
            // 
            // txtHobby
            // 
            txtHobby.Location = new Point(129, 248);
            txtHobby.Name = "txtHobby";
            txtHobby.Size = new Size(150, 30);
            txtHobby.TabIndex = 8;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(129, 183);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(150, 30);
            txtAge.TabIndex = 9;
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(129, 318);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(150, 30);
            txtGrade.TabIndex = 11;
            // 
            // comboSex
            // 
            comboSex.FormattingEnabled = true;
            comboSex.Items.AddRange(new object[] { "男", "女" });
            comboSex.Location = new Point(129, 112);
            comboSex.Name = "comboSex";
            comboSex.Size = new Size(150, 32);
            comboSex.TabIndex = 12;
            // 
            // frmAdd
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 446);
            Controls.Add(comboSex);
            Controls.Add(txtGrade);
            Controls.Add(txtAge);
            Controls.Add(txtHobby);
            Controls.Add(txtName);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmAdd";
            Text = "增加信息";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnSubmit;
        private Button btnCancel;
        private TextBox txtName;
        private TextBox txtHobby;
        private TextBox txtAge;
        private TextBox txtGrade;
        private ComboBox comboSex;
    }
}