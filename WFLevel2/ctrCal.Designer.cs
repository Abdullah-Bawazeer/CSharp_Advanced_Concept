namespace WFLevel2
{
    partial class ctrCal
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            Number1 = new Label();
            label1 = new Label();
            button1 = new Button();
            rs = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(151, 18);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(152, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(151, 70);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(152, 27);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // Number1
            // 
            Number1.AutoSize = true;
            Number1.Location = new Point(64, 30);
            Number1.Name = "Number1";
            Number1.Size = new Size(59, 20);
            Number1.TabIndex = 2;
            Number1.Text = "numer1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 73);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 3;
            label1.Text = "numer2";
            // 
            // button1
            // 
            button1.Location = new Point(154, 115);
            button1.Name = "button1";
            button1.Size = new Size(149, 29);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // rs
            // 
            rs.AutoSize = true;
            rs.Location = new Point(201, 159);
            rs.Name = "rs";
            rs.Size = new Size(44, 20);
            rs.TabIndex = 5;
            rs.Text = "?????";
            // 
            // ctrCal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(rs);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(Number1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "ctrCal";
            Size = new Size(393, 197);
            Load += ctrCal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Label Number1;
        private Label label1;
        private Button button1;
        private Label rs;
    }
}
