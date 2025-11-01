using System.ComponentModel;

namespace SecureServerChat
{
    partial class ProtocolDialog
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
            this.label1 = new System.Windows.Forms.Label();
            this.radioTCP = new System.Windows.Forms.RadioButton();
            this.radioUDP = new System.Windows.Forms.RadioButton();
            this.btnSetProtocole = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Protocol";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // radioTCP
            // 
            this.radioTCP.Location = new System.Drawing.Point(42, 74);
            this.radioTCP.Name = "radioTCP";
            this.radioTCP.Size = new System.Drawing.Size(126, 25);
            this.radioTCP.TabIndex = 1;
            this.radioTCP.TabStop = true;
            this.radioTCP.Text = "TCP";
            this.radioTCP.UseVisualStyleBackColor = true;
            // 
            // radioUDP
            // 
            this.radioUDP.Location = new System.Drawing.Point(42, 123);
            this.radioUDP.Name = "radioUDP";
            this.radioUDP.Size = new System.Drawing.Size(126, 25);
            this.radioUDP.TabIndex = 2;
            this.radioUDP.TabStop = true;
            this.radioUDP.Text = "UDP";
            this.radioUDP.UseVisualStyleBackColor = true;
            // 
            // btnSetProtocole
            // 
            this.btnSetProtocole.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnSetProtocole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSetProtocole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetProtocole.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSetProtocole.Location = new System.Drawing.Point(42, 174);
            this.btnSetProtocole.Name = "btnSetProtocole";
            this.btnSetProtocole.Size = new System.Drawing.Size(69, 34);
            this.btnSetProtocole.TabIndex = 3;
            this.btnSetProtocole.Text = "Set";
            this.btnSetProtocole.UseVisualStyleBackColor = false;
            this.btnSetProtocole.Click += new System.EventHandler(this.btnSetProtocole_Click);
            // 
            // ProtocolDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(457, 266);
            this.Controls.Add(this.btnSetProtocole);
            this.Controls.Add(this.radioUDP);
            this.Controls.Add(this.radioTCP);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Location = new System.Drawing.Point(15, 15);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ProtocolDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.RadioButton radioTCP;
        private System.Windows.Forms.RadioButton radioUDP;
        private System.Windows.Forms.Button btnSetProtocole;

        private System.Windows.Forms.Label label1;

        #endregion
    }
}