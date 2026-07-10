using DataModel;
using fof.Models;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Remoting.Messaging;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Services;
using System.Web.UI;

namespace fof.Controllers
{

    public class HomeController : Controller
    {
        private static Binding binding = (Binding)new BasicHttpBinding();
        private static EndpointAddress endpointAddress = new EndpointAddress("http://dataservice.galaxyflights.co.uk/DataService.asmx");
        private DataServiceSoapClient client = new DataServiceSoapClient(binding, endpointAddress);
        private static DataServiceSoapClient client2 = new DataServiceSoapClient(binding, endpointAddress);

        private string emailContent2;
        private object lblerrror;
        public string currencySymbole;
        public string mobileType { get; set; }
        public ActionResult Index()
        {
         
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;

            return View();
        }
        public ActionResult About()
        {
            return View();
        }
        
        public ActionResult blogdetail()
        {
            return View();
        }
        public ActionResult enquiry()
        {
            return View();
        }
        
        public ActionResult travelguide()
        {
            return View();
        }
        
        public ActionResult blog()
        {
            return View();
        }

        public ActionResult FAQ()
        {
            return View();
        }

        public ActionResult AirportServices()
        {
            return View();
        }

        public ActionResult CustomerRelation()
        {
            return View();
        }
        public ActionResult Contact()
        {
            return View();
        }
        public ActionResult Privacy()
        {
            return View();
        }
        public ActionResult Terms()
        {
            return View();
        }
        public ActionResult TravelDocument()
        {
            return View();
        }
        public ActionResult Enquiry_now()
        {
            return View();
        }

        public ActionResult DubaiActivity()
        {
            return View();
        }

