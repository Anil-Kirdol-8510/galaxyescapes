using System;
using System.IO;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace fof
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private static readonly object _cleanupLock = new object();

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            RunCleanupOncePerDay();
        }

        private void RunCleanupOncePerDay()
        {
            string cacheKey = "APPDATA_FILE_CLEANUP_DONE";

            if (HttpRuntime.Cache[cacheKey] != null)
                return;

            lock (_cleanupLock)
            {
                if (HttpRuntime.Cache[cacheKey] != null)
                    return;

                CleanupAppDataFiles();

                DateTime midnight = DateTime.Today.AddDays(1);

                HttpRuntime.Cache.Insert(
                    cacheKey,
                    true,
                    null,
                    midnight,
                    System.Web.Caching.Cache.NoSlidingExpiration);
            }
        }

        private void CleanupAppDataFiles()
        {
            try
            {
                string appDataPath = Server.MapPath("~/App_Data");

                if (!Directory.Exists(appDataPath))
                    return;

                DeleteFilesRecursive(appDataPath);
            }
            catch (Exception ex)
            {
                // optional logging
            }
        }

        private void DeleteFilesRecursive(string path)
        {
            try
            {
                // delete files older than 4 days
                var files = Directory.GetFiles(path);

                foreach (var file in files)
                {
                    DateTime created = File.GetCreationTime(file);

                    if (created < DateTime.Now.AddDays(-4))
                    {
                        File.Delete(file);
                    }
                }

                // recursive folders (folder delete nahi karna)
                var directories = Directory.GetDirectories(path);

                foreach (var dir in directories)
                {
                    DeleteFilesRecursive(dir);
                }
            }
            catch
            {
                // ignore individual file errors
            }
        }
    }
}