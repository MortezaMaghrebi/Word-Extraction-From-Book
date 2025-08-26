namespace ExtractWordsFromBook
{
    partial class Form1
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
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFindWords = new System.Windows.Forms.Button();
            this.lblWordsCount = new System.Windows.Forms.Label();
            this.btnSaveCompareResults = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRepeated = new System.Windows.Forms.Label();
            this.btnCompareFiles = new System.Windows.Forms.Button();
            this.lblCompareResults = new System.Windows.Forms.Label();
            this.btnSaveWords = new System.Windows.Forms.Button();
            this.btnToUpperLower = new System.Windows.Forms.Button();
            this.chkCompareDictionary = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(20, 5);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(810, 10);
            this.progressBar1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label1.Location = new System.Drawing.Point(16, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Words Found:";
            // 
            // btnFindWords
            // 
            this.btnFindWords.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.25F);
            this.btnFindWords.Location = new System.Drawing.Point(20, 67);
            this.btnFindWords.Name = "btnFindWords";
            this.btnFindWords.Size = new System.Drawing.Size(810, 49);
            this.btnFindWords.TabIndex = 4;
            this.btnFindWords.Text = "Find All Words";
            this.btnFindWords.UseVisualStyleBackColor = true;
            this.btnFindWords.Click += new System.EventHandler(this.btnFindWords_Click);
            // 
            // lblWordsCount
            // 
            this.lblWordsCount.AutoSize = true;
            this.lblWordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lblWordsCount.ForeColor = System.Drawing.Color.Blue;
            this.lblWordsCount.Location = new System.Drawing.Point(136, 182);
            this.lblWordsCount.Name = "lblWordsCount";
            this.lblWordsCount.Size = new System.Drawing.Size(18, 20);
            this.lblWordsCount.TabIndex = 3;
            this.lblWordsCount.Text = "0";
            // 
            // btnSaveCompareResults
            // 
            this.btnSaveCompareResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnSaveCompareResults.Location = new System.Drawing.Point(20, 316);
            this.btnSaveCompareResults.Name = "btnSaveCompareResults";
            this.btnSaveCompareResults.Size = new System.Drawing.Size(810, 32);
            this.btnSaveCompareResults.TabIndex = 4;
            this.btnSaveCompareResults.Text = "Save Compare Results";
            this.btnSaveCompareResults.UseVisualStyleBackColor = true;
            this.btnSaveCompareResults.Click += new System.EventHandler(this.btnSaveCompareResults_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label2.Location = new System.Drawing.Point(286, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "New Words:";
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lblNew.ForeColor = System.Drawing.Color.Blue;
            this.lblNew.Location = new System.Drawing.Point(393, 182);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(18, 20);
            this.lblNew.TabIndex = 3;
            this.lblNew.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.label3.Location = new System.Drawing.Point(534, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Repeated Words:";
            // 
            // lblRepeated
            // 
            this.lblRepeated.AutoSize = true;
            this.lblRepeated.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.lblRepeated.ForeColor = System.Drawing.Color.Blue;
            this.lblRepeated.Location = new System.Drawing.Point(676, 182);
            this.lblRepeated.Name = "lblRepeated";
            this.lblRepeated.Size = new System.Drawing.Size(18, 20);
            this.lblRepeated.TabIndex = 3;
            this.lblRepeated.Text = "0";
            // 
            // btnCompareFiles
            // 
            this.btnCompareFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.25F);
            this.btnCompareFiles.Location = new System.Drawing.Point(20, 261);
            this.btnCompareFiles.Name = "btnCompareFiles";
            this.btnCompareFiles.Size = new System.Drawing.Size(810, 49);
            this.btnCompareFiles.TabIndex = 4;
            this.btnCompareFiles.Text = "Compare Word Files";
            this.btnCompareFiles.UseVisualStyleBackColor = true;
            this.btnCompareFiles.Click += new System.EventHandler(this.btnCompareFiles_Click);
            // 
            // lblCompareResults
            // 
            this.lblCompareResults.AutoSize = true;
            this.lblCompareResults.Location = new System.Drawing.Point(30, 363);
            this.lblCompareResults.Name = "lblCompareResults";
            this.lblCompareResults.Size = new System.Drawing.Size(90, 13);
            this.lblCompareResults.TabIndex = 5;
            this.lblCompareResults.Text = "Compare Results:";
            // 
            // btnSaveWords
            // 
            this.btnSaveWords.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnSaveWords.Location = new System.Drawing.Point(20, 122);
            this.btnSaveWords.Name = "btnSaveWords";
            this.btnSaveWords.Size = new System.Drawing.Size(810, 32);
            this.btnSaveWords.TabIndex = 4;
            this.btnSaveWords.Text = "Save Non Repeated Words";
            this.btnSaveWords.UseVisualStyleBackColor = true;
            this.btnSaveWords.Click += new System.EventHandler(this.btnSaveWords_Click);
            // 
            // btnToUpperLower
            // 
            this.btnToUpperLower.Location = new System.Drawing.Point(355, 29);
            this.btnToUpperLower.Name = "btnToUpperLower";
            this.btnToUpperLower.Size = new System.Drawing.Size(112, 23);
            this.btnToUpperLower.TabIndex = 6;
            this.btnToUpperLower.Text = "To Upper Lower";
            this.btnToUpperLower.UseVisualStyleBackColor = true;
            this.btnToUpperLower.Click += new System.EventHandler(this.btnToUpperLower_Click);
            // 
            // chkCompareDictionary
            // 
            this.chkCompareDictionary.AutoSize = true;
            this.chkCompareDictionary.Checked = true;
            this.chkCompareDictionary.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCompareDictionary.Location = new System.Drawing.Point(20, 238);
            this.chkCompareDictionary.Name = "chkCompareDictionary";
            this.chkCompareDictionary.Size = new System.Drawing.Size(138, 17);
            this.chkCompareDictionary.TabIndex = 7;
            this.chkCompareDictionary.Text = "Compare with dictionary";
            this.chkCompareDictionary.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 565);
            this.Controls.Add(this.chkCompareDictionary);
            this.Controls.Add(this.btnToUpperLower);
            this.Controls.Add(this.lblCompareResults);
            this.Controls.Add(this.btnCompareFiles);
            this.Controls.Add(this.btnSaveWords);
            this.Controls.Add(this.btnSaveCompareResults);
            this.Controls.Add(this.btnFindWords);
            this.Controls.Add(this.lblRepeated);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.lblWordsCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFindWords;
        private System.Windows.Forms.Label lblWordsCount;
        private System.Windows.Forms.Button btnSaveCompareResults;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRepeated;
        private System.Windows.Forms.Button btnCompareFiles;
        private System.Windows.Forms.Label lblCompareResults;
        private System.Windows.Forms.Button btnSaveWords;
        private System.Windows.Forms.Button btnToUpperLower;
        private System.Windows.Forms.CheckBox chkCompareDictionary;
    }
}

