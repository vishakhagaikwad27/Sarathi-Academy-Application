
namespace Sarthi_Academy_Application.Forms.Course
{
    partial class frm_Update_Course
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
            this.gb_Course_Details = new System.Windows.Forms.GroupBox();
            this.btn_Search = new System.Windows.Forms.Button();
            this.cmb_Status = new System.Windows.Forms.ComboBox();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.lbl_Course_Status = new System.Windows.Forms.Label();
            this.dtp_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Months = new System.Windows.Forms.Label();
            this.tb_Note = new System.Windows.Forms.TextBox();
            this.lbl_Note = new System.Windows.Forms.Label();
            this.tb_Course_Duration = new System.Windows.Forms.TextBox();
            this.Duration = new System.Windows.Forms.Label();
            this.tb_Course_Fees = new System.Windows.Forms.TextBox();
            this.lbl_Course_Fees = new System.Windows.Forms.Label();
            this.cmb_Subject = new System.Windows.Forms.ComboBox();
            this.lbl_Subject = new System.Windows.Forms.Label();
            this.lbl_Standard = new System.Windows.Forms.Label();
            this.tb_Course_Name = new System.Windows.Forms.TextBox();
            this.lbl_Course_Name = new System.Windows.Forms.Label();
            this.tb_Course_ID = new System.Windows.Forms.TextBox();
            this.lbl_Course_ID = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.gb_Course_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // gb_Course_Details
            // 
            this.gb_Course_Details.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gb_Course_Details.Controls.Add(this.btn_Search);
            this.gb_Course_Details.Controls.Add(this.cmb_Status);
            this.gb_Course_Details.Controls.Add(this.cmb_Standard);
            this.gb_Course_Details.Controls.Add(this.lbl_Course_Status);
            this.gb_Course_Details.Controls.Add(this.dtp_Date);
            this.gb_Course_Details.Controls.Add(this.lbl_Date);
            this.gb_Course_Details.Controls.Add(this.lbl_Months);
            this.gb_Course_Details.Controls.Add(this.tb_Note);
            this.gb_Course_Details.Controls.Add(this.lbl_Note);
            this.gb_Course_Details.Controls.Add(this.tb_Course_Duration);
            this.gb_Course_Details.Controls.Add(this.Duration);
            this.gb_Course_Details.Controls.Add(this.tb_Course_Fees);
            this.gb_Course_Details.Controls.Add(this.lbl_Course_Fees);
            this.gb_Course_Details.Controls.Add(this.cmb_Subject);
            this.gb_Course_Details.Controls.Add(this.lbl_Subject);
            this.gb_Course_Details.Controls.Add(this.lbl_Standard);
            this.gb_Course_Details.Controls.Add(this.tb_Course_Name);
            this.gb_Course_Details.Controls.Add(this.lbl_Course_Name);
            this.gb_Course_Details.Controls.Add(this.tb_Course_ID);
            this.gb_Course_Details.Controls.Add(this.lbl_Course_ID);
            this.gb_Course_Details.Location = new System.Drawing.Point(16, 19);
            this.gb_Course_Details.Name = "gb_Course_Details";
            this.gb_Course_Details.Size = new System.Drawing.Size(958, 486);
            this.gb_Course_Details.TabIndex = 1;
            this.gb_Course_Details.TabStop = false;
            this.gb_Course_Details.Text = "Course Details";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(426, 33);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(98, 36);
            this.btn_Search.TabIndex = 3;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // cmb_Status
            // 
            this.cmb_Status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Status.FormattingEnabled = true;
            this.cmb_Status.Location = new System.Drawing.Point(158, 405);
            this.cmb_Status.Name = "cmb_Status";
            this.cmb_Status.Size = new System.Drawing.Size(265, 33);
            this.cmb_Status.TabIndex = 7;
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Items.AddRange(new object[] {
            "11th",
            "12th"});
            this.cmb_Standard.Location = new System.Drawing.Point(154, 212);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(265, 33);
            this.cmb_Standard.TabIndex = 5;
            // 
            // lbl_Course_Status
            // 
            this.lbl_Course_Status.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course_Status.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course_Status.Location = new System.Drawing.Point(34, 411);
            this.lbl_Course_Status.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Course_Status.Name = "lbl_Course_Status";
            this.lbl_Course_Status.Size = new System.Drawing.Size(116, 30);
            this.lbl_Course_Status.TabIndex = 93;
            this.lbl_Course_Status.Text = "Status";
            // 
            // dtp_Date
            // 
            this.dtp_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Date.Location = new System.Drawing.Point(664, 38);
            this.dtp_Date.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_Date.Name = "dtp_Date";
            this.dtp_Date.Size = new System.Drawing.Size(266, 29);
            this.dtp_Date.TabIndex = 8;
            // 
            // lbl_Date
            // 
            this.lbl_Date.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Date.Location = new System.Drawing.Point(530, 37);
            this.lbl_Date.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(114, 28);
            this.lbl_Date.TabIndex = 90;
            this.lbl_Date.Text = "Date";
            // 
            // lbl_Months
            // 
            this.lbl_Months.AutoSize = true;
            this.lbl_Months.Font = new System.Drawing.Font("Mongolian Baiti", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Months.ForeColor = System.Drawing.Color.Maroon;
            this.lbl_Months.Location = new System.Drawing.Point(859, 154);
            this.lbl_Months.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Months.Name = "lbl_Months";
            this.lbl_Months.Size = new System.Drawing.Size(71, 13);
            this.lbl_Months.TabIndex = 87;
            this.lbl_Months.Text = "*(In Months)";
            // 
            // tb_Note
            // 
            this.tb_Note.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Note.Location = new System.Drawing.Point(664, 312);
            this.tb_Note.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Note.MaxLength = 100;
            this.tb_Note.Multiline = true;
            this.tb_Note.Name = "tb_Note";
            this.tb_Note.Size = new System.Drawing.Size(266, 137);
            this.tb_Note.TabIndex = 11;
            // 
            // lbl_Note
            // 
            this.lbl_Note.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Note.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Note.Location = new System.Drawing.Point(530, 317);
            this.lbl_Note.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Note.Name = "lbl_Note";
            this.lbl_Note.Size = new System.Drawing.Size(118, 28);
            this.lbl_Note.TabIndex = 86;
            this.lbl_Note.Text = "Note / Details";
            // 
            // tb_Course_Duration
            // 
            this.tb_Course_Duration.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Course_Duration.Location = new System.Drawing.Point(664, 120);
            this.tb_Course_Duration.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Course_Duration.MaxLength = 4;
            this.tb_Course_Duration.Name = "tb_Course_Duration";
            this.tb_Course_Duration.Size = new System.Drawing.Size(266, 30);
            this.tb_Course_Duration.TabIndex = 9;
            this.tb_Course_Duration.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Only_Decimal);
            // 
            // Duration
            // 
            this.Duration.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Duration.ForeColor = System.Drawing.Color.MediumBlue;
            this.Duration.Location = new System.Drawing.Point(530, 120);
            this.Duration.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Duration.Name = "Duration";
            this.Duration.Size = new System.Drawing.Size(114, 30);
            this.Duration.TabIndex = 88;
            this.Duration.Text = "Duration";
            // 
            // tb_Course_Fees
            // 
            this.tb_Course_Fees.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Course_Fees.Location = new System.Drawing.Point(664, 215);
            this.tb_Course_Fees.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Course_Fees.MaxLength = 6;
            this.tb_Course_Fees.Name = "tb_Course_Fees";
            this.tb_Course_Fees.Size = new System.Drawing.Size(266, 30);
            this.tb_Course_Fees.TabIndex = 10;
            this.tb_Course_Fees.Text = "0";
            this.tb_Course_Fees.Enter += new System.EventHandler(this.tb_Course_Fees_Enter);
            this.tb_Course_Fees.Leave += new System.EventHandler(this.tb_Course_Fees_Leave);
            // 
            // lbl_Course_Fees
            // 
            this.lbl_Course_Fees.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course_Fees.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course_Fees.Location = new System.Drawing.Point(530, 215);
            this.lbl_Course_Fees.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Course_Fees.Name = "lbl_Course_Fees";
            this.lbl_Course_Fees.Size = new System.Drawing.Size(114, 30);
            this.lbl_Course_Fees.TabIndex = 89;
            this.lbl_Course_Fees.Text = "Course Fees";
            // 
            // cmb_Subject
            // 
            this.cmb_Subject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Subject.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Subject.FormattingEnabled = true;
            this.cmb_Subject.Items.AddRange(new object[] {
            "PCM",
            "PCB",
            "PCMB",
            "ALL"});
            this.cmb_Subject.Location = new System.Drawing.Point(158, 317);
            this.cmb_Subject.Name = "cmb_Subject";
            this.cmb_Subject.Size = new System.Drawing.Size(265, 33);
            this.cmb_Subject.TabIndex = 6;
            // 
            // lbl_Subject
            // 
            this.lbl_Subject.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Subject.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Subject.Location = new System.Drawing.Point(32, 317);
            this.lbl_Subject.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Subject.Name = "lbl_Subject";
            this.lbl_Subject.Size = new System.Drawing.Size(117, 33);
            this.lbl_Subject.TabIndex = 82;
            this.lbl_Subject.Text = "Subject";
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(30, 217);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(118, 28);
            this.lbl_Standard.TabIndex = 79;
            this.lbl_Standard.Text = "Standard";
            // 
            // tb_Course_Name
            // 
            this.tb_Course_Name.Enabled = false;
            this.tb_Course_Name.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Course_Name.Location = new System.Drawing.Point(154, 120);
            this.tb_Course_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Course_Name.MaxLength = 80;
            this.tb_Course_Name.Name = "tb_Course_Name";
            this.tb_Course_Name.Size = new System.Drawing.Size(266, 30);
            this.tb_Course_Name.TabIndex = 4;
            // 
            // lbl_Course_Name
            // 
            this.lbl_Course_Name.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course_Name.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course_Name.Location = new System.Drawing.Point(30, 120);
            this.lbl_Course_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Course_Name.Name = "lbl_Course_Name";
            this.lbl_Course_Name.Size = new System.Drawing.Size(116, 30);
            this.lbl_Course_Name.TabIndex = 80;
            this.lbl_Course_Name.Text = "Course Name";
            // 
            // tb_Course_ID
            // 
            this.tb_Course_ID.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Course_ID.Location = new System.Drawing.Point(154, 37);
            this.tb_Course_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Course_ID.MaxLength = 6;
            this.tb_Course_ID.Name = "tb_Course_ID";
            this.tb_Course_ID.Size = new System.Drawing.Size(266, 30);
            this.tb_Course_ID.TabIndex = 2;
            // 
            // lbl_Course_ID
            // 
            this.lbl_Course_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course_ID.Location = new System.Drawing.Point(29, 37);
            this.lbl_Course_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Course_ID.Name = "lbl_Course_ID";
            this.lbl_Course_ID.Size = new System.Drawing.Size(117, 30);
            this.lbl_Course_ID.TabIndex = 81;
            this.lbl_Course_ID.Text = "Course ID";
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save.Location = new System.Drawing.Point(198, 512);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(164, 52);
            this.btn_Save.TabIndex = 12;
            this.btn_Save.Text = "Update";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(602, 512);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(164, 52);
            this.btn_Refresh.TabIndex = 13;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frm_Update_Course
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.gb_Course_Details);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Update_Course";
            this.Text = "frm_Update_Course";
            this.Load += new System.EventHandler(this.frm_Update_Course_Load);
            this.gb_Course_Details.ResumeLayout(false);
            this.gb_Course_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Course_Details;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.Label lbl_Course_Status;
        private System.Windows.Forms.DateTimePicker dtp_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Label lbl_Months;
        private System.Windows.Forms.TextBox tb_Note;
        private System.Windows.Forms.Label lbl_Note;
        private System.Windows.Forms.TextBox tb_Course_Duration;
        private System.Windows.Forms.Label Duration;
        private System.Windows.Forms.TextBox tb_Course_Fees;
        private System.Windows.Forms.Label lbl_Course_Fees;
        private System.Windows.Forms.ComboBox cmb_Subject;
        private System.Windows.Forms.Label lbl_Subject;
        private System.Windows.Forms.Label lbl_Standard;
        private System.Windows.Forms.TextBox tb_Course_Name;
        private System.Windows.Forms.Label lbl_Course_Name;
        private System.Windows.Forms.TextBox tb_Course_ID;
        private System.Windows.Forms.Label lbl_Course_ID;
        private System.Windows.Forms.ComboBox cmb_Status;
        private System.Windows.Forms.Button btn_Search;
    }
}