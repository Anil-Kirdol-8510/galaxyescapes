using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DataModel
{
    public class WebsiteStaticData
    {

        public static string ContactNo1
        {
            get
            {
                HttpContext context = HttpContext.Current;
                string contact1 = "208 044 4444";
                if (context.Request.Cookies["TD_SourceMedia"] != null)
                {
                    HttpCookie nameCookie = context.Request.Cookies["TD_SourceMedia"]; // Ensure you are getting the cookie from the request

                    string mediaSource = nameCookie.Values["TD_SourceMedia"].ToUpper();

                    if (mediaSource == "GFS_DC_IL")
                    {
                        contact1 = "20 8044 4433";
                    }
                    else if (mediaSource == "SMS")
                    {
                        contact1 = "20 8044 4440";
                    }
                    else if (mediaSource == "FB")
                    {
                        contact1 = "20 8044 4464";
                    }
                    else if (mediaSource == "DESTINATION")
                    {
                        contact1 = "2080 444 488";
                    }
                }
                else
                {
                    contact1 = "208 044 4444";
                }

                return contact1;

            }
        }

        public static string EmailID1
        {
            get { return "support@galaxyflights.co.uk"; }
        }

        public static string EmailID2
        {
            get { return "support@galaxyflights.co.uk"; }
        }
        public static string SendMail
        {
            get { return "Web@galaxyflights.co.uk"; }
        }
        public static string Site
        {
            get { return "galaxyflights"; }
        }
        public static string SiteName
        {
            get { return "galaxyflights.co.uk"; }
        }
        public static string SiteURL
        {
            get { return "https://galaxyflights.co.uk/"; }
        }
        public static string SiteWatsappno
        {
            get { return "020 8044 4444"; }
        }
        public static string SiteAddress
        {
            get { return "2 Manor House Lane, Datchet, Slough, England, SL3 9EB"; }
        }
        public static string WebsiteUrl
        {

            get
            {

                if (System.Web.HttpContext.Current.Request.Url.Host.ToLower().Contains("localhost"))
                {


                    return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + ":" + HttpContext.Current.Request.Url.Port.ToString() + "/";
                }
                else { return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + "/"; }

            }


        }
        public static string WebsiteUrlHTTPS
        {
            get
            {

                if (HttpContext.Current.Request.Url.Host.ToLower().Contains("localhost"))
                {


                    return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + ":" + HttpContext.Current.Request.Url.Port.ToString() + "/";
                }
                else { return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + "/"; }

            }
        }
        public static string SiteCurrency
        {
            get
            {
                HttpContext context = HttpContext.Current;
                string Currency = ConfigurationSettings.AppSettings["SiteCurrency"].ToString();
                if (context.Request.Cookies["SiteCurrency"] != null)
                {
                   
                    HttpCookie nameCookie = context.Request.Cookies["SiteCurrency"]; // Ensure you are getting the cookie from the request

                    if (nameCookie != null && !string.IsNullOrEmpty(nameCookie.Values["SiteCurrency"]))
                    {
                        Currency = nameCookie.Values["SiteCurrency"];

                    }
                }
                return Currency;
            }
        }



   

    }
}
