namespace Day6
{
    partial class Form3_練習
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
            this.btn1_Load = new System.Windows.Forms.Button();
            this.btn2_Prev = new System.Windows.Forms.Button();
            this.btn3_NEXT = new System.Windows.Forms.Button();
            this.lblmessage = new System.Windows.Forms.Label();
            this.dgvCurrency = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrency)).BeginInit();
            this.SuspendLayout();
            // 
            // btn1_Load
            // 
            this.btn1_Load.Location = new System.Drawing.Point(36, 27);
            this.btn1_Load.Name = "btn1_Load";
            this.btn1_Load.Size = new System.Drawing.Size(163, 65);
            this.btn1_Load.TabIndex = 0;
            this.btn1_Load.Text = "讀取";
            this.btn1_Load.UseVisualStyleBackColor = true;
            this.btn1_Load.Click += new System.EventHandler(this.btn1_Load_Click);
            // 
            // btn2_Prev
            // 
            this.btn2_Prev.Location = new System.Drawing.Point(272, 27);
            this.btn2_Prev.Name = "btn2_Prev";
            this.btn2_Prev.Size = new System.Drawing.Size(152, 65);
            this.btn2_Prev.TabIndex = 1;
            this.btn2_Prev.Text = "上一頁";
            this.btn2_Prev.UseVisualStyleBackColor = true;
            this.btn2_Prev.Click += new System.EventHandler(this.btn2_Prev_Click);
            // 
            // btn3_NEXT
            // 
            this.btn3_NEXT.Location = new System.Drawing.Point(430, 27);
            this.btn3_NEXT.Name = "btn3_NEXT";
            this.btn3_NEXT.Size = new System.Drawing.Size(154, 65);
            this.btn3_NEXT.TabIndex = 2;
            this.btn3_NEXT.Text = "下一頁";
            this.btn3_NEXT.UseVisualStyleBackColor = true;
            this.btn3_NEXT.Click += new System.EventHandler(this.btn3_NEXT_Click);
            // 
            // lblmessage
            // 
            this.lblmessage.AutoSize = true;
            this.lblmessage.Location = new System.Drawing.Point(40, 107);
            this.lblmessage.Name = "lblmessage";
            this.lblmessage.Size = new System.Drawing.Size(183, 36);
            this.lblmessage.TabIndex = 3;
            this.lblmessage.Text = "顯示資料筆數";
            // 
            // dgvCurrency
            // 
            this.dgvCurrency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurrency.Location = new System.Drawing.Point(36, 146);
            this.dgvCurrency.Name = "dgvCurrency";
            this.dgvCurrency.RowHeadersWidth = 51;
            this.dgvCurrency.RowTemplate.Height = 27;
            this.dgvCurrency.Size = new System.Drawing.Size(548, 511);
            this.dgvCurrency.TabIndex = 4;
            // 
            // Form3_練習
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(17F, 35F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(618, 669);
            this.Controls.Add(this.dgvCurrency);
            this.Controls.Add(this.lblmessage);
            this.Controls.Add(this.btn3_NEXT);
            this.Controls.Add(this.btn2_Prev);
            this.Controls.Add(this.btn1_Load);
            this.Font = new System.Drawing.Font("微軟正黑體", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "Form3_練習";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3_練習";
            this.Load += new System.EventHandler(this.Form3_練習_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrency)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn1_Load;
        private System.Windows.Forms.Button btn2_Prev;
        private System.Windows.Forms.Button btn3_NEXT;
        private System.Windows.Forms.Label lblmessage;
        private System.Windows.Forms.DataGridView dgvCurrency;
    }
}