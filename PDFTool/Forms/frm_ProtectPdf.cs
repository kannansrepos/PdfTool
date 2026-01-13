using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDFTool.Forms
{
    public partial class frm_protectPdf : Form
    {
        public frm_protectPdf()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e) {
            using OpenFileDialog ofd = new OpenFileDialog() { Filter = "PDF Files|*.pdf" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txt_fileName.Text = ofd.FileName;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            using SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Files|*.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK) { }
            // 1. Pick the source file
            string sourceFile = txt_fileName.Text;
            string outputFile = sfd.FileName;
            string userPassword = txt_password.Text;   // Password to open
            string ownerPassword = "P@55w0rd!"; // Password to change settings

            try
            {
                // 2. Open the document in 'Import' mode to create a secure copy
                using (PdfDocument document = PdfReader.Open(sourceFile, PdfDocumentOpenMode.Import))
                {
                    // 3. Set security settings
                    PdfSecuritySettings securitySettings = document.SecuritySettings;

                    // Setting a password automatically enables 128-bit encryption
                    securitySettings.UserPassword = userPassword;
                    securitySettings.OwnerPassword = ownerPassword;

                    // 4. Optional: Restrict specific permissions
                    securitySettings.PermitPrint = false;              // Prevent printing
                    securitySettings.PermitExtractContent = false;    // Prevent copy-pasting
                    securitySettings.PermitModifyDocument = false;    // Prevent editing

                    // 5. Save the new protected file
                    document.Save(outputFile);
                }
                MessageBox.Show("PDF Protected successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
