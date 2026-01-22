using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.IO;
using System.Web.Script.Serialization;
using System.Configuration;

namespace MokaOnline.Utilities.TaxCode
{
    public class Handler : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            string input = new StreamReader(context.Request.InputStream).ReadToEnd();

            Arguments args = new JavaScriptSerializer().Deserialize<Arguments>(input);
            Process.ProcessRequest(context, args);
        }
    }
}
