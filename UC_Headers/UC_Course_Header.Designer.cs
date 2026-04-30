
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Course_Header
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
            this.lbl_Course_Header = new System.Windows.Forms.Label();
            this.btn_Course_List = new System.Windows.Forms.Button();
            this.btn_Course = new System.Windows.Forms.Button();
            this.btn_Update_Course = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Course_Header
            // 
            this.lbl_Course_Header.AutoSize = true;
            this.lbl_Course_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Course_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Course_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Course_Header.Location = new System.Drawing.Point(354, 14);
            this.lbl_Course_Header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Course_Header.Name = "lbl_Course_Header";
            this.lbl_Course_Header.Size = new System.Drawing.Size(271, 40);
            this.lbl_Course_Header.TabIndex = 26;
            this.lbl_Course_Header.Text = "Course Master";
            // 
            // btn_Course_List
            // 
            this.btn_Course_List.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Course_List.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Course_List.ForeColor = System.Drawing.Color.Blue;
            this.btn_Course_List.Location = new System.Drawing.Point(761, 67);
            this.btn_Course_List.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Course_List.Name = "btn_Course_List";
            this.btn_Course_List.Size = new System.Drawing.Size(185, 41);
            this.btn_Course_List.TabIndex = 25;
            this.btn_Course_List.Text = "Course List";
            this.btn_Course_List.UseVisualStyleBackColor = false;
            this.btn_Course_List.Click += new System.EventHandler(this.btn_Course_List_Click);
            // 
            // btn_Course
            // 
            this.btn_Course.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Course.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Course.ForeColor = System.Drawing.Color.Blue;
            this.btn_Course.Location = new System.Drawing.Point(49, 67);
            this.btn_Course.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Course.Name = "btn_Course";
            this.btn_Course.Size = new System.Drawing.Size(202, 41);
            this.btn_Course.TabIndex = 23;
            this.btn_Course.Text = "Add New Course";
            this.btn_Course.UseVisualStyleBackColor = false;
            this.btn_Course.Click += new System.EventHandler(this.btn_Course_Click);
            // 
            // btn_Update_Course
            // 
            this.btn_Update_Course.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Update_Course.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update_Course.ForeColor = System.Drawing.Color.Blue;
            this.btn_Update_Course.Location = new System.Drawing.Point(399, 67);
            this.btn_Update_Course.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update_Course.Name = "btn_Update_Course";
            this.btn_Update_Course.Size = new System.Drawing.Size(202, 41);
            this.btn_Update_Course.TabIndex = 27;
            this.btn_Update_Course.Text = "Update Course";
            this.btn_Update_Course.UseVisualStyleBackColor = false;
            this.btn_Update_Course.Click += new System.EventHandler(this.btn_Update_Course_Click);
            // 
            // UC_Course_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.btn_Update_Course);
            this.Controls.Add(this.lbl_Course_Header);
            this.Controls.Add(this.btn_Course_List);
            this.Controls.Add(this.btn_Course);
            this.Name = "UC_Course_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Course_Header;
        private System.Windows.Forms.Button btn_Course_List;
        private System.Windows.Forms.Button btn_Course;
        private System.Windows.Forms.Button btn_Update_Course;
    }
}
