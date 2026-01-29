using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(KOLOK2_FINAL.Startup))]
namespace KOLOK2_FINAL
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
