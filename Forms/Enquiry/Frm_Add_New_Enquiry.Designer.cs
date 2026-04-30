
namespace Sarthi_Academy_Application.Forms.Enquiry
{
    partial class frm_Add_New_Enquiry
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
            this.gb_Enquiry_Details = new System.Windows.Forms.GroupBox();
            this.lbl_Date_Of_Enquiry = new System.Windows.Forms.Label();
            this.cmb_Qualification = new System.Windows.Forms.ComboBox();
            this.lbl_Qualification = new System.Windows.Forms.Label();
            this.cmb_School_Or_College = new System.Windows.Forms.ComboBox();
            this.lbl_College_Name = new System.Windows.Forms.Label();
            this.cmb_Enqiry_for_Course = new System.Windows.Forms.ComboBox();
            this.dtp_Date_Of_Enquiry = new System.Windows.Forms.DateTimePicker();
            this.tb_Note = new System.Windows.Forms.TextBox();
            this.tb_Mob_No = new System.Windows.Forms.TextBox();
            this.tb_Student_Name = new System.Windows.Forms.TextBox();
            this.tb_Enquiry_ID = new System.Windows.Forms.TextBox();
            this.lbl_Note = new System.Windows.Forms.Label();
            this.lbl_Course = new System.Windows.Forms.Label();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_Student_Name = new System.Windows.Forms.Label();
            this.lbl_Enquiry_ID = new System.Windows.Forms.Label();
            this.btn_Save_Enquiry = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.gb_Enquiry_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Enquiry_Details
            // 
            this.gb_Enquiry_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Date_Of_Enquiry);
            this.gb_Enquiry_Details.Controls.Add(this.cmb_Qualification);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Qualification);
            this.gb_Enquiry_Details.Controls.Add(this.cmb_School_Or_College);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_College_Name);
            this.gb_Enquiry_Details.Controls.Add(this.cmb_Enqiry_for_Course);
            this.gb_Enquiry_Details.Controls.Add(this.dtp_Date_Of_Enquiry);
            this.gb_Enquiry_Details.Controls.Add(this.tb_Note);
            this.gb_Enquiry_Details.Controls.Add(this.tb_Mob_No);
            this.gb_Enquiry_Details.Controls.Add(this.tb_Student_Name);
            this.gb_Enquiry_Details.Controls.Add(this.tb_Enquiry_ID);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Note);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Course);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Mobile_No);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Student_Name);
            this.gb_Enquiry_Details.Controls.Add(this.lbl_Enquiry_ID);
            this.gb_Enquiry_Details.Location = new System.Drawing.Point(12, 20);
            this.gb_Enquiry_Details.Name = "gb_Enquiry_Details";
            this.gb_Enquiry_Details.Size = new System.Drawing.Size(968, 471);
            this.gb_Enquiry_Details.TabIndex = 1;
            this.gb_Enquiry_Details.TabStop = false;
            this.gb_Enquiry_Details.Text = "Enquiry Details";
            // 
            // lbl_Date_Of_Enquiry
            // 
            this.lbl_Date_Of_Enquiry.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date_Of_Enquiry.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Date_Of_Enquiry.Location = new System.Drawing.Point(24, 252);
            this.lbl_Date_Of_Enquiry.Name = "lbl_Date_Of_Enquiry";
            this.lbl_Date_Of_Enquiry.Size = new System.Drawing.Size(181, 32);
            this.lbl_Date_Of_Enquiry.TabIndex = 49;
            this.lbl_Date_Of_Enquiry.Text = "Date Of Enquiry";
            // 
            // cmb_Qualification
            // 
            this.cmb_Qualification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Qualification.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Qualification.FormattingEnabled = true;
            this.cmb_Qualification.Items.AddRange(new object[] {
            "11th",
            "12th"});
            this.cmb_Qualification.Location = new System.Drawing.Point(730, 127);
            this.cmb_Qualification.Name = "cmb_Qualification";
            this.cmb_Qualification.Size = new System.Drawing.Size(232, 32);
            this.cmb_Qualification.TabIndex = 7;
            // 
            // lbl_Qualification
            // 
            this.lbl_Qualification.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Qualification.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Qualification.Location = new System.Drawing.Point(526, 127);
            this.lbl_Qualification.Name = "lbl_Qualification";
            this.lbl_Qualification.Size = new System.Drawing.Size(197, 32);
            this.lbl_Qualification.TabIndex = 48;
            this.lbl_Qualification.Text = "Qualification";
            // 
            // cmb_School_Or_College
            // 
            this.cmb_School_Or_College.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_School_Or_College.FormattingEnabled = true;
            this.cmb_School_Or_College.Items.AddRange(new object[] {
            "YC",
            "SGM",
            "KMR"});
            this.cmb_School_Or_College.Location = new System.Drawing.Point(211, 372);
            this.cmb_School_Or_College.Name = "cmb_School_Or_College";
            this.cmb_School_Or_College.Size = new System.Drawing.Size(232, 32);
            this.cmb_School_Or_College.TabIndex = 5;
            // 
            // lbl_College_Name
            // 
            this.lbl_College_Name.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_College_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_College_Name.Location = new System.Drawing.Point(20, 376);
            this.lbl_College_Name.Name = "lbl_College_Name";
            this.lbl_College_Name.Size = new System.Drawing.Size(185, 32);
            this.lbl_College_Name.TabIndex = 46;
            this.lbl_College_Name.Text = "School / College ";
            // 
            // cmb_Enqiry_for_Course
            // 
            this.cmb_Enqiry_for_Course.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Enqiry_for_Course.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Enqiry_for_Course.FormattingEnabled = true;
            this.cmb_Enqiry_for_Course.Location = new System.Drawing.Point(730, 218);
            this.cmb_Enqiry_for_Course.Name = "cmb_Enqiry_for_Course";
            this.cmb_Enqiry_for_Course.Size = new System.Drawing.Size(232, 32);
            this.cmb_Enqiry_for_Course.TabIndex = 8;
            // 
            // dtp_Date_Of_Enquiry
            // 
            this.dtp_Date_Of_Enquiry.CalendarForeColor = System.Drawing.Color.CornflowerBlue;
            this.dtp_Date_Of_Enquiry.CalendarMonthBackground = System.Drawing.SystemColors.ActiveCaption;
            this.dtp_Date_Of_Enquiry.CalendarTitleBackColor = System.Drawing.Color.AliceBlue;
            this.dtp_Date_Of_Enquiry.CalendarTitleForeColor = System.Drawing.Color.AntiqueWhite;
            this.dtp_Date_Of_Enquiry.CalendarTrailingForeColor = System.Drawing.Color.GreenYellow;
            this.dtp_Date_Of_Enquiry.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.dtp_Date_Of_Enquiry.Location = new System.Drawing.Point(211, 254);
            this.dtp_Date_Of_Enquiry.Name = "dtp_Date_Of_Enquiry";
            this.dtp_Date_Of_Enquiry.Size = new System.Drawing.Size(232, 30);
            this.dtp_Date_Of_Enquiry.TabIndex = 4;
            // 
            // tb_Note
            // 
            this.tb_Note.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Note.Location = new System.Drawing.Point(730, 303);
            this.tb_Note.MaxLength = 100;
            this.tb_Note.Multiline = true;
            this.tb_Note.Name = "tb_Note";
            this.tb_Note.Size = new System.Drawing.Size(232, 153);
            this.tb_Note.TabIndex = 9;
            // 
            // tb_Mob_No
            // 
            this.tb_Mob_No.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mob_No.Location = new System.Drawing.Point(730, 33);
            this.tb_Mob_No.MaxLength = 10;
            this.tb_Mob_No.Name = "tb_Mob_No";
            this.tb_Mob_No.Size = new System.Drawing.Size(232, 30);
            this.tb_Mob_No.TabIndex = 6;
            this.tb_Mob_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Student_Name
            // 
            this.tb_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_Name.Location = new System.Drawing.Point(211, 150);
            this.tb_Student_Name.MaxLength = 80;
            this.tb_Student_Name.Name = "tb_Student_Name";
            this.tb_Student_Name.Size = new System.Drawing.Size(232, 30);
            this.tb_Student_Name.TabIndex = 3;
            this.tb_Student_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // tb_Enquiry_ID
            // 
            this.tb_Enquiry_ID.Enabled = false;
            this.tb_Enquiry_ID.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Enquiry_ID.Location = new System.Drawing.Point(211, 33);
            this.tb_Enquiry_ID.MaxLength = 6;
            this.tb_Enquiry_ID.Name = "tb_Enquiry_ID";
            this.tb_Enquiry_ID.Size = new System.Drawing.Size(232, 30);
            this.tb_Enquiry_ID.TabIndex = 2;
            this.tb_Enquiry_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Note
            // 
            this.lbl_Note.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Note.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Note.Location = new System.Drawing.Point(521, 358);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Size = new System.Drawing.Size(197, 30);
            this.lbl_Note.TabIndex = 40;
            this.lbl_Note.Text = "Note/Details";
            // 
            // lbl_Course
            // 
            this.lbl_Course.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course.Location = new System.Drawing.Point(521, 218);
            this.lbl_Course.Name = "lbl_Course";
            this.lbl_Course.Size = new System.Drawing.Size(202, 32);
            this.lbl_Course.TabIndex = 41;
            this.lbl_Course.Text = "Enquiry for Course";
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Mobile_No.Location = new System.Drawing.Point(526, 33);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(185, 30);
            this.lbl_Mobile_No.TabIndex = 42;
            this.lbl_Mobile_No.Text = "Mobile No";
            // 
            // lbl_Student_Name
            // 
            this.lbl_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_Name.Location = new System.Drawing.Point(25, 150);
            this.lbl_Student_Name.Name = "lbl_Student_Name";
            this.lbl_Student_Name.Size = new System.Drawing.Size(180, 30);
            this.lbl_Student_Name.TabIndex = 43;
            this.lbl_Student_Name.Text = "Student Name";
            // 
            // lbl_Enquiry_ID
            // 
            this.lbl_Enquiry_ID.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Enquiry_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Enquiry_ID.Location = new System.Drawing.Point(20, 31);
            this.lbl_Enquiry_ID.Name = "lbl_Enquiry_ID";
            this.lbl_Enquiry_ID.Size = new System.Drawing.Size(185, 30);
            this.lbl_Enquiry_ID.TabIndex = 44;
            this.lbl_Enquiry_ID.Text = "Enquiry ID";
            // 
            // btn_Save_Enquiry
            // 
            this.btn_Save_Enquiry.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save_Enquiry.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save_Enquiry.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save_Enquiry.Location = new System.Drawing.Point(161, 501);
            this.btn_Save_Enquiry.Name = "btn_Save_Enquiry";
            this.btn_Save_Enquiry.Size = new System.Drawing.Size(204, 56);
            this.btn_Save_Enquiry.TabIndex = 10;
            this.btn_Save_Enquiry.Text = "Save Enquiry";
            this.btn_Save_Enquiry.UseVisualStyleBackColor = false;
            this.btn_Save_Enquiry.Click += new System.EventHandler(this.btn_Save_Enquiry_Click);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(659, 501);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(163, 56);
            this.btn_Refresh.TabIndex = 11;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frm_Add_New_Enquiry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.gb_Enquiry_Details);
            this.Controls.Add(this.btn_Save_Enquiry);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_Add_New_Enquiry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add New Enquiry";
            this.Load += new System.EventHandler(this.frm_Add_New_Enquiry_Load);
            this.gb_Enquiry_Details.ResumeLayout(false);
            this.gb_Enquiry_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Enquiry_Details;
        private System.Windows.Forms.ComboBox cmb_Enqiry_for_Course;
        private System.Windows.Forms.TextBox tb_Note;
        private System.Windows.Forms.TextBox tb_Mob_No;
        private System.Windows.Forms.TextBox tb_Student_Name;
        private System.Windows.Forms.TextBox tb_Enquiry_ID;
        private System.Windows.Forms.Label lbl_Note;
        private System.Windows.Forms.Label lbl_Course;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_Student_Name;
        private System.Windows.Forms.Label lbl_Enquiry_ID;
        private System.Windows.Forms.Button btn_Save_Enquiry;
        private System.Windows.Forms.DateTimePicker dtp_Date_Of_Enquiry;
        private System.Windows.Forms.ComboBox cmb_Qualification;
        private System.Windows.Forms.Label lbl_Qualification;
        private System.Windows.Forms.ComboBox cmb_School_Or_College;
        private System.Windows.Forms.Label lbl_College_Name;
        private System.Windows.Forms.Label lbl_Date_Of_Enquiry;
        private System.Windows.Forms.Button btn_Refresh;
    }
}