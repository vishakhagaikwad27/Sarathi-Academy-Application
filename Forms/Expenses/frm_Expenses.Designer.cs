
namespace Sarthi_Academy_Application.Forms.Expenses
{
    partial class frm_Expenses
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
            this.gb_Salary_Expenses = new System.Windows.Forms.GroupBox();
            this.cmb_Bill_Paid_By = new System.Windows.Forms.ComboBox();
            this.lbl_Paid_By = new System.Windows.Forms.Label();
            this.btn_Browse = new System.Windows.Forms.Button();
            this.tb_Expence_Details = new System.Windows.Forms.TextBox();
            this.pb_Bill_Image = new System.Windows.Forms.PictureBox();
            this.tb_Amount_Paid = new System.Windows.Forms.TextBox();
            this.llbl_Total_Amount = new System.Windows.Forms.Label();
            this.cmb_Payment_Mode = new System.Windows.Forms.ComboBox();
            this.lbl_Payment_Mode = new System.Windows.Forms.Label();
            this.lbl_Bill_Image = new System.Windows.Forms.Label();
            this.lbl_Expence_Details = new System.Windows.Forms.Label();
            this.dtp_Expence_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Expence_ID = new System.Windows.Forms.Label();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_Expence_Id = new System.Windows.Forms.TextBox();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.gb_Salary_Expenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Bill_Image)).BeginInit();
            this.SuspendLayout();
            // 
            // gb_Salary_Expenses
            // 
            this.gb_Salary_Expenses.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gb_Salary_Expenses.Controls.Add(this.cmb_Bill_Paid_By);
            this.gb_Salary_Expenses.Controls.Add(this.lbl_Paid_By);
            this.gb_Salary_Expenses.Controls.Add(this.btn_Browse);
            this.gb_Salary_Expenses.Controls.Add(this.tb_Expence_Details);
            this.gb_Salary_Expenses.Controls.Add(this.pb_Bill_Image);
            this.gb_Salary_Expenses.Controls.Add(this.tb_Amount_Paid);
            this.gb_Salary_Expenses.Controls.Add(this.llbl_Total_Amount);
            this.gb_Salary_Expenses.Controls.Add(this.cmb_Payment_Mode);
            this.gb_Salary_Expenses.Controls.Add(this.lbl_Payment_Mode);
            this.gb_Salary_Expenses.Controls.Add(this.lbl_Bill_Image);
            this.gb_Salary_Expenses.Controls.Add(this.lbl_Expence_Details);
            this.gb_Salary_Expenses.Controls.Add(this.dtp_Expence_Date);
            this.gb_Salary_Expenses.Controls.Add(this.lbl_Expence_ID);
            this.gb_Salary_Expenses.Controls.Add(this.lbl_Date);
            this.gb_Salary_Expenses.Controls.Add(this.tb_Expence_Id);
            this.gb_Salary_Expenses.Location = new System.Drawing.Point(12, 12);
            this.gb_Salary_Expenses.Name = "gb_Salary_Expenses";
            this.gb_Salary_Expenses.Size = new System.Drawing.Size(968, 479);
            this.gb_Salary_Expenses.TabIndex = 0;
            this.gb_Salary_Expenses.TabStop = false;
            this.gb_Salary_Expenses.Text = "Salary Expenses";
            // 
            // cmb_Bill_Paid_By
            // 
            this.cmb_Bill_Paid_By.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Bill_Paid_By.FormattingEnabled = true;
            this.cmb_Bill_Paid_By.ItemHeight = 24;
            this.cmb_Bill_Paid_By.Items.AddRange(new object[] {
            "Online",
            "Offline"});
            this.cmb_Bill_Paid_By.Location = new System.Drawing.Point(208, 426);
            this.cmb_Bill_Paid_By.Name = "cmb_Bill_Paid_By";
            this.cmb_Bill_Paid_By.Size = new System.Drawing.Size(240, 32);
            this.cmb_Bill_Paid_By.TabIndex = 142;
            // 
            // lbl_Paid_By
            // 
            this.lbl_Paid_By.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Paid_By.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Paid_By.Location = new System.Drawing.Point(33, 426);
            this.lbl_Paid_By.Name = "lbl_Paid_By";
            this.lbl_Paid_By.Size = new System.Drawing.Size(133, 30);
            this.lbl_Paid_By.TabIndex = 141;
            this.lbl_Paid_By.Text = "Paid By";
            // 
            // btn_Browse
            // 
            this.btn_Browse.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Browse.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Browse.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Browse.Location = new System.Drawing.Point(774, 328);
            this.btn_Browse.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Browse.Name = "btn_Browse";
            this.btn_Browse.Size = new System.Drawing.Size(106, 37);
            this.btn_Browse.TabIndex = 140;
            this.btn_Browse.Text = "Browse";
            this.btn_Browse.UseVisualStyleBackColor = false;
            this.btn_Browse.Click += new System.EventHandler(this.btn_Browse_Click);
            // 
            // tb_Expence_Details
            // 
            this.tb_Expence_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Expence_Details.Location = new System.Drawing.Point(208, 96);
            this.tb_Expence_Details.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Expence_Details.MaxLength = 100;
            this.tb_Expence_Details.Multiline = true;
            this.tb_Expence_Details.Name = "tb_Expence_Details";
            this.tb_Expence_Details.Size = new System.Drawing.Size(240, 216);
            this.tb_Expence_Details.TabIndex = 139;
            // 
            // pb_Bill_Image
            // 
            this.pb_Bill_Image.BackColor = System.Drawing.Color.LavenderBlush;
            this.pb_Bill_Image.Location = new System.Drawing.Point(708, 96);
            this.pb_Bill_Image.Name = "pb_Bill_Image";
            this.pb_Bill_Image.Size = new System.Drawing.Size(240, 216);
            this.pb_Bill_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_Bill_Image.TabIndex = 138;
            this.pb_Bill_Image.TabStop = false;
            // 
            // tb_Amount_Paid
            // 
            this.tb_Amount_Paid.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Amount_Paid.Location = new System.Drawing.Point(208, 357);
            this.tb_Amount_Paid.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Amount_Paid.MaxLength = 6;
            this.tb_Amount_Paid.Name = "tb_Amount_Paid";
            this.tb_Amount_Paid.Size = new System.Drawing.Size(240, 30);
            this.tb_Amount_Paid.TabIndex = 136;
            this.tb_Amount_Paid.Text = "0";
            // 
            // llbl_Total_Amount
            // 
            this.llbl_Total_Amount.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llbl_Total_Amount.ForeColor = System.Drawing.Color.MediumBlue;
            this.llbl_Total_Amount.Location = new System.Drawing.Point(33, 357);
            this.llbl_Total_Amount.Name = "llbl_Total_Amount";
            this.llbl_Total_Amount.Size = new System.Drawing.Size(133, 30);
            this.llbl_Total_Amount.TabIndex = 137;
            this.llbl_Total_Amount.Text = "Total Amount";
            // 
            // cmb_Payment_Mode
            // 
            this.cmb_Payment_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Payment_Mode.Font = new System.Drawing.Font("Modern No. 20", 15.75F);
            this.cmb_Payment_Mode.FormattingEnabled = true;
            this.cmb_Payment_Mode.ItemHeight = 24;
            this.cmb_Payment_Mode.Items.AddRange(new object[] {
            "Online",
            "Offline"});
            this.cmb_Payment_Mode.Location = new System.Drawing.Point(708, 421);
            this.cmb_Payment_Mode.Name = "cmb_Payment_Mode";
            this.cmb_Payment_Mode.Size = new System.Drawing.Size(240, 32);
            this.cmb_Payment_Mode.TabIndex = 134;
            // 
            // lbl_Payment_Mode
            // 
            this.lbl_Payment_Mode.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Payment_Mode.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Payment_Mode.Location = new System.Drawing.Point(564, 421);
            this.lbl_Payment_Mode.Name = "lbl_Payment_Mode";
            this.lbl_Payment_Mode.Size = new System.Drawing.Size(133, 32);
            this.lbl_Payment_Mode.TabIndex = 135;
            this.lbl_Payment_Mode.Text = "Payment Mode";
            // 
            // lbl_Bill_Image
            // 
            this.lbl_Bill_Image.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bill_Image.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Bill_Image.Location = new System.Drawing.Point(564, 96);
            this.lbl_Bill_Image.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Bill_Image.Name = "lbl_Bill_Image";
            this.lbl_Bill_Image.Size = new System.Drawing.Size(114, 30);
            this.lbl_Bill_Image.TabIndex = 133;
            this.lbl_Bill_Image.Text = "Bill Image";
            // 
            // lbl_Expence_Details
            // 
            this.lbl_Expence_Details.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Expence_Details.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Expence_Details.Location = new System.Drawing.Point(33, 96);
            this.lbl_Expence_Details.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Expence_Details.Name = "lbl_Expence_Details";
            this.lbl_Expence_Details.Size = new System.Drawing.Size(142, 30);
            this.lbl_Expence_Details.TabIndex = 132;
            this.lbl_Expence_Details.Text = "Expence Details";
            // 
            // dtp_Expence_Date
            // 
            this.dtp_Expence_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Expence_Date.Location = new System.Drawing.Point(708, 27);
            this.dtp_Expence_Date.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_Expence_Date.Name = "dtp_Expence_Date";
            this.dtp_Expence_Date.Size = new System.Drawing.Size(240, 29);
            this.dtp_Expence_Date.TabIndex = 131;
            // 
            // lbl_Expence_ID
            // 
            this.lbl_Expence_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Expence_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Expence_ID.Location = new System.Drawing.Point(33, 26);
            this.lbl_Expence_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Expence_ID.Name = "lbl_Expence_ID";
            this.lbl_Expence_ID.Size = new System.Drawing.Size(117, 30);
            this.lbl_Expence_ID.TabIndex = 129;
            this.lbl_Expence_ID.Text = "Expence ID";
            // 
            // lbl_Date
            // 
            this.lbl_Date.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Date.Location = new System.Drawing.Point(564, 26);
            this.lbl_Date.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(114, 28);
            this.lbl_Date.TabIndex = 130;
            this.lbl_Date.Text = "Date";
            // 
            // tb_Expence_Id
            // 
            this.tb_Expence_Id.Enabled = false;
            this.tb_Expence_Id.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Expence_Id.Location = new System.Drawing.Point(208, 28);
            this.tb_Expence_Id.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Expence_Id.MaxLength = 6;
            this.tb_Expence_Id.Name = "tb_Expence_Id";
            this.tb_Expence_Id.Size = new System.Drawing.Size(240, 30);
            this.tb_Expence_Id.TabIndex = 128;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(633, 498);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(149, 57);
            this.btn_Refresh.TabIndex = 14;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Save.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Save.Location = new System.Drawing.Point(180, 498);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(149, 57);
            this.btn_Save.TabIndex = 13;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // frm_Expenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.gb_Salary_Expenses);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Expenses";
            this.Text = "frm_Expenses";
            this.Load += new System.EventHandler(this.frm_Expenses_Load);
            this.gb_Salary_Expenses.ResumeLayout(false);
            this.gb_Salary_Expenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Bill_Image)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gb_Salary_Expenses;
        private System.Windows.Forms.DateTimePicker dtp_Expence_Date;
        private System.Windows.Forms.Label lbl_Expence_ID;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.TextBox tb_Expence_Id;
        private System.Windows.Forms.Label lbl_Expence_Details;
        private System.Windows.Forms.Label lbl_Bill_Image;
        private System.Windows.Forms.ComboBox cmb_Payment_Mode;
        private System.Windows.Forms.Label lbl_Payment_Mode;
        private System.Windows.Forms.TextBox tb_Amount_Paid;
        private System.Windows.Forms.Label llbl_Total_Amount;
        private System.Windows.Forms.PictureBox pb_Bill_Image;
        private System.Windows.Forms.TextBox tb_Expence_Details;
        private System.Windows.Forms.Button btn_Browse;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.ComboBox cmb_Bill_Paid_By;
        private System.Windows.Forms.Label lbl_Paid_By;
    }
}