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
    public partial class product : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            xuly kn = new xuly();
            if (Page.IsPostBack) return;
            string q;
            if(Context.Items["ml"] == null)
            {
                q = "select * from MATHANG";

            }
            else
            {
                string maloai = Context.Items["ml"].ToString();
                q = "select * from MATHANG where MaHang = '" + maloai + "'";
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

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            string mahang = ((ImageButton)sender).CommandArgument;
            Context.Items["mh"] = mahang;
            Server.Transfer("Detail.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            IButtonControl btn = sender as IButtonControl;
            string mahang = btn.CommandArgument;
            Context.Items["mh"] = mahang;
            Server.Transfer("Detail.aspx");
        }
    }
}