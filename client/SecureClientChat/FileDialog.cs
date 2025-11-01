using System.Windows.Forms;
using System;
using System.IO;

namespace SecureClientChat
{
    public partial class FileDialog : Form
    {
        private string selectedFilePath;
        public FileDialog()
        {
            InitializeComponent();
        }

        private void btnSend_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Please select a valid file first.");
                return;
            }

            if (Owner is Main mainForm)
            {
                mainForm.SendFile(selectedFilePath);
            }

            Close();
        }

        private void btnBrowse_Click_1(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                textFilePath.Text = selectedFilePath;
                btnSend.Enabled = true;
            }
        }
    }
}