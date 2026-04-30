
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Expence_Header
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
            this.btn_Add_Expence = new System.Windows.Forms.Button();
            this.lbl_Expence_Header = new System.Windows.Forms.Label();
            this.btn_Expence_List = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Add_Expence
            // 
            this.btn_Add_Expence.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Add_Expence.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add_Expence.ForeColor = System.Drawing.Color.Blue;
            this.btn_Add_Expence.Location = new System.Drawing.Point(66, 67);
            this.btn_Add_Expence.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Add_Expence.Name = "btn_Add_Expence";
            this.btn_Add_Expence.Size = new System.Drawing.Size(174, 41);
            this.btn_Add_Expence.TabIndex = 23;
            this.btn_Add_Expence.Text = "Add Expence";
            this.btn_Add_Expence.UseVisualStyleBackColor = false;
            this.btn_Add_Expence.Click += new System.EventHandler(this.btn_Add_Expence_Click);
            // 
            // lbl_Expence_Header
            // 
            this.lbl_Expence_Header.AutoSize = true;
            this.lbl_Expence_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Expence_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Expence_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Expence_Header.Location = new System.Drawing.Point(354, 14);
            this.lbl_Expence_Header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Expence_Header.Name = "lbl_Expence_Header";
            this.lbl_Expence_Header.Size = new System.Drawing.Size(295, 40);
            this.lbl_Expence_Header.TabIndex = 26;
            this.lbl_Expence_Header.Text = "Expence Master";
            // 
            // btn_Expence_List
            // 
            this.btn_Expence_List.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Expence_List.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Expence_List.ForeColor = System.Drawing.Color.Blue;
            this.btn_Expence_List.Location = new System.Drawing.Point(758, 67);
            this.btn_Expence_List.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Expence_List.Name = "btn_Expence_List";
            this.btn_Expence_List.Size = new System.Drawing.Size(168, 41);
            this.btn_Expence_List.TabIndex = 25;
            this.btn_Expence_List.Text = "Expence List";
            this.btn_Expence_List.UseVisualStyleBackColor = false;
            this.btn_Expence_List.Click += new System.EventHandler(this.btn_Expence_List_Click);
            // 
            // UC_Expence_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.lbl_Expence_Header);
            this.Controls.Add(this.btn_Expence_List);
            this.Controls.Add(this.btn_Add_Expence);
            this.Name = "UC_Expence_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Add_Expence;
        private System.Windows.Forms.Label lbl_Expence_Header;
        private System.Windows.Forms.Button btn_Expence_List;
    }
}
