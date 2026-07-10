using fof.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace fof.Controllers
{
    public class CMSController : Controller
    {
        // GET: CMS
        public bool IsPostBack { get; private set; }
        public string mobileType { get; set; }
        public ActionResult AirlinePages(string URL)
        {
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;

            Airline AirlineList = new Airline();
            try
            {
                string CS = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {


                    SqlCommand cmd = new SqlCommand("SELECT * FROM DynamicAirlinePages where PageUrl='" + URL + "' and isActive=1 and PageType='Airline' and CompanyId='FFC'", con);
                    cmd.CommandType = CommandType.Text;
                    con.Open();

                    SqlDataReader sdr = cmd.ExecuteReader();
                    sdr.Read();
                    AirlineList.PageType = sdr["PageType"].ToString();
                    AirlineList.PageName = sdr["PageName"].ToString();
                    AirlineList.airlineCode = sdr["airlineCode"].ToString();
                    AirlineList.AirlineBannerImg = sdr["AirlineBannerImg"].ToString();
                    AirlineList.PageUrl = sdr["PageUrl"].ToString();
                    AirlineList.MetaUrl = sdr["MetaUrl"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    AirlineList.PageTitle = sdr["PageTitle"].ToString().Replace("Aeromexico", AirlineList.PageName); ;
                    AirlineList.BannerHeding = sdr["BannerHeding"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    AirlineList.bannerSubheading = sdr["bannerSubheading"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    AirlineList.DealsHeading = sdr["DealsHeading"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    AirlineList.DealsContent = sdr["DealsContent"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    AirlineList.Faq = sdr["Faq"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    AirlineList.content = sdr["content"].ToString().Replace("Aeromexico", AirlineList.PageName);
                    //AirlineList.CompanyId = sdr["content"].ToString();
                    //AirlineList.SeoTag = "";
                    //if (!string.IsNullOrEmpty(sdr["SeoTag"].ToString()))
                    //{
                    //    AirlineList.SeoTag = sdr["SeoTag"].ToString().Replace("<p>", "").Replace("</p>", "").Replace("&nbsp;", "");
                    //}
                     
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("/");
            }

            return View(AirlineList);
        }

        public ActionResult BusinessClass(string URL)
        {
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;
            BusinessClassPage BusinessList = new BusinessClassPage();
            try
            {
                string CS = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {


                    SqlCommand cmd = new SqlCommand("SELECT * FROM BusinessClassTemplate where pageurl='" + URL + "' and isActive=1 and pagetype='businessclass' and CompanyId='FFC'", con);
                    cmd.CommandType = CommandType.Text;
                    con.Open();

                    SqlDataReader sdr = cmd.ExecuteReader();
                    sdr.Read();
                    BusinessList.pagename = sdr["pagename"].ToString();
                    BusinessList.pagetype = sdr["pagetype"].ToString();
                    BusinessList.bannerImage = sdr["bannerImage"].ToString();
                    BusinessList.bannerheading = sdr["bannerheading"].ToString();
                    BusinessList.bannersubheading = sdr["bannersubheading"].ToString();
                    BusinessList.topcontentheading = sdr["topcontentheading"].ToString();
                    BusinessList.topcontent = sdr["topcontent"].ToString();
                    BusinessList.maincontent = sdr["maincontent"].ToString();
                    BusinessList.businesscontent = sdr["businesscontent"].ToString();
                    BusinessList.faq = sdr["faq"].ToString();
                    BusinessList.pageurl = sdr["pageurl"].ToString();
                    BusinessList.metatitle = sdr["metatitle"].ToString();
                    BusinessList.metadescription = sdr["metadescription"].ToString();

                    // Assuming BannerImage contains only the file name (e.g., "example.jpg")
                    string imgUrl = "~/images/Businessclass.jpg"; // Default image path

                    if (!string.IsNullOrEmpty(BusinessList.bannerImage))
                    {
                        string imagePath = Server.MapPath("~/images/" + BusinessList.bannerImage);

                        if (System.IO.File.Exists(imagePath))
                        {
                            imgUrl = Url.Content("~/images/" + BusinessList.bannerImage);
                        }
                        else
                        {
                            // Log the error or handle it accordingly
                            // Here, I'm setting the path to the default image if the specified image doesn't exist
                            imgUrl = Url.Content("~/images/Businessclass.jpg");
                        }
                    } 
                    ViewBag.BackgroundImage = imgUrl; 
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("/");
            } 
            return View(BusinessList); 
        }
         
        public ActionResult FirstClass(string URL)
        {
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;

            FirstClassPage FirstList = new FirstClassPage();
            try
            {
                string CS = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                { 
                    SqlCommand cmd = new SqlCommand("SELECT * FROM BusinessClassTemplate where pageurl='" + URL + "' and isActive=1 and pagetype='firstclass' and CompanyId='FFC'", con);
                    cmd.CommandType = CommandType.Text;
                    con.Open();

                    SqlDataReader sdr = cmd.ExecuteReader();
                    sdr.Read();
                    FirstList.pagename = sdr["pagename"].ToString();
                    FirstList.pagetype = sdr["pagetype"].ToString().ToLower();
                    FirstList.bannerImage = sdr["bannerImage"].ToString();
                    FirstList.bannerheading = sdr["bannerheading"].ToString();
                    FirstList.bannersubheading = sdr["bannersubheading"].ToString();
                    FirstList.topcontentheading = sdr["topcontentheading"].ToString();
                    FirstList.topcontent = sdr["topcontent"].ToString();
                    FirstList.maincontent = sdr["maincontent"].ToString();
                    FirstList.businesscontent = sdr["businesscontent"].ToString();
                    FirstList.faq = sdr["faq"].ToString();
                    FirstList.pageurl = sdr["pageurl"].ToString().ToLower();
                    FirstList.metatitle = sdr["metatitle"].ToString();
                    FirstList.metadescription = sdr["metadescription"].ToString(); 
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("/");
            } 
            return View(FirstList);  
        }

        public ActionResult Deals(string URL)
        {
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;

            DealsPage DealsList = new DealsPage();
            try
            {
                string CS = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM DealsPage where PageUrl='" + URL.ToLower() + "' and IsActive=1  and CompanyId='FFC'", con);
                    cmd.CommandType = CommandType.Text;
                    con.Open();

                    SqlDataReader sdr = cmd.ExecuteReader();
                    if (sdr.Read())
                    {
                        DealsList.PageName = sdr["PageName"].ToString();
                        DealsList.PageUrl = sdr["PageUrl"].ToString().ToLower();
                        DealsList.MetaTitle = sdr["MetaTitle"].ToString();
                        DealsList.MetaDescription = sdr["MetaDescription"].ToString();
                        DealsList.BannerImage = sdr["BannerImage"].ToString();
                        DealsList.BannerHeading = sdr["BannerHeading"].ToString();
                        DealsList.BannerSubheading = sdr["BannerSubheading"].ToString();
                        DealsList.MainContent = sdr["MainContent"].ToString();
                        DealsList.Faq = sdr["Faq"].ToString();

                        // Assuming BannerImage contains only the file name (e.g., "example.jpg")
                        string imgUrl = "/ffccss/images/deals-generic.jpg"; // Default image path

                        if (!string.IsNullOrEmpty(DealsList.BannerImage))
                        {
                            string imagePath = Server.MapPath("~/ffccss/images/" + DealsList.BannerImage);

                            if (System.IO.File.Exists(imagePath))
                            {
                                imgUrl = Url.Content("~/ffccss/images/" + DealsList.BannerImage);
                            }
                            else
                            { 
                                imgUrl = Url.Content("~/ffccss/images/deals-generic.jpg");
                            }
                        }

                        ViewBag.BackgroundImage = imgUrl; 
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index", "Home"); // Redirect to home page or handle the exception as needed
            }

            return View(DealsList);
        }

        public ActionResult Destinations(string URL)
        {
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;

            Destinations destinlist = new Destinations();

            try
            {
                string CS = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM DealsPage where PageUrl='" + URL + "' and IsActive=1  and CompanyId='FFC'", con);
                    cmd.CommandType = CommandType.Text;
                    con.Open();

                    SqlDataReader sdr = cmd.ExecuteReader();
                    if (sdr.Read())
                    {
                        destinlist.PageName = sdr["PageName"].ToString();
                        destinlist.PageUrl = sdr["PageUrl"].ToString();
                        destinlist.MetaTitle = sdr["MetaTitle"].ToString();
                        destinlist.MetaDescription = sdr["MetaDescription"].ToString();
                        destinlist.BannerImage = sdr["BannerImage"].ToString();
                        destinlist.BannerHeading = sdr["BannerHeading"].ToString();
                        destinlist.BannerSubheading = sdr["BannerSubheading"].ToString();
                        destinlist.MainContent = sdr["MainContent"].ToString();
                        destinlist.Faq = sdr["Faq"].ToString();

                        // Assuming BannerImage contains only the file name (e.g., "example.jpg")
                        string imgUrl = "/ffccss/images/deals-generic.jpg"; // Default image path

                        if (!string.IsNullOrEmpty(destinlist.BannerImage))
                        {
                            string imagePath = Server.MapPath("~/ffccss/images/" + destinlist.BannerImage);

                            if (System.IO.File.Exists(imagePath))
                            {
                                imgUrl = Url.Content("~/ffccss/images/" + destinlist.BannerImage);
                            }
                            else
                            {
                                imgUrl = Url.Content("~/ffccss/images/deals-generic.jpg");
                            }
                        }

                        ViewBag.BackgroundImage = imgUrl;
                    }
                    else
                    {
                       
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index", "Home"); // Redirect to home page or handle the exception as needed
            }

            return View(destinlist);
        }
    }
}