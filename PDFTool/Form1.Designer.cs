namespace PDFTool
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
            pnl_Header = new Panel();
            label1 = new Label();
            pnl_SideBar = new Panel();
            btn_protectPdf = new Button();
            btn_mergePdf = new Button();
            pnl_Content = new Panel();
            pnl_Main = new Panel();
            pnl_content_header = new Panel();
            pnl_content_header_label = new Label();
            pnl_Header.SuspendLayout();
            pnl_SideBar.SuspendLayout();
            pnl_Content.SuspendLayout();
            pnl_content_header.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_Header
            // 
            pnl_Header.BackColor = Color.MediumPurple;
            pnl_Header.Controls.Add(label1);
            pnl_Header.Dock = DockStyle.Top;
            pnl_Header.Location = new Point(0, 0);
            pnl_Header.Name = "pnl_Header";
            pnl_Header.Size = new Size(856, 53);
            pnl_Header.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cooper Black", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.GhostWhite;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(140, 31);
            label1.TabIndex = 0;
            label1.Text = "PDF Tool";
            // 
            // pnl_SideBar
            // 
            pnl_SideBar.BackColor = Color.Lavender;
            pnl_SideBar.Controls.Add(btn_protectPdf);
            pnl_SideBar.Controls.Add(btn_mergePdf);
            pnl_SideBar.Dock = DockStyle.Left;
            pnl_SideBar.Location = new Point(0, 53);
            pnl_SideBar.Name = "pnl_SideBar";
            pnl_SideBar.Size = new Size(200, 562);
            pnl_SideBar.TabIndex = 1;
            // 
            // btn_protectPdf
            // 
            btn_protectPdf.BackColor = Color.SlateBlue;
            btn_protectPdf.Dock = DockStyle.Top;
            btn_protectPdf.FlatStyle = FlatStyle.Flat;
            btn_protectPdf.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_protectPdf.ForeColor = SystemColors.ControlLightLight;
            btn_protectPdf.Location = new Point(0, 45);
            btn_protectPdf.Name = "btn_protectPdf";
            btn_protectPdf.Size = new Size(200, 45);
            btn_protectPdf.TabIndex = 1;
            btn_protectPdf.Text = "Prodtect PDF";
            btn_protectPdf.UseVisualStyleBackColor = false;
            btn_protectPdf.Click += btn_protectPdf_Click;
            // 
            // btn_mergePdf
            // 
            btn_mergePdf.BackColor = Color.SlateBlue;
            btn_mergePdf.Dock = DockStyle.Top;
            btn_mergePdf.FlatStyle = FlatStyle.Flat;
            btn_mergePdf.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_mergePdf.ForeColor = SystemColors.ControlLightLight;
            btn_mergePdf.Location = new Point(0, 0);
            btn_mergePdf.Name = "btn_mergePdf";
            btn_mergePdf.Size = new Size(200, 45);
            btn_mergePdf.TabIndex = 0;
            btn_mergePdf.Text = "Merge PDF";
            btn_mergePdf.UseVisualStyleBackColor = false;
            btn_mergePdf.Click += btn_mergePdf_Click;
            // 
            // pnl_Content
            // 
            pnl_Content.Controls.Add(pnl_Main);
            pnl_Content.Controls.Add(pnl_content_header);
            pnl_Content.Dock = DockStyle.Fill;
            pnl_Content.Location = new Point(200, 53);
            pnl_Content.Name = "pnl_Content";
            pnl_Content.Size = new Size(656, 562);
            pnl_Content.TabIndex = 2;
            // 
            // pnl_Main
            // 
            pnl_Main.Dock = DockStyle.Fill;
            pnl_Main.Location = new Point(0, 42);
            pnl_Main.Name = "pnl_Main";
            pnl_Main.Size = new Size(656, 520);
            pnl_Main.TabIndex = 1;
            // 
            // pnl_content_header
            // 
            pnl_content_header.BackColor = Color.GhostWhite;
            pnl_content_header.Controls.Add(pnl_content_header_label);
            pnl_content_header.Dock = DockStyle.Top;
            pnl_content_header.Location = new Point(0, 0);
            pnl_content_header.Name = "pnl_content_header";
            pnl_content_header.Size = new Size(656, 42);
            pnl_content_header.TabIndex = 0;
            // 
            // pnl_content_header_label
            // 
            pnl_content_header_label.AutoSize = true;
            pnl_content_header_label.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnl_content_header_label.Location = new Point(6, 3);
            pnl_content_header_label.Name = "pnl_content_header_label";
            pnl_content_header_label.Size = new Size(66, 30);
            pnl_content_header_label.TabIndex = 0;
            pnl_content_header_label.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(856, 615);
            Controls.Add(pnl_Content);
            Controls.Add(pnl_SideBar);
            Controls.Add(pnl_Header);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            pnl_Header.ResumeLayout(false);
            pnl_Header.PerformLayout();
            pnl_SideBar.ResumeLayout(false);
            pnl_Content.ResumeLayout(false);
            pnl_content_header.ResumeLayout(false);
            pnl_content_header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_Header;
        private Panel pnl_SideBar;
        private Button btn_mergePdf;
        private Panel pnl_Content;
        private Panel pnl_Main;
        private Panel pnl_content_header;
        private Label pnl_content_header_label;
        private Button btn_protectPdf;
        private Label label1;
    }
}
