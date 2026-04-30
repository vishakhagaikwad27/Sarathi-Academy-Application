using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Sarthi_Academy_Application.Forms.Admission
{
    public partial class frm_Add_New_Admission : Form
    {
        public frm_Add_New_Admission()
        {
            InitializeComponent();
        }

        void Clear_Controls()
        {
            tb_Student_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Admission_Details", "Student_Id", 1));

            tb_Student_Name.Clear();
            tb_Mothers_Name.Clear();
            dtp_DOB.Value = DateTime.Today;
            tb_Mobile_No.Clear();
            tb_Alternate_Mob_No.Clear();
            tb_Adhar_No.Clear();
            tb_10th_Seat_No.Clear();
            tb_10th_Marks.Clear();
            tb_10th_Board.Clear();
            tb_11th_Seat_No.Clear();
            tb_11th_Marks.Clear();
            tb_11th_Board.Clear();
            cmb_School_Name.SelectedIndex = -1;
            cmb_College_Name.SelectedIndex = -1;

            cmb_School_Name.Text = " ";
            cmb_College_Name.Text = " ";

            if (pb_Photo.Image != null)
            {
                pb_Photo.Image.Dispose();
                pb_Photo.Image = null;
            }

            if (pb_Sign.Image != null)
            {
                pb_Sign.Image.Dispose();
                pb_Sign.Image = null;
            }
        }

        private void frm_Add_New_Admission_Load(object sender, EventArgs e)
        {
            if (Sarathi_App_Shared_Content.UAFlag == true)
            {
                btn_Search.Visible = true;
                tb_Student_ID.Enabled = true;
                btn_Update.Visible = true;
                btn_Save_and_Next.Visible = false;
            }
            else
            {
                tb_Student_ID.Text = Convert.ToString(Sarathi_App_Shared_Content.Auto_Incr("Admission_Details", "Student_Id", 1));
            }
        }
        
        private void btn_Save_Click(object sender, EventArgs e)
        {

            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Student_Name.Text != "" && tb_Mothers_Name.Text != "" && dtp_DOB.Text != "" && tb_Mobile_No.Text != "" && tb_Alternate_Mob_No.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = @"INSERT INTO Admission_Details (Student_Id, Date, Student_Name, Mother_Name, Date_Of_Birth, Mob_No, Alt_Mob_No, Adhar_No, Tenth_Seat_No, Tenth_Marks, Tenth_Board, Tenth_School, Eleventh_Seat_No, Eleventh_Marks, Eleventh_Board, Eleventh_College, Photo, Sign ) VALUES ( @SID, @Date, @SNm, @MNm, @DOB,@MNo, @AMNo, @ANo, @T10Seat, @T10Marks, @T10Board, @School, @T11Seat, @T11Marks, @T11Board, @College,  @Photo, @Sign )";

                Cmd.Parameters.Add("SID", SqlDbType.Int).Value = tb_Student_ID.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Text;
                Cmd.Parameters.Add("SNm", SqlDbType.VarChar).Value = tb_Student_Name.Text;
                Cmd.Parameters.Add("MNm", SqlDbType.VarChar).Value = tb_Mothers_Name.Text;
                Cmd.Parameters.Add("DOB", SqlDbType.Date).Value = dtp_DOB.Text;
                Cmd.Parameters.Add("MNo", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("AMNo", SqlDbType.Decimal).Value = tb_Alternate_Mob_No.Text;

                Cmd.Parameters.Add("@ANo", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(tb_Adhar_No.Text) ? (object)DBNull.Value : tb_Adhar_No.Text;
                Cmd.Parameters.Add("@T10Seat", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(tb_10th_Seat_No.Text) ? (object)DBNull.Value : tb_10th_Seat_No.Text;
                Cmd.Parameters.Add("@T10Marks", SqlDbType.Decimal).Value = string.IsNullOrWhiteSpace(tb_10th_Marks.Text) ? (object)DBNull.Value : tb_10th_Marks.Text;
                Cmd.Parameters.Add("@T10Board", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(tb_10th_Board.Text) ? (object)DBNull.Value : tb_10th_Board.Text;
                Cmd.Parameters.Add("@School", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(cmb_School_Name.Text) ? (object)DBNull.Value : cmb_School_Name.Text;
                Cmd.Parameters.Add("@T11Seat", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(tb_11th_Seat_No.Text) ? (object)DBNull.Value : tb_11th_Seat_No.Text;
                Cmd.Parameters.Add("@T11Marks", SqlDbType.Decimal).Value = string.IsNullOrWhiteSpace(tb_11th_Marks.Text) ? (object)DBNull.Value : tb_11th_Marks.Text;
                Cmd.Parameters.Add("@T11Board", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(tb_11th_Board.Text) ? (object)DBNull.Value : tb_11th_Board.Text;
                Cmd.Parameters.Add("@College", SqlDbType.VarChar).Value = string.IsNullOrWhiteSpace(cmb_College_Name.Text) ? (object)DBNull.Value : cmb_College_Name.Text;

                // PHOTO
                ImageConverter IC1 = new ImageConverter();
                byte[] imgArray1 = (byte[])IC1.ConvertTo(pb_Photo.Image, typeof(byte[]));
                Cmd.Parameters.Add("@Photo", SqlDbType.Image).Value = imgArray1;

                //Sign
                ImageConverter IC2 = new ImageConverter();
                byte[] imgArray2 = (byte[])IC2.ConvertTo(pb_Sign.Image, typeof(byte[]));
                Cmd.Parameters.Add("@Sign", SqlDbType.Image).Value = imgArray2;

                Cmd.ExecuteNonQuery();

                MessageBox.Show("Admission Process Completed Successfully.\n\nStudent details have been saved.","Admission Successful",MessageBoxButtons.OK,MessageBoxIcon.Information);

                MessageBox.Show("Next Step:\nPlease complete the payment process in the Accept Payment Form.","Proceed to Payment",MessageBoxButtons.OK,MessageBoxIcon.Information);


                ///
                Sarathi_App_Shared_Content.Stud_ID = Convert.ToInt32(tb_Student_ID.Text);
                Sarathi_App_Shared_Content.Mob_No = Convert.ToInt64(tb_Mobile_No.Text);
                Sarathi_App_Shared_Content.Stud_Name = tb_Student_Name.Text;
                Clear_Controls();
            }
            else
            {
                MessageBox.Show("Student Name, Mother Name, DOB, Mobile No, Alternate Mobile No", "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Sarathi_App_Shared_Content.Con_Stop();

            /// Accept Payment Form
            Forms.Admission.frm_Accept_Payment Obj = new Forms.Admission.frm_Accept_Payment() { TopLevel = false, TopMost = true };
            Forms.frm_Main_Form.pnl_Container.Controls.Clear();
            Forms.frm_Main_Form.pnl_Container.Controls.Add(Obj);
            Obj.Show();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            Clear_Controls();
        }

        private void Only_Text(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Text(e);
        }

        private void Only_Numeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_Numeric(e);
        }

        private void Only_AlphaNumeric(object sender, KeyPressEventArgs e)
        {
            Sarathi_App_Shared_Content.Only_AlphaNumeric(e);
        }



        private void pb_Photo_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "My Files (*.jpg; *.ipeg; *.gif; *.bmp)| *.jpg; *.ipeg; *.gif; *.bmp";
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                pb_Photo.Image = new Bitmap(OFD.FileName);
            }
        }
        private void pb_Sign_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.Filter = "My Files (*.jpg; *.ipeg; *.gif; *.bmp)| *.jpg; *.ipeg; *.gif; *.bmp";
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                pb_Sign.Image = new Bitmap(OFD.FileName);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            Sarathi_App_Shared_Content.Con_Start();

            if (tb_Student_Name.Text != "" && tb_Mothers_Name.Text != "" && dtp_DOB.Text != "" && tb_Mobile_No.Text != "" && tb_Alternate_Mob_No.Text != "" && tb_Adhar_No.Text != "" && tb_10th_Seat_No.Text != "" && tb_10th_Marks.Text != "" && tb_10th_Board.Text != "" && cmb_School_Name.Text != "" && tb_11th_Seat_No.Text != "" && tb_11th_Marks.Text != "" && tb_11th_Board.Text != "" && cmb_College_Name.Text != "")
            {
                SqlCommand Cmd = new SqlCommand();
                Cmd.Connection = Sarathi_App_Shared_Content.Con;

                Cmd.CommandText = @"Update Admission_Details set Student_Id= @SID, Date= @Date, Student_Name= @SNm, Mother_Name= @MNm, Date_Of_Birth= @DOB, Mob_No= @MNo, Alt_Mob_No= @AMNo, Adhar_No = @ANo, Tenth_Seat_No = @10SNo, Tenth_Marks = @10Marks, Tenth_Board = @10Board, Tenth_School = @Scl, Eleventh_Seat_No = @11SNo, Eleventh_Marks = @11Marks, Eleventh_Board = @11Board, Eleventh_College = @Clg, Photo = @Photo, Sign = @Sign where Student_ID= @SID";

                Cmd.Parameters.Add("SID", SqlDbType.Int).Value = tb_Student_ID.Text;
                Cmd.Parameters.Add("Date", SqlDbType.Date).Value = dtp_Date.Text;
                Cmd.Parameters.Add("SNm", SqlDbType.VarChar).Value = tb_Student_Name.Text;
                Cmd.Parameters.Add("MNm", SqlDbType.VarChar).Value = tb_Mothers_Name.Text;
                Cmd.Parameters.Add("DOB", SqlDbType.Date).Value = dtp_DOB.Text;
                Cmd.Parameters.Add("MNo", SqlDbType.Decimal).Value = tb_Mobile_No.Text;
                Cmd.Parameters.Add("AMNo", SqlDbType.Decimal).Value = tb_Alternate_Mob_No.Text;
                Cmd.Parameters.Add("ANo", SqlDbType.Decimal).Value = tb_Adhar_No.Text;

                Cmd.Parameters.Add("10SNo", SqlDbType.NVarChar).Value = tb_10th_Seat_No.Text;
                Cmd.Parameters.Add("10Marks", SqlDbType.Decimal).Value = tb_10th_Marks.Text;
                Cmd.Parameters.Add("10Board", SqlDbType.NVarChar).Value = tb_10th_Board.Text;
                Cmd.Parameters.Add("Scl", SqlDbType.NVarChar).Value = cmb_School_Name.Text;
                Cmd.Parameters.Add("11SNo", SqlDbType.NVarChar).Value = tb_11th_Seat_No.Text;
                Cmd.Parameters.Add("11Marks", SqlDbType.Decimal).Value = tb_11th_Marks.Text;
                Cmd.Parameters.Add("11Board", SqlDbType.NVarChar).Value = tb_11th_Board.Text;
                Cmd.Parameters.Add("Clg", SqlDbType.NVarChar).Value = cmb_College_Name.Text;

                ImageConverter IC1 = new ImageConverter();
                byte[] imgArray1 = (byte[])IC1.ConvertTo(pb_Photo.Image, typeof(byte[]));
                Cmd.Parameters.Add("@Photo", SqlDbType.Image).Value = imgArray1;

                ImageConverter IC2 = new ImageConverter();
                byte[] imgArray2 = (byte[])IC2.ConvertTo(pb_Photo.Image, typeof(byte[]));
                Cmd.Parameters.Add("@Sign", SqlDbType.Image).Value = imgArray2;

                Cmd.ExecuteNonQuery();

                MessageBox.Show("Admission Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Clear_Controls();
                tb_Student_ID.Clear();

            }
            else
            {
                MessageBox.Show("Fill All Compulsory Fields..!", "Incomplete Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            Sarathi_App_Shared_Content.Con_Stop();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            if (tb_Student_ID.Text == "")
            {
                MessageBox.Show("Please enter Student ID first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Sarathi_App_Shared_Content.Con_Start();

            SqlCommand Cmd = new SqlCommand();
            Cmd.Connection = Sarathi_App_Shared_Content.Con;
            Cmd.CommandText = "SELECT * FROM Admission_Details WHERE Student_ID = @SID";
            Cmd.Parameters.Add("@SID", SqlDbType.Int).Value = Convert.ToInt32(tb_Student_ID.Text);

            SqlDataReader Dr = Cmd.ExecuteReader();

            if (Dr.Read())
            {
                dtp_Date.Value = Convert.ToDateTime(Dr["Date"]);
                tb_Student_Name.Text = Dr["Student_Name"].ToString();
                tb_Mothers_Name.Text = Dr["Mother_Name"].ToString();
                dtp_DOB.Value = Convert.ToDateTime(Dr["Date_Of_Birth"]);
                tb_Mobile_No.Text = Dr["Mob_No"].ToString();
                tb_Alternate_Mob_No.Text = Dr["Alt_Mob_No"].ToString();
                tb_Adhar_No.Text = Dr["Adhar_No"].ToString();

                tb_10th_Seat_No.Text = Dr["Tenth_Seat_No"].ToString();
                tb_10th_Marks.Text = Dr["Tenth_Marks"].ToString();
                tb_10th_Board.Text = Dr["Tenth_Board"].ToString();
                cmb_School_Name.Text = Dr["Tenth_School"].ToString();

                tb_11th_Seat_No.Text = Dr["Eleventh_Seat_No"].ToString();
                tb_11th_Marks.Text = Dr["Eleventh_Marks"].ToString();
                tb_11th_Board.Text = Dr["Eleventh_Board"].ToString();
                cmb_College_Name.Text = Dr["Eleventh_College"].ToString();
            }
            else
            {
                MessageBox.Show("Student ID not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb_Student_ID.Clear();
            }

            Dr.Close();
            Sarathi_App_Shared_Content.Con_Stop();
        }
    }
}
