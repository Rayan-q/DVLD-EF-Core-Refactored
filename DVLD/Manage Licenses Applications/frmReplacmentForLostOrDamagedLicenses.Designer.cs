namespace DVLD.Manage_Licenses_Applications
{
    partial class frmLostDamReplace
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
            lbOLicenseID = new Label();
            pictureBox11 = new PictureBox();
            label12 = new Label();
            lbCreatedByUser = new Label();
            pictureBox5 = new PictureBox();
            label11 = new Label();
            lbShowLicense = new LinkLabel();
            lbLicenseHistory = new LinkLabel();
            btnIssue = new Button();
            btnClose = new Button();
            groupBox1 = new GroupBox();
            btnSearchForLicense = new Button();
            txtLicenseID = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lbRLicenseID = new Label();
            pictureBox8 = new PictureBox();
            label17 = new Label();
            lbAppFees = new Label();
            pictureBox4 = new PictureBox();
            label9 = new Label();
            lbApplicationDate = new Label();
            pictureBox2 = new PictureBox();
            label5 = new Label();
            lbRLApplicationID = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            crtLicenseInfo1 = new DVLD.Manage_LDLApplications.crtLicenseInfo();
            label3 = new Label();
            rdLost = new RadioButton();
            rdDamaged = new RadioButton();
            gbIssueReason = new GroupBox();
            lbCurrentAction = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gbIssueReason.SuspendLayout();
            SuspendLayout();
            // 
            // lbOLicenseID
            // 
            lbOLicenseID.AutoSize = true;
            lbOLicenseID.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbOLicenseID.Location = new Point(633, 84);
            lbOLicenseID.Name = "lbOLicenseID";
            lbOLicenseID.Size = new Size(41, 16);
            lbOLicenseID.TabIndex = 33;
            lbOLicenseID.Text = "[???]";
            // 
            // pictureBox11
            // 
            pictureBox11.Image = Properties.Resources.Number_32;
            pictureBox11.Location = new Point(577, 74);
            pictureBox11.Margin = new Padding(3, 4, 3, 4);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(35, 40);
            pictureBox11.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox11.TabIndex = 32;
            pictureBox11.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(408, 81);
            label12.Name = "label12";
            label12.Size = new Size(112, 16);
            label12.TabIndex = 31;
            label12.Text = "Old License ID:";
            // 
            // lbCreatedByUser
            // 
            lbCreatedByUser.AutoSize = true;
            lbCreatedByUser.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbCreatedByUser.Location = new Point(633, 132);
            lbCreatedByUser.Name = "lbCreatedByUser";
            lbCreatedByUser.Size = new Size(41, 16);
            lbCreatedByUser.TabIndex = 24;
            lbCreatedByUser.Text = "[???]";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.User_32__2;
            pictureBox5.Location = new Point(577, 122);
            pictureBox5.Margin = new Padding(3, 4, 3, 4);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(35, 40);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 23;
            pictureBox5.TabStop = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(408, 130);
            label11.Name = "label11";
            label11.Size = new Size(88, 16);
            label11.TabIndex = 22;
            label11.Text = "Created By:";
            // 
            // lbShowLicense
            // 
            lbShowLicense.AutoSize = true;
            lbShowLicense.Enabled = false;
            lbShowLicense.Font = new Font("Microsoft Sans Serif", 10F);
            lbShowLicense.Location = new Point(744, 700);
            lbShowLicense.Name = "lbShowLicense";
            lbShowLicense.Size = new Size(217, 20);
            lbShowLicense.TabIndex = 95;
            lbShowLicense.TabStop = true;
            lbShowLicense.Text = "Show Replacement License";
            lbShowLicense.LinkClicked += lbShowLicense_LinkClicked;
            // 
            // lbLicenseHistory
            // 
            lbLicenseHistory.AutoSize = true;
            lbLicenseHistory.Font = new Font("Microsoft Sans Serif", 10F);
            lbLicenseHistory.Location = new Point(768, 649);
            lbLicenseHistory.Name = "lbLicenseHistory";
            lbLicenseHistory.Size = new Size(173, 20);
            lbLicenseHistory.TabIndex = 94;
            lbLicenseHistory.TabStop = true;
            lbLicenseHistory.Text = "Show License History";
            lbLicenseHistory.LinkClicked += lbLicenseHistory_LinkClicked;
            // 
            // btnIssue
            // 
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.Font = new Font("Microsoft Sans Serif", 10F);
            btnIssue.Image = Properties.Resources.Renew_Driving_License_321;
            btnIssue.ImageAlign = ContentAlignment.MiddleLeft;
            btnIssue.Location = new Point(872, 756);
            btnIssue.Margin = new Padding(3, 4, 3, 4);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(128, 51);
            btnIssue.TabIndex = 93;
            btnIssue.Text = "Issue";
            btnIssue.TextAlign = ContentAlignment.MiddleRight;
            btnIssue.UseVisualStyleBackColor = true;
            btnIssue.Click += btnRenew_Click;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Microsoft Sans Serif", 10F);
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(729, 755);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(117, 51);
            btnClose.TabIndex = 91;
            btnClose.Text = "Close";
            btnClose.TextAlign = ContentAlignment.MiddleRight;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSearchForLicense);
            groupBox1.Controls.Add(txtLicenseID);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 59);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(470, 91);
            groupBox1.TabIndex = 90;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filter";
            // 
            // btnSearchForLicense
            // 
            btnSearchForLicense.BackColor = SystemColors.ButtonFace;
            btnSearchForLicense.Image = Properties.Resources.License_Type_32;
            btnSearchForLicense.Location = new Point(383, 19);
            btnSearchForLicense.Margin = new Padding(3, 4, 3, 4);
            btnSearchForLicense.Name = "btnSearchForLicense";
            btnSearchForLicense.Size = new Size(64, 68);
            btnSearchForLicense.TabIndex = 2;
            btnSearchForLicense.UseVisualStyleBackColor = false;
            btnSearchForLicense.Click += btnSearchForLicense_Click;
            // 
            // txtLicenseID
            // 
            txtLicenseID.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLicenseID.Location = new Point(131, 34);
            txtLicenseID.Margin = new Padding(3, 4, 3, 4);
            txtLicenseID.Name = "txtLicenseID";
            txtLicenseID.Size = new Size(227, 30);
            txtLicenseID.TabIndex = 1;
            txtLicenseID.KeyPress += txtLicenseID_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 38);
            label1.Name = "label1";
            label1.Size = new Size(109, 23);
            label1.TabIndex = 0;
            label1.Text = "License ID:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lbOLicenseID);
            groupBox2.Controls.Add(pictureBox11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(lbCreatedByUser);
            groupBox2.Controls.Add(pictureBox5);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(lbRLicenseID);
            groupBox2.Controls.Add(pictureBox8);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(lbAppFees);
            groupBox2.Controls.Add(pictureBox4);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(lbApplicationDate);
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(lbRLApplicationID);
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(9, 622);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(714, 185);
            groupBox2.TabIndex = 92;
            groupBox2.TabStop = false;
            groupBox2.Text = "Application Info";
            // 
            // lbRLicenseID
            // 
            lbRLicenseID.AutoSize = true;
            lbRLicenseID.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbRLicenseID.Location = new Point(633, 36);
            lbRLicenseID.Name = "lbRLicenseID";
            lbRLicenseID.Size = new Size(41, 16);
            lbRLicenseID.TabIndex = 15;
            lbRLicenseID.Text = "[???]";
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.Number_32;
            pictureBox8.Location = new Point(577, 26);
            pictureBox8.Margin = new Padding(3, 4, 3, 4);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(35, 40);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 14;
            pictureBox8.TabStop = false;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(408, 34);
            label17.Name = "label17";
            label17.Size = new Size(153, 16);
            label17.TabIndex = 13;
            label17.Text = "Renewed License ID:";
            // 
            // lbAppFees
            // 
            lbAppFees.AutoSize = true;
            lbAppFees.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbAppFees.Location = new Point(229, 132);
            lbAppFees.Name = "lbAppFees";
            lbAppFees.Size = new Size(41, 16);
            lbAppFees.TabIndex = 12;
            lbAppFees.Text = "[???]";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.money_32;
            pictureBox4.Location = new Point(173, 122);
            pictureBox4.Margin = new Padding(3, 4, 3, 4);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(35, 40);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(24, 132);
            label9.Name = "label9";
            label9.Size = new Size(128, 16);
            label9.TabIndex = 10;
            label9.Text = "Application Fees:";
            // 
            // lbApplicationDate
            // 
            lbApplicationDate.AutoSize = true;
            lbApplicationDate.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbApplicationDate.Location = new Point(229, 84);
            lbApplicationDate.Name = "lbApplicationDate";
            lbApplicationDate.Size = new Size(41, 16);
            lbApplicationDate.TabIndex = 6;
            lbApplicationDate.Text = "[???]";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Calendar_32;
            pictureBox2.Location = new Point(173, 74);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 84);
            label5.Name = "label5";
            label5.Size = new Size(126, 16);
            label5.TabIndex = 4;
            label5.Text = "Application Date:";
            // 
            // lbRLApplicationID
            // 
            lbRLApplicationID.AutoSize = true;
            lbRLApplicationID.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbRLApplicationID.Location = new Point(229, 36);
            lbRLApplicationID.Name = "lbRLApplicationID";
            lbRLApplicationID.Size = new Size(41, 16);
            lbRLApplicationID.TabIndex = 3;
            lbRLApplicationID.Text = "[???]";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Number_32;
            pictureBox1.Location = new Point(173, 26);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 36);
            label2.Name = "label2";
            label2.Size = new Size(142, 16);
            label2.TabIndex = 1;
            label2.Text = "R.D. Application ID:";
            // 
            // crtLicenseInfo1
            // 
            crtLicenseInfo1.Location = new Point(9, 170);
            crtLicenseInfo1.Margin = new Padding(3, 5, 3, 5);
            crtLicenseInfo1.Name = "crtLicenseInfo1";
            crtLicenseInfo1.Size = new Size(952, 459);
            crtLicenseInfo1.TabIndex = 89;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(18, 29);
            label3.Name = "label3";
            label3.Size = new Size(120, 19);
            label3.TabIndex = 96;
            label3.Text = "Issue Reason:";
            // 
            // rdLost
            // 
            rdLost.AutoSize = true;
            rdLost.Checked = true;
            rdLost.Font = new Font("Arial", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdLost.Location = new Point(190, 30);
            rdLost.Margin = new Padding(3, 4, 3, 4);
            rdLost.Name = "rdLost";
            rdLost.Size = new Size(53, 20);
            rdLost.TabIndex = 97;
            rdLost.TabStop = true;
            rdLost.Text = "Lost";
            rdLost.UseVisualStyleBackColor = true;
            rdLost.CheckedChanged += rdLost_CheckedChanged;
            // 
            // rdDamaged
            // 
            rdDamaged.AutoSize = true;
            rdDamaged.Font = new Font("Arial", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdDamaged.Location = new Point(274, 30);
            rdDamaged.Margin = new Padding(3, 4, 3, 4);
            rdDamaged.Name = "rdDamaged";
            rdDamaged.Size = new Size(83, 20);
            rdDamaged.TabIndex = 98;
            rdDamaged.Text = "Damaged";
            rdDamaged.UseVisualStyleBackColor = true;
            rdDamaged.CheckedChanged += rdDamaged_CheckedChanged;
            // 
            // gbIssueReason
            // 
            gbIssueReason.Controls.Add(rdDamaged);
            gbIssueReason.Controls.Add(label3);
            gbIssueReason.Controls.Add(rdLost);
            gbIssueReason.Location = new Point(554, 66);
            gbIssueReason.Margin = new Padding(3, 4, 3, 4);
            gbIssueReason.Name = "gbIssueReason";
            gbIssueReason.Padding = new Padding(3, 4, 3, 4);
            gbIssueReason.Size = new Size(394, 70);
            gbIssueReason.TabIndex = 99;
            gbIssueReason.TabStop = false;
            // 
            // lbCurrentAction
            // 
            lbCurrentAction.AutoSize = true;
            lbCurrentAction.Font = new Font("Arial", 19.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbCurrentAction.ForeColor = Color.FromArgb(192, 0, 0);
            lbCurrentAction.Location = new Point(109, 9);
            lbCurrentAction.Name = "lbCurrentAction";
            lbCurrentAction.Size = new Size(692, 38);
            lbCurrentAction.TabIndex = 100;
            lbCurrentAction.Text = "Replacement For Lost Or Damaged License";
            // 
            // frmLostDamReplace
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 816);
            Controls.Add(groupBox2);
            Controls.Add(lbCurrentAction);
            Controls.Add(gbIssueReason);
            Controls.Add(lbShowLicense);
            Controls.Add(lbLicenseHistory);
            Controls.Add(btnIssue);
            Controls.Add(btnClose);
            Controls.Add(crtLicenseInfo1);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmLostDamReplace";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Replacement Application";
            Load += frmLostDamReplace_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gbIssueReason.ResumeLayout(false);
            gbIssueReason.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbOLicenseID;
        private System.Windows.Forms.PictureBox pictureBox11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbCreatedByUser;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.LinkLabel lbShowLicense;
        private System.Windows.Forms.LinkLabel lbLicenseHistory;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button btnClose;
        private Manage_LDLApplications.crtLicenseInfo crtLicenseInfo1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSearchForLicense;
        private System.Windows.Forms.TextBox txtLicenseID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lbRLicenseID;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lbAppFees;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbApplicationDate;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbRLApplicationID;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rdLost;
        private System.Windows.Forms.RadioButton rdDamaged;
        private System.Windows.Forms.GroupBox gbIssueReason;
        private System.Windows.Forms.Label lbCurrentAction;
    }
}