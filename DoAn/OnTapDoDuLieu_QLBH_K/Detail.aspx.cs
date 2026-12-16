using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace OnTapDoDuLieu_QLBH_K
{
    public partial class Detail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            xuly kn = new xuly();
            if (Page.IsPostBack) return;
            string q;
            if (Context.Items["mh"] == null)
            {
                q = "select * from MATHANG";

            }
            else
            {
                string mathang = Context.Items["mh"].ToString();
                q = "select * from MATHANG where MaHang = '" + mathang + "'";
            }
            try
            {
                this.DataList2.DataSource = kn.GetData(q) ;
                this.DataList2.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }
    }
}