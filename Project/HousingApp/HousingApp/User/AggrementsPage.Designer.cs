namespace HousingApp.User
{
    partial class AggrementsPage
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
            this.lbAgreements = new System.Windows.Forms.ListBox();
            this.tbAgreementName = new System.Windows.Forms.TextBox();
            this.rtAgreementdis = new System.Windows.Forms.RichTextBox();
            this.btaddagreement = new System.Windows.Forms.Button();
            this.btYes = new System.Windows.Forms.Button();
            this.btNo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbAgreements
            // 
            this.lbAgreements.FormattingEnabled = true;
            this.lbAgreements.Location = new System.Drawing.Point(12, 12);
            this.lbAgreements.Name = "lbAgreements";
            this.lbAgreements.Size = new System.Drawing.Size(230, 420);
            this.lbAgreements.TabIndex = 0;
            this.lbAgreements.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // tbAgreementName
            // 
            this.tbAgreementName.Location = new System.Drawing.Point(621, 44);
            this.tbAgreementName.Name = "tbAgreementName";
            this.tbAgreementName.Size = new System.Drawing.Size(100, 20);
            this.tbAgreementName.TabIndex = 1;
            // 
            // rtAgreementdis
            // 
            this.rtAgreementdis.Location = new System.Drawing.Point(621, 87);
            this.rtAgreementdis.Name = "rtAgreementdis";
            this.rtAgreementdis.Size = new System.Drawing.Size(100, 96);
            this.rtAgreementdis.TabIndex = 2;
            this.rtAgreementdis.Text = "";
            // 
            // btaddagreement
            // 
            this.btaddagreement.Location = new System.Drawing.Point(633, 253);
            this.btaddagreement.Name = "btaddagreement";
            this.btaddagreement.Size = new System.Drawing.Size(75, 23);
            this.btaddagreement.TabIndex = 3;
            this.btaddagreement.Text = "button1";
            this.btaddagreement.UseVisualStyleBackColor = true;
            this.btaddagreement.Click += new System.EventHandler(this.btaddagreement_Click);
            // 
            // btYes
            // 
            this.btYes.Location = new System.Drawing.Point(292, 138);
            this.btYes.Name = "btYes";
            this.btYes.Size = new System.Drawing.Size(75, 23);
            this.btYes.TabIndex = 4;
            this.btYes.Text = "button1";
            this.btYes.UseVisualStyleBackColor = true;
            this.btYes.Click += new System.EventHandler(this.btYes_Click);
            // 
            // btNo
            // 
            this.btNo.Location = new System.Drawing.Point(305, 213);
            this.btNo.Name = "btNo";
            this.btNo.Size = new System.Drawing.Size(75, 23);
            this.btNo.TabIndex = 5;
            this.btNo.Text = "button2";
            this.btNo.UseVisualStyleBackColor = true;
            this.btNo.Click += new System.EventHandler(this.btNo_Click);
            // 
            // AggrementsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btNo);
            this.Controls.Add(this.btYes);
            this.Controls.Add(this.btaddagreement);
            this.Controls.Add(this.rtAgreementdis);
            this.Controls.Add(this.tbAgreementName);
            this.Controls.Add(this.lbAgreements);
            this.Name = "AggrementsPage";
            this.Text = "Aggrements";
            this.Load += new System.EventHandler(this.AggrementsPage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbAgreements;
        private System.Windows.Forms.TextBox tbAgreementName;
        private System.Windows.Forms.RichTextBox rtAgreementdis;
        private System.Windows.Forms.Button btaddagreement;
        private System.Windows.Forms.Button btYes;
        private System.Windows.Forms.Button btNo;
    }
}