using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace OnTapDoDuLieu_QLBH_K
{
    public class xuly:System.Web.UI.Page
    {
        SqlConnection con;
        //xây dựng hàm kết nối Database
        private void connect()
        {
            string path = Page.Server.MapPath("App_Data");
            path += "\\Database1.mdf";
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename="+ path +";Integrated Security=True");
            con.Open();
        }
        //xây dựng hàm đóng kết nối Database
        private void close_connect()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
        //hàm lấy dữ liệu, tham số truyền vào là chuỗi sql
        public DataTable GetData(string q)
        {
            DataTable dt = new DataTable();
            try
            {
                connect();
                SqlDataAdapter da = new SqlDataAdapter(q,con);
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