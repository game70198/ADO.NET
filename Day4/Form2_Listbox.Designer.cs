namespace Day4
{
    partial class Form2_Listbox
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
            this.C1 = new System.Windows.Forms.ListBox();
            this.A1 = new System.Windows.Forms.Button();
            this.B1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // C1
            // 
            this.C1.FormattingEnabled = true;
            this.C1.ItemHeight = 38;
            this.C1.Items.AddRange(new object[] {
            "A",
            "B",
            "C"});
            this.C1.Location = new System.Drawing.Point(64, 192);
            this.C1.Name = "C1";
            this.C1.Size = new System.Drawing.Size(270, 308);
            this.C1.TabIndex = 0;
            // 
            // A1
            // 
            this.A1.Location = new System.Drawing.Point(64, 27);
            this.A1.Name = "A1";
            this.A1.Size = new System.Drawing.Size(270, 56);
            this.A1.TabIndex = 1;
            this.A1.Text = "button1";
            this.A1.UseVisualStyleBackColor = true;
            this.A1.Click += new System.EventHandler(this.A1_Click);
            // 
            // B1
            // 
            this.B1.Location = new System.Drawing.Point(64, 107);
            this.B1.Name = "B1";
            this.B1.Size = new System.Drawing.Size(268, 47);
            this.B1.TabIndex = 2;
            // 
            // DAY4Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(18F, 38F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1116, 512);
            this.Controls.Add(this.B1);
            this.Controls.Add(this.A1);
            this.Controls.Add(this.C1);
            this.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.Name = "DAY4Form2";
            this.Text = "DAY4Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox C1;
        private System.Windows.Forms.Button A1;
        private System.Windows.Forms.TextBox B1;
    }
}