namespace HousingApp
{
    partial class AgreeementsUser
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
            this.btnAgree = new System.Windows.Forms.Button();
            this.btnDisagree = new System.Windows.Forms.Button();
            this.btnCreateAgreement = new System.Windows.Forms.Button();
            this.rtAgreementdis = new System.Windows.Forms.RichTextBox();
            this.tbAgreementName = new System.Windows.Forms.TextBox();
            this.lbAgreements = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAgree
            // 
            this.btnAgree.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnAgree.Location = new System.Drawing.Point(428, 122);
            this.btnAgree.Margin = new System.Windows.Forms.Padding(2);
            this.btnAgree.Name = "btnAgree";
            this.btnAgree.Size = new System.Drawing.Size(103, 37);
            this.btnAgree.TabIndex = 0;
            this.btnAgree.Text = "Agree";
            this.btnAgree.UseVisualStyleBackColor = true;
            this.btnAgree.Click += new System.EventHandler(this.btnAgree_Click);
            // 
            // btnDisagree
            // 
            this.btnDisagree.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnDisagree.Location = new System.Drawing.Point(428, 199);
            this.btnDisagree.Margin = new System.Windows.Forms.Padding(2);
            this.btnDisagree.Name = "btnDisagree";
            this.btnDisagree.Size = new System.Drawing.Size(103, 40);
            this.btnDisagree.TabIndex = 1;
            this.btnDisagree.Text = "Disagree";
            this.btnDisagree.UseVisualStyleBackColor = true;
            this.btnDisagree.Click += new System.EventHandler(this.btnDisagree_Click);
            // 
            // btnCreateAgreement
            // 
            this.btnCreateAgreement.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnCreateAgreement.Location = new System.Drawing.Point(587, 262);
            this.btnCreateAgreement.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateAgreement.Name = "btnCreateAgreement";
            this.btnCreateAgreement.Size = new System.Drawing.Size(158, 62);
            this.btnCreateAgreement.TabIndex = 2;
            this.btnCreateAgreement.Text = "Create an Agreement";
            this.btnCreateAgreement.UseVisualStyleBackColor = true;
            this.btnCreateAgreement.Click += new System.EventHandler(this.btnCreateAgreement_Click);
            // 
            // rtAgreementdis
            // 
            this.rtAgreementdis.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.rtAgreementdis.Location = new System.Drawing.Point(576, 85);
            this.rtAgreementdis.Margin = new System.Windows.Forms.Padding(2);
            this.rtAgreementdis.Name = "rtAgreementdis";
            this.rtAgreementdis.Size = new System.Drawing.Size(169, 154);
            this.rtAgreementdis.TabIndex = 3;
            this.rtAgreementdis.Text = "";
            // 
            // tbAgreementName
            // 
            this.tbAgreementName.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.tbAgreementName.Location = new System.Drawing.Point(576, 33);
            this.tbAgreementName.Margin = new System.Windows.Forms.Padding(2);
            this.tbAgreementName.Name = "tbAgreementName";
            this.tbAgreementName.Size = new System.Drawing.Size(169, 24);
            this.tbAgreementName.TabIndex = 4;
            // 
            // lbAgreements
            // 
            this.lbAgreements.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.lbAgreements.FormattingEnabled = true;
            this.lbAgreements.ItemHeight = 17;
            this.lbAgreements.Location = new System.Drawing.Point(22, 34);
            this.lbAgreements.Margin = new System.Windows.Forms.Padding(2);
            this.lbAgreements.Name = "lbAgreements";
            this.lbAgreements.Size = new System.Drawing.Size(310, 276);
            this.lbAgreements.TabIndex = 5;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HousingApp.Properties.Resources._93634;
            this.pictureBox1.Location = new System.Drawing.Point(11, 324);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(74, 31);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(768, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 19);
            this.label1.TabIndex = 20;
            this.label1.Text = "Title";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(768, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 19);
            this.label2.TabIndex = 21;
            this.label2.Text = "Descfription";
            // 
            // AgreeementsUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(888, 366);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbAgreements);
            this.Controls.Add(this.tbAgreementName);
            this.Controls.Add(this.rtAgreementdis);
            this.Controls.Add(this.btnCreateAgreement);
            this.Controls.Add(this.btnDisagree);
            this.Controls.Add(this.btnAgree);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AgreeementsUser";
            this.Text = "AgreeementsUser";
            this.Load += new System.EventHandler(this.AgreeementsUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAgree;
        private System.Windows.Forms.Button btnDisagree;
        private System.Windows.Forms.Button btnCreateAgreement;
        private System.Windows.Forms.RichTextBox rtAgreementdis;
        private System.Windows.Forms.TextBox tbAgreementName;
        private System.Windows.Forms.ListBox lbAgreements;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}