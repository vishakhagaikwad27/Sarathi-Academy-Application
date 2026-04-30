
namespace Sarthi_Academy_Application.Forms.Login_Users
{
    partial class frm_Delete_Users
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
            this.gb_Delete_User = new System.Windows.Forms.GroupBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.tb_Password = new System.Windows.Forms.TextBox();
            this.lbl_Admin_Password = new System.Windows.Forms.Label();
            this.dtp_Date_Of_Enquiry = new System.Windows.Forms.DateTimePicker();
            this.cmb_User_Role = new System.Windows.Forms.ComboBox();
            this.lbl_User_Role = new System.Windows.Forms.Label();
            this.lbl_Username = new System.Windows.Forms.Label();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.gb_Delete_User.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Delete_User
            // 
            this.gb_Delete_User.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Delete_User.Controls.Add(this.textBox2);
            this.gb_Delete_User.Controls.Add(this.tb_Password);
            this.gb_Delete_User.Controls.Add(this.lbl_Admin_Password);
            this.gb_Delete_User.Controls.Add(this.dtp_Date_Of_Enquiry);
            this.gb_Delete_User.Controls.Add(this.cmb_User_Role);
            this.gb_Delete_User.Controls.Add(this.lbl_User_Role);
            this.gb_Delete_User.Controls.Add(this.lbl_Username);
            this.gb_Delete_User.Location = new System.Drawing.Point(37, 37);
            this.gb_Delete_User.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Delete_User.Name = "gb_Delete_User";
            this.gb_Delete_User.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Delete_User.Size = new System.Drawing.Size(913, 453);
            this.gb_Delete_User.TabIndex = 1;
            this.gb_Delete_User.TabStop = false;
            this.gb_Delete_User.Text = "Delete User";
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(560, 364);
            this.textBox2.MaxLength = 10;
            this.textBox2.Name = "textBox2";
            this.textBox2.PasswordChar = '$';
            this.textBox2.Size = new System.Drawing.Size(283, 30);
            this.textBox2.TabIndex = 5;
            // 
            // tb_Password
            // 
            this.tb_Password.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Password.Location = new System.Drawing.Point(560, 227);
            this.tb_Password.MaxLength = 80;
            this.tb_Password.Name = "tb_Password";
            this.tb_Password.PasswordChar = '$';
            this.tb_Password.Size = new System.Drawing.Size(283, 30);
            this.tb_Password.TabIndex = 4;
            // 
            // lbl_Admin_Password
            // 
            this.lbl_Admin_Password.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Admin_Password.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Admin_Password.Location = new System.Drawing.Point(121, 369);
            this.lbl_Admin_Password.Name = "lbl_Admin_Password";
            this.lbl_Admin_Password.Size = new System.Drawing.Size(202, 25);
            this.lbl_Admin_Password.TabIndex = 39;
            this.lbl_Admin_Password.Text = "Admin Password";
            // 
            // dtp_Date_Of_Enquiry
            // 
            this.dtp_Date_Of_Enquiry.CalendarForeColor = System.Drawing.Color.CornflowerBlue;
            this.dtp_Date_Of_Enquiry.CalendarMonthBackground = System.Drawing.SystemColors.ActiveCaption;
            this.dtp_Date_Of_Enquiry.CalendarTitleBackColor = System.Drawing.Color.AliceBlue;
            this.dtp_Date_Of_Enquiry.CalendarTitleForeColor = System.Drawing.Color.AntiqueWhite;
            this.dtp_Date_Of_Enquiry.CalendarTrailingForeColor = System.Drawing.Color.GreenYellow;
            this.dtp_Date_Of_Enquiry.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.dtp_Date_Of_Enquiry.Location = new System.Drawing.Point(670, 18);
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
            this.lbl_Username.Location = new System.Drawing.Point(122, 227);
            this.lbl_Username.Name = "lbl_Username";
            this.lbl_Username.Size = new System.Drawing.Size(207, 25);
            this.lbl_Username.TabIndex = 24;
            this.lbl_Username.Text = "User Name";
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Delete.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Delete.Location = new System.Drawing.Point(396, 501);
            this.btn_Delete.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(179, 53);
            this.btn_Delete.TabIndex = 6;
            this.btn_Delete.Text = "Delete";
            this.btn_Delete.UseVisualStyleBackColor = false;
            // 
            // frm_Delete_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.gb_Delete_User);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Delete_Users";
            this.Text = "frm_Delete_Users";
            this.gb_Delete_User.ResumeLayout(false);
            this.gb_Delete_User.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Delete_User;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox tb_Password;
        private System.Windows.Forms.Label lbl_Admin_Password;
        private System.Windows.Forms.DateTimePicker dtp_Date_Of_Enquiry;
        private System.Windows.Forms.ComboBox cmb_User_Role;
        private System.Windows.Forms.Label lbl_User_Role;
        private System.Windows.Forms.Label lbl_Username;
        private System.Windows.Forms.Button btn_Delete;
    }
}