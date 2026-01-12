using ComplaintManagement.Web.Data;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", Watch = true)]

namespace ComplaintManagement.Web
{
    public class MvcApplication : HttpApplication
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected void Application_Start()
        {
            log.Info("========================================");
            log.Info("Application Starting...");
            log.Info("========================================");

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Seed complaints data on startup if needed
            try
            {
                log.Info("Checking database seeding requirements...");
                using (var context = new ApplicationDbContext())
                {
                    ComplaintSeeder.SeedComplaints(context, 2000);
                    log.Info("Database seeding completed successfully");
                }
            }
            catch (System.Exception ex)
            {
                log.Error("Error during database seeding", ex);
            }

            log.Info("Application Started Successfully");
        }

        protected void Application_Error()
        {
            var exception = Server.GetLastError();
            if (exception != null)
            {
                log.Error("Unhandled Exception in Application", exception);
            }
        }

        protected void Application_End()
        {
            log.Info("Application Shutting Down");
        }
    }
}
