
namespace Sarthi_Academy_Application.UC_Headers
{
    partial class UC_Batch_Header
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
            this.lbl_Batch_Header = new System.Windows.Forms.Label();
            this.btn_Batch_List = new System.Windows.Forms.Button();
            this.btn_Batch = new System.Windows.Forms.Button();
            this.btn_Update_Batch = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_Batch_Header
            // 
            this.lbl_Batch_Header.AutoSize = true;
            this.lbl_Batch_Header.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Batch_Header.Font = new System.Drawing.Font("Lucida Bright", 26F, System.Drawing.FontStyle.Bold);
            this.lbl_Batch_Header.ForeColor = System.Drawing.Color.Moccasin;
            this.lbl_Batch_Header.Location = new System.Drawing.Point(354, 14);
            this.lbl_Batch_Header.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Batch_Header.Name = "lbl_Batch_Header";
            this.lbl_Batch_Header.Size = new System.Drawing.Size(245, 40);
            this.lbl_Batch_Header.TabIndex = 30;
            this.lbl_Batch_Header.Text = "Batch Master";
            // 
            // btn_Batch_List
            // 
            this.btn_Batch_List.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Batch_List.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Batch_List.ForeColor = System.Drawing.Color.Blue;
            this.btn_Batch_List.Location = new System.Drawing.Point(762, 67);
            this.btn_Batch_List.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Batch_List.Name = "btn_Batch_List";
            this.btn_Batch_List.Size = new System.Drawing.Size(185, 41);
            this.btn_Batch_List.TabIndex = 29;
            this.btn_Batch_List.Text = "Batch List";
            this.btn_Batch_List.UseVisualStyleBackColor = false;
            this.btn_Batch_List.Click += new System.EventHandler(this.btn_Batch_List_Click);
            // 
            // btn_Batch
            // 
            this.btn_Batch.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Batch.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Batch.ForeColor = System.Drawing.Color.Blue;
            this.btn_Batch.Location = new System.Drawing.Point(49, 67);
            this.btn_Batch.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Batch.Name = "btn_Batch";
            this.btn_Batch.Size = new System.Drawing.Size(202, 41);
            this.btn_Batch.TabIndex = 27;
            this.btn_Batch.Text = "Add New Batch";
            this.btn_Batch.UseVisualStyleBackColor = false;
            this.btn_Batch.Click += new System.EventHandler(this.btn_Batch_Click);
            // 
            // btn_Update_Batch
            // 
            this.btn_Update_Batch.BackColor = System.Drawing.Color.FloralWhite;
            this.btn_Update_Batch.Font = new System.Drawing.Font("Mongolian Baiti", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Update_Batch.ForeColor = System.Drawing.Color.Blue;
            this.btn_Update_Batch.Location = new System.Drawing.Point(408, 67);
            this.btn_Update_Batch.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Update_Batch.Name = "btn_Update_Batch";
            this.btn_Update_Batch.Size = new System.Drawing.Size(176, 41);
            this.btn_Update_Batch.TabIndex = 31;
            this.btn_Update_Batch.Text = "Update Batch";
            this.btn_Update_Batch.UseVisualStyleBackColor = false;
            this.btn_Update_Batch.Click += new System.EventHandler(this.btn_Update_Batch_Click);
            // 
            // UC_Batch_Header
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.Controls.Add(this.btn_Update_Batch);
            this.Controls.Add(this.lbl_Batch_Header);
            this.Controls.Add(this.btn_Batch_List);
            this.Controls.Add(this.btn_Batch);
            this.Name = "UC_Batch_Header";
            this.Size = new System.Drawing.Size(996, 123);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Batch_Header;
        private System.Windows.Forms.Button btn_Batch_List;
        private System.Windows.Forms.Button btn_Batch;
        private System.Windows.Forms.Button btn_Update_Batch;
    }
}
