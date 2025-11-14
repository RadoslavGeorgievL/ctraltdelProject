namespace HousingApp.Hleader
{
    partial class TasksCreationPage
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
            this.txtbJobName = new System.Windows.Forms.TextBox();
            this.rchtxtbJob = new System.Windows.Forms.RichTextBox();
            this.btnCreateTask = new System.Windows.Forms.Button();
            this.dtpDateEnd = new System.Windows.Forms.DateTimePicker();
            this.lstbJobs = new System.Windows.Forms.ListBox();
            this.lstbUsers = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAssignJob = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // txtbJobName
            // 
            this.txtbJobName.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.txtbJobName.Location = new System.Drawing.Point(136, 39);
            this.txtbJobName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtbJobName.Name = "txtbJobName";
            this.txtbJobName.Size = new System.Drawing.Size(194, 24);
            this.txtbJobName.TabIndex = 0;
            // 
            // rchtxtbJob
            // 
            this.rchtxtbJob.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.rchtxtbJob.Location = new System.Drawing.Point(136, 86);
            this.rchtxtbJob.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rchtxtbJob.Name = "rchtxtbJob";
            this.rchtxtbJob.Size = new System.Drawing.Size(194, 130);
            this.rchtxtbJob.TabIndex = 1;
            this.rchtxtbJob.Text = "";
            // 
            // btnCreateTask
            // 
            this.btnCreateTask.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnCreateTask.Location = new System.Drawing.Point(157, 322);
            this.btnCreateTask.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCreateTask.Name = "btnCreateTask";
            this.btnCreateTask.Size = new System.Drawing.Size(155, 51);
            this.btnCreateTask.TabIndex = 3;
            this.btnCreateTask.Text = "Create a task";
            this.btnCreateTask.UseVisualStyleBackColor = true;
            this.btnCreateTask.Click += new System.EventHandler(this.btnCreateTask_Click);
            // 
            // dtpDateEnd
            // 
            this.dtpDateEnd.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.dtpDateEnd.Location = new System.Drawing.Point(136, 271);
            this.dtpDateEnd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpDateEnd.Name = "dtpDateEnd";
            this.dtpDateEnd.Size = new System.Drawing.Size(197, 24);
            this.dtpDateEnd.TabIndex = 5;
            // 
            // lstbJobs
            // 
            this.lstbJobs.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.lstbJobs.FormattingEnabled = true;
            this.lstbJobs.ItemHeight = 17;
            this.lstbJobs.Location = new System.Drawing.Point(421, 10);
            this.lstbJobs.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lstbJobs.Name = "lstbJobs";
            this.lstbJobs.Size = new System.Drawing.Size(290, 344);
            this.lstbJobs.TabIndex = 6;
            this.lstbJobs.SelectedIndexChanged += new System.EventHandler(this.lstbJobs_SelectedIndexChanged);
            // 
            // lstbUsers
            // 
            this.lstbUsers.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.lstbUsers.FormattingEnabled = true;
            this.lstbUsers.ItemHeight = 17;
            this.lstbUsers.Location = new System.Drawing.Point(751, 10);
            this.lstbUsers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lstbUsers.Name = "lstbUsers";
            this.lstbUsers.Size = new System.Drawing.Size(218, 344);
            this.lstbUsers.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(79, 39);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "Title:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(31, 86);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 19);
            this.label2.TabIndex = 9;
            this.label2.Text = "Description:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(49, 271);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 19);
            this.label5.TabIndex = 12;
            this.label5.Text = "Deadline:";
            // 
            // btnAssignJob
            // 
            this.btnAssignJob.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnAssignJob.Location = new System.Drawing.Point(670, 374);
            this.btnAssignJob.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAssignJob.Name = "btnAssignJob";
            this.btnAssignJob.Size = new System.Drawing.Size(115, 49);
            this.btnAssignJob.TabIndex = 13;
            this.btnAssignJob.Text = "Assign User";
            this.btnAssignJob.UseVisualStyleBackColor = true;
            this.btnAssignJob.Click += new System.EventHandler(this.btnAssignJob_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::HousingApp.Properties.Resources._93634;
            this.pictureBox5.Location = new System.Drawing.Point(0, 374);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(100, 61);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 15;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // TasksCreationPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1006, 429);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.btnAssignJob);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstbUsers);
            this.Controls.Add(this.lstbJobs);
            this.Controls.Add(this.dtpDateEnd);
            this.Controls.Add(this.btnCreateTask);
            this.Controls.Add(this.rchtxtbJob);
            this.Controls.Add(this.txtbJobName);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "TasksCreationPage";
            this.Text = "TasksCreationPage";
            this.Load += new System.EventHandler(this.TasksCreationPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtbJobName;
        private System.Windows.Forms.RichTextBox rchtxtbJob;
        private System.Windows.Forms.Button btnCreateTask;
        private System.Windows.Forms.DateTimePicker dtpDateEnd;
        private System.Windows.Forms.ListBox lstbJobs;
        private System.Windows.Forms.ListBox lstbUsers;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAssignJob;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}