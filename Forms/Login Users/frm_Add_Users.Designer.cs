
namespace Sarthi_Academy_Application.Forms.Login_Users
{
    partial class frm_Add_Users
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
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.gb_Add_User = new System.Windows.Forms.GroupBox();
            this.tb_Confirm_Password = new System.Windows.Forms.TextBox();
            this.tb_Password = new System.Windows.Forms.TextBox();
            this.tb_UserName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_Date_Of_Enquiry = new System.Windows.Forms.DateTimePicker();
            this.cmb_User_Role = new System.Windows.Forms.ComboBox();
            this.lbl_Password = new System.Windows.Forms.Label();
            this.lbl_User_Role = new System.Windows.Forms.Label();
            this.lbl_Username = new System.Windows.Forms.Label();
            this.gb_Add_User.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(673, 499);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(163, 60);
            this.btn_Refresh.TabIndex = 8;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save.Location = new System.Drawing.Point(159, 499);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(163, 60);
            this.btn_Save.TabIndex = 7;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // gb_Add_User
            // 
            this.gb_Add_User.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Add_User.Controls.Add(this.tb_Confirm_Password);
            this.gb_Add_User.Controls.Add(this.tb_Password);
            this.gb_Add_User.Controls.Add(this.tb_UserName);
            this.gb_Add_User.Controls.Add(this.label1);
            this.gb_Add_User.Controls.Add(this.dtp_Date_Of_Enquiry);
            this.gb_Add_User.Controls.Add(this.cmb_User_Role);
            this.gb_Add_User.Controls.Add(this.lbl_Password);
            this.gb_Add_User.Controls.Add(this.lbl_User_Role);
            this.gb_Add_User.Controls.Add(this.lbl_Username);
            this.gb_Add_User.Location = new System.Drawing.Point(25, 23);
            this.gb_Add_User.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Add_User.Name = "gb_Add_User";
            this.gb_Add_User.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Add_User.Size = new System.Drawing.Size(943, 469);
            this.gb_Add_User.TabIndex = 1;
            this.gb_Add_User.TabStop = false;
            this.gb_Add_User.Text = "Add User";
            // 
            // tb_Confirm_Password
            // 
            this.tb_Confirm_Password.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Confirm_Password.Location = new System.Drawing.Point(560, 394);
            this.tb_Confirm_Password.MaxLength = 10;
            this.tb_Confirm_Password.Name = "tb_Confirm_Password";
            this.tb_Confirm_Password.PasswordChar = '$';
            this.tb_Confirm_Password.Size = new System.Drawing.Size(283, 30);
            this.tb_Confirm_Password.TabIndex = 6;
            // 
            // tb_Password
            // 
            this.tb_Password.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Password.Location = new System.Drawing.Point(560, 285);
            this.tb_Password.MaxLength = 10;
            this.tb_Password.Name = "tb_Password";
            this.tb_Password.PasswordChar = '$';
            this.tb_Password.Size = new System.Drawing.Size(283, 30);
            this.tb_Password.TabIndex = 5;
            // 
            // tb_UserName
            // 
            this.tb_UserName.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_UserName.Location = new System.Drawing.Point(560, 183);
            this.tb_UserName.MaxLength = 80;
            this.tb_UserName.Name = "tb_UserName";
            this.tb_UserName.Size = new System.Drawing.Size(283, 30);
            this.tb_UserName.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MediumBlue;
            this.label1.Location = new System.Drawing.Point(121, 399);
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
            this.dtp_Date_Of_Enquiry.Location = new System.Drawing.Point(710, 18);
            this.dtp_Date_Of_Enquiry.Name = "dtp_Date_Of_Enquiry";
            this.dtp_Date_Of_Enquiry.Size = new System.Drawing.Size(207, 30);
            this.dtp_Date_Of_Enquiry.TabIndex = 2;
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
            this.cmb_User_Role.Location = new System.Drawing.Point(560, 85);
            this.cmb_User_Role.Name = "cmb_User_Role";
            this.cmb_User_Role.Size = new System.Drawing.Size(283, 32);
            this.cmb_User_Role.TabIndex = 3;
            // 
            // lbl_Password
            // 
            this.lbl_Password.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Password.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Password.Location = new System.Drawing.Point(121, 287);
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
            this.lbl_Username.Location = new System.Drawing.Point(122, 183);
            this.lbl_Username.Name = "lbl_Username";
            this.lbl_Username.Size = new System.Drawing.Size(207, 25);
            this.lbl_Username.TabIndex = 24;
            this.lbl_Username.Text = "User Name";
            // 
            // frm_Add_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.gb_Add_User);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_Add_Users";
            this.Text = "111111111111111q";
            this.Load += new System.EventHandler(this.frm_Add_Users_Load);
            this.gb_Add_User.ResumeLayout(false);
            this.gb_Add_User.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.GroupBox gb_Add_User;
        private System.Windows.Forms.TextBox tb_UserName;
        private System.Windows.Forms.ComboBox cmb_User_Role;
        private System.Windows.Forms.Label lbl_User_Role;
        private System.Windows.Forms.Label lbl_Password;
        private System.Windows.Forms.Label lbl_Username;
        private System.Windows.Forms.TextBox tb_Confirm_Password;
        private System.Windows.Forms.TextBox tb_Password;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_Date_Of_Enquiry;
    }
}