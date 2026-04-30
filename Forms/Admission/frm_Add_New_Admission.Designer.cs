
namespace Sarthi_Academy_Application.Forms.Admission
{
    partial class frm_Add_New_Admission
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
            this.btn_Save_and_Next = new System.Windows.Forms.Button();
            this.gb_Personal_Details = new System.Windows.Forms.GroupBox();
            this.dtp_DOB = new System.Windows.Forms.DateTimePicker();
            this.tb_Adhar_No = new System.Windows.Forms.TextBox();
            this.tb_Alternate_Mob_No = new System.Windows.Forms.TextBox();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Mothers_Name = new System.Windows.Forms.TextBox();
            this.tb_Student_Name = new System.Windows.Forms.TextBox();
            this.lbl_Adhar_No = new System.Windows.Forms.Label();
            this.lbl_Alternate_Mob_No = new System.Windows.Forms.Label();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_DOB = new System.Windows.Forms.Label();
            this.lbl_Mothers_Name = new System.Windows.Forms.Label();
            this.lbl_Student_Name = new System.Windows.Forms.Label();
            this.gb_10th = new System.Windows.Forms.GroupBox();
            this.cmb_School_Name = new System.Windows.Forms.ComboBox();
            this.tb_10th_Board = new System.Windows.Forms.TextBox();
            this.tb_10th_Seat_No = new System.Windows.Forms.TextBox();
            this.tb_10th_Marks = new System.Windows.Forms.TextBox();
            this.lbl_School_Name = new System.Windows.Forms.Label();
            this.lbl_Board = new System.Windows.Forms.Label();
            this.lbl_Seat_No = new System.Windows.Forms.Label();
            this.lbl_10th_Marks = new System.Windows.Forms.Label();
            this.gb_11th = new System.Windows.Forms.GroupBox();
            this.cmb_College_Name = new System.Windows.Forms.ComboBox();
            this.tb_11th_Board = new System.Windows.Forms.TextBox();
            this.tb_11th_Seat_No = new System.Windows.Forms.TextBox();
            this.tb_11th_Marks = new System.Windows.Forms.TextBox();
            this.lbl_College_Name = new System.Windows.Forms.Label();
            this.lbl_11th_Board = new System.Windows.Forms.Label();
            this.lbl_11th_Seat_No = new System.Windows.Forms.Label();
            this.lbl_11th_Marks = new System.Windows.Forms.Label();
            this.pnl_Add_Admission = new System.Windows.Forms.Panel();
            this.btn_Search = new System.Windows.Forms.Button();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.tb_Student_ID = new System.Windows.Forms.TextBox();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Student_ID = new System.Windows.Forms.Label();
            this.pb_Photo = new System.Windows.Forms.PictureBox();
            this.pb_Sign = new System.Windows.Forms.PictureBox();
            this.gb_Sign = new System.Windows.Forms.GroupBox();
            this.gb_Photo = new System.Windows.Forms.GroupBox();
            this.btn_Update = new System.Windows.Forms.Button();
            this.gb_Personal_Details.SuspendLayout();
            this.gb_10th.SuspendLayout();
            this.gb_11th.SuspendLayout();
            this.pnl_Add_Admission.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Photo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Sign)).BeginInit();
            this.gb_Sign.SuspendLayout();
            this.gb_Photo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(638, 515);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(153, 44);
            this.btn_Refresh.TabIndex = 24;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // btn_Save_and_Next
            // 
            this.btn_Save_and_Next.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save_and_Next.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save_and_Next.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save_and_Next.Location = new System.Drawing.Point(164, 515);
            this.btn_Save_and_Next.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save_and_Next.Name = "btn_Save_and_Next";
            this.btn_Save_and_Next.Size = new System.Drawing.Size(203, 44);
            this.btn_Save_and_Next.TabIndex = 23;
            this.btn_Save_and_Next.Text = "Save and Next";
            this.btn_Save_and_Next.UseVisualStyleBackColor = false;
            this.btn_Save_and_Next.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // gb_Personal_Details
            // 
            this.gb_Personal_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Personal_Details.Controls.Add(this.dtp_DOB);
            this.gb_Personal_Details.Controls.Add(this.tb_Adhar_No);
            this.gb_Personal_Details.Controls.Add(this.tb_Alternate_Mob_No);
            this.gb_Personal_Details.Controls.Add(this.tb_Mobile_No);
            this.gb_Personal_Details.Controls.Add(this.tb_Mothers_Name);
            this.gb_Personal_Details.Controls.Add(this.tb_Student_Name);
            this.gb_Personal_Details.Controls.Add(this.lbl_Adhar_No);
            this.gb_Personal_Details.Controls.Add(this.lbl_Alternate_Mob_No);
            this.gb_Personal_Details.Controls.Add(this.lbl_Mobile_No);
            this.gb_Personal_Details.Controls.Add(this.lbl_DOB);
            this.gb_Personal_Details.Controls.Add(this.lbl_Mothers_Name);
            this.gb_Personal_Details.Controls.Add(this.lbl_Student_Name);
            this.gb_Personal_Details.Location = new System.Drawing.Point(11, 66);
            this.gb_Personal_Details.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Personal_Details.Name = "gb_Personal_Details";
            this.gb_Personal_Details.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Personal_Details.Size = new System.Drawing.Size(974, 145);
            this.gb_Personal_Details.TabIndex = 4;
            this.gb_Personal_Details.TabStop = false;
            this.gb_Personal_Details.Text = "Personal_Details";
            // 
            // dtp_DOB
            // 
            this.dtp_DOB.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_DOB.Location = new System.Drawing.Point(157, 109);
            this.dtp_DOB.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_DOB.Name = "dtp_DOB";
            this.dtp_DOB.Size = new System.Drawing.Size(239, 27);
            this.dtp_DOB.TabIndex = 7;
            // 
            // tb_Adhar_No
            // 
            this.tb_Adhar_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Adhar_No.Location = new System.Drawing.Point(722, 106);
            this.tb_Adhar_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Adhar_No.MaxLength = 12;
            this.tb_Adhar_No.Name = "tb_Adhar_No";
            this.tb_Adhar_No.Size = new System.Drawing.Size(242, 29);
            this.tb_Adhar_No.TabIndex = 10;
            this.tb_Adhar_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Alternate_Mob_No
            // 
            this.tb_Alternate_Mob_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Alternate_Mob_No.Location = new System.Drawing.Point(722, 63);
            this.tb_Alternate_Mob_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Alternate_Mob_No.MaxLength = 10;
            this.tb_Alternate_Mob_No.Name = "tb_Alternate_Mob_No";
            this.tb_Alternate_Mob_No.Size = new System.Drawing.Size(242, 29);
            this.tb_Alternate_Mob_No.TabIndex = 9;
            this.tb_Alternate_Mob_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(722, 17);
            this.tb_Mobile_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Mobile_No.MaxLength = 10;
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(242, 29);
            this.tb_Mobile_No.TabIndex = 8;
            this.tb_Mobile_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Mothers_Name
            // 
            this.tb_Mothers_Name.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mothers_Name.Location = new System.Drawing.Point(157, 63);
            this.tb_Mothers_Name.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Mothers_Name.MaxLength = 80;
            this.tb_Mothers_Name.Name = "tb_Mothers_Name";
            this.tb_Mothers_Name.Size = new System.Drawing.Size(239, 27);
            this.tb_Mothers_Name.TabIndex = 6;
            this.tb_Mothers_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // tb_Student_Name
            // 
            this.tb_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_Name.Location = new System.Drawing.Point(157, 17);
            this.tb_Student_Name.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_Name.MaxLength = 80;
            this.tb_Student_Name.Name = "tb_Student_Name";
            this.tb_Student_Name.Size = new System.Drawing.Size(239, 27);
            this.tb_Student_Name.TabIndex = 5;
            this.tb_Student_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // lbl_Adhar_No
            // 
            this.lbl_Adhar_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Adhar_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Adhar_No.Location = new System.Drawing.Point(560, 106);
            this.lbl_Adhar_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Adhar_No.Name = "lbl_Adhar_No";
            this.lbl_Adhar_No.Size = new System.Drawing.Size(158, 28);
            this.lbl_Adhar_No.TabIndex = 5;
            this.lbl_Adhar_No.Text = "Adhar No";
            // 
            // lbl_Alternate_Mob_No
            // 
            this.lbl_Alternate_Mob_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Alternate_Mob_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Alternate_Mob_No.Location = new System.Drawing.Point(560, 61);
            this.lbl_Alternate_Mob_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Alternate_Mob_No.Name = "lbl_Alternate_Mob_No";
            this.lbl_Alternate_Mob_No.Size = new System.Drawing.Size(158, 28);
            this.lbl_Alternate_Mob_No.TabIndex = 4;
            this.lbl_Alternate_Mob_No.Text = "Alternate Mob No";
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Mobile_No.Location = new System.Drawing.Point(560, 17);
            this.lbl_Mobile_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(158, 28);
            this.lbl_Mobile_No.TabIndex = 3;
            this.lbl_Mobile_No.Text = "Mobile No";
            // 
            // lbl_DOB
            // 
            this.lbl_DOB.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DOB.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_DOB.Location = new System.Drawing.Point(20, 110);
            this.lbl_DOB.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_DOB.Name = "lbl_DOB";
            this.lbl_DOB.Size = new System.Drawing.Size(132, 27);
            this.lbl_DOB.TabIndex = 2;
            this.lbl_DOB.Text = "DOB";
            // 
            // lbl_Mothers_Name
            // 
            this.lbl_Mothers_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mothers_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Mothers_Name.Location = new System.Drawing.Point(20, 63);
            this.lbl_Mothers_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Mothers_Name.Name = "lbl_Mothers_Name";
            this.lbl_Mothers_Name.Size = new System.Drawing.Size(132, 28);
            this.lbl_Mothers_Name.TabIndex = 1;
            this.lbl_Mothers_Name.Text = "Mothers Name";
            // 
            // lbl_Student_Name
            // 
            this.lbl_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_Name.Location = new System.Drawing.Point(24, 17);
            this.lbl_Student_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_Name.Name = "lbl_Student_Name";
            this.lbl_Student_Name.Size = new System.Drawing.Size(128, 28);
            this.lbl_Student_Name.TabIndex = 0;
            this.lbl_Student_Name.Text = "Student Name";
            // 
            // gb_10th
            // 
            this.gb_10th.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_10th.Controls.Add(this.cmb_School_Name);
            this.gb_10th.Controls.Add(this.tb_10th_Board);
            this.gb_10th.Controls.Add(this.tb_10th_Seat_No);
            this.gb_10th.Controls.Add(this.tb_10th_Marks);
            this.gb_10th.Controls.Add(this.lbl_School_Name);
            this.gb_10th.Controls.Add(this.lbl_Board);
            this.gb_10th.Controls.Add(this.lbl_Seat_No);
            this.gb_10th.Controls.Add(this.lbl_10th_Marks);
            this.gb_10th.Location = new System.Drawing.Point(11, 215);
            this.gb_10th.Margin = new System.Windows.Forms.Padding(2);
            this.gb_10th.Name = "gb_10th";
            this.gb_10th.Padding = new System.Windows.Forms.Padding(2);
            this.gb_10th.Size = new System.Drawing.Size(786, 150);
            this.gb_10th.TabIndex = 11;
            this.gb_10th.TabStop = false;
            this.gb_10th.Text = "10th";
            // 
            // cmb_School_Name
            // 
            this.cmb_School_Name.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_School_Name.FormattingEnabled = true;
            this.cmb_School_Name.Items.AddRange(new object[] {
            "Potadar",
            "Mahila",
            "SGM",
            "YC"});
            this.cmb_School_Name.Location = new System.Drawing.Point(570, 86);
            this.cmb_School_Name.Name = "cmb_School_Name";
            this.cmb_School_Name.Size = new System.Drawing.Size(208, 32);
            this.cmb_School_Name.TabIndex = 15;
            this.cmb_School_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_10th_Board
            // 
            this.tb_10th_Board.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_10th_Board.Location = new System.Drawing.Point(575, 26);
            this.tb_10th_Board.Margin = new System.Windows.Forms.Padding(2);
            this.tb_10th_Board.MaxLength = 80;
            this.tb_10th_Board.Name = "tb_10th_Board";
            this.tb_10th_Board.Size = new System.Drawing.Size(203, 29);
            this.tb_10th_Board.TabIndex = 14;
            this.tb_10th_Board.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_10th_Seat_No
            // 
            this.tb_10th_Seat_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_10th_Seat_No.Location = new System.Drawing.Point(108, 90);
            this.tb_10th_Seat_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_10th_Seat_No.MaxLength = 20;
            this.tb_10th_Seat_No.Name = "tb_10th_Seat_No";
            this.tb_10th_Seat_No.Size = new System.Drawing.Size(207, 29);
            this.tb_10th_Seat_No.TabIndex = 13;
            this.tb_10th_Seat_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_10th_Marks
            // 
            this.tb_10th_Marks.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_10th_Marks.Location = new System.Drawing.Point(108, 26);
            this.tb_10th_Marks.Margin = new System.Windows.Forms.Padding(2);
            this.tb_10th_Marks.MaxLength = 6;
            this.tb_10th_Marks.Name = "tb_10th_Marks";
            this.tb_10th_Marks.Size = new System.Drawing.Size(207, 29);
            this.tb_10th_Marks.TabIndex = 12;
            this.tb_10th_Marks.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_School_Name
            // 
            this.lbl_School_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_School_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_School_Name.Location = new System.Drawing.Point(449, 90);
            this.lbl_School_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_School_Name.Name = "lbl_School_Name";
            this.lbl_School_Name.Size = new System.Drawing.Size(116, 24);
            this.lbl_School_Name.TabIndex = 3;
            this.lbl_School_Name.Text = "School Name";
            // 
            // lbl_Board
            // 
            this.lbl_Board.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Board.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Board.Location = new System.Drawing.Point(449, 26);
            this.lbl_Board.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Board.Name = "lbl_Board";
            this.lbl_Board.Size = new System.Drawing.Size(116, 28);
            this.lbl_Board.TabIndex = 2;
            this.lbl_Board.Text = "Board";
            // 
            // lbl_Seat_No
            // 
            this.lbl_Seat_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Seat_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Seat_No.Location = new System.Drawing.Point(20, 90);
            this.lbl_Seat_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Seat_No.Name = "lbl_Seat_No";
            this.lbl_Seat_No.Size = new System.Drawing.Size(80, 28);
            this.lbl_Seat_No.TabIndex = 1;
            this.lbl_Seat_No.Text = "Seat No";
            // 
            // lbl_10th_Marks
            // 
            this.lbl_10th_Marks.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_10th_Marks.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_10th_Marks.Location = new System.Drawing.Point(20, 26);
            this.lbl_10th_Marks.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_10th_Marks.Name = "lbl_10th_Marks";
            this.lbl_10th_Marks.Size = new System.Drawing.Size(80, 28);
            this.lbl_10th_Marks.TabIndex = 0;
            this.lbl_10th_Marks.Text = "Marks";
            // 
            // gb_11th
            // 
            this.gb_11th.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_11th.Controls.Add(this.cmb_College_Name);
            this.gb_11th.Controls.Add(this.tb_11th_Board);
            this.gb_11th.Controls.Add(this.tb_11th_Seat_No);
            this.gb_11th.Controls.Add(this.tb_11th_Marks);
            this.gb_11th.Controls.Add(this.lbl_College_Name);
            this.gb_11th.Controls.Add(this.lbl_11th_Board);
            this.gb_11th.Controls.Add(this.lbl_11th_Seat_No);
            this.gb_11th.Controls.Add(this.lbl_11th_Marks);
            this.gb_11th.Location = new System.Drawing.Point(11, 369);
            this.gb_11th.Margin = new System.Windows.Forms.Padding(2);
            this.gb_11th.Name = "gb_11th";
            this.gb_11th.Padding = new System.Windows.Forms.Padding(2);
            this.gb_11th.Size = new System.Drawing.Size(786, 140);
            this.gb_11th.TabIndex = 16;
            this.gb_11th.TabStop = false;
            this.gb_11th.Text = "11th";
            // 
            // cmb_College_Name
            // 
            this.cmb_College_Name.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_College_Name.FormattingEnabled = true;
            this.cmb_College_Name.Items.AddRange(new object[] {
            "YC",
            "SGM",
            "KMR"});
            this.cmb_College_Name.Location = new System.Drawing.Point(570, 95);
            this.cmb_College_Name.Name = "cmb_College_Name";
            this.cmb_College_Name.Size = new System.Drawing.Size(203, 32);
            this.cmb_College_Name.TabIndex = 20;
            this.cmb_College_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_11th_Board
            // 
            this.tb_11th_Board.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_11th_Board.Location = new System.Drawing.Point(570, 25);
            this.tb_11th_Board.Margin = new System.Windows.Forms.Padding(2);
            this.tb_11th_Board.MaxLength = 80;
            this.tb_11th_Board.Name = "tb_11th_Board";
            this.tb_11th_Board.Size = new System.Drawing.Size(203, 29);
            this.tb_11th_Board.TabIndex = 19;
            this.tb_11th_Board.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_11th_Seat_No
            // 
            this.tb_11th_Seat_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_11th_Seat_No.Location = new System.Drawing.Point(108, 98);
            this.tb_11th_Seat_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_11th_Seat_No.MaxLength = 20;
            this.tb_11th_Seat_No.Name = "tb_11th_Seat_No";
            this.tb_11th_Seat_No.Size = new System.Drawing.Size(207, 29);
            this.tb_11th_Seat_No.TabIndex = 18;
            this.tb_11th_Seat_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_AlphaNumeric);
            // 
            // tb_11th_Marks
            // 
            this.tb_11th_Marks.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_11th_Marks.Location = new System.Drawing.Point(108, 29);
            this.tb_11th_Marks.Margin = new System.Windows.Forms.Padding(2);
            this.tb_11th_Marks.MaxLength = 6;
            this.tb_11th_Marks.Name = "tb_11th_Marks";
            this.tb_11th_Marks.Size = new System.Drawing.Size(207, 29);
            this.tb_11th_Marks.TabIndex = 17;
            this.tb_11th_Marks.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_College_Name
            // 
            this.lbl_College_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_College_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_College_Name.Location = new System.Drawing.Point(446, 98);
            this.lbl_College_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_College_Name.Name = "lbl_College_Name";
            this.lbl_College_Name.Size = new System.Drawing.Size(119, 29);
            this.lbl_College_Name.TabIndex = 7;
            this.lbl_College_Name.Text = "College Name";
            // 
            // lbl_11th_Board
            // 
            this.lbl_11th_Board.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_11th_Board.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_11th_Board.Location = new System.Drawing.Point(446, 25);
            this.lbl_11th_Board.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_11th_Board.Name = "lbl_11th_Board";
            this.lbl_11th_Board.Size = new System.Drawing.Size(119, 29);
            this.lbl_11th_Board.TabIndex = 6;
            this.lbl_11th_Board.Text = "Board";
            // 
            // lbl_11th_Seat_No
            // 
            this.lbl_11th_Seat_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_11th_Seat_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_11th_Seat_No.Location = new System.Drawing.Point(20, 98);
            this.lbl_11th_Seat_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_11th_Seat_No.Name = "lbl_11th_Seat_No";
            this.lbl_11th_Seat_No.Size = new System.Drawing.Size(80, 29);
            this.lbl_11th_Seat_No.TabIndex = 5;
            this.lbl_11th_Seat_No.Text = "Seat No";
            // 
            // lbl_11th_Marks
            // 
            this.lbl_11th_Marks.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_11th_Marks.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_11th_Marks.Location = new System.Drawing.Point(20, 29);
            this.lbl_11th_Marks.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_11th_Marks.Name = "lbl_11th_Marks";
            this.lbl_11th_Marks.Size = new System.Drawing.Size(80, 28);
            this.lbl_11th_Marks.TabIndex = 4;
            this.lbl_11th_Marks.Text = "Marks";
            // 
            // pnl_Add_Admission
            // 
            this.pnl_Add_Admission.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pnl_Add_Admission.Controls.Add(this.btn_Search);
            this.pnl_Add_Admission.Controls.Add(this.dtp_Date);
            this.pnl_Add_Admission.Controls.Add(this.tb_Student_ID);
            this.pnl_Add_Admission.Controls.Add(this.lbl_Date);
            this.pnl_Add_Admission.Controls.Add(this.lbl_Student_ID);
            this.pnl_Add_Admission.Location = new System.Drawing.Point(11, 0);
            this.pnl_Add_Admission.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_Add_Admission.Name = "pnl_Add_Admission";
            this.pnl_Add_Admission.Size = new System.Drawing.Size(974, 60);
            this.pnl_Add_Admission.TabIndex = 1;
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(330, 16);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(98, 36);
            this.btn_Search.TabIndex = 4;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Visible = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // dtp_Date
            // 
            this.dtp_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(752, 19);
            this.dtp_Date.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(207, 29);
            this.dtp_Date.TabIndex = 3;
            // 
            // tb_Student_ID
            // 
            this.tb_Student_ID.Enabled = false;
            this.tb_Student_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_ID.Location = new System.Drawing.Point(136, 19);
            this.tb_Student_ID.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_ID.MaxLength = 6;
            this.tb_Student_ID.Name = "tb_Student_ID";
            this.tb_Student_ID.Size = new System.Drawing.Size(188, 29);
            this.tb_Student_ID.TabIndex = 2;
            this.tb_Student_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Date
            // 
            this.lbl_Date.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Date.Location = new System.Drawing.Point(681, 19);
            this.lbl_Date.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(67, 28);
            this.lbl_Date.TabIndex = 1;
            this.lbl_Date.Text = "Date";
            // 
            // lbl_Student_ID
            // 
            this.lbl_Student_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_ID.Location = new System.Drawing.Point(9, 19);
            this.lbl_Student_ID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_ID.Name = "lbl_Student_ID";
            this.lbl_Student_ID.Size = new System.Drawing.Size(118, 28);
            this.lbl_Student_ID.TabIndex = 0;
            this.lbl_Student_ID.Text = "Student ID";
            // 
            // pb_Photo
            // 
            this.pb_Photo.Location = new System.Drawing.Point(5, 16);
            this.pb_Photo.Name = "pb_Photo";
            this.pb_Photo.Size = new System.Drawing.Size(174, 201);
            this.pb_Photo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_Photo.TabIndex = 0;
            this.pb_Photo.TabStop = false;
            this.pb_Photo.Click += new System.EventHandler(this.pb_Photo_Click);
            // 
            // pb_Sign
            // 
            this.pb_Sign.Location = new System.Drawing.Point(5, 11);
            this.pb_Sign.Name = "pb_Sign";
            this.pb_Sign.Size = new System.Drawing.Size(174, 50);
            this.pb_Sign.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_Sign.TabIndex = 0;
            this.pb_Sign.TabStop = false;
            this.pb_Sign.Click += new System.EventHandler(this.pb_Sign_Click);
            // 
            // gb_Sign
            // 
            this.gb_Sign.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Sign.Controls.Add(this.pb_Sign);
            this.gb_Sign.Location = new System.Drawing.Point(801, 443);
            this.gb_Sign.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Sign.Name = "gb_Sign";
            this.gb_Sign.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Sign.Size = new System.Drawing.Size(184, 66);
            this.gb_Sign.TabIndex = 22;
            this.gb_Sign.TabStop = false;
            this.gb_Sign.Text = "Sign";
            // 
            // gb_Photo
            // 
            this.gb_Photo.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Photo.Controls.Add(this.pb_Photo);
            this.gb_Photo.Location = new System.Drawing.Point(801, 215);
            this.gb_Photo.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Photo.Name = "gb_Photo";
            this.gb_Photo.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Photo.Size = new System.Drawing.Size(184, 224);
            this.gb_Photo.TabIndex = 21;
            this.gb_Photo.TabStop = false;
            this.gb_Photo.Text = "Photo";
            // 
            // btn_Update
            // 
            this.btn_Update.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Update.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Update.Location = new System.Drawing.Point(123, 515);
            this.btn_Update.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(181, 44);
            this.btn_Update.TabIndex = 25;
            this.btn_Update.Text = "Update";
            this.btn_Update.UseVisualStyleBackColor = false;
            this.btn_Update.Visible = false;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // frm_Add_New_Admission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.ControlBox = false;
            this.Controls.Add(this.btn_Update);
            this.Controls.Add(this.pnl_Add_Admission);
            this.Controls.Add(this.gb_Sign);
            this.Controls.Add(this.gb_Photo);
            this.Controls.Add(this.gb_11th);
            this.Controls.Add(this.gb_10th);
            this.Controls.Add(this.gb_Personal_Details);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.btn_Save_and_Next);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Add_New_Admission";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "1";
            this.Load += new System.EventHandler(this.frm_Add_New_Admission_Load);
            this.gb_Personal_Details.ResumeLayout(false);
            this.gb_Personal_Details.PerformLayout();
            this.gb_10th.ResumeLayout(false);
            this.gb_10th.PerformLayout();
            this.gb_11th.ResumeLayout(false);
            this.gb_11th.PerformLayout();
            this.pnl_Add_Admission.ResumeLayout(false);
            this.pnl_Add_Admission.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Photo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Sign)).EndInit();
            this.gb_Sign.ResumeLayout(false);
            this.gb_Photo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Button btn_Save_and_Next;
        private System.Windows.Forms.GroupBox gb_Personal_Details;
        private System.Windows.Forms.DateTimePicker dtp_DOB;
        private System.Windows.Forms.TextBox tb_Adhar_No;
        private System.Windows.Forms.TextBox tb_Alternate_Mob_No;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.TextBox tb_Mothers_Name;
        private System.Windows.Forms.TextBox tb_Student_Name;
        private System.Windows.Forms.Label lbl_Adhar_No;
        private System.Windows.Forms.Label lbl_Alternate_Mob_No;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_DOB;
        private System.Windows.Forms.Label lbl_Mothers_Name;
        private System.Windows.Forms.Label lbl_Student_Name;
        private System.Windows.Forms.GroupBox gb_10th;
        private System.Windows.Forms.TextBox tb_10th_Board;
        private System.Windows.Forms.TextBox tb_10th_Seat_No;
        private System.Windows.Forms.TextBox tb_10th_Marks;
        private System.Windows.Forms.Label lbl_School_Name;
        private System.Windows.Forms.Label lbl_Board;
        private System.Windows.Forms.Label lbl_Seat_No;
        private System.Windows.Forms.Label lbl_10th_Marks;
        private System.Windows.Forms.GroupBox gb_11th;
        private System.Windows.Forms.TextBox tb_11th_Board;
        private System.Windows.Forms.TextBox tb_11th_Seat_No;
        private System.Windows.Forms.TextBox tb_11th_Marks;
        private System.Windows.Forms.Label lbl_College_Name;
        private System.Windows.Forms.Label lbl_11th_Board;
        private System.Windows.Forms.Label lbl_11th_Seat_No;
        private System.Windows.Forms.Label lbl_11th_Marks;
        private System.Windows.Forms.Panel pnl_Add_Admission;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.TextBox tb_Student_ID;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_Student_ID;
        private System.Windows.Forms.PictureBox pb_Photo;
        private System.Windows.Forms.PictureBox pb_Sign;
        private System.Windows.Forms.GroupBox gb_Sign;
        private System.Windows.Forms.GroupBox gb_Photo;
        private System.Windows.Forms.ComboBox cmb_School_Name;
        private System.Windows.Forms.ComboBox cmb_College_Name;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Button btn_Search;
    }
}