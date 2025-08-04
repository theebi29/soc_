using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebClaint.Startup))]
namespace WebClaint
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
