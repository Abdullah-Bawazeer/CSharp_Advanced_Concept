namespace WFLevel2
{
    partial class Form4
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
            ctrCal1 = new ctrCal();
            SuspendLayout();
            // 
            // ctrCal1
            // 
            ctrCal1.BackColor = SystemColors.ActiveCaption;
            ctrCal1.Location = new Point(127, 64);
            ctrCal1.Name = "ctrCal1";
            ctrCal1.Size = new Size(491, 246);
            ctrCal1.TabIndex = 0;
            ctrCal1.OnCalculationComplate += ctrCal1_OnCalculationComplate;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 452);
            Controls.Add(ctrCal1);
            Name = "Form4";
            Text = "Form4";
            Load += Form4_Load;
            ResumeLayout(false);
        }

        #endregion

        private ctrCal ctrCal1;
    }
}