        [HttpPost]
        public JsonResult EnquiryMail(Enquiry model) 
        {
            var httpUri = HttpContext.Request.Url.ToString().ToLower();

            emailContent2 += @"<table width='700' border='0' align='center' cellpadding='0' cellspacing='0' bgcolor='#FFFFFF'>" +
               "<tr><td>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr>" +
               "<td align='left' valign='top'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr>" +
               "<td align='left' valign='top' style='background-color: #ffc107;'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr>" +
               "<td height='80' align='center' valign='middle'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='5'>" +
               "<tr>" +
               "<td align='center'><a href='https://findflightcost.com'>" +
               "<img src='https://findflightcost.com/Images/logo.png' alt='Findflightcost' width='auto' height='40' border='0' /></a></td>" +
               "<td align='center'>" +
               "<h2 style='color: #C34B26; margin: 0px; padding: 0px; font-family: Arial, Helvetica, sans-serif; font-size: 18px;'><span style='color: #C34B26;'>CALL US: </span><a href='tel:" + WebsiteStaticData.ContactNo1 + "' style='text-decoration: none; color: #000;'>" + WebsiteStaticData.ContactNo1 + "</a></h2>" +
               "<p style='color: #FFF; font-size: 12px; font-family: Arial, Helvetica, sans-serif;'></p></td>" +
               "<td align='center'></td></tr>" +
               "</table></td></tr></table></td></tr><tr><td align='left' valign='top' style='background: #e7f3ff;'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr><td height='50' align='center' valign='middle' style='border-bottom: #acc2d6 solid 1px; font-family: Arial, Helvetica, sans-serif; font-size: 14px; font-weight: bold; color: #49596c;background: #ffc107;'></td>" +
               "</tr><tr><td align='left' valign='top' style='padding: 0 20px;'></td></tr><tr><td align='left' valign='top'>&nbsp;</td>" +
               "</tr><tr><td align='left' valign='top'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr><td height='40' align='left' valign='middle' style='font-size: 18px; color: #333333; font-family: Arial, Helvetica, sans-serif; font-weight: bold;text-align: center;'>Enquiry Details</td>" +
               "</tr></table></td></tr>" +
               "<tr><td align='left' valign='top' style='background: #EEEEEE;'>" +
               "<table width='100%' cellpadding='5' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;'>" +
               "<thead><tr><th align='left' valign='middle' style='background: #333333;color:#fff;'>Full Name</th> " +
               "<th align='left' valign='middle' style='background: #333333;color:#fff;'>Email ID</th>" +
               "<th align='left' valign='middle' style='background: #333333;color:#fff;'>Phone Number </th>" +
               "</tr></thead>" +
               "<tbody><tr><td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'>" + model.FName + "</td> " +
               "<td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'><strong> " + model.Email + "</strong></td>" +
               "<td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'> " + model.Mobile + " </td>" +
               "</tr></tbody></table>" +
               "<table width='100%' cellpadding='5' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;'>" +
               "<thead><tr><th align = 'left' valign = 'middle' style = 'background: #333333;color:#fff;'> Departure City </th>                  " +
               "<th align='left' valign='middle' style='background: #333333;color:#fff;'> Arrival City </th>     " +
               "<th align='left' valign='middle' style='background: #333333;color:#fff;'> Travel Date </th>        " +
               "<th align='left' valign='middle' style='background: #333333;color:#fff;'> Number of Travellers</th>" +
               "</tr></thead><tbody> " +
               " <tr><td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'> " + model.DepartureCity + " </td>" +
               " <td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'>" + model.DestinationCity + "</td>" +
               "<td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'>" + model.travelDate + " </td>" +
               "<td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'>" + model.traveler + "</td>" +
               "</tr></tbody></table></td></tr><tr><td align='left' valign='top'> &nbsp;</td>" +
               "</tr><tr><td align='left' valign='top'></td> </tr> <tr> <td align='left' valign='top' style='background: #26519E; padding: 0 10px;'></td>" +
               "</tr> <tr> <td align='left' valign='top'> &nbsp;</td></tr><tr><td align='left' valign='top'>" +
               "<table width='100%' borde ='0' cellspacing='0' cellpadding='0'> <tr><td align='left' valign='top' style='background: #333333; border-bottom: #FFF solid 1px; color: #FFF; padding: 5px 10px; font-size: 12px; font-weight: bold; font-family: Arial, Helvetica, sans-serif;'> Special Notes or Requests </td>" +
               "</tr><tr> <td align='left' valign='top' style='padding: 10px; background: #eee; font-family: Arial, Helvetica, sans-serif; font-size: 11px; font-weight: normal; border: #acc2d6 solid 1px;' >" + model.subject + " </td></table></td>" +
               " </tr><tr> <td align='left' valign='top'> &nbsp;</td>  </tr></table></td></tr><tr><td align='left' valign='top'></td>" +
               "</tr></table> </td></tr>  <tr>  <td align='center' style='padding: 10px;'></td> </tr><tr><td align='left' valign='top' style='padding: 10px 10px;'>" +
               " <table width='100%' border='0' cellspacing='0' cellpadding='0'> <tr>" +
               "<td align='center' valign='middle' style='font-family: Arial, Helvetica, sans-serif; font-size: 11px; color: #6c6c6c; text-decoration: none; line-height: 22px; text-align: center;'>" +
               " <table width='100%' border='0' cellspacing='0' ellpadding='0'><tr>" +
               "<td align='center' valign='middle' ><a href='mailto:" + WebsiteStaticData.EmailID1 + "' style='color: #469ca9; text-decoration: none;' > " + WebsiteStaticData.EmailID1 + " </a> | Call " + WebsiteStaticData.ContactNo1 + " <br/>" +
               "Offer valid only on <a href='https://findflightcost.com' style='color: #469ca9; text-decoration: none;' > Findflightcost.com </a> &nbsp; Check out our <a href='https://findflightcost.com/terms' style='color: #469ca9; text-decoration: none;'> Terms And Conditions</a> <br/> &copy;" + DateTime.Now.Year + "All Right Reserved. <a href='https://findflightcost.com' style='color: #469ca9; text-decoration: none;' > Findflightcost.com </a></td>" +
               " </tr></table></td></tr></table> </td></tr></table></td></tr></table> ";
             
            try
            {
                object mailsent = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1, 
                                                            "Find Flightcost Enquiry Mail",
                                                            emailContent2,
                                                             "",
                                                             "");
                var responseData = new
                {
                    success = true,
                };
               
                return Json(responseData);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    success = false,
                };

