using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sarthi_Academy_Application
{
    class Sarathi_App_Shared_Content
    {
        public static int Stud_ID = 0;
        public static String Stud_Name = "";
        public static long Mob_No = 0;

        public static int UserRole = 0;
        public static String LoggedInUName = "Dummy";

        public static bool UAFlag = false;

        public static SqlConnection Con = new SqlConnection(@"Data Source=LAPTOP-9K1QB8VR;Initial Catalog=Sarathi_Student_Admission_System_DB;Integrated Security=True");

        public static void Con_Start()
        {
            if (Con.State != System.Data.ConnectionState.Open)
            {
                Con.Open();
            }
        }

        public static void Con_Stop()
        {
            if (Con.State != System.Data.ConnectionState.Closed)
            {
                Con.Close();
            }
        }

        public static void Only_Numeric(KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
            }
        }

        public static void Only_Text(KeyPressEventArgs e)
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Space) || (e.KeyChar == (char)Keys.ShiftKey) || (e.KeyChar == (char)Keys.CapsLock)))
            {
                e.Handled = true;
            }
        }

        public static void Only_AlphaNumeric(KeyPressEventArgs e)
        {
            if (!(Char.IsLetterOrDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Space) || (e.KeyChar == (char)Keys.ShiftKey) || (e.KeyChar == (char)Keys.CapsLock)))
            {
                e.Handled = true;
            }
        }

        public static void Only_Decimal(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        public static int Auto_Incr(string Table_Name, string ID_Field_Name, int Start_Point)
        {
            Con_Start();

            int Cnt = 0;

            SqlCommand Cmd = new SqlCommand();

            Cmd.Connection = Con;
            Cmd.CommandText = "Select Count(*) From " + Table_Name + "";

            Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            if (Cnt > 0)
            {
                Cmd.Dispose();

                Cmd.Connection = Con;
                Cmd.CommandText = "Select Max(" + ID_Field_Name + ") From " + Table_Name + "";

                Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

                Cnt += 1;
            }
            else
            {
                Cnt = Start_Point;
            }

            Con_Stop();
            return Cnt; 
        }

        public static void Bind_Grid(DataGridView DGV, string Query)
        {
            Con_Start();

            //DGV.Rows.Clear();

            SqlDataAdapter SDA = new SqlDataAdapter(Query, Con);

            DataTable dt = new DataTable();

            SDA.Fill(dt);

            DGV.DataSource = dt;

            Con_Stop();
        }

        public static void Bind_Combobox(ComboBox Refcmb, string Qurery, string Column)
        {
            Con_Start();

            //Refcmb.Items.Clear();

            SqlCommand Cmd = new SqlCommand();

            Cmd.Connection = Con;
            Cmd.CommandText = Qurery;

            SqlDataReader Dr = Cmd.ExecuteReader();

            Refcmb.Items.Clear();

            while (Dr.Read())
            {
                Refcmb.Items.Add(Dr.GetString(Dr.GetOrdinal(Column)));
            }

            Dr.Dispose();
            Con_Stop();
        }

        public static void Get_Single_Value(string Query, TextBox tb)
        {
            Con_Start();

            SqlCommand cmd = new SqlCommand(Query, Con);
            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                tb.Text = result.ToString();
            }
            else
            {
                tb.Text = "0";   // default value
            }

            Con_Stop();
        }
    }
}
