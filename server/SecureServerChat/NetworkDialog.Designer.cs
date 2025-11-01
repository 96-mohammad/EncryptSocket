using System.ComponentModel;

namespace SecureServerChat
{
    partial class NetworkDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            this.networkLabel = new System.Windows.Forms.Label();
            this.ipLabel = new System.Windows.Forms.Label();
            this.portLabel = new System.Windows.Forms.Label();
            this.ipTextBox = new System.Windows.Forms.TextBox();
            this.portTextBox = new System.Windows.Forms.TextBox();
            this.btnSetNetwork = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // networkLabel
            // 
            this.networkLabel.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.networkLabel.Location = new System.Drawing.Point(20, 35);
            this.networkLabel.Name = "networkLabel";
            this.networkLabel.Size = new System.Drawing.Size(210, 30);
            this.networkLabel.TabIndex = 0;
            this.networkLabel.Text = "Set Network and IP";
            // 
            // ipLabel
            // 
            this.ipLabel.Location = new System.Drawing.Point(20, 102);
            this.ipLabel.Name = "ipLabel";
            this.ipLabel.Size = new System.Drawing.Size(68, 24);
            this.ipLabel.TabIndex = 1;
            this.ipLabel.Text = "IP";
            // 
            // portLabel
            // 
            this.portLabel.Location = new System.Drawing.Point(20, 148);
            this.portLabel.Name = "portLabel";
            this.portLabel.Size = new System.Drawing.Size(68, 24);
            this.portLabel.TabIndex = 2;
            this.portLabel.Text = "Port";
            // 
            // ipTextBox
            // 
            this.ipTextBox.Location = new System.Drawing.Point(129, 101);
            this.ipTextBox.Name = "ipTextBox";
            this.ipTextBox.Size = new System.Drawing.Size(172, 27);
            this.ipTextBox.TabIndex = 3;
            this.ipTextBox.Text = "127.0.0.1";
            // 
            // portTextBox
            // 
            this.portTextBox.Location = new System.Drawing.Point(129, 148);
            this.portTextBox.Name = "portTextBox";
            this.portTextBox.Size = new System.Drawing.Size(172, 27);
            this.portTextBox.TabIndex = 4;
            this.portTextBox.Text = "6000";
            // 
            // btnSetNetwork
            // 
            this.btnSetNetwork.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnSetNetwork.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSetNetwork.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetNetwork.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSetNetwork.Location = new System.Drawing.Point(129, 204);
            this.btnSetNetwork.Name = "btnSetNetwork";
            this.btnSetNetwork.Size = new System.Drawing.Size(91, 34);
            this.btnSetNetwork.TabIndex = 5;
            this.btnSetNetwork.Text = "Set";
            this.btnSetNetwork.UseVisualStyleBackColor = false;
            this.btnSetNetwork.Click += new System.EventHandler(this.btnSetNetwork_Click);
            // 
            // NetworkDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(523, 289);
            this.Controls.Add(this.btnSetNetwork);
            this.Controls.Add(this.portTextBox);
            this.Controls.Add(this.ipTextBox);
            this.Controls.Add(this.portLabel);
            this.Controls.Add(this.ipLabel);
            this.Controls.Add(this.networkLabel);
            this.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "NetworkDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NetworkDialog";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label ipLabel;
        private System.Windows.Forms.TextBox ipTextBox;
        private System.Windows.Forms.TextBox portTextBox;
        private System.Windows.Forms.Button btnSetNetwork;

        private System.Windows.Forms.Label networkLabel;
        private System.Windows.Forms.Label portLabel;

        #endregion
    }
}