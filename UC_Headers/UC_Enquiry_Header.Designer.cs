
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Enquiry_Header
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
            this.lbl_Enquiry_Header = new System.Windows.Forms.Label();
            this.btn_Enquiry_List = new System.Windows.Forms.Button();
            this.btn_Enquiry = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Enquiry_Header
            // 
            this.lbl_Enquiry_Header.AutoSize = true;
            this.lbl_Enquiry_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Enquiry_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Enquiry_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Enquiry_Header.Location = new System.Drawing.Point(368, 15);
            this.lbl_Enquiry_Header.Name = "lbl_Enquiry_Header";
            this.lbl_Enquiry_Header.Size = new System.Drawing.Size(288, 40);
            this.lbl_Enquiry_Header.TabIndex = 18;
            this.lbl_Enquiry_Header.Text = "Enquiry Master";
            // 
            // btn_Enquiry_List
            // 
            this.btn_Enquiry_List.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Enquiry_List.Font = new System.Drawing.Font("Mongolian Baiti", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Enquiry_List.ForeColor = System.Drawing.Color.Blue;
            this.btn_Enquiry_List.Location = new System.Drawing.Point(671, 66);
            this.btn_Enquiry_List.Name = "btn_Enquiry_List";
            this.btn_Enquiry_List.Size = new System.Drawing.Size(204, 41);
            this.btn_Enquiry_List.TabIndex = 17;
            this.btn_Enquiry_List.Text = "Enquiry List";
            this.btn_Enquiry_List.UseVisualStyleBackColor = false;
            this.btn_Enquiry_List.Click += new System.EventHandler(this.btn_Enquiry_List_Click);
            // 
            // btn_Enquiry
            // 
            this.btn_Enquiry.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Enquiry.Font = new System.Drawing.Font("Mongolian Baiti", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Enquiry.ForeColor = System.Drawing.Color.Blue;
            this.btn_Enquiry.Location = new System.Drawing.Point(128, 66);
            this.btn_Enquiry.Name = "btn_Enquiry";
            this.btn_Enquiry.Size = new System.Drawing.Size(229, 41);
            this.btn_Enquiry.TabIndex = 16;
            this.btn_Enquiry.Text = "Add New Enquiry ";
            this.btn_Enquiry.UseVisualStyleBackColor = false;
            this.btn_Enquiry.Click += new System.EventHandler(this.btn_Enquiry_Click);
            // 
            // UC_Enquiry_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.lbl_Enquiry_Header);
            this.Controls.Add(this.btn_Enquiry_List);
            this.Controls.Add(this.btn_Enquiry);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UC_Enquiry_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Enquiry_Header;
        private System.Windows.Forms.Button btn_Enquiry_List;
        private System.Windows.Forms.Button btn_Enquiry;
    }
}
