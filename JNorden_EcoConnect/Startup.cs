using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(JNorden_EcoConnect.Startup))]
namespace JNorden_EcoConnect
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
