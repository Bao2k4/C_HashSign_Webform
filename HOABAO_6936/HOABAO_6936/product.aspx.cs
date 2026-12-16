using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace HOABAO_6936
{
    public partial class product : System.Web.UI.Page
    {
        xuly kn = new xuly();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack) return;
            string q;
            if(Context.Items["mdm"] == null)
            {
                q = "select * from MATHANG";
            }
            else
            {
                string madanhmuc = Context.Items["mdm"].ToString();
                q = "select * from MATHANG where MaDM = '" + madanhmuc + "'";
            }
            try
            {
                this.DataList1.DataSource = kn.GetData(q);
                this.DataList1.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }
    }
}