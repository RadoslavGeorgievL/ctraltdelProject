namespace HousingApp
{
    partial class AdminComp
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
            this.btnRemoveComplaint = new System.Windows.Forms.Button();
            this.lbComplaints = new System.Windows.Forms.ListBox();
            this.rchtxtComplaints = new System.Windows.Forms.RichTextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtTitleComplaint = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRemoveComplaint
            // 
            this.btnRemoveComplaint.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnRemoveComplaint.Location = new System.Drawing.Point(475, 322);
            this.btnRemoveComplaint.Name = "btnRemoveComplaint";
            this.btnRemoveComplaint.Size = new System.Drawing.Size(225, 48);
            this.btnRemoveComplaint.TabIndex = 0;
            this.btnRemoveComplaint.Text = "Remove Complaint";
            this.btnRemoveComplaint.UseVisualStyleBackColor = true;
            this.btnRemoveComplaint.Click += new System.EventHandler(this.btnRemoveComplaint_Click);
            // 
            // lbComplaints
            // 
            this.lbComplaints.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.lbComplaints.FormattingEnabled = true;
            this.lbComplaints.ItemHeight = 21;
            this.lbComplaints.Location = new System.Drawing.Point(475, 12);
            this.lbComplaints.Name = "lbComplaints";
            this.lbComplaints.Size = new System.Drawing.Size(393, 277);
            this.lbComplaints.TabIndex = 1;
            this.lbComplaints.SelectedIndexChanged += new System.EventHandler(this.lbComplaints_SelectedIndexChanged);
            // 
            // rchtxtComplaints
            // 
            this.rchtxtComplaints.Location = new System.Drawing.Point(147, 52);
            this.rchtxtComplaints.Name = "rchtxtComplaints";
            this.rchtxtComplaints.Size = new System.Drawing.Size(235, 291);
            this.rchtxtComplaints.TabIndex = 2;
            this.rchtxtComplaints.Text = "";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HousingApp.Properties.Resources._93634;
            this.pictureBox1.Location = new System.Drawing.Point(0, 412);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(125, 71);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtTitleComplaint
            // 
            this.txtTitleComplaint.Location = new System.Drawing.Point(147, 12);
            this.txtTitleComplaint.Name = "txtTitleComplaint";
            this.txtTitleComplaint.Size = new System.Drawing.Size(235, 22);
            this.txtTitleComplaint.TabIndex = 20;
            this.txtTitleComplaint.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AdminComp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(889, 481);
            this.Controls.Add(this.txtTitleComplaint);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.rchtxtComplaints);
            this.Controls.Add(this.lbComplaints);
            this.Controls.Add(this.btnRemoveComplaint);
            this.Name = "AdminComp";
            this.Text = "AdminComp";
            this.Load += new System.EventHandler(this.AdminComp_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRemoveComplaint;
        private System.Windows.Forms.ListBox lbComplaints;
        private System.Windows.Forms.RichTextBox rchtxtComplaints;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtTitleComplaint;
    }
}