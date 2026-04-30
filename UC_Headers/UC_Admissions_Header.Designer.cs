
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Admissions_Header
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
            this.lbl_Admission_Header = new System.Windows.Forms.Label();
            this.btn_Admission_List = new System.Windows.Forms.Button();
            this.btn_Update_Admission = new System.Windows.Forms.Button();
            this.btn_Admission = new System.Windows.Forms.Button();
            this.btn_Remaining_Payment = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Admission_Header
            // 
            this.lbl_Admission_Header.AutoSize = true;
            this.lbl_Admission_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Admission_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Admission_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Admission_Header.Location = new System.Drawing.Point(327, 15);
            this.lbl_Admission_Header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Admission_Header.Name = "lbl_Admission_Header";
            this.lbl_Admission_Header.Size = new System.Drawing.Size(337, 40);
            this.lbl_Admission_Header.TabIndex = 22;
            this.lbl_Admission_Header.Text = "Admission Master";
            // 
            // btn_Admission_List
            // 
            this.btn_Admission_List.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Admission_List.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Admission_List.ForeColor = System.Drawing.Color.Blue;
            this.btn_Admission_List.Location = new System.Drawing.Point(735, 68);
            this.btn_Admission_List.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Admission_List.Name = "btn_Admission_List";
            this.btn_Admission_List.Size = new System.Drawing.Size(185, 41);
            this.btn_Admission_List.TabIndex = 21;
            this.btn_Admission_List.Text = "Admission List";
            this.btn_Admission_List.UseVisualStyleBackColor = false;
            this.btn_Admission_List.Click += new System.EventHandler(this.btn_Admission_List_Click);
            // 
            // btn_Update_Admission
            // 
            this.btn_Update_Admission.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Update_Admission.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update_Admission.ForeColor = System.Drawing.Color.Blue;
            this.btn_Update_Admission.Location = new System.Drawing.Point(275, 68);
            this.btn_Update_Admission.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update_Admission.Name = "btn_Update_Admission";
            this.btn_Update_Admission.Size = new System.Drawing.Size(176, 41);
            this.btn_Update_Admission.TabIndex = 20;
            this.btn_Update_Admission.Text = "Update Admission";
            this.btn_Update_Admission.UseVisualStyleBackColor = false;
            this.btn_Update_Admission.Click += new System.EventHandler(this.btn_Update_Admission_Click);
            // 
            // btn_Admission
            // 
            this.btn_Admission.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Admission.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Admission.ForeColor = System.Drawing.Color.Blue;
            this.btn_Admission.Location = new System.Drawing.Point(22, 68);
            this.btn_Admission.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Admission.Name = "btn_Admission";
            this.btn_Admission.Size = new System.Drawing.Size(202, 41);
            this.btn_Admission.TabIndex = 19;
            this.btn_Admission.Text = "Add New Admission";
            this.btn_Admission.UseVisualStyleBackColor = false;
            this.btn_Admission.Click += new System.EventHandler(this.btn_Admission_Click);
            // 
            // btn_Remaining_Payment
            // 
            this.btn_Remaining_Payment.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Remaining_Payment.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Remaining_Payment.ForeColor = System.Drawing.Color.Blue;
            this.btn_Remaining_Payment.Location = new System.Drawing.Point(506, 68);
            this.btn_Remaining_Payment.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Remaining_Payment.Name = "btn_Remaining_Payment";
            this.btn_Remaining_Payment.Size = new System.Drawing.Size(176, 41);
            this.btn_Remaining_Payment.TabIndex = 23;
            this.btn_Remaining_Payment.Text = "Remaining Payment ";
            this.btn_Remaining_Payment.UseVisualStyleBackColor = false;
            this.btn_Remaining_Payment.Click += new System.EventHandler(this.btn_Remaining_Payment_Click);
            // 
            // UC_Admissions_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.btn_Remaining_Payment);
            this.Controls.Add(this.lbl_Admission_Header);
            this.Controls.Add(this.btn_Admission_List);
            this.Controls.Add(this.btn_Update_Admission);
            this.Controls.Add(this.btn_Admission);
            this.Name = "UC_Admissions_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Admission_Header;
        private System.Windows.Forms.Button btn_Admission_List;
        private System.Windows.Forms.Button btn_Update_Admission;
        private System.Windows.Forms.Button btn_Admission;
        private System.Windows.Forms.Button btn_Remaining_Payment;
    }
}
