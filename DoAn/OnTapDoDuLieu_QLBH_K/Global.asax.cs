using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.IO; // làm việc với file

namespace OnTapDoDuLieu_QLBH_K
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            string path = Server.MapPath("~/Dem.txt");

            if (!File.Exists(path))
                File.WriteAllText(path, "0");

            Application["SoLuotTruyCap"] = int.Parse(File.ReadAllText(path));
            Application["SLOnline"] = 0;
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            string path = Server.MapPath("~/Dem.txt");

            Application["SoLuotTruyCap"] = (int)Application["SoLuotTruyCap"] + 1;

            File.WriteAllText(path, Application["SoLuotTruyCap"].ToString());

            Application["SLOnline"] = (int)Application["SLOnline"] + 1;
        }

        protected void Session_End(object sender, EventArgs e)
        {
            Application["SLOnline"] = (int)Application["SLOnline"] - 1;
        }
    }
}