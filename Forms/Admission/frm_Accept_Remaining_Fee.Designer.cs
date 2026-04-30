
namespace Sarthi_Academy_Application.Forms.Admission
{
    partial class frm_Accept_Remaining_Fee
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
            this.gb_Student_Details = new System.Windows.Forms.GroupBox();
            this.btn_Search = new System.Windows.Forms.Button();
            this.tb_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Student_Name = new System.Windows.Forms.TextBox();
            this.lbl_Mobile_No = new System.Windows.Forms.Label();
            this.lbl_Student_Name = new System.Windows.Forms.Label();
            this.tb_Student_ID = new System.Windows.Forms.TextBox();
            this.lbl_Student_ID = new System.Windows.Forms.Label();
            this.dtp_Payment_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Payment_Date = new System.Windows.Forms.Label();
            this.gb_Payment_Details = new System.Windows.Forms.GroupBox();
            this.tb_Note = new System.Windows.Forms.TextBox();
            this.lbl_Note = new System.Windows.Forms.Label();
            this.lbl_Paying_Today = new System.Windows.Forms.Label();
            this.tb_Paying_Today = new System.Windows.Forms.TextBox();
            this.tb_Paid_Fee = new System.Windows.Forms.TextBox();
            this.lbl_Payment_ID = new System.Windows.Forms.Label();
            this.cmb_Payment_Mode = new System.Windows.Forms.ComboBox();
            this.tb_Remaining_Fee = new System.Windows.Forms.TextBox();
            this.tb_Total_Fee = new System.Windows.Forms.TextBox();
            this.tb_Payment_ID = new System.Windows.Forms.TextBox();
            this.lbl_Payment_Mode = new System.Windows.Forms.Label();
            this.lbl_Remaining_Fee = new System.Windows.Forms.Label();
            this.lbl_Paid_Fee = new System.Windows.Forms.Label();
            this.llbl_Total_Fee = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.gb_Student_Details.SuspendLayout();
            this.gb_Payment_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Student_Details
            // 
            this.gb_Student_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Student_Details.Controls.Add(this.btn_Search);
            this.gb_Student_Details.Controls.Add(this.tb_Mobile_No);
            this.gb_Student_Details.Controls.Add(this.tb_Student_Name);
            this.gb_Student_Details.Controls.Add(this.lbl_Mobile_No);
            this.gb_Student_Details.Controls.Add(this.lbl_Student_Name);
            this.gb_Student_Details.Controls.Add(this.tb_Student_ID);
            this.gb_Student_Details.Controls.Add(this.lbl_Student_ID);
            this.gb_Student_Details.Location = new System.Drawing.Point(9, 13);
            this.gb_Student_Details.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Student_Details.Name = "gb_Student_Details";
            this.gb_Student_Details.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Student_Details.Size = new System.Drawing.Size(974, 124);
            this.gb_Student_Details.TabIndex = 1;
            this.gb_Student_Details.TabStop = false;
            this.gb_Student_Details.Text = "Student Details";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(424, 26);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(105, 30);
            this.btn_Search.TabIndex = 3;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // tb_Mobile_No
            // 
            this.tb_Mobile_No.Enabled = false;
            this.tb_Mobile_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Mobile_No.Location = new System.Drawing.Point(696, 27);
            this.tb_Mobile_No.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Mobile_No.MaxLength = 10;
            this.tb_Mobile_No.Name = "tb_Mobile_No";
            this.tb_Mobile_No.Size = new System.Drawing.Size(267, 29);
            this.tb_Mobile_No.TabIndex = 5;
            this.tb_Mobile_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Student_Name
            // 
            this.tb_Student_Name.Enabled = false;
            this.tb_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_Name.Location = new System.Drawing.Point(156, 74);
            this.tb_Student_Name.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_Name.MaxLength = 80;
            this.tb_Student_Name.Name = "tb_Student_Name";
            this.tb_Student_Name.Size = new System.Drawing.Size(262, 27);
            this.tb_Student_Name.TabIndex = 4;
            this.tb_Student_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Text);
            // 
            // lbl_Mobile_No
            // 
            this.lbl_Mobile_No.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Mobile_No.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Mobile_No.Location = new System.Drawing.Point(554, 28);
            this.lbl_Mobile_No.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Mobile_No.Name = "lbl_Mobile_No";
            this.lbl_Mobile_No.Size = new System.Drawing.Size(132, 28);
            this.lbl_Mobile_No.TabIndex = 10;
            this.lbl_Mobile_No.Text = "Mobile No";
            // 
            // lbl_Student_Name
            // 
            this.lbl_Student_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_Name.Location = new System.Drawing.Point(13, 73);
            this.lbl_Student_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_Name.Name = "lbl_Student_Name";
            this.lbl_Student_Name.Size = new System.Drawing.Size(128, 28);
            this.lbl_Student_Name.TabIndex = 9;
            this.lbl_Student_Name.Text = "Student Name";
            // 
            // tb_Student_ID
            // 
            this.tb_Student_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_ID.Location = new System.Drawing.Point(156, 27);
            this.tb_Student_ID.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_ID.MaxLength = 6;
            this.tb_Student_ID.Name = "tb_Student_ID";
            this.tb_Student_ID.Size = new System.Drawing.Size(262, 29);
            this.tb_Student_ID.TabIndex = 2;
            this.tb_Student_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Student_ID
            // 
            this.lbl_Student_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_ID.Location = new System.Drawing.Point(13, 26);
            this.lbl_Student_ID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_ID.Name = "lbl_Student_ID";
            this.lbl_Student_ID.Size = new System.Drawing.Size(128, 28);
            this.lbl_Student_ID.TabIndex = 4;
            this.lbl_Student_ID.Text = "Student ID";
            // 
            // dtp_Payment_Date
            // 
            this.dtp_Payment_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Payment_Date.Location = new System.Drawing.Point(694, 33);
            this.dtp_Payment_Date.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_Payment_Date.Name = "dtp_Payment_Date";
            this.dtp_Payment_Date.Size = new System.Drawing.Size(267, 29);
            this.dtp_Payment_Date.TabIndex = 11;
            // 
            // lbl_Payment_Date
            // 
            this.lbl_Payment_Date.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_Date.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Payment_Date.Location = new System.Drawing.Point(552, 34);
            this.lbl_Payment_Date.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Payment_Date.Name = "lbl_Payment_Date";
            this.lbl_Payment_Date.Size = new System.Drawing.Size(128, 28);
            this.lbl_Payment_Date.TabIndex = 5;
            this.lbl_Payment_Date.Text = "Payment Date";
            // 
            // gb_Payment_Details
            // 
            this.gb_Payment_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Payment_Details.Controls.Add(this.tb_Note);
            this.gb_Payment_Details.Controls.Add(this.lbl_Note);
            this.gb_Payment_Details.Controls.Add(this.lbl_Paying_Today);
            this.gb_Payment_Details.Controls.Add(this.tb_Paying_Today);
            this.gb_Payment_Details.Controls.Add(this.tb_Paid_Fee);
            this.gb_Payment_Details.Controls.Add(this.lbl_Payment_ID);
            this.gb_Payment_Details.Controls.Add(this.dtp_Payment_Date);
            this.gb_Payment_Details.Controls.Add(this.cmb_Payment_Mode);
            this.gb_Payment_Details.Controls.Add(this.lbl_Payment_Date);
            this.gb_Payment_Details.Controls.Add(this.tb_Remaining_Fee);
            this.gb_Payment_Details.Controls.Add(this.tb_Total_Fee);
            this.gb_Payment_Details.Controls.Add(this.tb_Payment_ID);
            this.gb_Payment_Details.Controls.Add(this.lbl_Payment_Mode);
            this.gb_Payment_Details.Controls.Add(this.lbl_Remaining_Fee);
            this.gb_Payment_Details.Controls.Add(this.lbl_Paid_Fee);
            this.gb_Payment_Details.Controls.Add(this.llbl_Total_Fee);
            this.gb_Payment_Details.Location = new System.Drawing.Point(11, 141);
            this.gb_Payment_Details.Margin = new System.Windows.Forms.Padding(2);
            this.gb_Payment_Details.Name = "gb_Payment_Details";
            this.gb_Payment_Details.Padding = new System.Windows.Forms.Padding(2);
            this.gb_Payment_Details.Size = new System.Drawing.Size(970, 355);
            this.gb_Payment_Details.TabIndex = 6;
            this.gb_Payment_Details.TabStop = false;
            this.gb_Payment_Details.Text = "Payment Details";
            // 
            // tb_Note
            // 
            this.tb_Note.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Note.Location = new System.Drawing.Point(694, 275);
            this.tb_Note.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Note.MaxLength = 100;
            this.tb_Note.Multiline = true;
            this.tb_Note.Name = "tb_Note";
            this.tb_Note.Size = new System.Drawing.Size(267, 69);
            this.tb_Note.TabIndex = 76;
            // 
            // lbl_Note
            // 
            this.lbl_Note.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Note.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Note.Location = new System.Drawing.Point(552, 280);
            this.lbl_Note.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Size = new System.Drawing.Size(128, 30);
            this.lbl_Note.TabIndex = 77;
            this.lbl_Note.Text = "Note/Details";
            // 
            // lbl_Paying_Today
            // 
            this.lbl_Paying_Today.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Paying_Today.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Paying_Today.Location = new System.Drawing.Point(552, 109);
            this.lbl_Paying_Today.Name = "lbl_Paying_Today";
            this.lbl_Paying_Today.Size = new System.Drawing.Size(132, 30);
            this.lbl_Paying_Today.TabIndex = 72;
            this.lbl_Paying_Today.Text = "Paying Today";
            // 
            // tb_Paying_Today
            // 
            this.tb_Paying_Today.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Paying_Today.Location = new System.Drawing.Point(694, 109);
            this.tb_Paying_Today.MaxLength = 6;
            this.tb_Paying_Today.Name = "tb_Paying_Today";
            this.tb_Paying_Today.Size = new System.Drawing.Size(267, 30);
            this.tb_Paying_Today.TabIndex = 12;
            this.tb_Paying_Today.Text = "0";
            this.tb_Paying_Today.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Paid_Fee
            // 
            this.tb_Paid_Fee.Enabled = false;
            this.tb_Paid_Fee.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Paid_Fee.Location = new System.Drawing.Point(154, 193);
            this.tb_Paid_Fee.MaxLength = 6;
            this.tb_Paid_Fee.Name = "tb_Paid_Fee";
            this.tb_Paid_Fee.Size = new System.Drawing.Size(271, 30);
            this.tb_Paid_Fee.TabIndex = 9;
            this.tb_Paid_Fee.Text = "0";
            this.tb_Paid_Fee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Payment_ID
            // 
            this.lbl_Payment_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Payment_ID.Location = new System.Drawing.Point(10, 32);
            this.lbl_Payment_ID.Name = "lbl_Payment_ID";
            this.lbl_Payment_ID.Size = new System.Drawing.Size(137, 30);
            this.lbl_Payment_ID.TabIndex = 69;
            this.lbl_Payment_ID.Text = "Payment ID";
            // 
            // cmb_Payment_Mode
            // 
            this.cmb_Payment_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Payment_Mode.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Payment_Mode.FormattingEnabled = true;
            this.cmb_Payment_Mode.Items.AddRange(new object[] {
            "ONLINE",
            "OFFLINE"});
            this.cmb_Payment_Mode.Location = new System.Drawing.Point(694, 193);
            this.cmb_Payment_Mode.Name = "cmb_Payment_Mode";
            this.cmb_Payment_Mode.Size = new System.Drawing.Size(267, 32);
            this.cmb_Payment_Mode.TabIndex = 13;
            // 
            // tb_Remaining_Fee
            // 
            this.tb_Remaining_Fee.Enabled = false;
            this.tb_Remaining_Fee.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Remaining_Fee.Location = new System.Drawing.Point(154, 280);
            this.tb_Remaining_Fee.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Remaining_Fee.MaxLength = 6;
            this.tb_Remaining_Fee.Name = "tb_Remaining_Fee";
            this.tb_Remaining_Fee.Size = new System.Drawing.Size(271, 30);
            this.tb_Remaining_Fee.TabIndex = 10;
            this.tb_Remaining_Fee.Text = "0";
            this.tb_Remaining_Fee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Total_Fee
            // 
            this.tb_Total_Fee.Enabled = false;
            this.tb_Total_Fee.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Total_Fee.Location = new System.Drawing.Point(153, 109);
            this.tb_Total_Fee.MaxLength = 6;
            this.tb_Total_Fee.Name = "tb_Total_Fee";
            this.tb_Total_Fee.Size = new System.Drawing.Size(271, 30);
            this.tb_Total_Fee.TabIndex = 8;
            this.tb_Total_Fee.Text = "0";
            this.tb_Total_Fee.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // tb_Payment_ID
            // 
            this.tb_Payment_ID.Enabled = false;
            this.tb_Payment_ID.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Payment_ID.Location = new System.Drawing.Point(154, 32);
            this.tb_Payment_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Payment_ID.MaxLength = 6;
            this.tb_Payment_ID.Name = "tb_Payment_ID";
            this.tb_Payment_ID.Size = new System.Drawing.Size(271, 30);
            this.tb_Payment_ID.TabIndex = 7;
            this.tb_Payment_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Numeric);
            // 
            // lbl_Payment_Mode
            // 
            this.lbl_Payment_Mode.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_Mode.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Payment_Mode.Location = new System.Drawing.Point(552, 193);
            this.lbl_Payment_Mode.Name = "lbl_Payment_Mode";
            this.lbl_Payment_Mode.Size = new System.Drawing.Size(132, 30);
            this.lbl_Payment_Mode.TabIndex = 64;
            this.lbl_Payment_Mode.Text = "Payment Mode";
            // 
            // lbl_Remaining_Fee
            // 
            this.lbl_Remaining_Fee.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Remaining_Fee.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Remaining_Fee.Location = new System.Drawing.Point(10, 285);
            this.lbl_Remaining_Fee.Name = "lbl_Remaining_Fee";
            this.lbl_Remaining_Fee.Size = new System.Drawing.Size(137, 30);
            this.lbl_Remaining_Fee.TabIndex = 63;
            this.lbl_Remaining_Fee.Text = "Remaining Fee";
            // 
            // lbl_Paid_Fee
            // 
            this.lbl_Paid_Fee.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Paid_Fee.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Paid_Fee.Location = new System.Drawing.Point(11, 193);
            this.lbl_Paid_Fee.Name = "lbl_Paid_Fee";
            this.lbl_Paid_Fee.Size = new System.Drawing.Size(137, 30);
            this.lbl_Paid_Fee.TabIndex = 62;
            this.lbl_Paid_Fee.Text = "Paid Fee";
            // 
            // llbl_Total_Fee
            // 
            this.llbl_Total_Fee.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbl_Total_Fee.ForeColor = System.Drawing.Color.MediumBlue;
            this.llbl_Total_Fee.Location = new System.Drawing.Point(10, 109);
            this.llbl_Total_Fee.Name = "llbl_Total_Fee";
            this.llbl_Total_Fee.Size = new System.Drawing.Size(137, 30);
            this.llbl_Total_Fee.TabIndex = 61;
            this.llbl_Total_Fee.Text = "Total Fee";
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save.Location = new System.Drawing.Point(440, 502);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(160, 54);
            this.btn_Save.TabIndex = 14;
            this.btn_Save.Text = "Update";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // frm_Accept_Remaining_Fee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.gb_Payment_Details);
            this.Controls.Add(this.gb_Student_Details);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Accept_Remaining_Fee";
            this.Load += new System.EventHandler(this.frm_Accept_Remaining_Fee_Load);
            this.gb_Student_Details.ResumeLayout(false);
            this.gb_Student_Details.PerformLayout();
            this.gb_Payment_Details.ResumeLayout(false);
            this.gb_Payment_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Student_Details;
        private System.Windows.Forms.TextBox tb_Mobile_No;
        private System.Windows.Forms.TextBox tb_Student_Name;
        private System.Windows.Forms.Label lbl_Mobile_No;
        private System.Windows.Forms.Label lbl_Student_Name;
        private System.Windows.Forms.DateTimePicker dtp_Payment_Date;
        private System.Windows.Forms.TextBox tb_Student_ID;
        private System.Windows.Forms.Label lbl_Payment_Date;
        private System.Windows.Forms.Label lbl_Student_ID;
        private System.Windows.Forms.GroupBox gb_Payment_Details;
        private System.Windows.Forms.Label lbl_Payment_ID;
        private System.Windows.Forms.ComboBox cmb_Payment_Mode;
        private System.Windows.Forms.TextBox tb_Remaining_Fee;
        private System.Windows.Forms.TextBox tb_Total_Fee;
        private System.Windows.Forms.TextBox tb_Payment_ID;
        private System.Windows.Forms.Label lbl_Payment_Mode;
        private System.Windows.Forms.Label lbl_Remaining_Fee;
        private System.Windows.Forms.Label lbl_Paid_Fee;
        private System.Windows.Forms.Label llbl_Total_Fee;
        private System.Windows.Forms.Label lbl_Paying_Today;
        private System.Windows.Forms.TextBox tb_Paying_Today;
        private System.Windows.Forms.TextBox tb_Paid_Fee;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.TextBox tb_Note;
        private System.Windows.Forms.Label lbl_Note;
    }
}