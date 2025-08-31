using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.Reflection.PortableExecutable;

namespace xPDF
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnCombine_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "PDF files (*.pdf)|*.pdf";
            dialog.Multiselect = true;

            // Show the dialog and get result
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string[] selectedFiles = dialog.FileNames;

                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = "combined.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string outputPdf = saveDialog.FileName;
                    Combine(selectedFiles, outputPdf);
                    MessageBox.Show("Combined PDF created: " + outputPdf);
                }
            }
        }


        public static void Combine(string[] inputFiles, string outputFile)
        {
            if (inputFiles == null || inputFiles.Length == 0)
                throw new ArgumentException("No input files specified.");

            using (PdfDocument outputDocument = new PdfDocument())
            {
                foreach (string file in inputFiles)
                {
                    using (PdfDocument inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import))
                    {
                        for (int idx = 0; idx < inputDocument.PageCount; idx++)
                        {
                            outputDocument.AddPage(inputDocument.Pages[idx]);
                        }
                    }
                }
                outputDocument.Save(outputFile);
            }
        }

        
    }
}
