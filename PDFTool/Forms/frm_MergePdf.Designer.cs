namespace PDFTool
{
    partial class frm_MergePdf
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
            label1 = new Label();
            mergePdf_FolderBrowser = new FolderBrowserDialog();
            txt_folderPath = new TextBox();
            btn_browse = new Button();
            lstFiles = new ListBox();
            btn_Merge = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 31);
            label1.Name = "label1";
            label1.Size = new Size(255, 15);
            label1.TabIndex = 0;
            label1.Text = "Choose the Folder to merge files contain folder";
            // 
            // txt_folderPath
            // 
            txt_folderPath.Location = new Point(30, 54);
            txt_folderPath.Name = "txt_folderPath";
            txt_folderPath.ReadOnly = true;
            txt_folderPath.Size = new Size(215, 23);
            txt_folderPath.TabIndex = 1;
            // 
            // btn_browse
            // 
            btn_browse.Location = new Point(242, 54);
            btn_browse.Name = "btn_browse";
            btn_browse.Size = new Size(40, 23);
            btn_browse.TabIndex = 2;
            btn_browse.Text = "...";
            btn_browse.UseVisualStyleBackColor = true;
            btn_browse.Click += btn_browse_Click;
            // 
            // lstFiles
            // 
            lstFiles.FormattingEnabled = true;
            lstFiles.ItemHeight = 15;
            lstFiles.Location = new Point(30, 91);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(675, 304);
            lstFiles.TabIndex = 3;
            // 
            // btn_Merge
            // 
            btn_Merge.Location = new Point(288, 54);
            btn_Merge.Name = "btn_Merge";
            btn_Merge.Size = new Size(75, 23);
            btn_Merge.TabIndex = 6;
            btn_Merge.Text = "Merge";
            btn_Merge.UseVisualStyleBackColor = true;
            btn_Merge.Click += btn_Merge_Click;
            // 
            // frm_MergePdf
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Merge);
            Controls.Add(lstFiles);
            Controls.Add(btn_browse);
            Controls.Add(txt_folderPath);
            Controls.Add(label1);
            Name = "frm_MergePdf";
            Text = "frm_MergePdf";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private FolderBrowserDialog mergePdf_FolderBrowser;
        private TextBox txt_folderPath;
        private Button btn_browse;
        private ListBox lstFiles;
        private Button btn_Merge;
    }
}