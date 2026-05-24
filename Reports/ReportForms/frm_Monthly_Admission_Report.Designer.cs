
namespace Sarthi_Academy_Application.Reports.ReportForms
{
    partial class frm_Monthly_Admission_Report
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
            this.crv_Monthly_Admission_List = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.lbl_Month = new System.Windows.Forms.Label();
            this.btn_Search = new System.Windows.Forms.Button();
            this.lbl_Year = new System.Windows.Forms.Label();
            this.cmb_Year = new System.Windows.Forms.ComboBox();
            this.cmb_Month = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // crv_Monthly_Admission_List
            // 
            this.crv_Monthly_Admission_List.ActiveViewIndex = -1;
            this.crv_Monthly_Admission_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Monthly_Admission_List.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Monthly_Admission_List.DisplayStatusBar = false;
            this.crv_Monthly_Admission_List.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Monthly_Admission_List.Location = new System.Drawing.Point(0, 126);
            this.crv_Monthly_Admission_List.Name = "crv_Monthly_Admission_List";
            this.crv_Monthly_Admission_List.ShowCopyButton = false;
            this.crv_Monthly_Admission_List.ShowExportButton = false;
            this.crv_Monthly_Admission_List.ShowRefreshButton = false;
            this.crv_Monthly_Admission_List.ShowZoomButton = false;
            this.crv_Monthly_Admission_List.Size = new System.Drawing.Size(1017, 461);
            this.crv_Monthly_Admission_List.TabIndex = 0;
            this.crv_Monthly_Admission_List.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // lbl_Month
            // 
            this.lbl_Month.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Month.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Month.Location = new System.Drawing.Point(214, 19);
            this.lbl_Month.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Month.Name = "lbl_Month";
            this.lbl_Month.Size = new System.Drawing.Size(80, 29);
            this.lbl_Month.TabIndex = 54;
            this.lbl_Month.Text = "Month";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(854, 48);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(137, 40);
            this.btn_Search.TabIndex = 52;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // lbl_Year
            // 
            this.lbl_Year.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Year.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Year.Location = new System.Drawing.Point(598, 24);
            this.lbl_Year.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Year.Name = "lbl_Year";
            this.lbl_Year.Size = new System.Drawing.Size(80, 28);
            this.lbl_Year.TabIndex = 53;
            this.lbl_Year.Text = "Year";
            // 
            // cmb_Year
            // 
            this.cmb_Year.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Year.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Year.FormattingEnabled = true;
            this.cmb_Year.Items.AddRange(new object[] {
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029"});
            this.cmb_Year.Location = new System.Drawing.Point(504, 56);
            this.cmb_Year.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Year.Name = "cmb_Year";
            this.cmb_Year.Size = new System.Drawing.Size(251, 32);
            this.cmb_Year.TabIndex = 51;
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
            this.cmb_Month.Location = new System.Drawing.Point(130, 55);
            this.cmb_Month.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Month.Name = "cmb_Month";
            this.cmb_Month.Size = new System.Drawing.Size(251, 32);
            this.cmb_Month.TabIndex = 50;
            // 
            // frm_Monthly_Admission_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 587);
            this.Controls.Add(this.lbl_Month);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.lbl_Year);
            this.Controls.Add(this.cmb_Year);
            this.Controls.Add(this.cmb_Month);
            this.Controls.Add(this.crv_Monthly_Admission_List);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Monthly_Admission_Report";
            this.Text = "frm_Monthly_Admission_Report";
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Monthly_Admission_List;
        private System.Windows.Forms.Label lbl_Month;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.Label lbl_Year;
        private System.Windows.Forms.ComboBox cmb_Year;
        private System.Windows.Forms.ComboBox cmb_Month;
    }
}