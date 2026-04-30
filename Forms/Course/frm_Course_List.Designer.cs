
namespace Sarthi_Academy_Application.Forms.Course
{
    partial class frm_Course_List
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
            this.dgv_Course_List = new System.Windows.Forms.DataGridView();
            this.lbl_Standard = new System.Windows.Forms.Label();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.btn_Refresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Course_List)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Course_List
            // 
            this.dgv_Course_List.AllowUserToAddRows = false;
            this.dgv_Course_List.AllowUserToDeleteRows = false;
            this.dgv_Course_List.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Course_List.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Course_List.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_Course_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Course_List.Location = new System.Drawing.Point(12, 79);
            this.dgv_Course_List.Name = "dgv_Course_List";
            this.dgv_Course_List.ReadOnly = true;
            this.dgv_Course_List.Size = new System.Drawing.Size(968, 478);
            this.dgv_Course_List.TabIndex = 2;
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(448, 9);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(84, 28);
            this.lbl_Standard.TabIndex = 53;
            this.lbl_Standard.Text = "Standard";
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Location = new System.Drawing.Point(368, 42);
            this.cmb_Standard.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(251, 32);
            this.cmb_Standard.TabIndex = 1;
            this.cmb_Standard.SelectedIndexChanged += new System.EventHandler(this.cmb_Standard_SelectedIndexChanged);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(825, 26);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(137, 48);
            this.btn_Refresh.TabIndex = 3;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frm_Course_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.cmb_Standard);
            this.Controls.Add(this.lbl_Standard);
            this.Controls.Add(this.dgv_Course_List);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Course_List";
            this.Text = "frm_Course_List";
            this.Load += new System.EventHandler(this.frm_Course_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Course_List)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Course_List;
        private System.Windows.Forms.Label lbl_Standard;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.Button btn_Refresh;
    }
}