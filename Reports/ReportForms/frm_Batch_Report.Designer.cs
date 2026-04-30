
namespace Sarthi_Academy_Application.Reports.ReportForms
{
    partial class frm_Batch_Report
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
            this.crv_Batch_List = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.lbl_Year = new System.Windows.Forms.Label();
            this.cmb_Year = new System.Windows.Forms.ComboBox();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.lbl_Standard = new System.Windows.Forms.Label();
            this.btn_Search = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // crv_Batch_List
            // 
            this.crv_Batch_List.ActiveViewIndex = -1;
            this.crv_Batch_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Batch_List.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Batch_List.DisplayStatusBar = false;
            this.crv_Batch_List.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Batch_List.Location = new System.Drawing.Point(0, 109);
            this.crv_Batch_List.Name = "crv_Batch_List";
            this.crv_Batch_List.ShowCopyButton = false;
            this.crv_Batch_List.ShowExportButton = false;
            this.crv_Batch_List.ShowRefreshButton = false;
            this.crv_Batch_List.ShowZoomButton = false;
            this.crv_Batch_List.Size = new System.Drawing.Size(1017, 478);
            this.crv_Batch_List.TabIndex = 0;
            this.crv_Batch_List.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // lbl_Year
            // 
            this.lbl_Year.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Year.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Year.Location = new System.Drawing.Point(172, 17);
            this.lbl_Year.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Year.Name = "lbl_Year";
            this.lbl_Year.Size = new System.Drawing.Size(80, 28);
            this.lbl_Year.TabIndex = 49;
            this.lbl_Year.Text = "Year";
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
            this.cmb_Year.Location = new System.Drawing.Point(80, 53);
            this.cmb_Year.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Year.Name = "cmb_Year";
            this.cmb_Year.Size = new System.Drawing.Size(251, 32);
            this.cmb_Year.TabIndex = 48;
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Location = new System.Drawing.Point(575, 53);
            this.cmb_Standard.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(227, 32);
            this.cmb_Standard.TabIndex = 75;
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(652, 17);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(85, 28);
            this.lbl_Standard.TabIndex = 76;
            this.lbl_Standard.Text = "Standard";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(877, 46);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(105, 43);
            this.btn_Search.TabIndex = 77;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // frm_Batch_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 587);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.cmb_Standard);
            this.Controls.Add(this.lbl_Standard);
            this.Controls.Add(this.lbl_Year);
            this.Controls.Add(this.cmb_Year);
            this.Controls.Add(this.crv_Batch_List);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Batch_Report";
            this.Text = "frm_Batch_Report";
            this.Load += new System.EventHandler(this.frm_Batch_Report_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Batch_List;
        private System.Windows.Forms.Label lbl_Year;
        private System.Windows.Forms.ComboBox cmb_Year;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.Label lbl_Standard;
        private System.Windows.Forms.Button btn_Search;
    }
}