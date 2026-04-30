
namespace Sarthi_Academy_Application.Reports.ReportForms
{
    partial class frm_Staff_Report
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
            this.crv_Staff_List = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.cmb_Designation = new System.Windows.Forms.ComboBox();
            this.lbl_Designation = new System.Windows.Forms.Label();
            this.btn_Search = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // crv_Staff_List
            // 
            this.crv_Staff_List.ActiveViewIndex = -1;
            this.crv_Staff_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Staff_List.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Staff_List.DisplayStatusBar = false;
            this.crv_Staff_List.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Staff_List.Location = new System.Drawing.Point(0, 108);
            this.crv_Staff_List.Name = "crv_Staff_List";
            this.crv_Staff_List.ShowCopyButton = false;
            this.crv_Staff_List.ShowExportButton = false;
            this.crv_Staff_List.ShowRefreshButton = false;
            this.crv_Staff_List.ShowZoomButton = false;
            this.crv_Staff_List.Size = new System.Drawing.Size(1017, 489);
            this.crv_Staff_List.TabIndex = 0;
            this.crv_Staff_List.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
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
            this.cmb_Designation.Location = new System.Drawing.Point(352, 49);
            this.cmb_Designation.Name = "cmb_Designation";
            this.cmb_Designation.Size = new System.Drawing.Size(263, 33);
            this.cmb_Designation.TabIndex = 7;
            // 
            // lbl_Designation
            // 
            this.lbl_Designation.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Designation.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Designation.Location = new System.Drawing.Point(425, 9);
            this.lbl_Designation.Name = "lbl_Designation";
            this.lbl_Designation.Size = new System.Drawing.Size(124, 37);
            this.lbl_Designation.TabIndex = 6;
            this.lbl_Designation.Text = "Designation";
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(880, 39);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(105, 43);
            this.btn_Search.TabIndex = 78;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            // 
            // frm_Staff_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 597);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.cmb_Designation);
            this.Controls.Add(this.lbl_Designation);
            this.Controls.Add(this.crv_Staff_List);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Staff_Report";
            this.Text = "frm_Staff_Report";
            this.Load += new System.EventHandler(this.frm_Staff_Report_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Staff_List;
        private System.Windows.Forms.ComboBox cmb_Designation;
        private System.Windows.Forms.Label lbl_Designation;
        private System.Windows.Forms.Button btn_Search;
    }
}