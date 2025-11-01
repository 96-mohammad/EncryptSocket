using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace SecureClientChat
{
    public partial class Main : Form
    {
        private IPEndPoint serverEndpoint;
        private TcpClient tcpClient;
        private UdpClient udpClient;
        private Thread clientThread;
        private volatile bool isRunning = false;
        private string selectedProtocol = "TCP";
        private string lastProtocol = "TCP";
        private string lastIP = "127.0.0.1";
        private int lastPort = 6000;
        private bool encryptionEnabled = false;
        private string selectedAlgorithm = null;
        private string selectedMode = null;
        private static readonly byte[] keyAES = new byte[32];
        private static readonly byte[] ivAES = new byte[16];
        private static readonly byte[] keyDES = new byte[8];
        private static readonly byte[] ivDES = new byte[8];
        private static readonly byte[] keyTripleDES = new byte[24];
        private static readonly byte[] ivTripleDES = new byte[8];
        public bool HashingEnabled = false;

        public Main()
        {
            InitializeComponent();
        }
        
        private void StartClient()
        {
            isRunning = true; 

            try
            {
                if (selectedProtocol == "TCP")
                {
                    tcpClient = new TcpClient();
                    tcpClient.Connect(serverEndpoint);
                    Invoke((Action)(() => btnSendMessage.Enabled = true));

                    NetworkStream stream = tcpClient.GetStream();
                    byte[] buffer = new byte[1024];

                    while (isRunning)
                    {
                        if (stream.DataAvailable)
                        {
                            int bytesRead = stream.Read(buffer, 0, buffer.Length);
                            if (bytesRead == 0) break;

                            string receivedText = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                            if (receivedText.StartsWith("[KEY_EXCHANGE]"))
                            {
                                string base64Encrypted = receivedText.Replace("[KEY_EXCHANGE]", "");
                                HandleKeyExchange(base64Encrypted);
                            }
                            else if (receivedText.StartsWith("startFile\r\n"))
                            {
                                ReceiveFileTcp(stream);
                            }
                            else
                            {
                                string decryptedMessage = DecryptMessage(receivedText);
                                Invoke((Action)(() => responseTextbox.Text += $"\r\nServer: {decryptedMessage}"));
                            }
                        }
                        Thread.Sleep(100); 
                    }
                }
                else if (selectedProtocol == "UDP")
                {
                    udpClient = new UdpClient();
                    udpClient.Connect(serverEndpoint);
                    Invoke((Action)(() => btnSendMessage.Enabled = true));

                    while (isRunning) 
                    {
                        IPEndPoint remoteEndpoint = null;
                        byte[] receivedData = udpClient.Receive(ref remoteEndpoint);
                        string receivedText = Encoding.UTF8.GetString(receivedData);
                        
                        if (receivedText.StartsWith("[KEY_EXCHANGE]"))
                        {
                            string base64Encrypted = receivedText.Replace("[KEY_EXCHANGE]", "");
                            HandleKeyExchange(base64Encrypted);
                        }
                        else if (receivedText.StartsWith("startFile\r\n"))
                        {
                            ReceiveFileUdp(serverEndpoint);
                        }
                        else
                        {
                            string decryptedMessage = DecryptMessage(receivedText);
                            Invoke((Action)(() => responseTextbox.Text += $"\r\nServer: {decryptedMessage}"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nError: {ex.Message}"));
            }
            finally
            {
                tcpClient?.Close();
                udpClient?.Close();
                Invoke((Action)(() => alertTextbox.Text += "\r\nClient disconnected."));
            }
        }
        
        private string EncryptMessage(string plainText)
        {
            if (selectedAlgorithm == "RSA")
            {
                using (var rsa = new RSACryptoServiceProvider())
                {
                    string publicKey = File.ReadAllText("keys/serverPublicKey.xml");
                    rsa.FromXmlString(publicKey);
                    byte[] rsaEncrypted = rsa.Encrypt(Encoding.UTF8.GetBytes(plainText), false);
                    return Convert.ToBase64String(rsaEncrypted);
                }
            }
            
            SymmetricAlgorithm algorithm = selectedAlgorithm switch
            {
                "AES" => Aes.Create(),
                "DES" => DES.Create(),
                "3DES" => TripleDES.Create(),
                _ => throw new InvalidOperationException("Invalid algorithm")
            };

            algorithm.Key = selectedAlgorithm switch
            {
                "AES" => keyAES,
                "DES" => keyDES,
                "3DES" => keyTripleDES, 
                _ => keyAES
            };
            
            algorithm.IV = selectedAlgorithm switch
            {
                "AES" => ivAES,
                "DES" => ivDES,
                "3DES" => ivTripleDES,
                _ => ivAES
            };
            
            algorithm.Mode = selectedMode switch
            {
                "CBC" => CipherMode.CBC,
                "ECB" => CipherMode.ECB,
                "CTR" => CipherMode.ECB,
                _ => CipherMode.CBC
            };

            using var encryptor = algorithm.CreateEncryptor();
            byte[] encrypted = encryptor.TransformFinalBlock(Encoding.UTF8.GetBytes(plainText), 0, plainText.Length);
            return Convert.ToBase64String(encrypted);
        }

        private string DecryptMessage(string cipherText)
        {
            if (!encryptionEnabled) return cipherText;
            
            if (selectedAlgorithm == "RSA")
            {
                using (var rsa = new RSACryptoServiceProvider())
                {
                    string privateKey = File.ReadAllText("keys/clientPrivateKey.xml");
                    rsa.FromXmlString(privateKey);
                    byte[] rsaDecrypted = rsa.Decrypt(Convert.FromBase64String(cipherText), false);
                    return Encoding.UTF8.GetString(rsaDecrypted);
                }
            }

            SymmetricAlgorithm algorithm = selectedAlgorithm switch
            {
                "AES" => Aes.Create(),
                "DES" => DES.Create(),
                "3DES" => TripleDES.Create(),
                _ => throw new InvalidOperationException("Invalid algorithm")
            };

            algorithm.Key = selectedAlgorithm switch
            {
                "AES" => keyAES,
                "DES" => keyDES,
                "3DES" => keyTripleDES, 
                _ => keyAES
            };
            
            algorithm.IV = selectedAlgorithm switch
            {
                "AES" => ivAES,
                "DES" => ivDES,
                "3DES" => ivTripleDES,
                _ => ivAES
            };
            
            algorithm.Mode = selectedMode switch
            {
                "CBC" => CipherMode.CBC,
                "ECB" => CipherMode.ECB,
                "CTR" => CipherMode.ECB,
                _ => CipherMode.CBC
            };

            using var decryptor = algorithm.CreateDecryptor();
            byte[] buffer = Convert.FromBase64String(cipherText);
            byte[] decrypted = decryptor.TransformFinalBlock(buffer, 0, buffer.Length);
            return Encoding.UTF8.GetString(decrypted);
        }
        
        private void ReceiveFileTcp(NetworkStream stream)
        {
            try
            {
                byte[] nameBuffer = new byte[256];
                int nameLength = stream.Read(nameBuffer, 0, nameBuffer.Length);
                string fileName = Encoding.UTF8.GetString(nameBuffer, 0, nameLength).Trim();
                
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(documentsPath, "rez");
                
                StringBuilder base64Builder = new StringBuilder();
                byte[] buffer = new byte[1024];

                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    if (chunk.Contains("EndFile\r\n"))
                    {
                        int index = chunk.IndexOf("EndFile\r\n");
                        base64Builder.Append(chunk.Substring(0, index));
                        break;
                    }

                    base64Builder.Append(chunk);
                }
                
                string base64Data = base64Builder.ToString();

                if (encryptionEnabled)
                    base64Data = DecryptMessage(base64Data);
                
                byte[] fileBytes = Convert.FromBase64String(base64Data);
                File.WriteAllBytes(filePath, fileBytes);
                
                Invoke((Action)(() => alertTextbox.Text += $"\r\nReceived TCP file saved to {filePath}"));
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nFile receive error: {ex.Message}"));
            }
        }
        
        private void ReceiveFileUdp(IPEndPoint serverEndpoint)
        {
            try
            {
                byte[] nameBuffer = udpClient.Receive(ref serverEndpoint);
                string fileName = Encoding.UTF8.GetString(nameBuffer).Trim();
                
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(documentsPath, $"{fileName}");

                StringBuilder base64Builder = new StringBuilder();

                while (true)
                {
                    byte[] chunk = udpClient.Receive(ref serverEndpoint);
                    string chunkStr = Encoding.UTF8.GetString(chunk);

                    if (chunkStr == "EndFile\r\n")
                        break;

                    base64Builder.Append(chunkStr);
                }
                
                string base64Data = base64Builder.ToString();

                if (encryptionEnabled)
                    base64Data = DecryptMessage(base64Data);
                
                byte[] fileBytes = Convert.FromBase64String(base64Data);
                File.WriteAllBytes(filePath, fileBytes);

                Invoke((Action)(() => alertTextbox.Text += $"\r\nReceived UDP file saved to {filePath}"));
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nFile receive error: {ex.Message}"));
            }
        }
        
        private void HandleKeyExchange(string message)
        {
            try
            {
                string[] parts = message.Split('|');
                if (parts.Length != 2)
                {
                    Invoke((Action)(() => alertTextbox.AppendText("\r\nInvalid key exchange format.")));
                    return;
                }

                string algorithmFromServer = parts[0];
                string base64Encrypted = parts[1];

                if (algorithmFromServer != selectedAlgorithm)
                {
                    Invoke((Action)(() => alertTextbox.AppendText("\r\nAlgorithm mismatch in key exchange.")));
                    return;
                }

                byte[] encryptedBytes = Convert.FromBase64String(base64Encrypted);

                using var rsa = new RSACryptoServiceProvider();
                string privateKeyXml = File.ReadAllText("keys/clientPrivateKey.xml");
                rsa.FromXmlString(privateKeyXml);

                byte[] decrypted = rsa.Decrypt(encryptedBytes, false);
                
                int algorithmMarkerLength = Encoding.UTF8.GetByteCount(selectedAlgorithm);
                if (decrypted.Length <= algorithmMarkerLength)
                {
                    Invoke((Action)(() => alertTextbox.AppendText("\r\nInvalid key exchange data.")));
                    return;
                }

                int expectedKeySize = selectedAlgorithm switch
                {
                    "AES" => 32,
                    "DES" => 8,
                    "3DES" => 24,
                    _ => throw new InvalidOperationException("Unsupported algorithm")
                };

                int expectedIVSize = selectedAlgorithm switch
                {
                    "AES" => 16,
                    "DES" => 8,
                    "3DES" => 8,
                    _ => 16
                };

                if (decrypted.Length < algorithmMarkerLength + expectedKeySize + expectedIVSize)
                {
                    Invoke((Action)(() => alertTextbox.AppendText("\r\nInsufficient key exchange data.")));
                    return;
                }

                byte[] key = new byte[expectedKeySize];
                byte[] iv = new byte[expectedIVSize];

                Buffer.BlockCopy(decrypted, algorithmMarkerLength, key, 0, key.Length);
                Buffer.BlockCopy(decrypted, algorithmMarkerLength + key.Length, iv, 0, iv.Length);
                
                if (selectedAlgorithm == "AES")
                {
                    Buffer.BlockCopy(key, 0, keyAES, 0, key.Length);
                    Buffer.BlockCopy(iv, 0, ivAES, 0, iv.Length);
                }
                else if (selectedAlgorithm == "DES")
                {
                    Buffer.BlockCopy(key, 0, keyDES, 0, key.Length);
                    Buffer.BlockCopy(iv, 0, ivDES, 0, iv.Length);
                }
                else if (selectedAlgorithm == "3DES")
                {
                    Buffer.BlockCopy(key, 0, keyTripleDES, 0, key.Length);
                    Buffer.BlockCopy(iv, 0, ivTripleDES, 0, iv.Length);
                }

                Invoke((Action)(() => alertTextbox.AppendText($"\r\nSecure {selectedAlgorithm} key received and applied.")));
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.AppendText($"\r\nKey exchange failed: {ex.Message}")));
            }
        }
        
        private string ComputeHash(string message)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(message);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
        
        public void SendFile(string filePath)
        {
            try
            {
                string fileName = Path.GetFileName(filePath);
                
                byte[] fileBytes = File.ReadAllBytes(filePath);
                string base64Data = Convert.ToBase64String(fileBytes);
                
                if (encryptionEnabled)
                {
                    base64Data = EncryptMessage(base64Data);
                }
                
                SendText("startFile\r\n");
                Thread.Sleep(50);
                
                SendText(fileName + "\r\n");
                Thread.Sleep(50); 
                
                int chunkSize = 1024;
                for (int i = 0; i < base64Data.Length; i += chunkSize)
                {
                    int size = Math.Min(chunkSize, base64Data.Length - i);
                    string chunk = base64Data.Substring(i, size);
                    SendText(chunk);
                    Thread.Sleep(10);
                }
                
                SendText("EndFile\r\n");
                
                Invoke((Action)(() => alertTextbox.AppendText($"\r\nFile '{fileName}' sent.")));
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.AppendText($"\r\nError sending file: {ex.Message}")));
            }
        }
        
        private void SendText(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            if (selectedProtocol == "TCP" && tcpClient?.Connected == true)
            {
                NetworkStream stream = tcpClient.GetStream();
                stream.Write(data, 0, data.Length);
                stream.Flush();
            }
            else if (selectedProtocol == "UDP" && udpClient != null)
            {
                udpClient.Send(data, data.Length);
            }
        }
        
        public void SetProtocol(string protocol)
        {
            selectedProtocol = protocol;
            Invoke((Action)(() => alertTextbox.Text += $"\r\nProtocol: {selectedProtocol}"));
        }
        
        private void networkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NetworkDialog dialog = new NetworkDialog(lastIP, lastPort);
            
            dialog.EnableTab += NetworkDialog_EnableConnectTab;

            dialog.ShowDialog();

            if (dialog.ServerEndpoint != null)
            {
                lastIP = dialog.ServerEndpoint.Address.ToString();
                lastPort = dialog.ServerEndpoint.Port;
                serverEndpoint = dialog.ServerEndpoint;

                Invoke((Action)(() =>
                    alertTextbox.Text += $"\r\nIP: {serverEndpoint.Address}\r\nPort: {serverEndpoint.Port}"));
            }
        }
        
        private void protocoleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProtocolDialog dialog = new ProtocolDialog(lastProtocol);
            
            dialog.Owner = this;
            dialog.ShowDialog();
            
            lastProtocol = selectedProtocol;
        }
        
        private void encryptionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using var dialog = new EncryptionDialog(encryptionEnabled, selectedAlgorithm, selectedMode);
    
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                encryptionEnabled = dialog.EncryptionEnabled;
                selectedAlgorithm = dialog.SelectedAlgorithm;
                selectedMode = dialog.SelectedMode;

                Invoke((Action)(() => alertTextbox.AppendText($"\r\nEncryption settings updated: " +
                                                              $"{(selectedAlgorithm != null ? selectedAlgorithm : "Without Encryption")} {(selectedMode != null ? selectedMode : "None")}")));
            }
        }

        private void NetworkDialog_EnableConnectTab(object sender, EventArgs e)
        {
            startToolStripMenuItem.Enabled = true;
        }
        
        private void startToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (serverEndpoint == null)
            {
                Invoke((Action)(() => alertTextbox.Text = "IP and Port are not set!"));
                return;
            }

            startToolStripMenuItem.Enabled = false;
            disconnectToolStripMenuItem.Enabled = true;

            clientThread = new Thread(StartClient)
            {
                IsBackground = true
            };
            clientThread.Start();
        }

        private void disconnectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                isRunning = false; 

                tcpClient?.Close();
                udpClient?.Close();

                Invoke((Action)(() =>
                {
                    alertTextbox.Clear();
                    responseTextbox.Clear();
                    btnSendMessage.Enabled = false;
                    startToolStripMenuItem.Enabled = false;
                    disconnectToolStripMenuItem.Enabled = false;
                }));
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nError stopping client: {ex.Message}"));
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void sendFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using FileDialog dialog = new FileDialog();
            dialog.Owner = this;
            dialog.ShowDialog();
        }
        
        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            string message = messageTextbox.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Enter a message to send.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string payload = encryptionEnabled ? EncryptMessage(message) : message;
                payload = HashingEnabled ? ComputeHash(payload) : payload;
                byte[] data = Encoding.UTF8.GetBytes(payload);

                if (selectedProtocol == "TCP" && tcpClient?.Connected == true)
                {
                    NetworkStream stream = tcpClient.GetStream();
                    stream.Write(data, 0, data.Length);
                    
                    Invoke((Action)(() => responseTextbox.Text += $"\r\nClient: {message}"));
                }
                else if (selectedProtocol == "UDP" && udpClient != null)
                {
                    udpClient.Send(data, data.Length);
                    
                    Invoke((Action)(() => responseTextbox.Text += $"\r\nClient: {message}"));
                }
                
                Invoke((Action)(() => messageTextbox.Clear()));
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nError sending message: {ex.Message}"));
            }
        }
    }
}
