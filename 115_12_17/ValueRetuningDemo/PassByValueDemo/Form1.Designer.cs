namespace PassByValueDemo
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblOriginalValue;
        private System.Windows.Forms.TextBox txtOriginalValue;
        private System.Windows.Forms.Label lblModifyingValueTitle;
        private System.Windows.Forms.Label lblModifyingValue;
        private System.Windows.Forms.Label lblModifiedValueTitle;
        private System.Windows.Forms.Label lblModifiedValue;
        private System.Windows.Forms.Button btnStart;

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
            this.lblOriginalValue = new System.Windows.Forms.Label();
            this.txtOriginalValue = new System.Windows.Forms.TextBox();
            this.lblModifyingValueTitle = new System.Windows.Forms.Label();
            this.lblModifyingValue = new System.Windows.Forms.Label();
            this.lblModifiedValueTitle = new System.Windows.Forms.Label();
            this.lblModifiedValue = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOriginalValue
            // 
            this.lblOriginalValue.AutoSize = true;
            this.lblOriginalValue.Location = new System.Drawing.Point(58, 54);
            this.lblOriginalValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOriginalValue.Name = "lblOriginalValue";
            this.lblOriginalValue.Size = new System.Drawing.Size(98, 18);
            this.lblOriginalValue.TabIndex = 0;
            this.lblOriginalValue.Text = "原本的值：";
            // 
            // txtOriginalValue
            // 
            this.txtOriginalValue.Location = new System.Drawing.Point(193, 50);
            this.txtOriginalValue.Margin = new System.Windows.Forms.Padding(4);
            this.txtOriginalValue.Name = "txtOriginalValue";
            this.txtOriginalValue.Size = new System.Drawing.Size(320, 29);
            this.txtOriginalValue.TabIndex = 1;
            this.txtOriginalValue.TextChanged += new System.EventHandler(this.txtOriginalValue_TextChanged);
            // 
            // lblModifyingValueTitle
            // 
            this.lblModifyingValueTitle.AutoSize = true;
            this.lblModifyingValueTitle.Location = new System.Drawing.Point(58, 114);
            this.lblModifyingValueTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModifyingValueTitle.Name = "lblModifyingValueTitle";
            this.lblModifyingValueTitle.Size = new System.Drawing.Size(98, 18);
            this.lblModifyingValueTitle.TabIndex = 2;
            this.lblModifyingValueTitle.Text = "修改中的值：";
            // 
            // lblModifyingValue
            // 
            this.lblModifyingValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModifyingValue.Location = new System.Drawing.Point(193, 108);
            this.lblModifyingValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModifyingValue.Name = "lblModifyingValue";
            this.lblModifyingValue.Size = new System.Drawing.Size(321, 30);
            this.lblModifyingValue.TabIndex = 3;
            this.lblModifyingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblModifiedValueTitle
            // 
            this.lblModifiedValueTitle.AutoSize = true;
            this.lblModifiedValueTitle.Location = new System.Drawing.Point(58, 174);
            this.lblModifiedValueTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModifiedValueTitle.Name = "lblModifiedValueTitle";
            this.lblModifiedValueTitle.Size = new System.Drawing.Size(134, 18);
            this.lblModifiedValueTitle.TabIndex = 4;
            this.lblModifiedValueTitle.Text = "修改過後的值：";
            // 
            // lblModifiedValue
            // 
            this.lblModifiedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModifiedValue.Location = new System.Drawing.Point(193, 168);
            this.lblModifiedValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblModifiedValue.Name = "lblModifiedValue";
            this.lblModifiedValue.Size = new System.Drawing.Size(321, 30);
            this.lblModifiedValue.TabIndex = 5;
            this.lblModifiedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(193, 234);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(129, 42);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "開始";
            this.btnStart.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 348);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblModifiedValue);
            this.Controls.Add(this.lblModifiedValueTitle);
            this.Controls.Add(this.lblModifyingValue);
            this.Controls.Add(this.lblModifyingValueTitle);
            this.Controls.Add(this.txtOriginalValue);
            this.Controls.Add(this.lblOriginalValue);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pass By Value Demo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

