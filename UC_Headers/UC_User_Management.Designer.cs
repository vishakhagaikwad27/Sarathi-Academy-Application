
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_User_Management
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
            this.lbl_User_Management_Master = new System.Windows.Forms.Label();
            this.btn_Delete_User = new System.Windows.Forms.Button();
            this.btn_Update_User = new System.Windows.Forms.Button();
            this.btn_Add_User = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_User_Management_Master
            // 
            this.lbl_User_Management_Master.AutoSize = true;
            this.lbl_User_Management_Master.BackColor = System.Drawing.Color.Transparent;
            this.lbl_User_Management_Master.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_User_Management_Master.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_User_Management_Master.Location = new System.Drawing.Point(271, 9);
            this.lbl_User_Management_Master.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_User_Management_Master.Name = "lbl_User_Management_Master";
            this.lbl_User_Management_Master.Size = new System.Drawing.Size(467, 40);
            this.lbl_User_Management_Master.TabIndex = 23;
            this.lbl_User_Management_Master.Text = "User Management Master";
            // 
            // btn_Delete_User
            // 
            this.btn_Delete_User.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Delete_User.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete_User.ForeColor = System.Drawing.Color.Blue;
            this.btn_Delete_User.Location = new System.Drawing.Point(760, 65);
            this.btn_Delete_User.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Delete_User.Name = "btn_Delete_User";
            this.btn_Delete_User.Size = new System.Drawing.Size(206, 41);
            this.btn_Delete_User.TabIndex = 26;
            this.btn_Delete_User.Text = "Delete User";
            this.btn_Delete_User.UseVisualStyleBackColor = false;
            this.btn_Delete_User.Click += new System.EventHandler(this.btn_Delete_User_Click);
            // 
            // btn_Update_User
            // 
            this.btn_Update_User.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Update_User.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update_User.ForeColor = System.Drawing.Color.Blue;
            this.btn_Update_User.Location = new System.Drawing.Point(399, 65);
            this.btn_Update_User.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update_User.Name = "btn_Update_User";
            this.btn_Update_User.Size = new System.Drawing.Size(208, 41);
            this.btn_Update_User.TabIndex = 25;
            this.btn_Update_User.Text = "Update User";
            this.btn_Update_User.UseVisualStyleBackColor = false;
            this.btn_Update_User.Click += new System.EventHandler(this.btn_Update_User_Click);
            // 
            // btn_Add_User
            // 
            this.btn_Add_User.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Add_User.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add_User.ForeColor = System.Drawing.Color.Blue;
            this.btn_Add_User.Location = new System.Drawing.Point(44, 65);
            this.btn_Add_User.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Add_User.Name = "btn_Add_User";
            this.btn_Add_User.Size = new System.Drawing.Size(202, 41);
            this.btn_Add_User.TabIndex = 24;
            this.btn_Add_User.Text = "Add User";
            this.btn_Add_User.UseVisualStyleBackColor = false;
            this.btn_Add_User.Click += new System.EventHandler(this.btn_Add_User_Click);
            // 
            // UC_User_Management
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.btn_Delete_User);
            this.Controls.Add(this.btn_Update_User);
            this.Controls.Add(this.btn_Add_User);
            this.Controls.Add(this.lbl_User_Management_Master);
            this.Name = "UC_User_Management";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_User_Management_Master;
        private System.Windows.Forms.Button btn_Delete_User;
        private System.Windows.Forms.Button btn_Update_User;
        private System.Windows.Forms.Button btn_Add_User;
    }
}
