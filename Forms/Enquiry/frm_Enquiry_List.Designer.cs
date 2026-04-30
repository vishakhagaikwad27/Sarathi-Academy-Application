
namespace Sarthi_Academy_Application.Forms.Enquiry
{
    partial class frm_Enquiry_List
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
            this.dgv_Enquiry_List = new System.Windows.Forms.DataGridView();
            this.lbl_Course = new System.Windows.Forms.Label();
            this.cmb_Enquiry_for_Course = new System.Windows.Forms.ComboBox();
            this.cmb_Month = new System.Windows.Forms.ComboBox();
            this.cmb_Year = new System.Windows.Forms.ComboBox();
            this.lbl_Year = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.lbl_Month = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Enquiry_List)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Enquiry_List
            // 
            this.dgv_Enquiry_List.AllowUserToAddRows = false;
            this.dgv_Enquiry_List.AllowUserToDeleteRows = false;
            this.dgv_Enquiry_List.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Enquiry_List.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Enquiry_List.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_Enquiry_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Enquiry_List.Location = new System.Drawing.Point(12, 99);
            this.dgv_Enquiry_List.Name = "dgv_Enquiry_List";
            this.dgv_Enquiry_List.ReadOnly = true;
            this.dgv_Enquiry_List.Size = new System.Drawing.Size(968, 458);
            this.dgv_Enquiry_List.TabIndex = 4;
            // 
            // lbl_Course
            // 
            this.lbl_Course.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course.Location = new System.Drawing.Point(48, 14);
            this.lbl_Course.Name = "lbl_Course";
            this.lbl_Course.Size = new System.Drawing.Size(172, 32);
            this.lbl_Course.TabIndex = 42;
            this.lbl_Course.Text = "Enquiry for Course";
            // 
            // cmb_Enquiry_for_Course
            // 
            this.cmb_Enquiry_for_Course.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Enquiry_for_Course.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Enquiry_for_Course.FormattingEnabled = true;
            this.cmb_Enquiry_for_Course.Location = new System.Drawing.Point(12, 49);
            this.cmb_Enquiry_for_Course.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Enquiry_for_Course.Name = "cmb_Enquiry_for_Course";
            this.cmb_Enquiry_for_Course.Size = new System.Drawing.Size(251, 32);
            this.cmb_Enquiry_for_Course.TabIndex = 1;
            this.cmb_Enquiry_for_Course.SelectedIndexChanged += new System.EventHandler(this.cmb_Enquiry_for_Course_SelectedIndexChanged);
            // 
            // cmb_Month
            // 
            this.cmb_Month.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Month.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Month.FormattingEnabled = true;
            this.cmb_Month.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.cmb_Month.Location = new System.Drawing.Point(287, 50);
            this.cmb_Month.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Month.Name = "cmb_Month";
            this.cmb_Month.Size = new System.Drawing.Size(251, 32);
            this.cmb_Month.TabIndex = 2;
            this.cmb_Month.SelectedIndexChanged += new System.EventHandler(this.cmb_Month_SelectedIndexChanged);
            // 
            // cmb_Year
            // 
            this.cmb_Year.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Year.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Year.FormattingEnabled = true;
            this.cmb_Year.Items.AddRange(new object[] {
            "2025",
            "2026",
            "2027",
            "2028",
            "2029"});
            this.cmb_Year.Location = new System.Drawing.Point(567, 50);
            this.cmb_Year.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Year.Name = "cmb_Year";
            this.cmb_Year.Size = new System.Drawing.Size(251, 32);
            this.cmb_Year.TabIndex = 3;
            this.cmb_Year.SelectedIndexChanged += new System.EventHandler(this.cmb_Year_SelectedIndexChanged);
            // 
            // lbl_Year
            // 
            this.lbl_Year.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Year.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Year.Location = new System.Drawing.Point(661, 18);
            this.lbl_Year.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Year.Name = "lbl_Year";
            this.lbl_Year.Size = new System.Drawing.Size(80, 28);
            this.lbl_Year.TabIndex = 47;
            this.lbl_Year.Text = "Year";
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(842, 38);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(137, 48);
            this.btn_Refresh.TabIndex = 5;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // lbl_Month
            // 
            this.lbl_Month.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Month.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Month.Location = new System.Drawing.Point(371, 14);
            this.lbl_Month.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Month.Name = "lbl_Month";
            this.lbl_Month.Size = new System.Drawing.Size(80, 29);
            this.lbl_Month.TabIndex = 49;
            this.lbl_Month.Text = "Month";
            // 
            // frm_Enquiry_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.lbl_Month);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.lbl_Year);
            this.Controls.Add(this.cmb_Year);
            this.Controls.Add(this.cmb_Month);
            this.Controls.Add(this.cmb_Enquiry_for_Course);
            this.Controls.Add(this.lbl_Course);
            this.Controls.Add(this.dgv_Enquiry_List);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_Enquiry_List";
            this.Text = "frm_Enquiry_List";
            this.Load += new System.EventHandler(this.frm_Enquiry_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Enquiry_List)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Enquiry_List;
        private System.Windows.Forms.Label lbl_Course;
        private System.Windows.Forms.ComboBox cmb_Enquiry_for_Course;
        private System.Windows.Forms.ComboBox cmb_Month;
        private System.Windows.Forms.ComboBox cmb_Year;
        private System.Windows.Forms.Label lbl_Year;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Label lbl_Month;
    }
}