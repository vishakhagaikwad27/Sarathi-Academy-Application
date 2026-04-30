
namespace Sarthi_Academy_Application.Forms.Admission
{
    partial class frm_Admission_List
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
            this.dgv_Admission_List = new System.Windows.Forms.DataGridView();
            this.cmb_Standard = new System.Windows.Forms.ComboBox();
            this.lbl_Standard = new System.Windows.Forms.Label();
            this.cmb_Batch = new System.Windows.Forms.ComboBox();
            this.lbl_Batch = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.lbl_Course = new System.Windows.Forms.Label();
            this.cmb_Course = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Admission_List)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Admission_List
            // 
            this.dgv_Admission_List.AllowUserToAddRows = false;
            this.dgv_Admission_List.AllowUserToDeleteRows = false;
            this.dgv_Admission_List.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Admission_List.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv_Admission_List.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_Admission_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Admission_List.Location = new System.Drawing.Point(12, 87);
            this.dgv_Admission_List.Name = "dgv_Admission_List";
            this.dgv_Admission_List.ReadOnly = true;
            this.dgv_Admission_List.Size = new System.Drawing.Size(968, 470);
            this.dgv_Admission_List.TabIndex = 4;
            // 
            // cmb_Standard
            // 
            this.cmb_Standard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Standard.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Standard.FormattingEnabled = true;
            this.cmb_Standard.Location = new System.Drawing.Point(27, 43);
            this.cmb_Standard.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Standard.Name = "cmb_Standard";
            this.cmb_Standard.Size = new System.Drawing.Size(227, 32);
            this.cmb_Standard.TabIndex = 1;
            // 
            // lbl_Standard
            // 
            this.lbl_Standard.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Standard.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Standard.Location = new System.Drawing.Point(102, 9);
            this.lbl_Standard.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Standard.Name = "lbl_Standard";
            this.lbl_Standard.Size = new System.Drawing.Size(85, 32);
            this.lbl_Standard.TabIndex = 74;
            this.lbl_Standard.Text = "Standard";
            // 
            // cmb_Batch
            // 
            this.cmb_Batch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Batch.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Batch.FormattingEnabled = true;
            this.cmb_Batch.Location = new System.Drawing.Point(585, 42);
            this.cmb_Batch.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Batch.Name = "cmb_Batch";
            this.cmb_Batch.Size = new System.Drawing.Size(227, 32);
            this.cmb_Batch.TabIndex = 3;
            // 
            // lbl_Batch
            // 
            this.lbl_Batch.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Batch.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Batch.Location = new System.Drawing.Point(663, 9);
            this.lbl_Batch.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Batch.Name = "lbl_Batch";
            this.lbl_Batch.Size = new System.Drawing.Size(67, 32);
            this.lbl_Batch.TabIndex = 71;
            this.lbl_Batch.Text = "Batch";
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Refresh.Font = new System.Drawing.Font("Mongolian Baiti", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.Crimson;
            this.btn_Refresh.Location = new System.Drawing.Point(833, 32);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(137, 48);
            this.btn_Refresh.TabIndex = 5;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            // 
            // lbl_Course
            // 
            this.lbl_Course.Font = new System.Drawing.Font("Modern No. 20", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Course.ForeColor = System.Drawing.Color.MediumBlue;
            this.lbl_Course.Location = new System.Drawing.Point(388, 9);
            this.lbl_Course.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Course.Name = "lbl_Course";
            this.lbl_Course.Size = new System.Drawing.Size(77, 32);
            this.lbl_Course.TabIndex = 72;
            this.lbl_Course.Text = "Course";
            // 
            // cmb_Course
            // 
            this.cmb_Course.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Course.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Course.FormattingEnabled = true;
            this.cmb_Course.Location = new System.Drawing.Point(300, 42);
            this.cmb_Course.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_Course.Name = "cmb_Course";
            this.cmb_Course.Size = new System.Drawing.Size(245, 32);
            this.cmb_Course.TabIndex = 2;
            // 
            // frm_Admission_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 569);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.cmb_Course);
            this.Controls.Add(this.cmb_Standard);
            this.Controls.Add(this.lbl_Standard);
            this.Controls.Add(this.lbl_Course);
            this.Controls.Add(this.cmb_Batch);
            this.Controls.Add(this.lbl_Batch);
            this.Controls.Add(this.dgv_Admission_List);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Admission_List";
            this.Text = "frm_Admission_List";
            this.Load += new System.EventHandler(this.frm_Admission_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Admission_List)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Admission_List;
        private System.Windows.Forms.ComboBox cmb_Standard;
        private System.Windows.Forms.Label lbl_Standard;
        private System.Windows.Forms.ComboBox cmb_Batch;
        private System.Windows.Forms.Label lbl_Batch;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Label lbl_Course;
        private System.Windows.Forms.ComboBox cmb_Course;
    }
}