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
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            xuly kn = new xuly();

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
            string maloai = ((LinkButton)sender).CommandArgument;
            Context.Items["ml"] = maloai;
            Server.Transfer("product.aspx");
        }
    }
}