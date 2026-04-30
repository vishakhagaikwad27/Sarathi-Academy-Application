
namespace Sarthi_Academy_Application.Forms.Batch
{
    partial class frm_Batch_List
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
            this.dgv_Batch_List = new System.Windows.Forms.DataGridView();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.lbl_Standard = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Batch_List)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Batch_List
            // 
            this.dgv_Batch_List.AllowUserToAddRows = false;
            this.dgv_Batch_List.AllowUserToDeleteRows = false;
            this.dgv_Batch_List.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Batch_List.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Batch_List.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_Batch_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Batch_List.Location = new System.Drawing.Point(12, 86);
            this.dgv_Batch_List.Name = "dgv_Batch_List";
            this.dgv_Batch_List.ReadOnly = true;
            this.dgv_Batch_List.Size = new System.Drawing.Size(968, 471);
            this.dgv_Batch_List.TabIndex = 4;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(843, 31);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(137, 48);
            this.btn_Refresh.TabIndex = 5;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Location = new System.Drawing.Point(366, 43);
            this.cmb_Standard.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(242, 32);
            this.cmb_Standard.TabIndex = 1;
            this.cmb_Standard.SelectedIndexChanged += new System.EventHandler(this.cmb_Standard_SelectedIndexChanged);
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(449, 9);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(85, 32);
            this.lbl_Standard.TabIndex = 69;
            this.lbl_Standard.Text = "Standard";
            // 
            // frm_Batch_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.cmb_Standard);
            this.Controls.Add(this.lbl_Standard);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.dgv_Batch_List);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Batch_List";
            this.Text = "frm_Batch_List";
            this.Load += new System.EventHandler(this.frm_Batch_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Batch_List)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Batch_List;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.Label lbl_Standard;
    }
}