                return Json(errorResponse);
            }
        }

        public ActionResult Disclaimer()
        {
            return View();
        }

        public ActionResult mytrip(string id, string lastname)
        {

            if (!string.IsNullOrEmpty(id))
            {
                ViewBag.id = id;

            }
            if (!string.IsNullOrEmpty(lastname))
            {
                ViewBag.lastname = lastname;

            }
            return View();
        }


        public ActionResult Fly_now_pay_later()
        {
            string mobileType = "false";

            if (Request.Browser.IsMobileDevice)
            {
                mobileType = "true";
            }
            ViewBag.MobileType = mobileType;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult SubscribeAsync(string email, string gRecaptchaResponse)
        {

            string secretKey = "6Leu8x0rAAAAAA4gleiy-DFc3_0dM7dR5mSoatqo";
            using (var client = new WebClient())
            {
                var result = client.DownloadString(
                    $"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={gRecaptchaResponse}"
                );
                var captchaResult = JsonConvert.DeserializeObject<RecaptchaVerificationResult>(result);

                if (!captchaResult.success)
                {
                    return Json(new { success = false, message = "Captcha verification failed." });
                }
            }

            try
            {
                 
                emailContent2 += @"<table class='table'> <tbody>" +
                          "<tr>" +
                                "<td>Subscribe Email</td>" +
                                 "<td>:</td>" +
                                "<td>" + email + "</td>" +
                              "</tr>" +
                            "</tbody>" +
                          "</table>";
                object mailsent = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1,
                                                            "Subscribe Mail From Findflightcost",
                                                            emailContent2,
                                                             "",
                                                             "");
                var responseData = new
                {
                    success = true,
                    message = "Email subscribed successfully",
                };

                return Json(responseData);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    success = false,
                    message = "An error occurred while subscribing email",
                    error = ex.Message // You can include additional error details if needed
                };

                return Json(errorResponse);
            }
        }

        public class RecaptchaVerificationResult
        {
            public bool success { get; set; }
            public DateTime challenge_ts { get; set; }
            public string hostname { get; set; }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult contactusMailAsync(string name, string email, string subject, string message, string gRecaptchaResponse)
        {  
            string url = HttpContext.Request.Url.Authority;

            emailContent2 += @"<table width='100%' border='0' align='center' cellpadding='0' cellspacing='0' bgcolor='#FFFFFF'>" +
               "<tr><td>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr>" +
               "<td align='left' valign='top'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr>" +
               "<td align='left' valign='top' style='background-color: #ffc107;'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr>" +
               "<td height='80' align='center' valign='middle'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='5'>" +
               "<tr>" +
               "<td align='center'><a href='" + WebsiteStaticData.WebsiteUrl + "'>" +
               "<img src='" + url + "/Images/logo.png' alt='Findflightcost' border='0' style='width:auto;height:40px;margin-top: 10px;'/></a></td>" +
               "<td align='center'>" +
               "<h2 style='color: #C34B26; margin: 0px; padding: 0px; font-family: Arial, Helvetica, sans-serif; font-size: 18px;'><span style='color: #000;'>CALL US: </span><a href='tel:" + WebsiteStaticData.ContactNo1 + "' style='text-decoration: none; color: #000;'>" + WebsiteStaticData.ContactNo1 + "</a></h2>" +
               "</td>" +
               "<td align='center'></td></tr>" +
               "</table></td></tr></table></td></tr><tr><td align='left' valign='top' style='background: #e7f3ff;'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr><td align='left' valign='top' style='padding: 0 20px;'></td></tr><tr><td align='left' valign='top'>&nbsp;</td>" +
               "</tr><tr><td align='left' valign='top'>" +
               "<table width='100%' border='0' cellspacing='0' cellpadding='0'>" +
               "<tr><td height='40' align='left' valign='middle' style='font-size: 18px; color: #333333; font-family: Arial, Helvetica, sans-serif; font-weight: bold;text-align: center;'>Contact Details</td>" +
               "</tr></table></td></tr>" +
               "<tr><td align='left' valign='top' style='background: #EEEEEE;'>" +
               "<table width='100%' cellpadding='5' style='font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;'>" +
               "<thead><tr><th align='left' valign='middle' style='background: #333333;color:#fff;'>Full Name</th> " +
               "<th align='left' valign='middle' style='background: #333333;color:#fff;'>Email ID</th>" +
               //"<th align='left' valign='middle' style='background: #333333;color:#fff;'>Subject</th>" +
               "</tr></thead>" +
               "<tbody><tr><td align='left' valign='top' style='border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'>" + name + "</td> " +
               "<td align = 'left' valign = 'top' style = 'border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'><strong> " + email + "</strong></td>" +
               //"<td align = 'left' valign = 'top' style = 'border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;'><strong> " + subject + "</strong></td>" +
               "</tr></tbody></table>" +
              "</td></tr><tr><td align = 'left' valign = 'top'> &nbsp;</td>" +
               "</tr><tr><td align = 'left' valign = 'top'></td> </tr> <tr> <td align = 'left' valign = 'top' style = 'background: #26519E; padding: 0 10px;'></td>" +
               "</tr> <tr> <td align = 'left' valign = 'top'> &nbsp;</td></tr><tr><td align = 'left' valign = 'top'>" +
               "<table width = '100%' border = '0' cellspacing = '0' cellpadding = '0'> <tr><td align = 'left' valign = 'top' style = 'background: #333333; border-bottom: #FFF solid 1px; color: #FFF; padding: 5px 10px; font-size: 12px; font-weight: bold; font-family: Arial, Helvetica, sans-serif;'> Message </td>" +
               "</tr><tr> <td align = 'left' valign = 'top' style = 'padding: 10px; background: #eee; font-family: Arial, Helvetica, sans-serif; font-size: 11px; font-weight: normal; border: #acc2d6 solid 1px;' >" + message + " </td></table></td>" +
               " </tr><tr> <td align = 'left' valign = 'top'> &nbsp;</td>  </tr></table></td></tr><tr><td align = 'left' valign = 'top'></td>" +
               "</tr></table> </td></tr>  <tr>  <td align = 'center' style = 'padding: 10px;'></td> </tr><tr><td align = 'left' valign = 'top' style = 'padding: 10px 10px;'>" +
               " <table width = '100%' border = '0' cellspacing = '0' cellpadding = '0'> <tr> " +
               "<td align = 'center' valign = 'middle' style = 'font-family: Arial, Helvetica, sans-serif; font-size: 11px; color: #6c6c6c; text-decoration: none; line-height: 22px; text-align: center;'>" +
               " <table width = '100%' border = '0' cellspacing = '0' ellpadding = '0'><tr>" +
               "<td align = 'center' valign = 'middle' ><a href = 'mailto:" + WebsiteStaticData.EmailID1 + "' style = 'color: #469ca9; text-decoration: none;' > " + WebsiteStaticData.EmailID1 + " </a> | Call " + WebsiteStaticData.ContactNo1 + " <br/>" +
               "Offer valid only on <a href='" + url + "' style = 'color: #469ca9; text-decoration: none;' > " + WebsiteStaticData.WebsiteUrl + " </a> &nbsp; Check out our <a href='" + url + "/terms.aspx' style = 'color: #469ca9; text-decoration: none;' > Terms And Conditions</a> © " + DateTime.Now.Year + ". <br/>All Right Reserved. <a href='" + url + "' style = 'color: #469ca9; text-decoration: none;' > " + WebsiteStaticData.WebsiteUrl + " </a></td>" +
               " </tr></table></td></tr></table> </td></tr></table></td></tr></table>";


            try
            {
                object mailsent = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1,
                                                            "Find Flightcost Contact Mail",
                                                            emailContent2,
                                                             "",
                                                             "");
                var responseData = new
                {
                    success = true,
                };

                return Json(responseData);
            }
            catch (Exception ex)
            {
                var errorResponse = new
                {
                    success = false,
                };

                return Json(errorResponse);
            }

        }


        public async Task<JsonResult> GetAutoCompleteData(string prefix)
        {
            var result = "";
            DataTable dt = await GetAutoCompleteAirport(prefix);
            if (dt.ToString() != "" || dt != null)
            {
                if (dt.Rows.Count <= 0)
                {
                    result += "+" + "Record not found";
                }
                else
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        result += "+" + (dr["City_Name"].ToString() + ", " + dr["Country_Name"].ToString() + ":" + dr["Airport_Name"].ToString() + ":" + dr["Airport_Code"] + ":" + dr["City_Name"].ToString() + "-" + dr["Airport_Name"].ToString() + "" + " [" + dr["Airport_Code"] + "]" + ", " + dr["Country_Name"]);
                    }
                }
            }
            return Json(new { data = result }, JsonRequestBehavior.AllowGet);
        }

        public static async Task<DataTable> GetAutoCompleteAirport(string Prefix)
        {
            DataTable dataTable = new DataTable();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string apiUrl = "http://Dataservice.galaxyflights.co.uk/api/GetAutoCompleteAirport?Prefix=" + Prefix;
                    // Make a GET request to the API
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    //Check if the request was successful(status code 200)
                    if (response.IsSuccessStatusCode) 
                    {
                        // Read the response content as a string
                        string responseBody = await response.Content.ReadAsStringAsync();

                        // Now you can parse the responseBody to convert it into a DataTable
                        // You might need to use a library like Newtonsoft.Json to deserialize JSON into DataTable

                        // For example (assuming responseBody is in JSON format):
                        dataTable = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(responseBody);

                        return dataTable;
                    }
                    else
                    {
                        // Handle the case where the API request was not successful
                        Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Console.WriteLine($"Exception: {ex.Message}");
                    return null;
                }
                return dataTable;
            }
        }

        ///MY Trip Detail------------------

        [WebMethod]
        [HttpPost]
        public ActionResult Bindtrip(string BookingID, string LastName)
        {
            MyPaxDetails myPaxDetails = new MyPaxDetails();
            try
            {
                GetSetDatabase objGetSetDatabase = new GetSetDatabase();
                DataTable passengerDataTable = objGetSetDatabase.GET_Passenger_Detail(BookingID, LastName);
                DataTable sectorMasterDataTable = objGetSetDatabase.GET_Sectors_Master(BookingID, LastName);
                DataTable sectorDetailDataTable = objGetSetDatabase.GET_Sector_Detail(BookingID, LastName);
                DataTable flightDetailDataTable = objGetSetDatabase.BookingDeatil(BookingID);
                if (flightDetailDataTable.Rows.Count > 0)
                {
                    myPaxDetails.Status = Convert.ToString(flightDetailDataTable.Rows[0]["BOK_DTL_Prod_Booking_Status"]).Trim();
                }

                List<paxDetails> paxll = new List<paxDetails>();
                List<SectorMaster> SectorMasterll = new List<SectorMaster>();

                foreach (DataRow row in passengerDataTable.Rows)
                {
                    paxDetails pax = new paxDetails();
                    pax.SrNo = row["SrNo"].ToString();
                    pax.BookingID = row["BookingID"].ToString();
                    pax.ProdID = row["ProdID"].ToString();
                    pax.PaxID = row["PaxID"].ToString();
                    pax.Title = row["Title"].ToString();
                    pax.FName = row["FName"].ToString();
                    pax.MName = row["MName"].ToString();
                    pax.LName = row["LName"].ToString();
                    pax.Tickets = row["Tickets"].ToString();
                    pax.DOB = row["DOB"].ToString();
                    pax.PaxType = row["PaxType"].ToString();
                    pax.PaxSex = row["PaxSex"].ToString();
                    pax.ModifiedBy = row["ModifiedBy"].ToString();
                    pax.ModifiedDate = row["ModifiedDate"].ToString();
                    paxll.Add(pax);
                }

                foreach (DataRow row in sectorMasterDataTable.Rows)
                {
                    SectorMaster Sector = new SectorMaster();
                    Sector.JType = row["JType"].ToString();
                    Sector.Origin = row["Origin"].ToString();
                    Sector.Destination = row["Destination"].ToString();
                    Sector.ValCarrier = row["ValCarrier"].ToString();
                    Sector.CabinClass = row["CabinClass"].ToString();
                    SectorMasterll.Add(Sector);
                }
                string AirlineName = "";
                string inv = "";
                    foreach (DataRow drFlight in sectorDetailDataTable.Rows)
                    {
                        SectorMaster Sector2 = new SectorMaster();
                        AirlineName = drFlight["AirlineName"].ToString();

                        inv += "<tr>" +
                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;  '>" + "<img style='border-radius:5px;border:2px solid #fff;padding:2px' src='"+WebsiteStaticData.WebsiteUrl+"AirlinesLogo/" + drFlight["CarierName"] + ".png'  height='35' alt='Logo' />" + "</td>" +

                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;'>" +
                        "<strong>" + drFlight["FromCityName"] + "</strong><br />" +
                        "" + drFlight["FromDestName"] + " (" + drFlight["FromDest"] + ")" +
                        "</td>" +
                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;'>" +
                        "<strong>" + drFlight["ToCityName"] + "</strong><br />" +
                        drFlight["ToDestName"] + " (" + drFlight["ToDest"] + ")" +
                        "</td>" +
                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;'>" + Convert.ToDateTime(drFlight["FromDateTime"]).ToString("ddd, dd MMM yy") + "<br>" + Convert.ToDateTime(drFlight["FromDateTime"]).ToString("HH:mm") + "<br><b>" + drFlight["CarierName"] + drFlight["FlightNo"] + "</b></td>" +
                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;'>" + Convert.ToDateTime(drFlight["ToDateTime"]).ToString("ddd, dd MMM yy") + "<br>" + Convert.ToDateTime(drFlight["ToDateTime"]).ToString("HH:mm") + "<br><b>" + drFlight["CarierName"] + drFlight["FlightNo"] + "</b></td>" +

                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;  '>" + Convert.ToString(drFlight["CabinClass"]) + "</td>" +
                        "<td align='left' valign='top' style='font-size:12px; font-family:Tahoma, Arial, Helvetica, sans-serif;padding-bottom:10px; padding-top:10px;padding-left:5px;  '>" + Convert.ToString(drFlight["BaggageAllownce"]) + " pc</td>" +
                       

                        "</tr>";
                    }
                
      
                myPaxDetails.paxDetailsl = paxll;
                myPaxDetails.SectorMasterl = SectorMasterll;
                myPaxDetails.sectorDetailsforpax = inv;
                myPaxDetails.AirlineName = AirlineName;

            }
            catch (Exception ex)
            {

            }
            return PartialView("_PaxDetails", myPaxDetails);
        }

        private static string DataTableToJSON(DataTable table)
        {
            var jsonString = new StringBuilder();
            if (table.Rows.Count > 0)
            {
                jsonString.Append("[");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    jsonString.Append("{");
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        jsonString.Append("\"" + table.Columns[j].ColumnName + "\":\"" + table.Rows[i][j] + "\"");
                        if (j < table.Columns.Count - 1)
                        {
                            jsonString.Append(",");
                        }
                    }
                    jsonString.Append("}");
                    if (i < table.Rows.Count - 1)
                    {
                        jsonString.Append(",");
                    }
                }
                jsonString.Append("]");
            }
            return jsonString.ToString();
        }

        public bool IsReCaptchValid()
        {
            var captchaResponse = Request.Form["g-recaptcha-response"];

            if (string.IsNullOrEmpty(captchaResponse))
            {
                // Display error message indicating that the checkbox wasn't checked
                //lblerrror.Text = "Please check the checkbox";
                return false;
            }

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // Use TLS 1.2 for security

            var secretKey = "6Lc2d-UpAAAAAECZqsfnaQQuanzLjs_6C_D_xm0a";
            var apiUrl = "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}";
            var requestUri = string.Format(apiUrl, secretKey, captchaResponse);

            try
            {
                using (var client = new WebClient())
                {
                    var response = client.DownloadString(requestUri);
                    JObject jResponse = JObject.Parse(response);
                    var isSuccess = jResponse.Value<bool>("success");
                    return isSuccess;
                }
            }
            catch (Exception ex)
            {
                //lblerrror.Text = "Please check the checkbox";
                // Handle any exceptions that occur during the reCAPTCHA validation process
                // You might want to log the exception or display an error message
                return false;
            }
        }

        //[HttpPost]
        //public bool IsReCaptchValid(string captchaResponse)
        //{
        //    if (string.IsNullOrEmpty(captchaResponse))
        //    {
        //        // Display error message indicating that the checkbox wasn't checked
        //        // ViewBag.ErrorMessage = "Please check the checkbox";
        //        return false;
        //    }

        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // Use TLS 1.2 for security

        //    var secretKey = "6Lc2d-UpAAAAAECZqsfnaQQuanzLjs_6C_D_xm0a";//6Le88-QpAAAAAI3_hO-a7t1Maq0LvSJb0SyJ5LUQ
        //    var apiUrl = "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}";
        //    var requestUri = string.Format(apiUrl, secretKey, captchaResponse);

        //    try
        //    {
        //        using (var client = new WebClient())
        //        {
        //            var response = client.DownloadString(requestUri);
        //            JObject jResponse = JObject.Parse(response);
        //            var isSuccess = jResponse.Value<bool>("success");
        //            return isSuccess;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle any exceptions that occur during the reCAPTCHA validation process
        //        // You might want to log the exception or display an error message
        //        // ViewBag.ErrorMessage = "An error occurred while processing reCAPTCHA. Please try again later.";
        //        return false;
        //    }
        //}
        SqlConnection con = new SqlConnection("Data Source=207.180.204.137;database=IBE_FFC;uid=Air;pwd=swadeep@007;");
        public ActionResult verification(string IsApproved, string ID, string SrNo)
        {
            ViewBag.IsApproved = IsApproved;
            ViewBag.ID = ID;
            ViewBag.SrNo = SrNo;


            return View();
        }

        public JsonResult SaveUserData(UserDetailsFromIP dataAddress, string ID, string IsApproved, string SrNo)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();

            string RefNumber = ID + "-" + DateTime.Now.ToString("HHmmddMMyy");
            string IP = Request.UserHostAddress;

            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("USP_InsertAcknowledgement", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IsApproved", IsApproved);
                cmd.Parameters.AddWithValue("@ID", ID);
                cmd.Parameters.AddWithValue("@SrNo", SrNo);
                cmd.Parameters.AddWithValue("@RefNumber", RefNumber);
                cmd.Parameters.AddWithValue("@IP", IP);
                cmd.Parameters.AddWithValue("@Location", dataAddress.city + " " + dataAddress.countryName);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }

            return Json(dic, JsonRequestBehavior.AllowGet);
        }

        public class UserDetailsFromIP
        {
            public string ipAddress { get; set; }
            public string continentCode { get; set; }
            public string continentName { get; set; }
            public string countryCode { get; set; }
            public string countryName { get; set; }
            public string stateProv { get; set; }
            public string city { get; set; }
        }

        public void SetMobileType()
        {
            ViewBag.MobileType = Request.Browser.IsMobileDevice ? "true" : "false";
        }
        [Route("flights-to-usa")]
        public ActionResult USA()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-canada")]
        public ActionResult Canada()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-australia")]
        public ActionResult Australia()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-new-zealand")]
        public ActionResult NewZealand()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-middle-east")]
        public ActionResult MiddleEast()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-africa")]
        public ActionResult Africa()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-far-east")]
        public ActionResult FarEast()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-latin-america")]
        public ActionResult LatinAmerica()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-caribbean")]
        public ActionResult Caribbean()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-asia")]
        public ActionResult Asia()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-mexico")]
        public ActionResult Mexico()
        {
            SetMobileType();
            return View();
        }

        [Route("flights-to-europe")]
        public ActionResult Europe()
        {
            SetMobileType();
            return View();
        }
        [Route("business-class/new-york")]
        public ActionResult NewYork() { SetMobileType(); return View(); }

        [Route("business-class/bangkok")]
        public ActionResult Bangkok() { SetMobileType(); return View(); }

        [Route("business-class/san-francisco")]
        public ActionResult SanFrancisco() { SetMobileType(); return View(); }

        [Route("business-class/los-angeles")]
        public ActionResult LosAngeles() { SetMobileType(); return View(); }

        [Route("business-class/singapore")]
        public ActionResult Singapore() { SetMobileType(); return View(); }

        [Route("business-class/chicago")]
        public ActionResult Chicago() { SetMobileType(); return View(); }

        [Route("business-class/antigua")]
        public ActionResult Antigua() { SetMobileType(); return View(); }

        [Route("business-class/orlando")]
        public ActionResult Orlando() { SetMobileType(); return View(); }

        [Route("business-class/miami")]
        public ActionResult Miami() { SetMobileType(); return View(); }

        [Route("business-class/newark")]
        public ActionResult Newark() { SetMobileType(); return View(); }

        [Route("business-class/houston")]
        public ActionResult Houston() { SetMobileType(); return View(); }

        [Route("business-class/tampa")]
        public ActionResult Tampa() { SetMobileType(); return View(); }

        [Route("business-class/montego-bay")]
        public ActionResult MontegoBay() { SetMobileType(); return View(); }

        [Route("business-class/barbados")]
        public ActionResult Barbados() { SetMobileType(); return View(); }

        [Route("business-class/kingston")]
        public ActionResult Kingston() { SetMobileType(); return View(); }

        [Route("business-class/hong-kong")]
        public ActionResult HongKong() { SetMobileType(); return View(); }
        [Route("premium-economy/new-york")]
        public ActionResult PENewYork() { SetMobileType(); return View(); }

        [Route("premium-economy/bangkok")]
        public ActionResult PEBangkok() { SetMobileType(); return View(); }

        [Route("premium-economy/singapore")]
        public ActionResult PESingapore() { SetMobileType(); return View(); }

        [Route("premium-economy/san-francisco")]
        public ActionResult PESanFrancisco() { SetMobileType(); return View(); }

        [Route("premium-economy/los-angeles")]
        public ActionResult PELosAngeles() { SetMobileType(); return View(); }

        [Route("premium-economy/chicago")]
        public ActionResult PEChicago() { SetMobileType(); return View(); }

        [Route("premium-economy/antigua")]
        public ActionResult PEAntigua() { SetMobileType(); return View(); }

        [Route("premium-economy/orlando")]
        public ActionResult PEOrlando() { SetMobileType(); return View(); }

        [Route("premium-economy/miami")]
        public ActionResult PEMiami() { SetMobileType(); return View(); }

        [Route("premium-economy/newark")]
        public ActionResult PENewark() { SetMobileType(); return View(); }

        [Route("premium-economy/houston")]
        public ActionResult PEHouston() { SetMobileType(); return View(); }

        [Route("premium-economy/tampa")]
        public ActionResult PETampa() { SetMobileType(); return View(); }

        [Route("premium-economy/montego-bay")]
        public ActionResult PEMontegoBay() { SetMobileType(); return View(); }

        [Route("premium-economy/barbados")]
        public ActionResult PEBarbados() { SetMobileType(); return View(); }

        [Route("premium-economy/kingston")]
        public ActionResult PEKingston() { SetMobileType(); return View(); }

        [Route("premium-economy/hong-kong")]
        public ActionResult PEHongKong() { SetMobileType(); return View(); }

    }
}