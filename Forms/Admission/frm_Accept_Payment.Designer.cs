
namespace Sarthi_Academy_Application.Forms.Admission
{
    partial class frm_Accept_Payment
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
            this.gb_Payment_Details = new System.Windows.Forms.GroupBox();
            this.tb_Payment_ID = new System.Windows.Forms.TextBox();
            this.lbl_Payment_ID = new System.Windows.Forms.Label();
            this.tb_Note = new System.Windows.Forms.TextBox();
            this.lbl_Note = new System.Windows.Forms.Label();
            this.cmb_Payment_Mode = new System.Windows.Forms.ComboBox();
            this.tb_Paid_Fee = new System.Windows.Forms.TextBox();
            this.tb_Total_Fee = new System.Windows.Forms.TextBox();
            this.lbl_Payment_Mode = new System.Windows.Forms.Label();
            this.lbl_Paid_Fee = new System.Windows.Forms.Label();
            this.llbl_Total_Fee = new System.Windows.Forms.Label();
            this.gb_Course_Details = new System.Windows.Forms.GroupBox();
            this.cmb_Batch_Name = new System.Windows.Forms.ComboBox();
            this.lbl_Batch_Name = new System.Windows.Forms.Label();
            this.btn_Add = new System.Windows.Forms.Button();
            this.cmb_Course_Name = new System.Windows.Forms.ComboBox();
            this.dgv_Course_Details = new System.Windows.Forms.DataGridView();
            this.tb_Course_Fee = new System.Windows.Forms.TextBox();
            this.lbl_Course_Fee = new System.Windows.Forms.Label();
            this.lbl_Course_Name = new System.Windows.Forms.Label();
            this.gb_Student_Details = new System.Windows.Forms.GroupBox();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.cmb_Subject = new System.Windows.Forms.ComboBox();
            this.lbl_Subject = new System.Windows.Forms.Label();
            this.lbl_Standard = new System.Windows.Forms.Label();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Student_Name = new System.Windows.Forms.TextBox();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_Student_Name = new System.Windows.Forms.Label();
            this.dtp_Date_Of_Payment = new System.Windows.Forms.DateTimePicker();
            this.tb_Student_ID = new System.Windows.Forms.TextBox();
            this.lbl_Date_Of_Payment = new System.Windows.Forms.Label();
            this.lbl_Student_ID = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.gb_Payment_Details.SuspendLayout();
            this.gb_Course_Details.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Course_Details)).BeginInit();
            this.gb_Student_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Payment_Details
            // 
            this.gb_Payment_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Payment_Details.Controls.Add(this.tb_Payment_ID);
            this.gb_Payment_Details.Controls.Add(this.lbl_Payment_ID);
            this.gb_Payment_Details.Controls.Add(this.tb_Note);
            this.gb_Payment_Details.Controls.Add(this.lbl_Note);
            this.gb_Payment_Details.Controls.Add(this.cmb_Payment_Mode);
            this.gb_Payment_Details.Controls.Add(this.tb_Paid_Fee);
            this.gb_Payment_Details.Controls.Add(this.tb_Total_Fee);
            this.gb_Payment_Details.Controls.Add(this.lbl_Payment_Mode);
            this.gb_Payment_Details.Controls.Add(this.lbl_Paid_Fee);
            this.gb_Payment_Details.Controls.Add(this.llbl_Total_Fee);
            this.gb_Payment_Details.Location = new System.Drawing.Point(488, 170);
            this.gb_Payment_Details.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Payment_Details.Name = "gb_Payment_Details";
            this.gb_Payment_Details.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Payment_Details.Size = new System.Drawing.Size(496, 333);
            this.gb_Payment_Details.TabIndex = 11;
            this.gb_Payment_Details.TabStop = false;
            this.gb_Payment_Details.Text = "Payment Details";
            // 
            // tb_Payment_ID
            // 
            this.tb_Payment_ID.Enabled = false;
            this.tb_Payment_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Payment_ID.Location = new System.Drawing.Point(190, 17);
            this.tb_Payment_ID.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Payment_ID.MaxLength = 6;
            this.tb_Payment_ID.Name = "tb_Payment_ID";
            this.tb_Payment_ID.Size = new System.Drawing.Size(285, 29);
            this.tb_Payment_ID.TabIndex = 14;
            this.tb_Payment_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Payment_ID
            // 
            this.lbl_Payment_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Payment_ID.Location = new System.Drawing.Point(15, 17);
            this.lbl_Payment_ID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Payment_ID.Name = "lbl_Payment_ID";
            this.lbl_Payment_ID.Size = new System.Drawing.Size(133, 29);
            this.lbl_Payment_ID.TabIndex = 77;
            this.lbl_Payment_ID.Text = "Payment ID";
            // 
            // tb_Note
            // 
            this.tb_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Note.Location = new System.Drawing.Point(190, 223);
            this.tb_Note.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Note.MaxLength = 100;
            this.tb_Note.Multiline = true;
            this.tb_Note.Name = "tb_Note";
            this.tb_Note.Size = new System.Drawing.Size(285, 102);
            this.tb_Note.TabIndex = 18;
            // 
            // lbl_Note
            // 
            this.lbl_Note.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Note.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Note.Location = new System.Drawing.Point(15, 252);
            this.lbl_Note.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Size = new System.Drawing.Size(128, 33);
            this.lbl_Note.TabIndex = 75;
            this.lbl_Note.Text = "Note/Details";
            // 
            // cmb_Payment_Mode
            // 
            this.cmb_Payment_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Payment_Mode.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Payment_Mode.FormattingEnabled = true;
            this.cmb_Payment_Mode.ItemHeight = 24;
            this.cmb_Payment_Mode.Items.AddRange(new object[] {
            "ONLINE",
            "OFFLINE"});
            this.cmb_Payment_Mode.Location = new System.Drawing.Point(190, 171);
            this.cmb_Payment_Mode.Name = "cmb_Payment_Mode";
            this.cmb_Payment_Mode.Size = new System.Drawing.Size(285, 32);
            this.cmb_Payment_Mode.TabIndex = 17;
            // 
            // tb_Paid_Fee
            // 
            this.tb_Paid_Fee.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Paid_Fee.Location = new System.Drawing.Point(190, 118);
            this.tb_Paid_Fee.MaxLength = 6;
            this.tb_Paid_Fee.Name = "tb_Paid_Fee";
            this.tb_Paid_Fee.Size = new System.Drawing.Size(285, 30);
            this.tb_Paid_Fee.TabIndex = 16;
            this.tb_Paid_Fee.Text = "0";
            this.tb_Paid_Fee.Enter += new System.EventHandler(this.tb_Paying_Fee_Enter);
            this.tb_Paid_Fee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            this.tb_Paid_Fee.Leave += new System.EventHandler(this.tb_Paying_Fee_Leave);
            // 
            // tb_Total_Fee
            // 
            this.tb_Total_Fee.Enabled = false;
            this.tb_Total_Fee.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Total_Fee.Location = new System.Drawing.Point(190, 65);
            this.tb_Total_Fee.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Total_Fee.MaxLength = 6;
            this.tb_Total_Fee.Name = "tb_Total_Fee";
            this.tb_Total_Fee.Size = new System.Drawing.Size(285, 30);
            this.tb_Total_Fee.TabIndex = 15;
            this.tb_Total_Fee.Text = "0";
            this.tb_Total_Fee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Payment_Mode
            // 
            this.lbl_Payment_Mode.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_Mode.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Payment_Mode.Location = new System.Drawing.Point(15, 171);
            this.lbl_Payment_Mode.Name = "lbl_Payment_Mode";
            this.lbl_Payment_Mode.Size = new System.Drawing.Size(133, 32);
            this.lbl_Payment_Mode.TabIndex = 64;
            this.lbl_Payment_Mode.Text = "Payment Mode";
            // 
            // lbl_Paid_Fee
            // 
            this.lbl_Paid_Fee.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Paid_Fee.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Paid_Fee.Location = new System.Drawing.Point(15, 118);
            this.lbl_Paid_Fee.Name = "lbl_Paid_Fee";
            this.lbl_Paid_Fee.Size = new System.Drawing.Size(133, 30);
            this.lbl_Paid_Fee.TabIndex = 62;
            this.lbl_Paid_Fee.Text = "Paid Fee";
            // 
            // llbl_Total_Fee
            // 
            this.llbl_Total_Fee.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbl_Total_Fee.ForeColor = System.Drawing.Color.MediumBlue;
            this.llbl_Total_Fee.Location = new System.Drawing.Point(15, 65);
            this.llbl_Total_Fee.Name = "llbl_Total_Fee";
            this.llbl_Total_Fee.Size = new System.Drawing.Size(133, 30);
            this.llbl_Total_Fee.TabIndex = 61;
            this.llbl_Total_Fee.Text = "Total Fee";
            // 
            // gb_Course_Details
            // 
            this.gb_Course_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Course_Details.Controls.Add(this.cmb_Batch_Name);
            this.gb_Course_Details.Controls.Add(this.lbl_Batch_Name);
            this.gb_Course_Details.Controls.Add(this.btn_Add);
            this.gb_Course_Details.Controls.Add(this.cmb_Course_Name);
            this.gb_Course_Details.Controls.Add(this.dgv_Course_Details);
            this.gb_Course_Details.Controls.Add(this.tb_Course_Fee);
            this.gb_Course_Details.Controls.Add(this.lbl_Course_Fee);
            this.gb_Course_Details.Controls.Add(this.lbl_Course_Name);
            this.gb_Course_Details.Location = new System.Drawing.Point(9, 170);
            this.gb_Course_Details.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Course_Details.Name = "gb_Course_Details";
            this.gb_Course_Details.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Course_Details.Size = new System.Drawing.Size(474, 333);
            this.gb_Course_Details.TabIndex = 8;
            this.gb_Course_Details.TabStop = false;
            this.gb_Course_Details.Text = "Course Details";
            // 
            // cmb_Batch_Name
            // 
            this.cmb_Batch_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Batch_Name.Enabled = false;
            this.cmb_Batch_Name.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Batch_Name.FormattingEnabled = true;
            this.cmb_Batch_Name.ItemHeight = 24;
            this.cmb_Batch_Name.Location = new System.Drawing.Point(168, 63);
            this.cmb_Batch_Name.Name = "cmb_Batch_Name";
            this.cmb_Batch_Name.Size = new System.Drawing.Size(197, 32);
            this.cmb_Batch_Name.TabIndex = 63;
            // 
            // lbl_Batch_Name
            // 
            this.lbl_Batch_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Batch_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Batch_Name.Location = new System.Drawing.Point(24, 65);
            this.lbl_Batch_Name.Name = "lbl_Batch_Name";
            this.lbl_Batch_Name.Size = new System.Drawing.Size(129, 30);
            this.lbl_Batch_Name.TabIndex = 62;
            this.lbl_Batch_Name.Text = "Batch Name";
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Add.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Add.Location = new System.Drawing.Point(388, 44);
            this.btn_Add.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(69, 53);
            this.btn_Add.TabIndex = 12;
            this.btn_Add.Text = "Add";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // cmb_Course_Name
            // 
            this.cmb_Course_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Course_Name.Enabled = false;
            this.cmb_Course_Name.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Course_Name.FormattingEnabled = true;
            this.cmb_Course_Name.ItemHeight = 24;
            this.cmb_Course_Name.Location = new System.Drawing.Point(168, 15);
            this.cmb_Course_Name.Name = "cmb_Course_Name";
            this.cmb_Course_Name.Size = new System.Drawing.Size(197, 32);
            this.cmb_Course_Name.TabIndex = 9;
            this.cmb_Course_Name.SelectedIndexChanged += new System.EventHandler(this.cmb_Course_Name_SelectedIndexChanged);
            // 
            // dgv_Course_Details
            // 
            this.dgv_Course_Details.AllowUserToAddRows = false;
            this.dgv_Course_Details.AllowUserToDeleteRows = false;
            this.dgv_Course_Details.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Course_Details.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Course_Details.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgv_Course_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Course_Details.Location = new System.Drawing.Point(16, 148);
            this.dgv_Course_Details.Name = "dgv_Course_Details";
            this.dgv_Course_Details.ReadOnly = true;
            this.dgv_Course_Details.Size = new System.Drawing.Size(441, 170);
            this.dgv_Course_Details.TabIndex = 13;
            // 
            // tb_Course_Fee
            // 
            this.tb_Course_Fee.Enabled = false;
            this.tb_Course_Fee.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Course_Fee.Location = new System.Drawing.Point(167, 109);
            this.tb_Course_Fee.MaxLength = 6;
            this.tb_Course_Fee.Name = "tb_Course_Fee";
            this.tb_Course_Fee.Size = new System.Drawing.Size(197, 30);
            this.tb_Course_Fee.TabIndex = 11;
            this.tb_Course_Fee.Text = "0";
            this.tb_Course_Fee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Course_Fee
            // 
            this.lbl_Course_Fee.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course_Fee.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course_Fee.Location = new System.Drawing.Point(24, 109);
            this.lbl_Course_Fee.Name = "lbl_Course_Fee";
            this.lbl_Course_Fee.Size = new System.Drawing.Size(129, 30);
            this.lbl_Course_Fee.TabIndex = 60;
            this.lbl_Course_Fee.Text = "Course Fee";
            // 
            // lbl_Course_Name
            // 
            this.lbl_Course_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course_Name.Location = new System.Drawing.Point(25, 17);
            this.lbl_Course_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Course_Name.Name = "lbl_Course_Name";
            this.lbl_Course_Name.Size = new System.Drawing.Size(128, 30);
            this.lbl_Course_Name.TabIndex = 58;
            this.lbl_Course_Name.Text = "Course Name";
            // 
            // gb_Student_Details
            // 
            this.gb_Student_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Student_Details.Controls.Add(this.cmb_Standard);
            this.gb_Student_Details.Controls.Add(this.cmb_Subject);
            this.gb_Student_Details.Controls.Add(this.lbl_Subject);
            this.gb_Student_Details.Controls.Add(this.lbl_Standard);
            this.gb_Student_Details.Controls.Add(this.tb_Mobile_No);
            this.gb_Student_Details.Controls.Add(this.tb_Student_Name);
            this.gb_Student_Details.Controls.Add(this.lbl_Mobile_No);
            this.gb_Student_Details.Controls.Add(this.lbl_Student_Name);
            this.gb_Student_Details.Controls.Add(this.dtp_Date_Of_Payment);
            this.gb_Student_Details.Controls.Add(this.tb_Student_ID);
            this.gb_Student_Details.Controls.Add(this.lbl_Date_Of_Payment);
            this.gb_Student_Details.Controls.Add(this.lbl_Student_ID);
            this.gb_Student_Details.Location = new System.Drawing.Point(9, 11);
            this.gb_Student_Details.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Student_Details.Name = "gb_Student_Details";
            this.gb_Student_Details.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Student_Details.Size = new System.Drawing.Size(974, 155);
            this.gb_Student_Details.TabIndex = 1;
            this.gb_Student_Details.TabStop = false;
            this.gb_Student_Details.Text = "Student Details";
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Items.AddRange(new object[] {
            "11th",
            "12th"});
            this.cmb_Standard.Location = new System.Drawing.Point(175, 111);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(262, 33);
            this.cmb_Standard.TabIndex = 4;
            this.cmb_Standard.SelectedIndexChanged += new System.EventHandler(this.cmb_Standard_SelectedIndexChanged);
            // 
            // cmb_Subject
            // 
            this.cmb_Subject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Subject.Enabled = false;
            this.cmb_Subject.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Subject.FormattingEnabled = true;
            this.cmb_Subject.Items.AddRange(new object[] {
            "PCM",
            "PCB",
            "PCMB",
            "ALL"});
            this.cmb_Subject.Location = new System.Drawing.Point(712, 111);
            this.cmb_Subject.Name = "cmb_Subject";
            this.cmb_Subject.Size = new System.Drawing.Size(224, 33);
            this.cmb_Subject.TabIndex = 7;
            this.cmb_Subject.SelectedIndexChanged += new System.EventHandler(this.cmb_Subject_SelectedIndexChanged);
            // 
            // lbl_Subject
            // 
            this.lbl_Subject.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Subject.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Subject.Location = new System.Drawing.Point(526, 111);
            this.lbl_Subject.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Subject.Name = "lbl_Subject";
            this.lbl_Subject.Size = new System.Drawing.Size(117, 33);
            this.lbl_Subject.TabIndex = 131;
            this.lbl_Subject.Text = "Subject";
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(32, 111);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(118, 33);
            this.lbl_Standard.TabIndex = 130;
            this.lbl_Standard.Text = "Standard";
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Enabled = false;
            this.tb_Mobile_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(712, 70);
            this.tb_Mobile_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Mobile_No.MaxLength = 10;
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(224, 29);
            this.tb_Mobile_No.TabIndex = 6;
            this.tb_Mobile_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Student_Name
            // 
            this.tb_Student_Name.Enabled = false;
            this.tb_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_Name.Location = new System.Drawing.Point(176, 70);
            this.tb_Student_Name.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_Name.MaxLength = 80;
            this.tb_Student_Name.Name = "tb_Student_Name";
            this.tb_Student_Name.Size = new System.Drawing.Size(262, 27);
            this.tb_Student_Name.TabIndex = 3;
            this.tb_Student_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Mobile_No.Location = new System.Drawing.Point(526, 69);
            this.lbl_Mobile_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(104, 28);
            this.lbl_Mobile_No.TabIndex = 10;
            this.lbl_Mobile_No.Text = "Mobile No";
            // 
            // lbl_Student_Name
            // 
            this.lbl_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_Name.Location = new System.Drawing.Point(33, 69);
            this.lbl_Student_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_Name.Name = "lbl_Student_Name";
            this.lbl_Student_Name.Size = new System.Drawing.Size(128, 28);
            this.lbl_Student_Name.TabIndex = 9;
            this.lbl_Student_Name.Text = "Student Name";
            // 
            // dtp_Date_Of_Payment
            // 
            this.dtp_Date_Of_Payment.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date_Of_Payment.Location = new System.Drawing.Point(712, 26);
            this.dtp_Date_Of_Payment.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_Date_Of_Payment.Name = "dtp_Date_Of_Payment";
            this.dtp_Date_Of_Payment.Size = new System.Drawing.Size(224, 29);
            this.dtp_Date_Of_Payment.TabIndex = 5;
            // 
            // tb_Student_ID
            // 
            this.tb_Student_ID.Enabled = false;
            this.tb_Student_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_ID.Location = new System.Drawing.Point(176, 27);
            this.tb_Student_ID.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_ID.MaxLength = 6;
            this.tb_Student_ID.Name = "tb_Student_ID";
            this.tb_Student_ID.Size = new System.Drawing.Size(262, 29);
            this.tb_Student_ID.TabIndex = 2;
            this.tb_Student_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Date_Of_Payment
            // 
            this.lbl_Date_Of_Payment.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date_Of_Payment.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Date_Of_Payment.Location = new System.Drawing.Point(526, 27);
            this.lbl_Date_Of_Payment.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Date_Of_Payment.Name = "lbl_Date_Of_Payment";
            this.lbl_Date_Of_Payment.Size = new System.Drawing.Size(154, 28);
            this.lbl_Date_Of_Payment.TabIndex = 5;
            this.lbl_Date_Of_Payment.Text = "Date Of Payment";
            // 
            // lbl_Student_ID
            // 
            this.lbl_Student_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_ID.Location = new System.Drawing.Point(33, 26);
            this.lbl_Student_ID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_ID.Name = "lbl_Student_ID";
            this.lbl_Student_ID.Size = new System.Drawing.Size(128, 28);
            this.lbl_Student_ID.TabIndex = 4;
            this.lbl_Student_ID.Text = "Student ID";
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save.Location = new System.Drawing.Point(431, 509);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(164, 55);
            this.btn_Save.TabIndex = 19;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // frm_Accept_Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.gb_Payment_Details);
            this.Controls.Add(this.gb_Course_Details);
            this.Controls.Add(this.gb_Student_Details);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_Accept_Payment";
            this.Load += new System.EventHandler(this.frm_Accept_Payment_Load);
            this.Shown += new System.EventHandler(this.frm_Accept_Payment_Shown);
            this.gb_Payment_Details.ResumeLayout(false);
            this.gb_Payment_Details.PerformLayout();
            this.gb_Course_Details.ResumeLayout(false);
            this.gb_Course_Details.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Course_Details)).EndInit();
            this.gb_Student_Details.ResumeLayout(false);
            this.gb_Student_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Payment_Details;
        private System.Windows.Forms.GroupBox gb_Course_Details;
        private System.Windows.Forms.GroupBox gb_Student_Details;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.DateTimePicker dtp_Date_Of_Payment;
        private System.Windows.Forms.TextBox tb_Student_ID;
        private System.Windows.Forms.Label lbl_Date_Of_Payment;
        private System.Windows.Forms.Label lbl_Student_ID;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.TextBox tb_Student_Name;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_Student_Name;
        private System.Windows.Forms.Label lbl_Course_Name;
        private System.Windows.Forms.TextBox tb_Course_Fee;
        private System.Windows.Forms.Label lbl_Course_Fee;
        private System.Windows.Forms.DataGridView dgv_Course_Details;
        private System.Windows.Forms.Label lbl_Payment_Mode;
        private System.Windows.Forms.Label lbl_Paid_Fee;
        private System.Windows.Forms.Label llbl_Total_Fee;
        private System.Windows.Forms.TextBox tb_Paid_Fee;
        private System.Windows.Forms.TextBox tb_Total_Fee;
        private System.Windows.Forms.ComboBox cmb_Payment_Mode;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.ComboBox cmb_Course_Name;
        private System.Windows.Forms.TextBox tb_Note;
        private System.Windows.Forms.Label lbl_Note;
        private System.Windows.Forms.TextBox tb_Payment_ID;
        private System.Windows.Forms.Label lbl_Payment_ID;
        private System.Windows.Forms.Label lbl_Batch_Name;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.ComboBox cmb_Subject;
        private System.Windows.Forms.Label lbl_Subject;
        private System.Windows.Forms.Label lbl_Standard;
        private System.Windows.Forms.ComboBox cmb_Batch_Name;
    }
}