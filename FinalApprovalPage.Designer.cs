namespace PROTOTYPE_DESIGN_POE_PART_1
{
    partial class FinalApprovalPage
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
            richTextBox1 = new RichTextBox();
            button1 = new Button();
            button2 = new Button();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(288, 9);
            label1.Name = "label1";
            label1.Size = new Size(158, 30);
            label1.TabIndex = 0;
            label1.Text = "FINAL REVIEW";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 87);
            label2.Name = "label2";
            label2.Size = new Size(230, 25);
            label2.TabIndex = 1;
            label2.Text = "CLAIM ID - XXXXXXXXXXX";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(40, 130);
            label3.Name = "label3";
            label3.Size = new Size(243, 25);
            label3.TabIndex = 2;
            label3.Text = "CLAIM TYPE - XXXXXXXXXX";
            label3.Click += this.label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(374, 87);
            label4.Name = "label4";
            label4.Size = new Size(298, 25);
            label4.TabIndex = 3;
            label4.Text = "SUBMITTED BY - XXXXXXXXXXXXX";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(40, 229);
            label5.Name = "label5";
            label5.Size = new Size(185, 25);
            label5.TabIndex = 4;
            label5.Text = "ADDITIONAL NOTES:";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(40, 257);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(650, 127);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            // 
            // button1
            // 
            button1.BackColor = Color.RoyalBlue;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(534, 406);
            button1.Name = "button1";
            button1.Size = new Size(103, 32);
            button1.TabIndex = 6;
            button1.Text = "ACCEPT";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Crimson;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(667, 406);
            button2.Name = "button2";
            button2.Size = new Size(103, 32);
            button2.TabIndex = 7;
            button2.Text = "REJECT";
            button2.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(374, 130);
            label6.Name = "label6";
            label6.Size = new Size(318, 25);
            label6.TabIndex = 8;
            label6.Text = "DATE OF SUBMISSION - XXXX/XX/XX";
            // 
            // FinalApprovalPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(richTextBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FinalApprovalPage";
            Text = "ApprovalPage";
            Load += this.FinalApprovalPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private RichTextBox richTextBox1;
        private Button button1;
        private Button button2;
        private Label label6;
    }
}