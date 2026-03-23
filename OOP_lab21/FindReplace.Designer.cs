namespace OOP_lab21
{
    partial class FindReplace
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
            this.lblFind = new System.Windows.Forms.Label();
            this.lblReplace = new System.Windows.Forms.Label();
            this.txtFindWord = new System.Windows.Forms.TextBox();
            this.txtReplaceWord = new System.Windows.Forms.TextBox();
            this.buttFindNext = new System.Windows.Forms.Button();
            this.buttReplace = new System.Windows.Forms.Button();
            this.buttReplaceAll = new System.Windows.Forms.Button();
            this.buttCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(13, 13);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(58, 16);
            this.lblFind.TabIndex = 0;
            this.lblFind.Text = "Знайти:";
            // 
            // lblReplace
            // 
            this.lblReplace.AutoSize = true;
            this.lblReplace.Location = new System.Drawing.Point(13, 46);
            this.lblReplace.Name = "lblReplace";
            this.lblReplace.Size = new System.Drawing.Size(89, 16);
            this.lblReplace.TabIndex = 1;
            this.lblReplace.Text = "Замінити на:";
            // 
            // txtFindWord
            // 
            this.txtFindWord.Location = new System.Drawing.Point(117, 13);
            this.txtFindWord.Name = "txtFindWord";
            this.txtFindWord.Size = new System.Drawing.Size(267, 22);
            this.txtFindWord.TabIndex = 2;
            // 
            // txtReplaceWord
            // 
            this.txtReplaceWord.Location = new System.Drawing.Point(117, 46);
            this.txtReplaceWord.Name = "txtReplaceWord";
            this.txtReplaceWord.Size = new System.Drawing.Size(267, 22);
            this.txtReplaceWord.TabIndex = 3;
            // 
            // buttFindNext
            // 
            this.buttFindNext.Location = new System.Drawing.Point(39, 91);
            this.buttFindNext.Name = "buttFindNext";
            this.buttFindNext.Size = new System.Drawing.Size(102, 46);
            this.buttFindNext.TabIndex = 4;
            this.buttFindNext.Text = "Знайти наступне";
            this.buttFindNext.UseVisualStyleBackColor = true;
            this.buttFindNext.Click += new System.EventHandler(this.buttFindNext_Click);
            // 
            // buttReplace
            // 
            this.buttReplace.Location = new System.Drawing.Point(195, 91);
            this.buttReplace.Name = "buttReplace";
            this.buttReplace.Size = new System.Drawing.Size(102, 46);
            this.buttReplace.TabIndex = 5;
            this.buttReplace.Text = "Замінити";
            this.buttReplace.UseVisualStyleBackColor = true;
            this.buttReplace.Click += new System.EventHandler(this.buttReplace_Click);
            // 
            // buttReplaceAll
            // 
            this.buttReplaceAll.Location = new System.Drawing.Point(352, 91);
            this.buttReplaceAll.Name = "buttReplaceAll";
            this.buttReplaceAll.Size = new System.Drawing.Size(102, 46);
            this.buttReplaceAll.TabIndex = 6;
            this.buttReplaceAll.Text = "Замінити все";
            this.buttReplaceAll.UseVisualStyleBackColor = true;
            this.buttReplaceAll.Click += new System.EventHandler(this.buttReplaceAll_Click);
            // 
            // buttCancel
            // 
            this.buttCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttCancel.Location = new System.Drawing.Point(403, 22);
            this.buttCancel.Name = "buttCancel";
            this.buttCancel.Size = new System.Drawing.Size(90, 40);
            this.buttCancel.TabIndex = 7;
            this.buttCancel.Text = "Скасувати";
            this.buttCancel.UseVisualStyleBackColor = true;
            this.buttCancel.Click += new System.EventHandler(this.buttCancel_Click);
            // 
            // FindReplace
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(505, 168);
            this.Controls.Add(this.buttCancel);
            this.Controls.Add(this.buttReplaceAll);
            this.Controls.Add(this.buttReplace);
            this.Controls.Add(this.buttFindNext);
            this.Controls.Add(this.txtReplaceWord);
            this.Controls.Add(this.txtFindWord);
            this.Controls.Add(this.lblReplace);
            this.Controls.Add(this.lblFind);
            this.Name = "FindReplace";
            this.Text = "FindReplace";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.Label lblReplace;
        private System.Windows.Forms.TextBox txtFindWord;
        private System.Windows.Forms.TextBox txtReplaceWord;
        private System.Windows.Forms.Button buttFindNext;
        private System.Windows.Forms.Button buttReplace;
        private System.Windows.Forms.Button buttReplaceAll;
        private System.Windows.Forms.Button buttCancel;
    }
}