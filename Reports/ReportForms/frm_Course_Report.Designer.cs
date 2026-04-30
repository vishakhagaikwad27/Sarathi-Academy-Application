
namespace Sarthi_Academy_Application.Reports.ReportForms
{
    partial class frm_Course_Report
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
            this.crv_Course_List = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.btn_Search = new System.Windows.Forms.Button();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.lbl_Standard = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // crv_Course_List
            // 
            this.crv_Course_List.ActiveViewIndex = -1;
            this.crv_Course_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Course_List.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Course_List.DisplayStatusBar = false;
            this.crv_Course_List.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Course_List.Location = new System.Drawing.Point(0, 101);
            this.crv_Course_List.Name = "crv_Course_List";
            this.crv_Course_List.ShowCopyButton = false;
            this.crv_Course_List.ShowExportButton = false;
            this.crv_Course_List.ShowRefreshButton = false;
            this.crv_Course_List.ShowZoomButton = false;
            this.crv_Course_List.Size = new System.Drawing.Size(1017, 486);
            this.crv_Course_List.TabIndex = 0;
            this.crv_Course_List.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(841, 40);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(105, 43);
            this.btn_Search.TabIndex = 80;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Location = new System.Drawing.Point(386, 51);
            this.cmb_Standard.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(227, 32);
            this.cmb_Standard.TabIndex = 78;
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(463, 9);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(85, 32);
            this.lbl_Standard.TabIndex = 79;
            this.lbl_Standard.Text = "Standard";
            // 
            // frm_Course_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 587);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.cmb_Standard);
            this.Controls.Add(this.lbl_Standard);
            this.Controls.Add(this.crv_Course_List);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Course_Report";
            this.Text = "frm_Course_Report";
            this.Load += new System.EventHandler(this.frm_Course_Report_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Course_List;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.Label lbl_Standard;
    }
}