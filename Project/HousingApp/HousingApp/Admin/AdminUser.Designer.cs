namespace HousingApp
{
    partial class AdminUser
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
            this.lb_persons = new System.Windows.Forms.ListBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.AddPerson = new System.Windows.Forms.TabPage();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cb_Person_role = new System.Windows.Forms.ComboBox();
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btnDeletePerson = new System.Windows.Forms.Button();
            this.btnEditPerson = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.AddPerson.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_persons
            // 
            this.lb_persons.Font = new System.Drawing.Font("Bahnschrift Condensed", 10.2F);
            this.lb_persons.FormattingEnabled = true;
            this.lb_persons.ItemHeight = 21;
            this.lb_persons.Location = new System.Drawing.Point(624, -5);
            this.lb_persons.Margin = new System.Windows.Forms.Padding(4);
            this.lb_persons.Name = "lb_persons";
            this.lb_persons.Size = new System.Drawing.Size(436, 487);
            this.lb_persons.TabIndex = 0;
            this.lb_persons.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.AddPerson);
            this.tabControl1.Location = new System.Drawing.Point(3, -5);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(613, 557);
            this.tabControl1.TabIndex = 1;
            // 
            // AddPerson
            // 
            this.AddPerson.BackColor = System.Drawing.Color.SteelBlue;
            this.AddPerson.Controls.Add(this.pictureBox1);
            this.AddPerson.Controls.Add(this.cb_Person_role);
            this.AddPerson.Controls.Add(this.btnAddPerson);
            this.AddPerson.Controls.Add(this.label6);
            this.AddPerson.Controls.Add(this.label5);
            this.AddPerson.Controls.Add(this.label4);
            this.AddPerson.Controls.Add(this.label3);
            this.AddPerson.Controls.Add(this.label2);
            this.AddPerson.Controls.Add(this.textBox6);
            this.AddPerson.Controls.Add(this.textBox5);
            this.AddPerson.Controls.Add(this.textBox3);
            this.AddPerson.Controls.Add(this.textBox2);
            this.AddPerson.Location = new System.Drawing.Point(4, 25);
            this.AddPerson.Margin = new System.Windows.Forms.Padding(4);
            this.AddPerson.Name = "AddPerson";
            this.AddPerson.Padding = new System.Windows.Forms.Padding(4);
            this.AddPerson.Size = new System.Drawing.Size(605, 528);
            this.AddPerson.TabIndex = 0;
            this.AddPerson.Text = "Add Person";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HousingApp.Properties.Resources._93634;
            this.pictureBox1.Location = new System.Drawing.Point(19, 446);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(99, 73);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // cb_Person_role
            // 
            this.cb_Person_role.FormattingEnabled = true;
            this.cb_Person_role.Items.AddRange(new object[] {
            "admin",
            "user",
            "Hleader"});
            this.cb_Person_role.Location = new System.Drawing.Point(240, 194);
            this.cb_Person_role.Margin = new System.Windows.Forms.Padding(4);
            this.cb_Person_role.Name = "cb_Person_role";
            this.cb_Person_role.Size = new System.Drawing.Size(160, 24);
            this.cb_Person_role.TabIndex = 16;
            this.cb_Person_role.SelectedIndexChanged += new System.EventHandler(this.cb_Person_role_SelectedIndexChanged);
            // 
            // btnAddPerson
            // 
            this.btnAddPerson.Font = new System.Drawing.Font("Bahnschrift Condensed", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddPerson.Location = new System.Drawing.Point(240, 423);
            this.btnAddPerson.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.Size = new System.Drawing.Size(163, 62);
            this.btnAddPerson.TabIndex = 15;
            this.btnAddPerson.Text = "Add a person";
            this.btnAddPerson.UseVisualStyleBackColor = true;
            this.btnAddPerson.Click += new System.EventHandler(this.button1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Bahnschrift Condensed", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(115, 296);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 34);
            this.label6.TabIndex = 13;
            this.label6.Text = "Age";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bahnschrift Condensed", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(112, 242);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 34);
            this.label5.TabIndex = 12;
            this.label5.Text = "Room";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bahnschrift Condensed", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(115, 184);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 34);
            this.label4.TabIndex = 11;
            this.label4.Text = "Role";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bahnschrift Condensed", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(115, 129);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 34);
            this.label3.TabIndex = 10;
            this.label3.Text = "Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bahnschrift Condensed", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(115, 75);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 34);
            this.label2.TabIndex = 9;
            this.label2.Text = "Name";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(240, 308);
            this.textBox6.Margin = new System.Windows.Forms.Padding(4);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(132, 22);
            this.textBox6.TabIndex = 6;
            this.textBox6.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(240, 254);
            this.textBox5.Margin = new System.Windows.Forms.Padding(4);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(132, 22);
            this.textBox5.TabIndex = 5;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(240, 140);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(132, 22);
            this.textBox3.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(240, 87);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(132, 22);
            this.textBox2.TabIndex = 2;
            // 
            // btnDeletePerson
            // 
            this.btnDeletePerson.Font = new System.Drawing.Font("Bahnschrift Condensed", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnDeletePerson.Location = new System.Drawing.Point(624, 503);
            this.btnDeletePerson.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeletePerson.Name = "btnDeletePerson";
            this.btnDeletePerson.Size = new System.Drawing.Size(165, 36);
            this.btnDeletePerson.TabIndex = 17;
            this.btnDeletePerson.Text = "Delete a person";
            this.btnDeletePerson.UseVisualStyleBackColor = true;
            this.btnDeletePerson.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnEditPerson
            // 
            this.btnEditPerson.Font = new System.Drawing.Font("Bahnschrift Condensed", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEditPerson.Location = new System.Drawing.Point(895, 505);
            this.btnEditPerson.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditPerson.Name = "btnEditPerson";
            this.btnEditPerson.Size = new System.Drawing.Size(165, 36);
            this.btnEditPerson.TabIndex = 18;
            this.btnEditPerson.Text = "Edit person\'s info";
            this.btnEditPerson.UseVisualStyleBackColor = true;
            this.btnEditPerson.Click += new System.EventHandler(this.button3_Click);
            // 
            // AdminUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btnEditPerson);
            this.Controls.Add(this.btnDeletePerson);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lb_persons);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AdminUser";
            this.Text = "AdminUser";
            this.Load += new System.EventHandler(this.AdminUser_Load);
            this.tabControl1.ResumeLayout(false);
            this.AddPerson.ResumeLayout(false);
            this.AddPerson.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lb_persons;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage AddPerson;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.ComboBox cb_Person_role;
        private System.Windows.Forms.Button btnDeletePerson;
        private System.Windows.Forms.Button btnEditPerson;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}