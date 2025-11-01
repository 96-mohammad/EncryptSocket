using System;
using System.Windows.Forms;

namespace SecureServerChat
{
    public partial class ProtocolDialog : Form
    {
        public ProtocolDialog(string lastProtocol)
        {
            InitializeComponent();
            
            if (lastProtocol == "UDP")
                radioUDP.Checked = true;
            else
                radioTCP.Checked = true;
        }

        private void btnSetProtocole_Click(object sender, EventArgs e)
        {
            string selectedProtocol = "TCP"; 

            if (radioUDP.Checked)
            {
                selectedProtocol = "UDP";
            }

            (Owner as Main)?.SetProtocol(selectedProtocol);
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new System.NotImplementedException();
        }
    }
}