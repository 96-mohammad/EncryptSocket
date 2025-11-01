using System.ComponentModel;

namespace SecureServerChat
{
    partial class EncryptionDialog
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
            this.encHeader = new System.Windows.Forms.Label();
            this.radioOn = new System.Windows.Forms.RadioButton();
            this.radioOff = new System.Windows.Forms.RadioButton();
            this.panelAlgo = new System.Windows.Forms.Panel();
            this.radioSSL = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.radioRSA = new System.Windows.Forms.RadioButton();
            this.radio3DES = new System.Windows.Forms.RadioButton();
            this.radioDES = new System.Windows.Forms.RadioButton();
            this.radioAES = new System.Windows.Forms.RadioButton();
            this.radioCTR = new System.Windows.Forms.RadioButton();
            this.radioCBC = new System.Windows.Forms.RadioButton();
            this.radioECB = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.panelMode = new System.Windows.Forms.Panel();
            this.btnSetEncryption = new System.Windows.Forms.Button();
            this.panelAlgo.SuspendLayout();
            this.panelMode.SuspendLayout();
            this.SuspendLayout();
            // 
            // encHeader
            // 
            this.encHeader.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.encHeader.Location = new System.Drawing.Point(28, 44);
            this.encHeader.Name = "encHeader";
            this.encHeader.Size = new System.Drawing.Size(268, 33);
            this.encHeader.TabIndex = 0;
            this.encHeader.Text = "Select Encrption Method";
            // 
            // radioOn
            // 
            this.radioOn.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioOn.Location = new System.Drawing.Point(674, 44);
            this.radioOn.Name = "radioOn";
            this.radioOn.Size = new System.Drawing.Size(60, 24);
            this.radioOn.TabIndex = 2;
            this.radioOn.TabStop = true;
            this.radioOn.Text = "ON";
            this.radioOn.UseVisualStyleBackColor = true;
            // 
            // radioOff
            // 
            this.radioOff.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioOff.Location = new System.Drawing.Point(604, 44);
            this.radioOff.Name = "radioOff";
            this.radioOff.Size = new System.Drawing.Size(64, 24);
            this.radioOff.TabIndex = 1;
            this.radioOff.TabStop = true;
            this.radioOff.Text = "OFF";
            this.radioOff.UseVisualStyleBackColor = true;
            // 
            // panelAlgo
            // 
            this.panelAlgo.Controls.Add(this.radioSSL);
            this.panelAlgo.Controls.Add(this.label1);
            this.panelAlgo.Controls.Add(this.radioRSA);
            this.panelAlgo.Controls.Add(this.radio3DES);
            this.panelAlgo.Controls.Add(this.radioDES);
            this.panelAlgo.Controls.Add(this.radioAES);
            this.panelAlgo.Location = new System.Drawing.Point(28, 121);
            this.panelAlgo.Name = "panelAlgo";
            this.panelAlgo.Size = new System.Drawing.Size(302, 265);
            this.panelAlgo.TabIndex = 3;
            // 
            // radioSSL
            // 
            this.radioSSL.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioSSL.Location = new System.Drawing.Point(142, 71);
            this.radioSSL.Name = "radioSSL";
            this.radioSSL.Size = new System.Drawing.Size(60, 24);
            this.radioSSL.TabIndex = 9;
            this.radioSSL.TabStop = true;
            this.radioSSL.Text = "SSL";
            this.radioSSL.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Algorithm";
            // 
            // radioRSA
            // 
            this.radioRSA.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioRSA.Location = new System.Drawing.Point(24, 212);
            this.radioRSA.Name = "radioRSA";
            this.radioRSA.Size = new System.Drawing.Size(60, 24);
            this.radioRSA.TabIndex = 7;
            this.radioRSA.TabStop = true;
            this.radioRSA.Text = "RSA";
            this.radioRSA.UseVisualStyleBackColor = true;
            // 
            // radio3DES
            // 
            this.radio3DES.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radio3DES.Location = new System.Drawing.Point(24, 165);
            this.radio3DES.Name = "radio3DES";
            this.radio3DES.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.radio3DES.Size = new System.Drawing.Size(73, 24);
            this.radio3DES.TabIndex = 6;
            this.radio3DES.TabStop = true;
            this.radio3DES.Text = "3DES";
            this.radio3DES.UseVisualStyleBackColor = true;
            // 
            // radioDES
            // 
            this.radioDES.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioDES.Location = new System.Drawing.Point(24, 118);
            this.radioDES.Name = "radioDES";
            this.radioDES.Size = new System.Drawing.Size(60, 24);
            this.radioDES.TabIndex = 5;
            this.radioDES.TabStop = true;
            this.radioDES.Text = "DES";
            this.radioDES.UseVisualStyleBackColor = true;
            // 
            // radioAES
            // 
            this.radioAES.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioAES.Location = new System.Drawing.Point(24, 71);
            this.radioAES.Name = "radioAES";
            this.radioAES.Size = new System.Drawing.Size(60, 24);
            this.radioAES.TabIndex = 4;
            this.radioAES.TabStop = true;
            this.radioAES.Text = "AES";
            this.radioAES.UseVisualStyleBackColor = true;
            // 
            // radioCTR
            // 
            this.radioCTR.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioCTR.Location = new System.Drawing.Point(22, 165);
            this.radioCTR.Name = "radioCTR";
            this.radioCTR.Size = new System.Drawing.Size(60, 24);
            this.radioCTR.TabIndex = 12;
            this.radioCTR.TabStop = true;
            this.radioCTR.Text = "CTR";
            this.radioCTR.UseVisualStyleBackColor = true;
            // 
            // radioCBC
            // 
            this.radioCBC.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioCBC.Location = new System.Drawing.Point(22, 118);
            this.radioCBC.Name = "radioCBC";
            this.radioCBC.Size = new System.Drawing.Size(60, 24);
            this.radioCBC.TabIndex = 11;
            this.radioCBC.TabStop = true;
            this.radioCBC.Text = "CBC";
            this.radioCBC.UseVisualStyleBackColor = true;
            // 
            // radioECB
            // 
            this.radioECB.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioECB.Location = new System.Drawing.Point(22, 71);
            this.radioECB.Name = "radioECB";
            this.radioECB.Size = new System.Drawing.Size(60, 24);
            this.radioECB.TabIndex = 10;
            this.radioECB.TabStop = true;
            this.radioECB.Text = "ECB";
            this.radioECB.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "Mode";
            // 
            // panelMode
            // 
            this.panelMode.Controls.Add(this.label2);
            this.panelMode.Controls.Add(this.radioCTR);
            this.panelMode.Controls.Add(this.radioECB);
            this.panelMode.Controls.Add(this.radioCBC);
            this.panelMode.Location = new System.Drawing.Point(396, 121);
            this.panelMode.Name = "panelMode";
            this.panelMode.Size = new System.Drawing.Size(255, 213);
            this.panelMode.TabIndex = 13;
            // 
            // btnSetEncryption
            // 
            this.btnSetEncryption.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnSetEncryption.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSetEncryption.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetEncryption.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetEncryption.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSetEncryption.Location = new System.Drawing.Point(582, 352);
            this.btnSetEncryption.Name = "btnSetEncryption";
            this.btnSetEncryption.Size = new System.Drawing.Size(69, 34);
            this.btnSetEncryption.TabIndex = 14;
            this.btnSetEncryption.Text = "Set";
            this.btnSetEncryption.UseVisualStyleBackColor = false;
            this.btnSetEncryption.Click += new System.EventHandler(this.btnSetEncryption_Click);
            // 
            // EncryptionDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 420);
            this.Controls.Add(this.btnSetEncryption);
            this.Controls.Add(this.panelMode);
            this.Controls.Add(this.panelAlgo);
            this.Controls.Add(this.radioOff);
            this.Controls.Add(this.radioOn);
            this.Controls.Add(this.encHeader);
            this.Name = "EncryptionDialog";
            this.Text = "EncryptionDialog";
            this.panelAlgo.ResumeLayout(false);
            this.panelMode.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.RadioButton radioSSL;

        private System.Windows.Forms.Button btnSetEncryption;

        private System.Windows.Forms.Panel panelMode;

        private System.Windows.Forms.RadioButton radioRSA;

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioECB;
        private System.Windows.Forms.RadioButton radioCBC;
        private System.Windows.Forms.RadioButton radioCTR;

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.RadioButton radioAES;
        private System.Windows.Forms.RadioButton radioDES;
        private System.Windows.Forms.RadioButton radio3DES;

        private System.Windows.Forms.RadioButton radioOff;
        private System.Windows.Forms.Panel panelAlgo;

        private System.Windows.Forms.RadioButton radioOn;

        private System.Windows.Forms.Label encHeader;

        #endregion
    }
}