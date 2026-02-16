namespace M64AddressFinderForModdedROMS
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label_RomFile = new System.Windows.Forms.Label();
            this.textBox_RomPath = new System.Windows.Forms.TextBox();
            this.button_BrowseRom = new System.Windows.Forms.Button();
            this.button_Scan = new System.Windows.Forms.Button();
            this.progressBar_Scan = new System.Windows.Forms.ProgressBar();
            this.label_Results = new System.Windows.Forms.Label();
            this.richTextBox_Results = new System.Windows.Forms.RichTextBox();
            this.button_Export = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label_RomFile
            // 
            this.label_RomFile.AutoSize = true;
            this.label_RomFile.Location = new System.Drawing.Point(12, 15);
            this.label_RomFile.Name = "label_RomFile";
            this.label_RomFile.Size = new System.Drawing.Size(58, 15);
            this.label_RomFile.TabIndex = 0;
            this.label_RomFile.Text = "ROM File:";
            // 
            // textBox_RomPath
            // 
            this.textBox_RomPath.Location = new System.Drawing.Point(76, 12);
            this.textBox_RomPath.Name = "textBox_RomPath";
            this.textBox_RomPath.ReadOnly = true;
            this.textBox_RomPath.Size = new System.Drawing.Size(500, 23);
            this.textBox_RomPath.TabIndex = 1;
            // 
            // button_BrowseRom
            // 
            this.button_BrowseRom.Location = new System.Drawing.Point(582, 11);
            this.button_BrowseRom.Name = "button_BrowseRom";
            this.button_BrowseRom.Size = new System.Drawing.Size(75, 25);
            this.button_BrowseRom.TabIndex = 2;
            this.button_BrowseRom.Text = "Browse...";
            this.button_BrowseRom.UseVisualStyleBackColor = true;
            this.button_BrowseRom.Click += new System.EventHandler(this.button_BrowseRom_Click);
            // 
            // button_Scan
            // 
            this.button_Scan.Enabled = false;
            this.button_Scan.Location = new System.Drawing.Point(12, 50);
            this.button_Scan.Name = "button_Scan";
            this.button_Scan.Size = new System.Drawing.Size(120, 30);
            this.button_Scan.TabIndex = 3;
            this.button_Scan.Text = "Scan ROM";
            this.button_Scan.UseVisualStyleBackColor = true;
            this.button_Scan.Click += new System.EventHandler(this.button_Scan_Click);
            // 
            // progressBar_Scan
            // 
            this.progressBar_Scan.Location = new System.Drawing.Point(12, 95);
            this.progressBar_Scan.Name = "progressBar_Scan";
            this.progressBar_Scan.Size = new System.Drawing.Size(645, 23);
            this.progressBar_Scan.TabIndex = 4;
            // 
            // label_Results
            // 
            this.label_Results.AutoSize = true;
            this.label_Results.Location = new System.Drawing.Point(12, 130);
            this.label_Results.Name = "label_Results";
            this.label_Results.Size = new System.Drawing.Size(48, 15);
            this.label_Results.TabIndex = 5;
            this.label_Results.Text = "Results:";
            // 
            // richTextBox_Results
            // 
            this.richTextBox_Results.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBox_Results.Location = new System.Drawing.Point(12, 150);
            this.richTextBox_Results.Name = "richTextBox_Results";
            this.richTextBox_Results.ReadOnly = true;
            this.richTextBox_Results.Size = new System.Drawing.Size(645, 250);
            this.richTextBox_Results.TabIndex = 6;
            this.richTextBox_Results.Text = "";
            // 
            // button_Export
            // 
            this.button_Export.Enabled = false;
            this.button_Export.Location = new System.Drawing.Point(12, 410);
            this.button_Export.Name = "button_Export";
            this.button_Export.Size = new System.Drawing.Size(120, 30);
            this.button_Export.TabIndex = 7;
            this.button_Export.Text = "Export Results";
            this.button_Export.UseVisualStyleBackColor = true;
            this.button_Export.Click += new System.EventHandler(this.button_Export_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(670, 455);
            this.Controls.Add(this.button_Export);
            this.Controls.Add(this.richTextBox_Results);
            this.Controls.Add(this.label_Results);
            this.Controls.Add(this.progressBar_Scan);
            this.Controls.Add(this.button_Scan);
            this.Controls.Add(this.button_BrowseRom);
            this.Controls.Add(this.textBox_RomPath);
            this.Controls.Add(this.label_RomFile);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "M64 Address Finder for Modded ROMs";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_RomFile;
        private System.Windows.Forms.TextBox textBox_RomPath;
        private System.Windows.Forms.Button button_BrowseRom;
        private System.Windows.Forms.Button button_Scan;
        private System.Windows.Forms.ProgressBar progressBar_Scan;
        private System.Windows.Forms.Label label_Results;
        private System.Windows.Forms.RichTextBox richTextBox_Results;
        private System.Windows.Forms.Button button_Export;
    }
}
