using System;
using System.Net;
using System.Windows.Forms;

namespace SecureClientChat
{
    public partial class NetworkDialog : Form
    {
        public event EventHandler EnableTab; 
        public IPEndPoint ServerEndpoint { get; private set; }

        public NetworkDialog(string lastIP, int lastPort)
        {
            InitializeComponent();
            
            ipTextBox.Text = lastIP;
            portTextBox.Text = lastPort.ToString();
        }

        private void btnSetNetwork_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ipTextBox.Text) || string.IsNullOrWhiteSpace(portTextBox.Text))
            {
                MessageBox.Show("Please enter a valid IP and Port.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string ip = ipTextBox.Text.Trim();
                int port = int.Parse(portTextBox.Text.Trim());
                
                ServerEndpoint = new IPEndPoint(IPAddress.Parse(ip), port);
                
                EnableTab?.Invoke(this, EventArgs.Empty);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Invalid IP or Port: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}