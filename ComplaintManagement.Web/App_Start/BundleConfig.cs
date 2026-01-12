using System.Web.Optimization;

namespace ComplaintManagement.Web
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // Only bundle our custom CSS since we're using Bootstrap 5 and jQuery from CDN
            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/Site.css"));
        }
    }
}
