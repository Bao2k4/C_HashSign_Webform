using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace HOABAO_6936
{
    public class xuly : System.Web.UI.Page
    {
        SqlConnection con;
        private void connect()
        {
            string path = Page.Server.MapPath("App_Data");
            path += "\\Database1.mdf";
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + path + ";Integrated Security=True");
            con.Open();
        }

        private void close_connect()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }

        public DataTable GetData(string q)
        {
            DataTable dt = new DataTable();
            try
            {
                connect();
                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.Fill(dt);
            }
            catch
            {
                dt = null;
            }
            finally
            {
                close_connect();
            }
            return dt;
        }
    }
}