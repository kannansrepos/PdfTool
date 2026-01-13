using PDFTool.Forms;

namespace PDFTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pnl_content_header_label.Text = "Welcome to PDF Tool";
        }
        private void LoadChildFormInPanel(Form childForm)
        {
            // Optional: Close any previously loaded form in the panel
            if (pnl_Main.Controls.Count > 0)
            {
                pnl_Main.Controls[0].Dispose();
            }

            // Configure the child form to behave as a control
            childForm.TopLevel = false;          // Crucial: Prevents it from being a top-level window
            childForm.FormBorderStyle = FormBorderStyle.None; // Optional: Remove the child form's borders
            childForm.Dock = DockStyle.Fill;     // Optional: Make the child form fill the panel

            // Add the form to the panel's controls and display it
            pnl_Main.Controls.Add(childForm);
            childForm.Show();
        }

        private void btn_mergePdf_Click(object sender, EventArgs e)
        {
            frm_MergePdf newChild = new frm_MergePdf();
            LoadChildFormInPanel(newChild);
            pnl_content_header_label.Text = "Merge PDF";
        }

        private void btn_protectPdf_Click(object sender, EventArgs e)
        {
            frm_protectPdf newChild = new frm_protectPdf();
            LoadChildFormInPanel(newChild);
            pnl_content_header_label.Text = "Protect PDF";
        }
    }
}
