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
    public partial class Site1 : System.Web.UI.MasterPage
    {
        xuly kn = new xuly();
        protected void Page_Load(object sender, EventArgs e)
        {
            //thống kê truy cập online
            lblSoLuotTC.Text = (Application["SoLuotTruyCap"] ?? 0).ToString();
            lblOnline.Text = (Application["SLOnline"] ?? 0).ToString();

            //tính tổng số sản phẩm 
            DataTable dt = kn.GetData("SELECT COUNT(*) AS Tong FROM MATHANG");
            lblTongSP.Text = dt.Rows[0]["Tong"].ToString();

            if (Page.IsPostBack) return;
            string q = "select * from DANHMUC";
            try
            {
                this.DataList1.DataSource = kn.GetData(q);
                this.DataList1.DataBind();
            }
            catch(Exception ex)
            {
                Response.Write(ex.Message);
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            string madanhmuc = ((LinkButton)sender).CommandArgument;
            Context.Items["mdm"] = madanhmuc;
            Server.Transfer("product.aspx");
        }
    }
}