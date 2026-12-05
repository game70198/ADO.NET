namespace Day6
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btnALL = new System.Windows.Forms.Button();
            this.btnWhere = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnWhereV2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnALL
            // 
            this.btnALL.Location = new System.Drawing.Point(16, 8);
            this.btnALL.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.btnALL.Name = "btnALL";
            this.btnALL.Size = new System.Drawing.Size(179, 129);
            this.btnALL.TabIndex = 0;
            this.btnALL.Text = "btnALL\r\n 全部";
            this.btnALL.UseVisualStyleBackColor = true;
            this.btnALL.Click += new System.EventHandler(this.btnALL_Click);
            // 
            // btnWhere
            // 
            this.btnWhere.Location = new System.Drawing.Point(209, 8);
            this.btnWhere.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.btnWhere.Name = "btnWhere";
            this.btnWhere.Size = new System.Drawing.Size(179, 129);
            this.btnWhere.TabIndex = 1;
            this.btnWhere.Text = "btn Where\r\n條件\r\n";
            this.btnWhere.UseVisualStyleBackColor = true;
            this.btnWhere.Click += new System.EventHandler(this.btnWhere_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(33, 148);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 27;
            this.dataGridView1.Size = new System.Drawing.Size(895, 257);
            this.dataGridView1.TabIndex = 2;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(701, 95);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(227, 47);
            this.textBox1.TabIndex = 3;
            // 
            // btnWhereV2
            // 
            this.btnWhereV2.Location = new System.Drawing.Point(402, 8);
            this.btnWhereV2.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.btnWhereV2.Name = "btnWhereV2";
            this.btnWhereV2.Size = new System.Drawing.Size(179, 129);
            this.btnWhereV2.TabIndex = 4;
            this.btnWhereV2.Text = "btn Where\r\n條件v2\r\n";
            this.btnWhereV2.UseVisualStyleBackColor = true;
            this.btnWhereV2.Click += new System.EventHandler(this.btnWhereV2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(591, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 38);
            this.label1.TabIndex = 5;
            this.label1.Text = "幣別";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(18F, 38F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 417);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnWhereV2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnWhere);
            this.Controls.Add(this.btnALL);
            this.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnALL;
        private System.Windows.Forms.Button btnWhere;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnWhereV2;
        private System.Windows.Forms.Label label1;
    }
}

