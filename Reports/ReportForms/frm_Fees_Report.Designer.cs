namespace Sarthi_Academy_Application.Reports.ReportForms
{
    partial class frm_Fees_Report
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
            this.crv_Fees_List = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // crv_Fees_List
            // 
            this.crv_Fees_List.ActiveViewIndex = -1;
            this.crv_Fees_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Fees_List.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Fees_List.DisplayStatusBar = false;
            this.crv_Fees_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crv_Fees_List.Location = new System.Drawing.Point(0, 0);
            this.crv_Fees_List.Margin = new System.Windows.Forms.Padding(2);
            this.crv_Fees_List.Name = "crv_Fees_List";
            this.crv_Fees_List.ShowCopyButton = false;
            this.crv_Fees_List.ShowExportButton = false;
            this.crv_Fees_List.ShowRefreshButton = false;
            this.crv_Fees_List.ShowZoomButton = false;
            this.crv_Fees_List.Size = new System.Drawing.Size(1017, 587);
            this.crv_Fees_List.TabIndex = 0;
            this.crv_Fees_List.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // frm_Fees_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 587);
            this.Controls.Add(this.crv_Fees_List);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Fees_Report";
            this.Text = "frm_Fees_Report";
            this.Load += new System.EventHandler(this.frm_Fees_Report_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Fees_List;
    }
}