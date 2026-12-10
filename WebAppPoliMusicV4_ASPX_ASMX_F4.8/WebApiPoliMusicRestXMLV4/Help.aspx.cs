using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.UI;

namespace WebApiPoliMusicRestXMLV4
{
    public partial class ApiHelp : Page
    {
        protected IEnumerable<ApiDescription> Endpoints
        {
            get
            {
                var explorer = GlobalConfiguration.Configuration.Services.GetApiExplorer();
                return explorer.ApiDescriptions.Where(endpoint =>
                    !endpoint.RelativePath.StartsWith("api/songs", StringComparison.OrdinalIgnoreCase));
            }
        }

        protected static string MethodName(ApiDescription endpoint)
        {
            return endpoint.HttpMethod.Method;
        }

        protected static string Describe(ApiDescription endpoint)
        {
            var description = endpoint.ActionDescriptor.GetCustomAttributes<DescriptionAttribute>().FirstOrDefault();
            return description?.Description;
        }
    }
}
