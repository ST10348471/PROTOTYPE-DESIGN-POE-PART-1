namespace PROTOTYPE_DESIGN_POE_PART_1
{
    partial class ClaimDashboard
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
            button1 = new Button();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(210, 9);
            label1.Name = "label1";
            label1.Size = new Size(323, 30);
            label1.TabIndex = 0;
            label1.Text = "LECTURER CLAIM DASHBOARD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(35, 80);
            label2.Name = "label2";
            label2.Size = new Size(191, 25);
            label2.TabIndex = 1;
            label2.Text = "SUBMIT NEW CLAIM ";
            // 
            // button1
            // 
            button1.BackColor = Color.DodgerBlue;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(35, 117);
            button1.Name = "button1";
            button1.Size = new Size(108, 23);
            button1.TabIndex = 2;
            button1.Text = "NEW CLAIM";
            button1.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(35, 175);
            label3.Name = "label3";
            label3.Size = new Size(265, 25);
            label3.TabIndex = 3;
            label3.Text = "EXISTING SUBMITTED CLAIMS";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(38, 241);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(754, 23);
            textBox1.TabIndex = 4;
            textBox1.Text = "CLAIM 2";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(38, 357);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(754, 23);
            textBox2.TabIndex = 5;
            textBox2.Text = "CLAIM 6";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(38, 386);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(754, 23);
            textBox3.TabIndex = 6;
            textBox3.Text = "CLAIM 7";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(38, 415);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(754, 23);
            textBox4.TabIndex = 7;
            textBox4.Text = "CLAIM 8";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(38, 270);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(754, 23);
            textBox5.TabIndex = 8;
            textBox5.Text = "CLAIM 3";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(38, 299);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(754, 23);
            textBox6.TabIndex = 9;
            textBox6.Text = "CLAIM 4";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(38, 328);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(754, 23);
            textBox7.TabIndex = 10;
            textBox7.Text = "CLAIM 5";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(38, 212);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(754, 23);
            textBox8.TabIndex = 11;
            textBox8.Text = "CLAIM 1";
            // 
            // ClaimDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ClaimDashboard";
            Text = "ClaimDashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
    }
}