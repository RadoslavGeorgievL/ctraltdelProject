namespace HousingApp.User
{
    partial class ComplaintPage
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
            this.dtpDateComplaint = new System.Windows.Forms.DateTimePicker();
            this.rchtxtDescription = new System.Windows.Forms.RichTextBox();
            this.txtComplaintTitle = new System.Windows.Forms.TextBox();
            this.btnSubmitComplaint = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpDateComplaint
            // 
            this.dtpDateComplaint.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.dtpDateComplaint.Location = new System.Drawing.Point(146, 288);
            this.dtpDateComplaint.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpDateComplaint.Name = "dtpDateComplaint";
            this.dtpDateComplaint.Size = new System.Drawing.Size(282, 24);
            this.dtpDateComplaint.TabIndex = 0;
            // 
            // rchtxtDescription
            // 
            this.rchtxtDescription.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.rchtxtDescription.Location = new System.Drawing.Point(146, 69);
            this.rchtxtDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rchtxtDescription.Name = "rchtxtDescription";
            this.rchtxtDescription.Size = new System.Drawing.Size(282, 200);
            this.rchtxtDescription.TabIndex = 3;
            this.rchtxtDescription.Text = "";
            // 
            // txtComplaintTitle
            // 
            this.txtComplaintTitle.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.txtComplaintTitle.Location = new System.Drawing.Point(146, 37);
            this.txtComplaintTitle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtComplaintTitle.Name = "txtComplaintTitle";
            this.txtComplaintTitle.Size = new System.Drawing.Size(127, 24);
            this.txtComplaintTitle.TabIndex = 4;
            // 
            // btnSubmitComplaint
            // 
            this.btnSubmitComplaint.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnSubmitComplaint.Location = new System.Drawing.Point(479, 288);
            this.btnSubmitComplaint.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSubmitComplaint.Name = "btnSubmitComplaint";
            this.btnSubmitComplaint.Size = new System.Drawing.Size(121, 78);
            this.btnSubmitComplaint.TabIndex = 5;
            this.btnSubmitComplaint.Text = "Submit";
            this.btnSubmitComplaint.UseVisualStyleBackColor = true;
            this.btnSubmitComplaint.Click += new System.EventHandler(this.btnSubmitComplaint_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(65, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 19);
            this.label1.TabIndex = 6;
            this.label1.Text = "Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(13, 69);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 19);
            this.label2.TabIndex = 7;
            this.label2.Text = "Description:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HousingApp.Properties.Resources._93634;
            this.pictureBox1.Location = new System.Drawing.Point(-3, 335);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(74, 31);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // ComplaintPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSubmitComplaint);
            this.Controls.Add(this.txtComplaintTitle);
            this.Controls.Add(this.rchtxtDescription);
            this.Controls.Add(this.dtpDateComplaint);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ComplaintPage";
            this.Text = "ComplaintPage";
            this.Load += new System.EventHandler(this.ComplaintPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDateComplaint;
        private System.Windows.Forms.RichTextBox rchtxtDescription;
        private System.Windows.Forms.TextBox txtComplaintTitle;
        private System.Windows.Forms.Button btnSubmitComplaint;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}