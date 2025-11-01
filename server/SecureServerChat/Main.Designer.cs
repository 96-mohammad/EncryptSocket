namespace SecureServerChat
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.disconnectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.networkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.protocoleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.encryptionToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.dataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sendFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.messageTextbox = new System.Windows.Forms.TextBox();
            this.responseTextbox = new System.Windows.Forms.TextBox();
            this.btnSendMessage = new System.Windows.Forms.Button();
            this.alertTextbox = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.fileToolStripMenuItem, this.settingsToolStripMenuItem, this.dataToolStripMenuItem });
            this.menuStrip1.Name = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            resources.ApplyResources(this.fileToolStripMenuItem, "fileToolStripMenuItem");
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.startToolStripMenuItem, this.disconnectToolStripMenuItem, this.exitToolStripMenuItem });
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            // 
            // startToolStripMenuItem
            // 
            resources.ApplyResources(this.startToolStripMenuItem, "startToolStripMenuItem");
            this.startToolStripMenuItem.Name = "startToolStripMenuItem";
            this.startToolStripMenuItem.Click += new System.EventHandler(this.startToolStripMenuItem_Click_1);
            // 
            // disconnectToolStripMenuItem
            // 
            resources.ApplyResources(this.disconnectToolStripMenuItem, "disconnectToolStripMenuItem");
            this.disconnectToolStripMenuItem.Name = "disconnectToolStripMenuItem";
            this.disconnectToolStripMenuItem.Click += new System.EventHandler(this.disconnectToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            resources.ApplyResources(this.exitToolStripMenuItem, "exitToolStripMenuItem");
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // settingsToolStripMenuItem
            // 
            resources.ApplyResources(this.settingsToolStripMenuItem, "settingsToolStripMenuItem");
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.networkToolStripMenuItem, this.protocoleToolStripMenuItem, this.encryptionToolStripMenuItem1 });
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            // 
            // networkToolStripMenuItem
            // 
            resources.ApplyResources(this.networkToolStripMenuItem, "networkToolStripMenuItem");
            this.networkToolStripMenuItem.Name = "networkToolStripMenuItem";
            this.networkToolStripMenuItem.Click += new System.EventHandler(this.networkToolStripMenuItem_Click);
            // 
            // protocoleToolStripMenuItem
            // 
            resources.ApplyResources(this.protocoleToolStripMenuItem, "protocoleToolStripMenuItem");
            this.protocoleToolStripMenuItem.Name = "protocoleToolStripMenuItem";
            this.protocoleToolStripMenuItem.Click += new System.EventHandler(this.protocoleToolStripMenuItem_Click);
            // 
            // encryptionToolStripMenuItem1
            // 
            resources.ApplyResources(this.encryptionToolStripMenuItem1, "encryptionToolStripMenuItem1");
            this.encryptionToolStripMenuItem1.Name = "encryptionToolStripMenuItem1";
            this.encryptionToolStripMenuItem1.Click += new System.EventHandler(this.encryptionToolStripMenuItem1_Click);
            // 
            // dataToolStripMenuItem
            // 
            resources.ApplyResources(this.dataToolStripMenuItem, "dataToolStripMenuItem");
            this.dataToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.sendFileToolStripMenuItem });
            this.dataToolStripMenuItem.Name = "dataToolStripMenuItem";
            // 
            // sendFileToolStripMenuItem
            // 
            resources.ApplyResources(this.sendFileToolStripMenuItem, "sendFileToolStripMenuItem");
            this.sendFileToolStripMenuItem.Name = "sendFileToolStripMenuItem";
            this.sendFileToolStripMenuItem.Click += new System.EventHandler(this.sendFileToolStripMenuItem_Click);
            // 
            // messageTextbox
            // 
            resources.ApplyResources(this.messageTextbox, "messageTextbox");
            this.messageTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.messageTextbox.ForeColor = System.Drawing.SystemColors.MenuText;
            this.messageTextbox.Name = "messageTextbox";
            // 
            // responseTextbox
            // 
            resources.ApplyResources(this.responseTextbox, "responseTextbox");
            this.responseTextbox.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.responseTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.responseTextbox.Name = "responseTextbox";
            this.responseTextbox.ReadOnly = true;
            // 
            // btnSendMessage
            // 
            resources.ApplyResources(this.btnSendMessage, "btnSendMessage");
            this.btnSendMessage.BackColor = System.Drawing.Color.Transparent;
            this.btnSendMessage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendMessage.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSendMessage.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnSendMessage.Name = "btnSendMessage";
            this.btnSendMessage.UseVisualStyleBackColor = false;
            this.btnSendMessage.Click += new System.EventHandler(this.btnSendMessage_Click);
            // 
            // alertTextbox
            // 
            resources.ApplyResources(this.alertTextbox, "alertTextbox");
            this.alertTextbox.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.alertTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.alertTextbox.Name = "alertTextbox";
            this.alertTextbox.ReadOnly = true;
            // 
            // Main
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.Controls.Add(this.alertTextbox);
            this.Controls.Add(this.btnSendMessage);
            this.Controls.Add(this.responseTextbox);
            this.Controls.Add(this.messageTextbox);
            this.Controls.Add(this.menuStrip1);
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Main";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ToolStripMenuItem dataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendFileToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem encryptionToolStripMenuItem1;

        private System.Windows.Forms.TextBox alertTextbox;

        private System.Windows.Forms.TextBox responseTextbox;
        private System.Windows.Forms.Button btnSendMessage;

        private System.Windows.Forms.TextBox messageTextbox;

        private System.Windows.Forms.ToolStripMenuItem protocoleToolStripMenuItem;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem startToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disconnectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem networkToolStripMenuItem;

        #endregion
    }
}