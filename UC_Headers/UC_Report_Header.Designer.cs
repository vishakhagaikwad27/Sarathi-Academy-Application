
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Report_Header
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_Report_Header = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_Report_Header
            // 
            this.lbl_Report_Header.AutoSize = true;
            this.lbl_Report_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Report_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Report_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Report_Header.Location = new System.Drawing.Point(378, 45);
            this.lbl_Report_Header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Report_Header.Name = "lbl_Report_Header";
            this.lbl_Report_Header.Size = new System.Drawing.Size(267, 40);
            this.lbl_Report_Header.TabIndex = 27;
            this.lbl_Report_Header.Text = "Report Master";
            // 
            // UC_Report_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.lbl_Report_Header);
            this.Name = "UC_Report_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Report_Header;
    }
}
