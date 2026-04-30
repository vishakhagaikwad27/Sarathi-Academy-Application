
namespace Sarthi_Academy_Application.Forms
{
    partial class frm_Main_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Main_Form));
            this.pnl_Menu_Panel = new System.Windows.Forms.Panel();
            this.pb_Logo = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_LoggedInUser = new System.Windows.Forms.Label();
            this.btn_LogOut = new System.Windows.Forms.Button();
            this.btn_Expences = new System.Windows.Forms.Button();
            this.btn_Staff = new System.Windows.Forms.Button();
            this.btn_Reports = new System.Windows.Forms.Button();
            this.btn_Batch = new System.Windows.Forms.Button();
            this.btn_User_Mgt = new System.Windows.Forms.Button();
            this.btn_Courses = new System.Windows.Forms.Button();
            this.btn_Admission = new System.Windows.Forms.Button();
            this.btn_Enquiry = new System.Windows.Forms.Button();
            this.pnl_Head = new System.Windows.Forms.Panel();
            this.lbl_Header = new System.Windows.Forms.Label();
            pnl_Container = new System.Windows.Forms.Panel();
            this.pnl_Menu_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Logo)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnl_Head.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Menu_Panel
            // 
            this.pnl_Menu_Panel.BackColor = System.Drawing.Color.Teal;
            this.pnl_Menu_Panel.Controls.Add(this.pb_Logo);
            this.pnl_Menu_Panel.Controls.Add(this.panel1);
            this.pnl_Menu_Panel.Controls.Add(this.btn_LogOut);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Expences);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Staff);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Reports);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Batch);
            this.pnl_Menu_Panel.Controls.Add(this.btn_User_Mgt);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Courses);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Admission);
            this.pnl_Menu_Panel.Controls.Add(this.btn_Enquiry);
            this.pnl_Menu_Panel.Location = new System.Drawing.Point(0, 0);
            this.pnl_Menu_Panel.Name = "pnl_Menu_Panel";
            this.pnl_Menu_Panel.Size = new System.Drawing.Size(237, 693);
            this.pnl_Menu_Panel.TabIndex = 2;
            // 
            // pb_Logo
            // 
            this.pb_Logo.BackColor = System.Drawing.Color.LavenderBlush;
            this.pb_Logo.Image = ((System.Drawing.Image)(resources.GetObject("pb_Logo.Image")));
            this.pb_Logo.Location = new System.Drawing.Point(1, 0);
            this.pb_Logo.Margin = new System.Windows.Forms.Padding(2);
            this.pb_Logo.Name = "pb_Logo";
            this.pb_Logo.Size = new System.Drawing.Size(237, 123);
            this.pb_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_Logo.TabIndex = 15;
            this.pb_Logo.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Crimson;
            this.panel1.Controls.Add(this.lbl_LoggedInUser);
            this.panel1.Location = new System.Drawing.Point(67, 622);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(165, 65);
            this.panel1.TabIndex = 14;
            // 
            // lbl_LoggedInUser
            // 
            this.lbl_LoggedInUser.AutoSize = true;
            this.lbl_LoggedInUser.BackColor = System.Drawing.Color.Crimson;
            this.lbl_LoggedInUser.Font = new System.Drawing.Font("Century", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LoggedInUser.ForeColor = System.Drawing.Color.FloralWhite;
            this.lbl_LoggedInUser.Location = new System.Drawing.Point(13, 20);
            this.lbl_LoggedInUser.Name = "lbl_LoggedInUser";
            this.lbl_LoggedInUser.Size = new System.Drawing.Size(135, 27);
            this.lbl_LoggedInUser.TabIndex = 13;
            this.lbl_LoggedInUser.Text = "Login User";
            // 
            // btn_LogOut
            // 
            this.btn_LogOut.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_LogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_LogOut.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LogOut.ForeColor = System.Drawing.Color.Crimson;
            this.btn_LogOut.Image = ((System.Drawing.Image)(resources.GetObject("btn_LogOut.Image")));
            this.btn_LogOut.Location = new System.Drawing.Point(3, 621);
            this.btn_LogOut.Name = "btn_LogOut";
            this.btn_LogOut.Size = new System.Drawing.Size(71, 66);
            this.btn_LogOut.TabIndex = 9;
            this.btn_LogOut.UseVisualStyleBackColor = false;
            this.btn_LogOut.Click += new System.EventHandler(this.btn_LogOut_Click);
            // 
            // btn_Expences
            // 
            this.btn_Expences.BackColor = System.Drawing.Color.White;
            this.btn_Expences.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Expences.ForeColor = System.Drawing.Color.Black;
            this.btn_Expences.Location = new System.Drawing.Point(10, 432);
            this.btn_Expences.Name = "btn_Expences";
            this.btn_Expences.Size = new System.Drawing.Size(209, 42);
            this.btn_Expences.TabIndex = 6;
            this.btn_Expences.Text = "Expences";
            this.btn_Expences.UseVisualStyleBackColor = false;
            this.btn_Expences.Click += new System.EventHandler(this.btn_Expences_Click);
            // 
            // btn_Staff
            // 
            this.btn_Staff.BackColor = System.Drawing.Color.White;
            this.btn_Staff.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Staff.ForeColor = System.Drawing.Color.Black;
            this.btn_Staff.Location = new System.Drawing.Point(10, 374);
            this.btn_Staff.Name = "btn_Staff";
            this.btn_Staff.Size = new System.Drawing.Size(209, 42);
            this.btn_Staff.TabIndex = 5;
            this.btn_Staff.Text = "Staff";
            this.btn_Staff.UseVisualStyleBackColor = false;
            this.btn_Staff.Click += new System.EventHandler(this.btn_Staff_Click);
            // 
            // btn_Reports
            // 
            this.btn_Reports.BackColor = System.Drawing.Color.White;
            this.btn_Reports.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Reports.ForeColor = System.Drawing.Color.Black;
            this.btn_Reports.Location = new System.Drawing.Point(10, 562);
            this.btn_Reports.Name = "btn_Reports";
            this.btn_Reports.Size = new System.Drawing.Size(209, 45);
            this.btn_Reports.TabIndex = 8;
            this.btn_Reports.Text = "Reports";
            this.btn_Reports.UseVisualStyleBackColor = false;
            this.btn_Reports.Click += new System.EventHandler(this.btn_Reports_Click);
            // 
            // btn_Batch
            // 
            this.btn_Batch.BackColor = System.Drawing.Color.White;
            this.btn_Batch.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Batch.ForeColor = System.Drawing.Color.Black;
            this.btn_Batch.Location = new System.Drawing.Point(10, 314);
            this.btn_Batch.Name = "btn_Batch";
            this.btn_Batch.Size = new System.Drawing.Size(209, 42);
            this.btn_Batch.TabIndex = 4;
            this.btn_Batch.Text = "Batch";
            this.btn_Batch.UseVisualStyleBackColor = false;
            this.btn_Batch.Click += new System.EventHandler(this.btn_Batch_Click);
            // 
            // btn_User_Mgt
            // 
            this.btn_User_Mgt.BackColor = System.Drawing.Color.White;
            this.btn_User_Mgt.Font = new System.Drawing.Font("Mongolian Baiti", 16F);
            this.btn_User_Mgt.ForeColor = System.Drawing.Color.Black;
            this.btn_User_Mgt.Location = new System.Drawing.Point(12, 489);
            this.btn_User_Mgt.Name = "btn_User_Mgt";
            this.btn_User_Mgt.Size = new System.Drawing.Size(209, 60);
            this.btn_User_Mgt.TabIndex = 7;
            this.btn_User_Mgt.Text = "User\r\nManagement";
            this.btn_User_Mgt.UseVisualStyleBackColor = false;
            this.btn_User_Mgt.Click += new System.EventHandler(this.btn_User_Mgt_Click);
            // 
            // btn_Courses
            // 
            this.btn_Courses.BackColor = System.Drawing.Color.White;
            this.btn_Courses.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Courses.ForeColor = System.Drawing.Color.Black;
            this.btn_Courses.Location = new System.Drawing.Point(10, 255);
            this.btn_Courses.Name = "btn_Courses";
            this.btn_Courses.Size = new System.Drawing.Size(209, 42);
            this.btn_Courses.TabIndex = 3;
            this.btn_Courses.Text = "Courses";
            this.btn_Courses.UseVisualStyleBackColor = false;
            this.btn_Courses.Click += new System.EventHandler(this.btn_Courses_Click);
            // 
            // btn_Admission
            // 
            this.btn_Admission.BackColor = System.Drawing.Color.White;
            this.btn_Admission.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Admission.ForeColor = System.Drawing.Color.Black;
            this.btn_Admission.Location = new System.Drawing.Point(10, 198);
            this.btn_Admission.Name = "btn_Admission";
            this.btn_Admission.Size = new System.Drawing.Size(209, 42);
            this.btn_Admission.TabIndex = 2;
            this.btn_Admission.Text = "Admission";
            this.btn_Admission.UseVisualStyleBackColor = false;
            this.btn_Admission.Click += new System.EventHandler(this.btn_Admission_Click);
            // 
            // btn_Enquiry
            // 
            this.btn_Enquiry.BackColor = System.Drawing.Color.White;
            this.btn_Enquiry.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Enquiry.ForeColor = System.Drawing.Color.Black;
            this.btn_Enquiry.Location = new System.Drawing.Point(12, 140);
            this.btn_Enquiry.Name = "btn_Enquiry";
            this.btn_Enquiry.Size = new System.Drawing.Size(209, 42);
            this.btn_Enquiry.TabIndex = 1;
            this.btn_Enquiry.Text = "Enquiry";
            this.btn_Enquiry.UseVisualStyleBackColor = false;
            this.btn_Enquiry.Click += new System.EventHandler(this.btn_Enquiry_Click);
            // 
            // pnl_Head
            // 
            this.pnl_Head.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_Head.BackColor = System.Drawing.Color.Teal;
            this.pnl_Head.Controls.Add(this.lbl_Header);
            this.pnl_Head.Location = new System.Drawing.Point(238, 0);
            this.pnl_Head.Name = "pnl_Head";
            this.pnl_Head.Size = new System.Drawing.Size(992, 123);
            this.pnl_Head.TabIndex = 3;
            // 
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.BackColor = System.Drawing.Color.White;
            this.lbl_Header.Font = new System.Drawing.Font("Cambria", 42F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.lbl_Header.Location = new System.Drawing.Point(66, 36);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(866, 65);
            this.lbl_Header.TabIndex = 1;
            this.lbl_Header.Text = "THE SARATHI SCIENCE INSTITUTE";
            // 
            // pnl_Container
            // 
            pnl_Container.BackColor = System.Drawing.SystemColors.ControlLightLight;
            pnl_Container.Location = new System.Drawing.Point(238, 124);
            pnl_Container.Margin = new System.Windows.Forms.Padding(2);
            pnl_Container.Name = "pnl_Container";
            pnl_Container.Size = new System.Drawing.Size(992, 569);
            pnl_Container.TabIndex = 4;
            // 
            // frm_Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1230, 693);
            this.Controls.Add(pnl_Container);
            this.Controls.Add(this.pnl_Head);
            this.Controls.Add(this.pnl_Menu_Panel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sarathi APP - [Main_Form]";
            this.Load += new System.EventHandler(this.frm_Main_Form_Load);
            this.pnl_Menu_Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pb_Logo)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnl_Head.ResumeLayout(false);
            this.pnl_Head.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Menu_Panel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_LogOut;
        private System.Windows.Forms.Button btn_Expences;
        private System.Windows.Forms.Button btn_Staff;
        private System.Windows.Forms.Button btn_Reports;
        private System.Windows.Forms.Button btn_Batch;
        private System.Windows.Forms.Button btn_User_Mgt;
        private System.Windows.Forms.Button btn_Courses;
        private System.Windows.Forms.Button btn_Admission;
        private System.Windows.Forms.Button btn_Enquiry;
        private System.Windows.Forms.PictureBox pb_Logo;
        private System.Windows.Forms.Panel pnl_Head;
        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.Label lbl_LoggedInUser;
        public static System.Windows.Forms.Panel pnl_Container;
    }
}