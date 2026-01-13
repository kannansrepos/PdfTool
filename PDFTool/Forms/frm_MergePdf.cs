using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PDFTool
{
    public partial class frm_MergePdf : Form
    {
        public frm_MergePdf()
        {
            InitializeComponent();
        }
        private void btn_browse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txt_folderPath.Text = fbd.SelectedPath;
                    // Get all PDF files from the selected folder
                    string[] pdfFiles = Directory.GetFiles(fbd.SelectedPath, "*.pdf");

                    lstFiles.Items.Clear();
                    foreach (string file in pdfFiles)
                    {
                        lstFiles.Items.Add(file);
                    }
                }

            }
        }

        private void MergePDFs(string[] inputPaths, string outputPath)
        {
            using (PdfDocument outputDocument = new PdfDocument())
            {
                foreach (string file in inputPaths)
                {
                    // Open the source PDF in "Import" mode
                    using (PdfDocument inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import))
                    {
                        // Iterate through all pages of the source PDF and add them to the output
                        foreach (PdfPage page in inputDocument.Pages)
                        {
                            outputDocument.AddPage(page);
                        }
                    }
                }
                // Save the final merged file
                outputDocument.Save(outputPath);
            }
        }

        private void btn_Merge_Click(object sender, EventArgs e)
        {
            if (lstFiles.Items.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Files|*.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    MergePDFs(lstFiles.Items.Cast<string>().ToArray(), sfd.FileName);
                    MessageBox.Show("PDFs merged successfully!");
                }
            }
        }
    }
}
