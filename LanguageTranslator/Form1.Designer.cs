namespace LanguageTranslator
{
    partial class instructionLabel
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
            this.label1 = new System.Windows.Forms.Label();
            this.printLabel = new System.Windows.Forms.Label();
            this.spanBtn = new System.Windows.Forms.Button();
            this.italBtn = new System.Windows.Forms.Button();
            this.gerBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(210, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select a language and I will say Good Morning";
            // 
            // printLabel
            // 
            this.printLabel.AutoSize = true;
            this.printLabel.Location = new System.Drawing.Point(284, 149);
            this.printLabel.Name = "printLabel";
            this.printLabel.Size = new System.Drawing.Size(77, 13);
            this.printLabel.TabIndex = 1;
            this.printLabel.Text = "Good Morning!";
            // 
            // spanBtn
            // 
            this.spanBtn.Location = new System.Drawing.Point(151, 191);
            this.spanBtn.Name = "spanBtn";
            this.spanBtn.Size = new System.Drawing.Size(114, 26);
            this.spanBtn.TabIndex = 2;
            this.spanBtn.Text = "Spanish";
            this.spanBtn.UseVisualStyleBackColor = true;
            this.spanBtn.Click += new System.EventHandler(this.spanBtn_Click);
            // 
            // italBtn
            // 
            this.italBtn.Location = new System.Drawing.Point(287, 194);
            this.italBtn.Name = "italBtn";
            this.italBtn.Size = new System.Drawing.Size(106, 20);
            this.italBtn.TabIndex = 3;
            this.italBtn.Text = "Italian";
            this.italBtn.UseVisualStyleBackColor = true;
            this.italBtn.Click += new System.EventHandler(this.italBtn_Click);
            // 
            // gerBtn
            // 
            this.gerBtn.Location = new System.Drawing.Point(414, 194);
            this.gerBtn.Name = "gerBtn";
            this.gerBtn.Size = new System.Drawing.Size(91, 23);
            this.gerBtn.TabIndex = 4;
            this.gerBtn.Text = "German";
            this.gerBtn.UseVisualStyleBackColor = true;
            this.gerBtn.Click += new System.EventHandler(this.gerBtn_Click);
            // 
            // instructionLabel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gerBtn);
            this.Controls.Add(this.italBtn);
            this.Controls.Add(this.spanBtn);
            this.Controls.Add(this.printLabel);
            this.Controls.Add(this.label1);
            this.Name = "instructionLabel";
            this.Text = "Good Morning!";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label printLabel;
        private System.Windows.Forms.Button spanBtn;
        private System.Windows.Forms.Button italBtn;
        private System.Windows.Forms.Button gerBtn;
    }
}

