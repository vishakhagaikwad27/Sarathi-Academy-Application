
namespace Sarthi_Academy_Application.Forms.Login_Users
{
    partial class frm_Update_Users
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
            this.gb_Add_User = new System.Windows.Forms.GroupBox();
            this.cmb_Username = new System.Windows.Forms.ComboBox();
            this.tb_Confirm_Password = new System.Windows.Forms.TextBox();
            this.tb_Password = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_Date_Of_Enquiry = new System.Windows.Forms.DateTimePicker();
            this.cmb_User_Role = new System.Windows.Forms.ComboBox();
            this.lbl_Password = new System.Windows.Forms.Label();
            this.lbl_User_Role = new System.Windows.Forms.Label();
            this.lbl_Username = new System.Windows.Forms.Label();
            this.btn_Update = new System.Windows.Forms.Button();
            this.gb_Add_User.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Add_User
            // 
            this.gb_Add_User.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Add_User.Controls.Add(this.cmb_Username);
            this.gb_Add_User.Controls.Add(this.tb_Confirm_Password);
            this.gb_Add_User.Controls.Add(this.tb_Password);
            this.gb_Add_User.Controls.Add(this.label1);
            this.gb_Add_User.Controls.Add(this.dtp_Date_Of_Enquiry);
            this.gb_Add_User.Controls.Add(this.cmb_User_Role);
            this.gb_Add_User.Controls.Add(this.lbl_Password);
            this.gb_Add_User.Controls.Add(this.lbl_User_Role);
            this.gb_Add_User.Controls.Add(this.lbl_Username);
            this.gb_Add_User.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gb_Add_User.Location = new System.Drawing.Point(24, 26);
            this.gb_Add_User.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Add_User.Name = "gb_Add_User";
            this.gb_Add_User.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Add_User.Size = new System.Drawing.Size(944, 455);
            this.gb_Add_User.TabIndex = 1;
            this.gb_Add_User.TabStop = false;
            this.gb_Add_User.Text = "Update User";
            // 
            // cmb_Username
            // 
            this.cmb_Username.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Username.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Username.FormattingEnabled = true;
            this.cmb_Username.Items.AddRange(new object[] {
            "Admin",
            "Accounts",
            "Management",
            "Faculty",
            "Student"});
            this.cmb_Username.Location = new System.Drawing.Point(556, 185);
            this.cmb_Username.Name = "cmb_Username";
            this.cmb_Username.Size = new System.Drawing.Size(283, 32);
            this.cmb_Username.TabIndex = 40;
            // 
            // tb_Confirm_Password
            // 
            this.tb_Confirm_Password.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Confirm_Password.Location = new System.Drawing.Point(556, 387);
            this.tb_Confirm_Password.MaxLength = 10;
            this.tb_Confirm_Password.Name = "tb_Confirm_Password";
            this.tb_Confirm_Password.PasswordChar = '$';
            this.tb_Confirm_Password.Size = new System.Drawing.Size(283, 30);
            this.tb_Confirm_Password.TabIndex = 5;
            // 
            // tb_Password
            // 
            this.tb_Password.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Password.Location = new System.Drawing.Point(556, 287);
            this.tb_Password.MaxLength = 10;
            this.tb_Password.Name = "tb_Password";
            this.tb_Password.PasswordChar = '$';
            this.tb_Password.Size = new System.Drawing.Size(283, 30);
            this.tb_Password.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MediumBlue;
            this.label1.Location = new System.Drawing.Point(121, 392);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 25);
            this.label1.TabIndex = 39;
            this.label1.Text = "Confirm Password";
            // 
            // dtp_Date_Of_Enquiry
            // 
            this.dtp_Date_Of_Enquiry.CalendarForeColor = System.Drawing.Color.CornflowerBlue;
            this.dtp_Date_Of_Enquiry.CalendarMonthBackground = System.Drawing.SystemColors.ActiveCaption;
            this.dtp_Date_Of_Enquiry.CalendarTitleBackColor = System.Drawing.Color.AliceBlue;
            this.dtp_Date_Of_Enquiry.CalendarTitleForeColor = System.Drawing.Color.AntiqueWhite;
            this.dtp_Date_Of_Enquiry.CalendarTrailingForeColor = System.Drawing.Color.GreenYellow;
            this.dtp_Date_Of_Enquiry.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.dtp_Date_Of_Enquiry.Location = new System.Drawing.Point(714, 18);
            this.dtp_Date_Of_Enquiry.Name = "dtp_Date_Of_Enquiry";
            this.dtp_Date_Of_Enquiry.Size = new System.Drawing.Size(207, 30);
            this.dtp_Date_Of_Enquiry.TabIndex = 38;
            // 
            // cmb_User_Role
            // 
            this.cmb_User_Role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_User_Role.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_User_Role.FormattingEnabled = true;
            this.cmb_User_Role.Items.AddRange(new object[] {
            "Admin",
            "Accounts",
            "Management",
            "Faculty",
            "Student"});
            this.cmb_User_Role.Location = new System.Drawing.Point(556, 85);
            this.cmb_User_Role.Name = "cmb_User_Role";
            this.cmb_User_Role.Size = new System.Drawing.Size(283, 32);
            this.cmb_User_Role.TabIndex = 2;
            // 
            // lbl_Password
            // 
            this.lbl_Password.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Password.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Password.Location = new System.Drawing.Point(121, 289);
            this.lbl_Password.Name = "lbl_Password";
            this.lbl_Password.Size = new System.Drawing.Size(202, 25);
            this.lbl_Password.TabIndex = 25;
            this.lbl_Password.Text = "Password";
            // 
            // lbl_User_Role
            // 
            this.lbl_User_Role.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_User_Role.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_User_Role.Location = new System.Drawing.Point(121, 92);
            this.lbl_User_Role.Name = "lbl_User_Role";
            this.lbl_User_Role.Size = new System.Drawing.Size(208, 25);
            this.lbl_User_Role.TabIndex = 26;
            this.lbl_User_Role.Text = "User Role";
            // 
            // lbl_Username
            // 
            this.lbl_Username.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Username.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Username.Location = new System.Drawing.Point(121, 185);
            this.lbl_Username.Name = "lbl_Username";
            this.lbl_Username.Size = new System.Drawing.Size(207, 25);
            this.lbl_Username.TabIndex = 24;
            this.lbl_Username.Text = "Username";
            // 
            // btn_Update
            // 
            this.btn_Update.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Update.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Update.Location = new System.Drawing.Point(402, 496);
            this.btn_Update.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(164, 55);
            this.btn_Update.TabIndex = 6;
            this.btn_Update.Text = "Update";
            this.btn_Update.UseVisualStyleBackColor = false;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // frm_Update_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Update);
            this.Controls.Add(this.gb_Add_User);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_Update_Users";
            this.Text = "frm_Update_Users";
            this.Load += new System.EventHandler(this.frm_Update_Users_Load);
            this.gb_Add_User.ResumeLayout(false);
            this.gb_Add_User.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Add_User;
        private System.Windows.Forms.TextBox tb_Confirm_Password;
        private System.Windows.Forms.TextBox tb_Password;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_Date_Of_Enquiry;
        private System.Windows.Forms.ComboBox cmb_User_Role;
        private System.Windows.Forms.Label lbl_Password;
        private System.Windows.Forms.Label lbl_User_Role;
        private System.Windows.Forms.Label lbl_Username;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.ComboBox cmb_Username;
    }
}