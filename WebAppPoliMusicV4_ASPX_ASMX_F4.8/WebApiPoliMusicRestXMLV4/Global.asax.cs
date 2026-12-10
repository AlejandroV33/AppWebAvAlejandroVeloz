using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace WebApiPoliMusicRestXMLV4
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteTable.Routes.MapPageRoute("Help", "Help", "~/Help.aspx");
        }
    }
}
