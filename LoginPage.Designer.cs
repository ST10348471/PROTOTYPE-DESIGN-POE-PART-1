namespace PROTOTYPE_DESIGN_POE_PART_1
{
    partial class LoginPage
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            USERNAME = new TextBox();
            PASSWORD = new TextBox();
            LOGIN = new Button();
            CANCEL = new Button();
            label4 = new Label();
            optionBox1 = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ImageAlign = ContentAlignment.TopCenter;
            label1.Location = new Point(190, 9);
            label1.Name = "label1";
            label1.Size = new Size(280, 26);
            label1.TabIndex = 0;
            label1.Text = "WELCOME TO LOGIN PAGE!";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(184, 65);
            label2.Name = "label2";
            label2.Size = new Size(109, 25);
            label2.TabIndex = 1;
            label2.Text = "USERNAME";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(184, 103);
            label3.Name = "label3";
            label3.Size = new Size(110, 25);
            label3.TabIndex = 2;
            label3.Text = "PASSWORD";
            // 
            // USERNAME
            // 
            USERNAME.Location = new Point(312, 65);
            USERNAME.Name = "USERNAME";
            USERNAME.PlaceholderText = "username";
            USERNAME.Size = new Size(158, 23);
            USERNAME.TabIndex = 3;
            // 
            // PASSWORD
            // 
            PASSWORD.Location = new Point(312, 103);
            PASSWORD.Name = "PASSWORD";
            PASSWORD.PlaceholderText = "password";
            PASSWORD.Size = new Size(158, 23);
            PASSWORD.TabIndex = 4;
            // 
            // LOGIN
            // 
            LOGIN.BackColor = Color.DeepSkyBlue;
            LOGIN.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LOGIN.ForeColor = SystemColors.ButtonFace;
            LOGIN.Location = new Point(395, 150);
            LOGIN.Name = "LOGIN";
            LOGIN.Size = new Size(75, 23);
            LOGIN.TabIndex = 5;
            LOGIN.Text = "LOGIN";
            LOGIN.UseVisualStyleBackColor = false;
            // 
            // CANCEL
            // 
            CANCEL.BackColor = Color.LightCoral;
            CANCEL.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CANCEL.ForeColor = SystemColors.ControlLight;
            CANCEL.Location = new Point(314, 150);
            CANCEL.Name = "CANCEL";
            CANCEL.Size = new Size(75, 23);
            CANCEL.TabIndex = 6;
            CANCEL.Text = "CANCEL";
            CANCEL.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(184, 203);
            label4.Name = "label4";
            label4.Size = new Size(97, 25);
            label4.TabIndex = 7;
            label4.Text = "LOGIN AS:";
            // 
            // optionBox1
            // 
            optionBox1.FormattingEnabled = true;
            optionBox1.Location = new Point(314, 203);
            optionBox1.Name = "optionBox1";
            optionBox1.Size = new Size(156, 23);
            optionBox1.TabIndex = 9;
            optionBox1.Tag = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(687, 361);
            Controls.Add(optionBox1);
            Controls.Add(label4);
            Controls.Add(CANCEL);
            Controls.Add(LOGIN);
            Controls.Add(PASSWORD);
            Controls.Add(USERNAME);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Login";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox USERNAME;
        private TextBox PASSWORD;
        private Button LOGIN;
        private Button CANCEL;
        private Label label4;
        private ComboBox optionBox1;
    }
}
