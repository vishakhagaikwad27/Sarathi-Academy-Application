
namespace Sarthi_Academy_Application.Forms.Staff
{
    partial class frm_Add_New_Staff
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
            this.gb_Personal_Details = new System.Windows.Forms.GroupBox();
            this.cmb_Designation = new System.Windows.Forms.ComboBox();
            this.dtp_Joining_Date = new System.Windows.Forms.DateTimePicker();
            this.tb_Staff_Name = new System.Windows.Forms.TextBox();
            this.tb_Staff_ID = new System.Windows.Forms.TextBox();
            this.lbl_Designation = new System.Windows.Forms.Label();
            this.lbl_Joining_Date = new System.Windows.Forms.Label();
            this.lbl_Staff_Name = new System.Windows.Forms.Label();
            this.lbl_Staff_ID = new System.Windows.Forms.Label();
            this.gb_More_Details = new System.Windows.Forms.GroupBox();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Alternate_Mob_No = new System.Windows.Forms.TextBox();
            this.tb_Salary = new System.Windows.Forms.TextBox();
            this.tb_Adhar_No = new System.Windows.Forms.TextBox();
            this.tb_Email_ID = new System.Windows.Forms.TextBox();
            this.tb_Note = new System.Windows.Forms.TextBox();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_Alternate_Mob_No = new System.Windows.Forms.Label();
            this.lbl_Salary = new System.Windows.Forms.Label();
            this.lbl_Adhar_No = new System.Windows.Forms.Label();
            this.lbl_Email_ID = new System.Windows.Forms.Label();
            this.lbl_Note = new System.Windows.Forms.Label();
            this.gb_Bank_Details = new System.Windows.Forms.GroupBox();
            this.tb_IFSC_Code = new System.Windows.Forms.TextBox();
            this.tb_Branch = new System.Windows.Forms.TextBox();
            this.tb_Account_No = new System.Windows.Forms.TextBox();
            this.tb_Bank_Name = new System.Windows.Forms.TextBox();
            this.lbl_Bank_Name = new System.Windows.Forms.Label();
            this.lbl_Account_No = new System.Windows.Forms.Label();
            this.lbl_Branch_Name = new System.Windows.Forms.Label();
            this.lbl_IFSC_Code = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.gb_Personal_Details.SuspendLayout();
            this.gb_More_Details.SuspendLayout();
            this.gb_Bank_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Personal_Details
            // 
            this.gb_Personal_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Personal_Details.Controls.Add(this.cmb_Designation);
            this.gb_Personal_Details.Controls.Add(this.dtp_Joining_Date);
            this.gb_Personal_Details.Controls.Add(this.tb_Staff_Name);
            this.gb_Personal_Details.Controls.Add(this.tb_Staff_ID);
            this.gb_Personal_Details.Controls.Add(this.lbl_Designation);
            this.gb_Personal_Details.Controls.Add(this.lbl_Joining_Date);
            this.gb_Personal_Details.Controls.Add(this.lbl_Staff_Name);
            this.gb_Personal_Details.Controls.Add(this.lbl_Staff_ID);
            this.gb_Personal_Details.Location = new System.Drawing.Point(12, 23);
            this.gb_Personal_Details.Name = "gb_Personal_Details";
            this.gb_Personal_Details.Size = new System.Drawing.Size(968, 133);
            this.gb_Personal_Details.TabIndex = 1;
            this.gb_Personal_Details.TabStop = false;
            this.gb_Personal_Details.Text = "Personal Details";
            // 
            // cmb_Designation
            // 
            this.cmb_Designation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Designation.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Designation.FormattingEnabled = true;
            this.cmb_Designation.Items.AddRange(new object[] {
            "Teacher",
            "Clerk",
            "Manager",
            "Accountant",
            "Lab Assistant"});
            this.cmb_Designation.Location = new System.Drawing.Point(692, 81);
            this.cmb_Designation.Name = "cmb_Designation";
            this.cmb_Designation.Size = new System.Drawing.Size(263, 33);
            this.cmb_Designation.TabIndex = 5;
            // 
            // dtp_Joining_Date
            // 
            this.dtp_Joining_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Joining_Date.Location = new System.Drawing.Point(692, 23);
            this.dtp_Joining_Date.Name = "dtp_Joining_Date";
            this.dtp_Joining_Date.Size = new System.Drawing.Size(263, 31);
            this.dtp_Joining_Date.TabIndex = 4;
            // 
            // tb_Staff_Name
            // 
            this.tb_Staff_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Staff_Name.Location = new System.Drawing.Point(189, 80);
            this.tb_Staff_Name.MaxLength = 80;
            this.tb_Staff_Name.Name = "tb_Staff_Name";
            this.tb_Staff_Name.Size = new System.Drawing.Size(278, 31);
            this.tb_Staff_Name.TabIndex = 3;
            this.tb_Staff_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Letter);
            // 
            // tb_Staff_ID
            // 
            this.tb_Staff_ID.Enabled = false;
            this.tb_Staff_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Staff_ID.Location = new System.Drawing.Point(189, 19);
            this.tb_Staff_ID.MaxLength = 6;
            this.tb_Staff_ID.Name = "tb_Staff_ID";
            this.tb_Staff_ID.Size = new System.Drawing.Size(278, 31);
            this.tb_Staff_ID.TabIndex = 2;
            // 
            // lbl_Designation
            // 
            this.lbl_Designation.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Designation.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Designation.Location = new System.Drawing.Point(561, 78);
            this.lbl_Designation.Name = "lbl_Designation";
            this.lbl_Designation.Size = new System.Drawing.Size(124, 37);
            this.lbl_Designation.TabIndex = 3;
            this.lbl_Designation.Text = "Designation";
            // 
            // lbl_Joining_Date
            // 
            this.lbl_Joining_Date.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Joining_Date.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Joining_Date.Location = new System.Drawing.Point(563, 20);
            this.lbl_Joining_Date.Name = "lbl_Joining_Date";
            this.lbl_Joining_Date.Size = new System.Drawing.Size(122, 34);
            this.lbl_Joining_Date.TabIndex = 2;
            this.lbl_Joining_Date.Text = "Joining Date";
            // 
            // lbl_Staff_Name
            // 
            this.lbl_Staff_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Staff_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Staff_Name.Location = new System.Drawing.Point(19, 83);
            this.lbl_Staff_Name.Name = "lbl_Staff_Name";
            this.lbl_Staff_Name.Size = new System.Drawing.Size(160, 25);
            this.lbl_Staff_Name.TabIndex = 1;
            this.lbl_Staff_Name.Text = "Staff Name";
            // 
            // lbl_Staff_ID
            // 
            this.lbl_Staff_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Staff_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Staff_ID.Location = new System.Drawing.Point(21, 19);
            this.lbl_Staff_ID.Name = "lbl_Staff_ID";
            this.lbl_Staff_ID.Size = new System.Drawing.Size(160, 29);
            this.lbl_Staff_ID.TabIndex = 0;
            this.lbl_Staff_ID.Text = "Staff ID";
            // 
            // gb_More_Details
            // 
            this.gb_More_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_More_Details.Controls.Add(this.tb_Mobile_No);
            this.gb_More_Details.Controls.Add(this.tb_Alternate_Mob_No);
            this.gb_More_Details.Controls.Add(this.tb_Salary);
            this.gb_More_Details.Controls.Add(this.tb_Adhar_No);
            this.gb_More_Details.Controls.Add(this.tb_Email_ID);
            this.gb_More_Details.Controls.Add(this.tb_Note);
            this.gb_More_Details.Controls.Add(this.lbl_Mobile_No);
            this.gb_More_Details.Controls.Add(this.lbl_Alternate_Mob_No);
            this.gb_More_Details.Controls.Add(this.lbl_Salary);
            this.gb_More_Details.Controls.Add(this.lbl_Adhar_No);
            this.gb_More_Details.Controls.Add(this.lbl_Email_ID);
            this.gb_More_Details.Controls.Add(this.lbl_Note);
            this.gb_More_Details.Location = new System.Drawing.Point(12, 165);
            this.gb_More_Details.Name = "gb_More_Details";
            this.gb_More_Details.Size = new System.Drawing.Size(968, 183);
            this.gb_More_Details.TabIndex = 6;
            this.gb_More_Details.TabStop = false;
            this.gb_More_Details.Text = "More Details";
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(189, 15);
            this.tb_Mobile_No.MaxLength = 10;
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(278, 31);
            this.tb_Mobile_No.TabIndex = 7;
            this.tb_Mobile_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Alternate_Mob_No
            // 
            this.tb_Alternate_Mob_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Alternate_Mob_No.Location = new System.Drawing.Point(189, 67);
            this.tb_Alternate_Mob_No.MaxLength = 10;
            this.tb_Alternate_Mob_No.Name = "tb_Alternate_Mob_No";
            this.tb_Alternate_Mob_No.Size = new System.Drawing.Size(278, 31);
            this.tb_Alternate_Mob_No.TabIndex = 8;
            this.tb_Alternate_Mob_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Salary
            // 
            this.tb_Salary.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Salary.Location = new System.Drawing.Point(189, 123);
            this.tb_Salary.MaxLength = 6;
            this.tb_Salary.Name = "tb_Salary";
            this.tb_Salary.Size = new System.Drawing.Size(278, 31);
            this.tb_Salary.TabIndex = 9;
            this.tb_Salary.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Adhar_No
            // 
            this.tb_Adhar_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Adhar_No.Location = new System.Drawing.Point(692, 16);
            this.tb_Adhar_No.MaxLength = 12;
            this.tb_Adhar_No.Name = "tb_Adhar_No";
            this.tb_Adhar_No.Size = new System.Drawing.Size(263, 31);
            this.tb_Adhar_No.TabIndex = 10;
            this.tb_Adhar_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Email_ID
            // 
            this.tb_Email_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Email_ID.Location = new System.Drawing.Point(692, 66);
            this.tb_Email_ID.MaxLength = 40;
            this.tb_Email_ID.Name = "tb_Email_ID";
            this.tb_Email_ID.Size = new System.Drawing.Size(263, 31);
            this.tb_Email_ID.TabIndex = 11;
            // 
            // tb_Note
            // 
            this.tb_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Note.Location = new System.Drawing.Point(692, 123);
            this.tb_Note.MaxLength = 100;
            this.tb_Note.Name = "tb_Note";
            this.tb_Note.Size = new System.Drawing.Size(263, 31);
            this.tb_Note.TabIndex = 12;
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Mobile_No.Location = new System.Drawing.Point(21, 15);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(158, 31);
            this.lbl_Mobile_No.TabIndex = 4;
            this.lbl_Mobile_No.Text = "Mobile No";
            // 
            // lbl_Alternate_Mob_No
            // 
            this.lbl_Alternate_Mob_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Alternate_Mob_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Alternate_Mob_No.Location = new System.Drawing.Point(19, 67);
            this.lbl_Alternate_Mob_No.Name = "lbl_Alternate_Mob_No";
            this.lbl_Alternate_Mob_No.Size = new System.Drawing.Size(158, 32);
            this.lbl_Alternate_Mob_No.TabIndex = 5;
            this.lbl_Alternate_Mob_No.Text = "Alternate Mob No";
            // 
            // lbl_Salary
            // 
            this.lbl_Salary.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Salary.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Salary.Location = new System.Drawing.Point(21, 123);
            this.lbl_Salary.Name = "lbl_Salary";
            this.lbl_Salary.Size = new System.Drawing.Size(158, 31);
            this.lbl_Salary.TabIndex = 6;
            this.lbl_Salary.Text = "Salary";
            // 
            // lbl_Adhar_No
            // 
            this.lbl_Adhar_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Adhar_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Adhar_No.Location = new System.Drawing.Point(563, 15);
            this.lbl_Adhar_No.Name = "lbl_Adhar_No";
            this.lbl_Adhar_No.Size = new System.Drawing.Size(122, 31);
            this.lbl_Adhar_No.TabIndex = 7;
            this.lbl_Adhar_No.Text = "Adhar No";
            // 
            // lbl_Email_ID
            // 
            this.lbl_Email_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Email_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Email_ID.Location = new System.Drawing.Point(563, 72);
            this.lbl_Email_ID.Name = "lbl_Email_ID";
            this.lbl_Email_ID.Size = new System.Drawing.Size(122, 31);
            this.lbl_Email_ID.TabIndex = 8;
            this.lbl_Email_ID.Text = "Email ID";
            // 
            // lbl_Note
            // 
            this.lbl_Note.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Note.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Note.Location = new System.Drawing.Point(563, 122);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Size = new System.Drawing.Size(122, 29);
            this.lbl_Note.TabIndex = 9;
            this.lbl_Note.Text = "Note/Details";
            // 
            // gb_Bank_Details
            // 
            this.gb_Bank_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Bank_Details.Controls.Add(this.tb_IFSC_Code);
            this.gb_Bank_Details.Controls.Add(this.tb_Branch);
            this.gb_Bank_Details.Controls.Add(this.tb_Account_No);
            this.gb_Bank_Details.Controls.Add(this.tb_Bank_Name);
            this.gb_Bank_Details.Controls.Add(this.lbl_Bank_Name);
            this.gb_Bank_Details.Controls.Add(this.lbl_Account_No);
            this.gb_Bank_Details.Controls.Add(this.lbl_Branch_Name);
            this.gb_Bank_Details.Controls.Add(this.lbl_IFSC_Code);
            this.gb_Bank_Details.Location = new System.Drawing.Point(12, 355);
            this.gb_Bank_Details.Name = "gb_Bank_Details";
            this.gb_Bank_Details.Size = new System.Drawing.Size(968, 133);
            this.gb_Bank_Details.TabIndex = 13;
            this.gb_Bank_Details.TabStop = false;
            this.gb_Bank_Details.Text = "Bank Details";
            // 
            // tb_IFSC_Code
            // 
            this.tb_IFSC_Code.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_IFSC_Code.Location = new System.Drawing.Point(692, 87);
            this.tb_IFSC_Code.MaxLength = 30;
            this.tb_IFSC_Code.Name = "tb_IFSC_Code";
            this.tb_IFSC_Code.Size = new System.Drawing.Size(263, 31);
            this.tb_IFSC_Code.TabIndex = 17;
            this.tb_IFSC_Code.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_Branch
            // 
            this.tb_Branch.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Branch.Location = new System.Drawing.Point(692, 26);
            this.tb_Branch.MaxLength = 40;
            this.tb_Branch.Name = "tb_Branch";
            this.tb_Branch.Size = new System.Drawing.Size(263, 31);
            this.tb_Branch.TabIndex = 16;
            this.tb_Branch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Letter);
            // 
            // tb_Account_No
            // 
            this.tb_Account_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Account_No.Location = new System.Drawing.Point(189, 82);
            this.tb_Account_No.MaxLength = 11;
            this.tb_Account_No.Name = "tb_Account_No";
            this.tb_Account_No.Size = new System.Drawing.Size(278, 31);
            this.tb_Account_No.TabIndex = 15;
            this.tb_Account_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Bank_Name
            // 
            this.tb_Bank_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Bank_Name.Location = new System.Drawing.Point(189, 21);
            this.tb_Bank_Name.MaxLength = 40;
            this.tb_Bank_Name.Name = "tb_Bank_Name";
            this.tb_Bank_Name.Size = new System.Drawing.Size(278, 31);
            this.tb_Bank_Name.TabIndex = 14;
            this.tb_Bank_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Letter);
            // 
            // lbl_Bank_Name
            // 
            this.lbl_Bank_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bank_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Bank_Name.Location = new System.Drawing.Point(21, 27);
            this.lbl_Bank_Name.Name = "lbl_Bank_Name";
            this.lbl_Bank_Name.Size = new System.Drawing.Size(150, 31);
            this.lbl_Bank_Name.TabIndex = 10;
            this.lbl_Bank_Name.Text = "Bank Name";
            // 
            // lbl_Account_No
            // 
            this.lbl_Account_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Account_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Account_No.Location = new System.Drawing.Point(21, 88);
            this.lbl_Account_No.Name = "lbl_Account_No";
            this.lbl_Account_No.Size = new System.Drawing.Size(150, 31);
            this.lbl_Account_No.TabIndex = 11;
            this.lbl_Account_No.Text = "Account No";
            // 
            // lbl_Branch_Name
            // 
            this.lbl_Branch_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Branch_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Branch_Name.Location = new System.Drawing.Point(563, 26);
            this.lbl_Branch_Name.Name = "lbl_Branch_Name";
            this.lbl_Branch_Name.Size = new System.Drawing.Size(124, 31);
            this.lbl_Branch_Name.TabIndex = 12;
            this.lbl_Branch_Name.Text = "Branch Name";
            // 
            // lbl_IFSC_Code
            // 
            this.lbl_IFSC_Code.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IFSC_Code.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_IFSC_Code.Location = new System.Drawing.Point(563, 87);
            this.lbl_IFSC_Code.Name = "lbl_IFSC_Code";
            this.lbl_IFSC_Code.Size = new System.Drawing.Size(124, 31);
            this.lbl_IFSC_Code.TabIndex = 13;
            this.lbl_IFSC_Code.Text = "IFSC Code";
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(676, 503);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(164, 53);
            this.btn_Refresh.TabIndex = 19;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save.Location = new System.Drawing.Point(150, 503);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(164, 53);
            this.btn_Save.TabIndex = 18;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // frm_Add_New_Staff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.gb_Bank_Details);
            this.Controls.Add(this.gb_More_Details);
            this.Controls.Add(this.gb_Personal_Details);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Add_New_Staff";
            this.Text = "frm_Add_New_Staff";
            this.Load += new System.EventHandler(this.frm_Add_New_Staff_Load);
            this.gb_Personal_Details.ResumeLayout(false);
            this.gb_Personal_Details.PerformLayout();
            this.gb_More_Details.ResumeLayout(false);
            this.gb_More_Details.PerformLayout();
            this.gb_Bank_Details.ResumeLayout(false);
            this.gb_Bank_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Personal_Details;
        private System.Windows.Forms.ComboBox cmb_Designation;
        private System.Windows.Forms.DateTimePicker dtp_Joining_Date;
        private System.Windows.Forms.TextBox tb_Staff_Name;
        private System.Windows.Forms.TextBox tb_Staff_ID;
        private System.Windows.Forms.Label lbl_Designation;
        private System.Windows.Forms.Label lbl_Joining_Date;
        private System.Windows.Forms.Label lbl_Staff_Name;
        private System.Windows.Forms.Label lbl_Staff_ID;
        private System.Windows.Forms.GroupBox gb_More_Details;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.TextBox tb_Alternate_Mob_No;
        private System.Windows.Forms.TextBox tb_Salary;
        private System.Windows.Forms.TextBox tb_Adhar_No;
        private System.Windows.Forms.TextBox tb_Email_ID;
        private System.Windows.Forms.TextBox tb_Note;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_Alternate_Mob_No;
        private System.Windows.Forms.Label lbl_Salary;
        private System.Windows.Forms.Label lbl_Adhar_No;
        private System.Windows.Forms.Label lbl_Email_ID;
        private System.Windows.Forms.Label lbl_Note;
        private System.Windows.Forms.GroupBox gb_Bank_Details;
        private System.Windows.Forms.TextBox tb_IFSC_Code;
        private System.Windows.Forms.TextBox tb_Branch;
        private System.Windows.Forms.TextBox tb_Account_No;
        private System.Windows.Forms.TextBox tb_Bank_Name;
        private System.Windows.Forms.Label lbl_Bank_Name;
        private System.Windows.Forms.Label lbl_Account_No;
        private System.Windows.Forms.Label lbl_Branch_Name;
        private System.Windows.Forms.Label lbl_IFSC_Code;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Button btn_Save;
    }
}