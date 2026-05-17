namespace Jagex_Jav_Translator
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
            this.changesButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // changesButton
            // 
            this.changesButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.changesButton.Location = new System.Drawing.Point(70, 50);
            this.changesButton.Name = "changesButton";
            this.changesButton.Size = new System.Drawing.Size(257, 60);
            this.changesButton.TabIndex = 0;
            this.changesButton.Text = "Install Changes";
            this.changesButton.UseVisualStyleBackColor = true;
            this.changesButton.Click += new System.EventHandler(this.changesButton_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Location = new System.Drawing.Point(70, 140);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(257, 59);
            this.button2.TabIndex = 1;
            this.button2.Text = "Revert Changes";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(412, 258);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.changesButton);
            this.MaximumSize = new System.Drawing.Size(434, 321);
            this.MinimumSize = new System.Drawing.Size(434, 321);
            this.Name = "Form1";
            this.Text = "Jagex-Jav Translator";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button changesButton;
        private System.Windows.Forms.Button button2;
    }
}

