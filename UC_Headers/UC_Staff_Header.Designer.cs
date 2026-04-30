
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Staff_Header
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
            this.lbl_Staff_Header = new System.Windows.Forms.Label();
            this.btn_Staff_List = new System.Windows.Forms.Button();
            this.btn_Staff = new System.Windows.Forms.Button();
            this.btn_Update_Staff = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Staff_Header
            // 
            this.lbl_Staff_Header.AutoSize = true;
            this.lbl_Staff_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Staff_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Staff_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Staff_Header.Location = new System.Drawing.Point(354, 14);
            this.lbl_Staff_Header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Staff_Header.Name = "lbl_Staff_Header";
            this.lbl_Staff_Header.Size = new System.Drawing.Size(231, 40);
            this.lbl_Staff_Header.TabIndex = 34;
            this.lbl_Staff_Header.Text = "Staff Master";
            // 
            // btn_Staff_List
            // 
            this.btn_Staff_List.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Staff_List.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Staff_List.ForeColor = System.Drawing.Color.Blue;
            this.btn_Staff_List.Location = new System.Drawing.Point(762, 67);
            this.btn_Staff_List.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Staff_List.Name = "btn_Staff_List";
            this.btn_Staff_List.Size = new System.Drawing.Size(185, 41);
            this.btn_Staff_List.TabIndex = 33;
            this.btn_Staff_List.Text = "Staff List";
            this.btn_Staff_List.UseVisualStyleBackColor = false;
            this.btn_Staff_List.Click += new System.EventHandler(this.btn_Staff_List_Click);
            // 
            // btn_Staff
            // 
            this.btn_Staff.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Staff.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Staff.ForeColor = System.Drawing.Color.Blue;
            this.btn_Staff.Location = new System.Drawing.Point(49, 67);
            this.btn_Staff.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Staff.Name = "btn_Staff";
            this.btn_Staff.Size = new System.Drawing.Size(202, 41);
            this.btn_Staff.TabIndex = 31;
            this.btn_Staff.Text = "Add New Staff";
            this.btn_Staff.UseVisualStyleBackColor = false;
            this.btn_Staff.Click += new System.EventHandler(this.btn_Staff_Click);
            // 
            // btn_Update_Staff
            // 
            this.btn_Update_Staff.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Update_Staff.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update_Staff.ForeColor = System.Drawing.Color.Blue;
            this.btn_Update_Staff.Location = new System.Drawing.Point(405, 67);
            this.btn_Update_Staff.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update_Staff.Name = "btn_Update_Staff";
            this.btn_Update_Staff.Size = new System.Drawing.Size(202, 41);
            this.btn_Update_Staff.TabIndex = 35;
            this.btn_Update_Staff.Text = "Update Staff";
            this.btn_Update_Staff.UseVisualStyleBackColor = false;
            this.btn_Update_Staff.Click += new System.EventHandler(this.btn_Update_Staff_Click);
            // 
            // UC_Staff_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.btn_Update_Staff);
            this.Controls.Add(this.lbl_Staff_Header);
            this.Controls.Add(this.btn_Staff_List);
            this.Controls.Add(this.btn_Staff);
            this.Name = "UC_Staff_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Staff_Header;
        private System.Windows.Forms.Button btn_Staff_List;
        private System.Windows.Forms.Button btn_Staff;
        private System.Windows.Forms.Button btn_Update_Staff;
    }
}
