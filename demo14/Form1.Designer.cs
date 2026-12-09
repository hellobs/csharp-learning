namespace demo14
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            PILBox = new PictureBox();
            PILbutton = new Button();
            PILlabel = new Label();
            Filepathtextbox = new TextBox();
            Largebutton = new Button();
            Minibutton = new Button();
            ((System.ComponentModel.ISupportInitialize)PILBox).BeginInit();
            SuspendLayout();
            // 
            // PILBox
            // 
            resources.ApplyResources(PILBox, "PILBox");
            PILBox.Name = "PILBox";
            PILBox.TabStop = false;
            PILBox.MouseDown += PILBox_MouseDown;
            PILBox.MouseMove += PILBox_MouseMove;
            PILBox.MouseUp += PILBox_MouseUp;
            // 
            // PILbutton
            // 
            resources.ApplyResources(PILbutton, "PILbutton");
            PILbutton.Name = "PILbutton";
            PILbutton.UseVisualStyleBackColor = true;
            PILbutton.Click += PILbutton_Click;
            // 
            // PILlabel
            // 
            resources.ApplyResources(PILlabel, "PILlabel");
            PILlabel.Name = "PILlabel";
            // 
            // Filepathtextbox
            // 
            resources.ApplyResources(Filepathtextbox, "Filepathtextbox");
            Filepathtextbox.Name = "Filepathtextbox";
            // 
            // Largebutton
            // 
            resources.ApplyResources(Largebutton, "Largebutton");
            Largebutton.Name = "Largebutton";
            Largebutton.UseVisualStyleBackColor = true;
            Largebutton.Click += Largebutton_Click;
            // 
            // Minibutton
            // 
            resources.ApplyResources(Minibutton, "Minibutton");
            Minibutton.Name = "Minibutton";
            Minibutton.UseVisualStyleBackColor = true;
            Minibutton.Click += Minibutton_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(Minibutton);
            Controls.Add(Largebutton);
            Controls.Add(Filepathtextbox);
            Controls.Add(PILlabel);
            Controls.Add(PILbutton);
            Controls.Add(PILBox);
            Name = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)PILBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox PILBox;
        private Button PILbutton;
        private Label PILlabel;
        private TextBox Filepathtextbox;
        private Button Largebutton;
        private Button Minibutton;
    }
}
