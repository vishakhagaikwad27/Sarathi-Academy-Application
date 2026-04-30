
namespace Sarthi_Academy_Application.Forms.Staff
{
    partial class frm_Staff_List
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
            this.dgv_Staff_List = new System.Windows.Forms.DataGridView();
            this.cmb_Designation = new System.Windows.Forms.ComboBox();
            this.lbl_Designation = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Staff_List)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Staff_List
            // 
            this.dgv_Staff_List.AllowUserToAddRows = false;
            this.dgv_Staff_List.AllowUserToDeleteRows = false;
            this.dgv_Staff_List.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Staff_List.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Staff_List.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_Staff_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Staff_List.Location = new System.Drawing.Point(12, 88);
            this.dgv_Staff_List.Name = "dgv_Staff_List";
            this.dgv_Staff_List.ReadOnly = true;
            this.dgv_Staff_List.Size = new System.Drawing.Size(968, 469);
            this.dgv_Staff_List.TabIndex = 2;
            // 
            // cmb_Designation
            // 
            this.cmb_Designation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Designation.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Designation.FormattingEnabled = true;
            this.cmb_Designation.Location = new System.Drawing.Point(355, 49);
            this.cmb_Designation.Name = "cmb_Designation";
            this.cmb_Designation.Size = new System.Drawing.Size(287, 33);
            this.cmb_Designation.TabIndex = 1;
            this.cmb_Designation.SelectedIndexChanged += new System.EventHandler(this.cmb_Designation_SelectedIndexChanged);
            // 
            // lbl_Designation
            // 
            this.lbl_Designation.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Designation.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Designation.Location = new System.Drawing.Point(444, 9);
            this.lbl_Designation.Name = "lbl_Designation";
            this.lbl_Designation.Size = new System.Drawing.Size(109, 37);
            this.lbl_Designation.TabIndex = 10;
            this.lbl_Designation.Text = "Designation";
            this.lbl_Designation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(823, 33);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(137, 48);
            this.btn_Refresh.TabIndex = 66;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frm_Staff_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.cmb_Designation);
            this.Controls.Add(this.lbl_Designation);
            this.Controls.Add(this.dgv_Staff_List);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Staff_List";
            this.Text = "frm_Staff_List";
            this.Load += new System.EventHandler(this.frm_Staff_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Staff_List)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Staff_List;
        private System.Windows.Forms.ComboBox cmb_Designation;
        private System.Windows.Forms.Label lbl_Designation;
        private System.Windows.Forms.Button btn_Refresh;
    }
}