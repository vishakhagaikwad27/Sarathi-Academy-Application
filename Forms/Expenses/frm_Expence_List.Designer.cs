
namespace Sarthi_Academy_Application.Forms.Expenses
{
    partial class frm_Expence_List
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
            this.dgv_Expence_List = new System.Windows.Forms.DataGridView();
            this.cmb_Month = new System.Windows.Forms.ComboBox();
            this.cmb_Year = new System.Windows.Forms.ComboBox();
            this.lbl_Month = new System.Windows.Forms.Label();
            this.lbl_Year = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Expence_List)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Expence_List
            // 
            this.dgv_Expence_List.AllowUserToAddRows = false;
            this.dgv_Expence_List.AllowUserToDeleteRows = false;
            this.dgv_Expence_List.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Expence_List.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Expence_List.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_Expence_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Expence_List.Location = new System.Drawing.Point(12, 106);
            this.dgv_Expence_List.Name = "dgv_Expence_List";
            this.dgv_Expence_List.ReadOnly = true;
            this.dgv_Expence_List.Size = new System.Drawing.Size(968, 451);
            this.dgv_Expence_List.TabIndex = 85;
            // 
            // cmb_Month
            // 
            this.cmb_Month.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Month.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Month.FormattingEnabled = true;
            this.cmb_Month.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.cmb_Month.Location = new System.Drawing.Point(117, 62);
            this.cmb_Month.Name = "cmb_Month";
            this.cmb_Month.Size = new System.Drawing.Size(229, 32);
            this.cmb_Month.TabIndex = 90;
            this.cmb_Month.SelectedIndexChanged += new System.EventHandler(this.cmb_Month_SelectedIndexChanged);
            // 
            // cmb_Year
            // 
            this.cmb_Year.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Year.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Year.FormattingEnabled = true;
            this.cmb_Year.Items.AddRange(new object[] {
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029"});
            this.cmb_Year.Location = new System.Drawing.Point(492, 62);
            this.cmb_Year.Name = "cmb_Year";
            this.cmb_Year.Size = new System.Drawing.Size(221, 32);
            this.cmb_Year.TabIndex = 91;
            this.cmb_Year.SelectedIndexChanged += new System.EventHandler(this.cmb_Year_SelectedIndexChanged);
            // 
            // lbl_Month
            // 
            this.lbl_Month.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Month.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Month.Location = new System.Drawing.Point(148, 9);
            this.lbl_Month.Name = "lbl_Month";
            this.lbl_Month.Size = new System.Drawing.Size(156, 38);
            this.lbl_Month.TabIndex = 94;
            this.lbl_Month.Text = "Month";
            this.lbl_Month.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Year
            // 
            this.lbl_Year.Font = new System.Drawing.Font("Modern No. 20", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Year.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Year.Location = new System.Drawing.Point(526, 9);
            this.lbl_Year.Name = "lbl_Year";
            this.lbl_Year.Size = new System.Drawing.Size(140, 38);
            this.lbl_Year.TabIndex = 93;
            this.lbl_Year.Text = "Year";
            this.lbl_Year.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.Window;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21.75F);
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(851, 49);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(129, 45);
            this.btn_Refresh.TabIndex = 92;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frm_Expence_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.cmb_Month);
            this.Controls.Add(this.cmb_Year);
            this.Controls.Add(this.lbl_Month);
            this.Controls.Add(this.lbl_Year);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.dgv_Expence_List);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Expence_List";
            this.Text = "frm_Expence_List";
            this.Load += new System.EventHandler(this.frm_Expence_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Expence_List)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Expence_List;
        private System.Windows.Forms.ComboBox cmb_Month;
        private System.Windows.Forms.ComboBox cmb_Year;
        private System.Windows.Forms.Label lbl_Month;
        private System.Windows.Forms.Label lbl_Year;
        private System.Windows.Forms.Button btn_Refresh;
    }
}