
namespace Sarthi_Academy_Application.Reports.ReportForms
{
    partial class frm_Admission_Report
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
            this.crv_Admission_List = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.btn_Search = new System.Windows.Forms.Button();
            this.tb_Student_ID = new System.Windows.Forms.TextBox();
            this.lbl_Student_ID = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // crv_Admission_List
            // 
            this.crv_Admission_List.ActiveViewIndex = -1;
            this.crv_Admission_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crv_Admission_List.Cursor = System.Windows.Forms.Cursors.Default;
            this.crv_Admission_List.DisplayStatusBar = false;
            this.crv_Admission_List.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.crv_Admission_List.Location = new System.Drawing.Point(0, 108);
            this.crv_Admission_List.Name = "crv_Admission_List";
            this.crv_Admission_List.ShowCopyButton = false;
            this.crv_Admission_List.ShowExportButton = false;
            this.crv_Admission_List.ShowRefreshButton = false;
            this.crv_Admission_List.ShowZoomButton = false;
            this.crv_Admission_List.Size = new System.Drawing.Size(1017, 479);
            this.crv_Admission_List.TabIndex = 0;
            this.crv_Admission_List.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Mongolian Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Search.Location = new System.Drawing.Point(884, 53);
            this.btn_Search.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(98, 36);
            this.btn_Search.TabIndex = 7;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Visible = false;
            // 
            // tb_Student_ID
            // 
            this.tb_Student_ID.Enabled = false;
            this.tb_Student_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Student_ID.Location = new System.Drawing.Point(397, 53);
            this.tb_Student_ID.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Student_ID.MaxLength = 6;
            this.tb_Student_ID.Name = "tb_Student_ID";
            this.tb_Student_ID.Size = new System.Drawing.Size(188, 29);
            this.tb_Student_ID.TabIndex = 6;
            // 
            // lbl_Student_ID
            // 
            this.lbl_Student_ID.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Student_ID.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Student_ID.Location = new System.Drawing.Point(437, 23);
            this.lbl_Student_ID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Student_ID.Name = "lbl_Student_ID";
            this.lbl_Student_ID.Size = new System.Drawing.Size(118, 28);
            this.lbl_Student_ID.TabIndex = 5;
            this.lbl_Student_ID.Text = "Student ID";
            // 
            // frm_Admission_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 587);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.tb_Student_ID);
            this.Controls.Add(this.lbl_Student_ID);
            this.Controls.Add(this.crv_Admission_List);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Admission_Report";
            this.Text = "frm_Admission_Report";
            this.Load += new System.EventHandler(this.frm_Admission_Report_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crv_Admission_List;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.TextBox tb_Student_ID;
        private System.Windows.Forms.Label lbl_Student_ID;
    }
}