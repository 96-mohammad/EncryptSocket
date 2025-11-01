using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace SecureServerChat
{
    public partial class Main : Form
    {
        private IPEndPoint serverEndpoint;
        private TcpListener tcpListener;
        private UdpClient udpListener;
        private Thread serverThread;
        private string selectedProtocol = "TCP";
        private string lastProtocol = "TCP";
        private string lastIP = "127.0.0.1";
        private int lastPort = 6000;
        private volatile bool isRunning = false;
        private TcpClient connectedClient = null; 
        private IPEndPoint lastClientEndpoint = null; 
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
        
        private void StartServer()
        {
            isRunning = true; 

            try
            {
                if (selectedProtocol == "TCP")
                {
                    tcpListener = new TcpListener(serverEndpoint);
                    tcpListener.Start();

                    Invoke((Action)(() => alertTextbox.Text += "\r\nTCP server started. Waiting for a client..."));

                    while (isRunning) 
                    {
                        if (tcpListener.Pending())
                        {
                            connectedClient = tcpListener.AcceptTcpClient();

                            Invoke((Action)(() =>
                            {
                                alertTextbox.Text += "\r\nClient connected!";
                                btnSendMessage.Enabled = true;
                            }));

                            ThreadPool.QueueUserWorkItem(_ => HandleTcpClient(connectedClient));
                        }
                        Thread.Sleep(100); 
                    }
                }
                else if (selectedProtocol == "UDP")
                {
                    udpListener = new UdpClient(serverEndpoint);
                    Invoke((Action)(() => alertTextbox.Text += "\r\nUDP server started. Listening for messages..."));

                    while (isRunning)
                    {
                        IPEndPoint clientEndpoint = null;
                        byte[] receivedData = udpListener.Receive(ref clientEndpoint);
                        string receivedMessage = Encoding.UTF8.GetString(receivedData);

                        if (receivedMessage == "startFile\r\n")
                        {
                            ReceiveFileUDP(clientEndpoint);
                        }
                        else
                        {
                            string decryptedMessage = DecryptMessage(receivedMessage);
                            Invoke((Action)(() =>
                            {
                                responseTextbox.Text += $"\r\nClient: {decryptedMessage}";
                                btnSendMessage.Enabled = true;
                            }));
                        }

                        lastClientEndpoint = clientEndpoint;
                    }
                }
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nServer error: {ex.Message}"));
            }
            finally
            {
                tcpListener?.Stop();
                udpListener?.Close();
                Invoke((Action)(() => alertTextbox.Text += "\r\nServer stopped."));
            }
        }

        private void HandleTcpClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];

                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    if (receivedMessage == "startFile\r\n")
                    {
                        ReceiveFileTCP(stream);
                        continue;
                    }

                    string decryptedMessage = DecryptMessage(receivedMessage);
                    Invoke((Action)(() => responseTextbox.Text += $"\r\nClient: {decryptedMessage}"));
                }
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.Text += $"\r\nClient handler error: {ex.Message}"));
            }
            finally
            {
                client.Close();
                Invoke((Action)(() => alertTextbox.Text += "\r\nClient disconnected."));
            }
        }

        private void ReceiveFileTCP(NetworkStream stream)
        {
            try
            {
                byte[] nameBuffer = new byte[256];
                int nameLength = stream.Read(nameBuffer, 0, nameBuffer.Length);
                string fileName = Encoding.UTF8.GetString(nameBuffer, 0, nameLength).Trim();
                
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(documentsPath, $"{fileName}");
                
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

        private void ReceiveFileUDP(IPEndPoint clientEndpoint)
        {
            try
            {
                byte[] nameBuffer = udpListener.Receive(ref clientEndpoint);
                string fileName = Encoding.UTF8.GetString(nameBuffer).Trim();
                
                string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string filePath = Path.Combine(documentsPath, $"{fileName}");
                
                StringBuilder base64Builder = new StringBuilder();

                while (true)
                {
                    byte[] chunk = udpListener.Receive(ref clientEndpoint);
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
        
        private string DecryptMessage(string cipherText)
        {
            if (!encryptionEnabled) return cipherText;
            
            if (selectedAlgorithm == "RSA")
            {
                using (var rsa = new RSACryptoServiceProvider())
                {
                    string privateKey = File.ReadAllText("keys/serverPrivateKey.xml");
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
        
        private string EncryptMessage(string plainText)
        {
            if (selectedAlgorithm == "RSA")
            {
                using (var rsa = new RSACryptoServiceProvider())
                {
                    string publicKey = File.ReadAllText("keys/clientPublicKey.xml");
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
        
        private void PerformKeyExchange()
        {
            if ((selectedProtocol == "TCP" && connectedClient == null) || 
                (selectedProtocol == "UDP" && lastClientEndpoint == null))
            {
                Invoke((Action)(() => alertTextbox.AppendText("\r\nNo client connected for key exchange.")));
                return;
            }

            try
            {
                using SymmetricAlgorithm algorithm = selectedAlgorithm switch
                {
                    "AES" => Aes.Create(),
                    "DES" => DES.Create(),
                    "3DES" => TripleDES.Create(),
                    _ => throw new InvalidOperationException("Invalid algorithm")
                };

                algorithm.GenerateKey();
                algorithm.GenerateIV();
                
                int expectedKeySize = selectedAlgorithm switch
                {
                    "AES" => 32,
                    "DES" => 8,
                    "3DES" => 24,
                    _ => 16
                };

                int expectedIVSize = selectedAlgorithm switch
                {
                    "AES" => 16,
                    "DES" => 8,
                    "3DES" => 8,
                    _ => 16
                };

                if (algorithm.Key.Length != expectedKeySize || algorithm.IV.Length != expectedIVSize)
                {
                    Invoke((Action)(() => alertTextbox.AppendText("\r\nInvalid key/IV size generated.")));
                    return;
                }
                
                byte[] key = algorithm.Key;
                byte[] iv = algorithm.IV;
                
                Buffer.BlockCopy(key, 0, 
                    selectedAlgorithm == "AES" ? keyAES : 
                    selectedAlgorithm == "DES" ? keyDES : keyTripleDES, 
                    0, key.Length);
                    
                Buffer.BlockCopy(iv, 0, 
                    selectedAlgorithm == "AES" ? ivAES : 
                    selectedAlgorithm == "DES" ? ivDES : ivTripleDES, 
                    0, iv.Length);
                
                string publicKeyXml = File.ReadAllText("keys/clientPublicKey.xml");
                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(publicKeyXml);
                
                byte[] algorithmMarker = Encoding.UTF8.GetBytes(selectedAlgorithm);
                byte[] combined = new byte[algorithmMarker.Length + key.Length + iv.Length];
                
                Buffer.BlockCopy(algorithmMarker, 0, combined, 0, algorithmMarker.Length);
                Buffer.BlockCopy(key, 0, combined, algorithmMarker.Length, key.Length);
                Buffer.BlockCopy(iv, 0, combined, algorithmMarker.Length + key.Length, iv.Length);

                byte[] encrypted = rsa.Encrypt(combined, false);
                string encryptedKey = Convert.ToBase64String(encrypted);
                
                byte[] data = Encoding.UTF8.GetBytes($"[KEY_EXCHANGE]{selectedAlgorithm}|{encryptedKey}");

                if (selectedProtocol == "TCP")
                {
                    NetworkStream stream = connectedClient.GetStream();
                    stream.Write(data, 0, data.Length);
                }
                else
                {
                    udpListener.Send(data, data.Length, lastClientEndpoint);
                }

                alertTextbox.AppendText($"\r\nSent encrypted {selectedAlgorithm} key to client.");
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
        
        private void SendText(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            
            if (selectedProtocol == "TCP" && connectedClient != null)
            {
                NetworkStream stream = connectedClient.GetStream();
                stream.Write(data, 0, data.Length);
            }
            else if (selectedProtocol == "UDP" && lastClientEndpoint != null)
            {
                udpListener.Send(data, data.Length, lastClientEndpoint);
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
        
        public void SetProtocol(string protocol)
        {
            selectedProtocol = protocol;
            Invoke((Action)(() => alertTextbox.Text += $"\r\nProtocol: {selectedProtocol}"));
        }
        
        private void NetworkDialog_EnableConnectTab(object sender, EventArgs e)
        {
            startToolStripMenuItem.Enabled = true;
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
                
                if (encryptionEnabled && selectedAlgorithm != "RSA")
                {
                    PerformKeyExchange();
                }
            }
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

            serverThread = new Thread(StartServer)
            {
                IsBackground = true
            };
            serverThread.Start();
        }

        private void disconnectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                isRunning = false;
        
                tcpListener?.Stop();
                udpListener?.Close();
                connectedClient?.Close();
        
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
                Invoke((Action)(() => alertTextbox.Text += $"\r\nError stopping server: {ex.Message}"));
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
            string message = messageTextbox.Text;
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

                if (selectedProtocol == "TCP" && connectedClient != null)
                {
                    NetworkStream stream = connectedClient.GetStream();
                    stream.Write(data, 0, data.Length);
                }
                else if (selectedProtocol == "UDP" && lastClientEndpoint != null)
                {
                    udpListener.Send(data, data.Length, lastClientEndpoint);
                }

                responseTextbox.AppendText($"\r\nServer: {message}");
                messageTextbox.Clear();
            }
            catch (Exception ex)
            {
                Invoke((Action)(() => alertTextbox.AppendText($"\r\nError sending message: {ex.Message}")));
            }
        }
    }
}
