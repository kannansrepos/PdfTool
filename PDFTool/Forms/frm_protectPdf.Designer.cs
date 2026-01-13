namespace PDFTool.Forms
{
    partial class frm_protectPdf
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
            btn_prodectFile = new Button();
            protectPdfFileDialog = new OpenFileDialog();
            txt_fileName = new TextBox();
            txt_password = new TextBox();
            label2 = new Label();
            btn_save = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 36);
            label1.Name = "label1";
            label1.Size = new Size(80, 15);
            label1.TabIndex = 0;
            label1.Text = "File to Protect";
            // 
            // btn_prodectFile
            // 
            btn_prodectFile.Location = new Point(251, 54);
            btn_prodectFile.Name = "btn_prodectFile";
            btn_prodectFile.Size = new Size(40, 23);
            btn_prodectFile.TabIndex = 1;
            btn_prodectFile.Text = "...";
            btn_prodectFile.UseVisualStyleBackColor = true;
            btn_prodectFile.Click += button1_Click;
            // 
            // protectPdfFileDialog
            // 
            protectPdfFileDialog.FileName = "openFileDialog1";
            // 
            // txt_fileName
            // 
            txt_fileName.Location = new Point(22, 54);
            txt_fileName.Name = "txt_fileName";
            txt_fileName.Size = new Size(223, 23);
            txt_fileName.TabIndex = 2;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(22, 122);
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(188, 23);
            txt_password.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 104);
            label2.Name = "label2";
            label2.Size = new Size(112, 15);
            label2.TabIndex = 4;
            label2.Text = "Password to Protect";
            // 
            // btn_save
            // 
            btn_save.Location = new Point(216, 122);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(75, 23);
            btn_save.TabIndex = 5;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // frm_protectPdf
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_save);
            Controls.Add(label2);
            Controls.Add(txt_password);
            Controls.Add(txt_fileName);
            Controls.Add(btn_prodectFile);
            Controls.Add(label1);
            Name = "frm_protectPdf";
            Text = "frm_protectPdf";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_prodectFile;
        private OpenFileDialog protectPdfFileDialog;
        private TextBox txt_fileName;
        private TextBox txt_password;
        private Label label2;
        private Button btn_save;
    }
}