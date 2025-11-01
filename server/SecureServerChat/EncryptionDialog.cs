using System;
using System.Windows.Forms;

namespace SecureServerChat
{
    public partial class EncryptionDialog : Form
    {
        public bool EncryptionEnabled { get; set; }
        public string SelectedAlgorithm { get; set; }
        public string SelectedMode { get; set; }

        public EncryptionDialog(bool encryptionEnabled, string selectedAlgorithm, string selectedMode)
        {
            InitializeComponent();

            EncryptionEnabled = encryptionEnabled;
            SelectedAlgorithm = selectedAlgorithm ?? "None";
            SelectedMode = selectedMode ?? "None";

            radioOn.Checked = encryptionEnabled;
            radioOff.Checked = !encryptionEnabled;

            panelAlgo.Enabled = encryptionEnabled;
            panelMode.Enabled = encryptionEnabled && selectedAlgorithm != "RSA" && selectedAlgorithm != "SSL";

            switch (selectedAlgorithm)
            {
                case "AES": radioAES.Checked = true; break;
                case "DES": radioDES.Checked = true; break;
                case "3DES": radio3DES.Checked = true; break;
                case "RSA": radioRSA.Checked = true; break;
                case "SSL": radioSSL.Checked = true; break;
                //default: radioAES.Checked = true; break; // Default to AES
            }

            if (selectedAlgorithm != "RSA" && selectedAlgorithm != "SSL")
            {
                switch (selectedMode)
                {
                    case "ECB": radioECB.Checked = true; break;
                    case "CBC": radioCBC.Checked = true; break;
                    case "CTR": radioCTR.Checked = true; break;
                    //default: radioCBC.Checked = true; break; // Default to CBC
                }
            }

            radioOff.CheckedChanged += (s, e) => HandleEncryptionToggle();
            radioOn.CheckedChanged += (s, e) => HandleEncryptionToggle();

            radioAES.CheckedChanged += (s, e) => HandleAlgorithmSelection();
            radioDES.CheckedChanged += (s, e) => HandleAlgorithmSelection();
            radio3DES.CheckedChanged += (s, e) => HandleAlgorithmSelection();
            radioRSA.CheckedChanged += (s, e) => HandleAlgorithmSelection();
            radioSSL.CheckedChanged += (s, e) => HandleAlgorithmSelection();
        }

        private void HandleEncryptionToggle()
        {
            EncryptionEnabled = radioOn.Checked;
            panelAlgo.Enabled = EncryptionEnabled;
            panelMode.Enabled = EncryptionEnabled && SelectedAlgorithm != "RSA" && SelectedAlgorithm != "SSL";

            if (!EncryptionEnabled)
            {
                SelectedAlgorithm = "None";
                SelectedMode = "None";
                radioAES.Checked = true;
                radioCBC.Checked = true;
            }
        }

        private void HandleAlgorithmSelection()
        {
            if (radioAES.Checked)
                SelectedAlgorithm = "AES";
            else if (radioDES.Checked)
                SelectedAlgorithm = "DES";
            else if (radio3DES.Checked)
                SelectedAlgorithm = "3DES";
            else if (radioRSA.Checked)
                SelectedAlgorithm = "RSA";
            else if (radioSSL.Checked)
                SelectedAlgorithm = "SSL";

            panelMode.Enabled = EncryptionEnabled && SelectedAlgorithm != "RSA" && SelectedAlgorithm != "SSL";
            if (!panelMode.Enabled)
                SelectedMode = "None";
        }

        private void btnSetEncryption_Click(object sender, EventArgs e)
        {
            if (panelMode.Enabled)
            {
                if (radioECB.Checked)
                    SelectedMode = "ECB";
                else if (radioCBC.Checked)
                    SelectedMode = "CBC";
                else if (radioCTR.Checked)
                    SelectedMode = "CTR";
            }
            else
            {
                SelectedMode = "None";
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

// using System;
// using System.Windows.Forms;
//
// namespace SecureServerChat
// {
//     public partial class EncryptionDialog : Form
//     {
//         public bool EncryptionEnabled = false;
//         public string SelectedAlgorithm = "None";
//         public string SelectedMode = "None";
//
//         public EncryptionDialog(bool encryptionEnabled, string selectedAlgorithm, string selectedMode)
//         {
//             InitializeComponent();
//             
//             EncryptionEnabled = encryptionEnabled;
//             SelectedAlgorithm = selectedAlgorithm;
//             SelectedMode = selectedMode;
//             
//             radioOn.Checked = encryptionEnabled;
//             radioOff.Checked = !encryptionEnabled;
//
//             panelAlgo.Enabled = encryptionEnabled;
//             panelMode.Enabled = encryptionEnabled && selectedAlgorithm != "RSA";
//             
//             switch (selectedAlgorithm)
//             {
//                 case "AES": radioAES.Checked = true; break;
//                 case "DES": radioDES.Checked = true; break;
//                 case "3DES": radio3DES.Checked = true; break;
//                 case "RSA": radioRSA.Checked = true; break;
//             }
//             
//             if (selectedAlgorithm != "RSA")
//             {
//                 switch (selectedMode)
//                 {
//                     case "ECB": radioECB.Checked = true; break;
//                     case "CBC": radioCBC.Checked = true; break;
//                     case "CTR": radioCTR.Checked = true; break;
//                 }
//             }
//             
//             radioOff.CheckedChanged += (s, e) => HandleEncryptionToggle();
//             radioOn.CheckedChanged += (s, e) => HandleEncryptionToggle();
//
//             radioAES.CheckedChanged += (s, e) => HandleAlgorithmSelection();
//             radioDES.CheckedChanged += (s, e) => HandleAlgorithmSelection();
//             radio3DES.CheckedChanged += (s, e) => HandleAlgorithmSelection();
//             radioRSA.CheckedChanged += (s, e) => HandleAlgorithmSelection();
//         }
//
//         private void HandleEncryptionToggle()
//         {
//             EncryptionEnabled = radioOn.Checked;
//             panelAlgo.Enabled = EncryptionEnabled;
//
//             if (!EncryptionEnabled)
//             {
//                 SelectedAlgorithm = "None";
//                 SelectedMode = "None";
//                 panelMode.Enabled = false;
//             }
//         }
//
//         private void HandleAlgorithmSelection()
//         {
//             if (radioAES.Checked)
//                 SelectedAlgorithm = "AES";
//             else if (radioDES.Checked)
//                 SelectedAlgorithm = "DES";
//             else if (radio3DES.Checked)
//                 SelectedAlgorithm = "3DES";
//             else if (radioRSA.Checked)
//                 SelectedAlgorithm = "RSA";
//
//             panelMode.Enabled = (SelectedAlgorithm != "RSA");
//         }
//
//         private void btnSetEncryption_Click(object sender, EventArgs e)
//         {
//             if (panelMode.Enabled)
//             {
//                 if (radioECB.Checked)
//                     SelectedMode = "ECB";
//                 else if (radioCBC.Checked)
//                     SelectedMode = "CBC";
//                 else if (radioCTR.Checked)
//                     SelectedMode = "CTR";
//             }
//
//             DialogResult = DialogResult.OK;
//             Close();
//         }
//
//         private void radioButton1_CheckedChanged(object sender, EventArgs e)
//         {
//             throw new System.NotImplementedException();
//         }
//     }
// }