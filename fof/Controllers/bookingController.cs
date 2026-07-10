using DataModel;
using fof.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace fof.Controllers
{
    public class bookingController : Controller
    {
        // GET: booking
        SearchDetails SearchDetails = null;
        string MarkupInfoJson = "";
        public ActionResult Index(string q)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            Booking confirm = new Booking();
            FlightsBL objFlight = new FlightsBL();
            try
            {

                confirm.TRVBookingredirectID = "";
                //SearchDetails = SearchDetails.Current(q);

                //SearchDetails = SearchDetails.Current(q);
                if (SearchDetails == null)
                {
                    try
                    {

                        string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + q + ".txt");


                        if (System.IO.File.Exists(fileUrl))
                        {
                            string result = System.IO.File.ReadAllText(fileUrl);
                            System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            jsSerializer.MaxJsonLength = Int32.MaxValue;
                            SearchDetails = jsSerializer.Deserialize<SearchDetails>(result);
                            SearchDetails.SetCurrentSession(q, SearchDetails);
                        }

                    }
                    catch (Exception nx)
                    {
                        // ErrorSignal.FromCurrentContext().Raise(nx);
                    }
                }

             

                //if (!(SearchDetails.Passenger[0].FirstName).ToUpper().Contains("TEST"))
                //{
                //    if (!string.IsNullOrEmpty(SearchDetails.flightFareSearchRQ.RedirectId))
                //    {
                //        confirm.redirectID = SearchDetails.flightFareSearchRQ.RedirectId;
                //        confirm.price = SearchDetails.Itinerary.GrandTotal.ToString();
                //        confirm.currency = SearchDetails.Itinerary.Currency;
                //        confirm.confirmation = SearchDetails.BookingID;

                //        confirm.TRVBookingredirectID = "<img crossorigin='anonymous' src='https://api.travolic.com/tr/flights/findflightcost/pixel/?redirectID=" + SearchDetails.flightFareSearchRQ.RedirectId + "&price=" + SearchDetails.Itinerary.GrandTotal + "&currency=" + SearchDetails.Itinerary.Currency + "&confirmation=" + SearchDetails.BookingID + "' alt='Image' />";
                //    }
                //}
                confirm.HAP = SearchDetails.flightFareSearchRQ.HAP;
                confirm.bookingdetails = objFlight.BookingDetailsAsync(q, SearchDetails);
                bool mailsent2 = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, SearchDetails.EmailID, "Booking Details", confirm.bookingdetails, "", "");

                PageTracker oTrack = new PageTracker();

                StringBuilder sb = new StringBuilder();
                sb.Append("Airline = " + SearchDetails.Itinerary.Sectors[0].AirV);
                sb.Append("; Class = " + SearchDetails.Itinerary.Sectors[0].Class);
                sb.Append("; PaxType = " + "Adult");
                try
                {
                    sb.Append("; BaseFare = " + SearchDetails.Itinerary.AdultInfo.AdtBFare);
                }
                catch { sb.Append("; BaseFare = NA"); }
                sb.Append("; Taxes = " + SearchDetails.Itinerary.AdultInfo.AdTax);
                sb.Append("; Markup = " + SearchDetails.Itinerary.AdultInfo.MarkUp);
                try
                {
                    sb.Append("; Total = " + (SearchDetails.Itinerary.AdultInfo.AdtBFare + SearchDetails.Itinerary.AdultInfo.AdTax + SearchDetails.Itinerary.AdultInfo.MarkUp).ToString("f2"));
                }
                catch { sb.Append("; Total = NA"); }
                sb.Append("; No of Pax: " + "Adult = " + SearchDetails.Itinerary.AdultInfo.NoAdult + "; Child = " + SearchDetails.Itinerary.ChildInfo.NoChild + "; Infant = " + SearchDetails.Itinerary.InfantInfo.NoInfant);

                sb.Append("; All Total" + SearchDetails.Itinerary.GrandTotal);

                if (SearchDetails.Itinerary.MarkupInfo.InfantMarkupInfo != null || SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo != null || SearchDetails.Itinerary.MarkupInfo.ChildMarkupInfo != null)
                {
                    MarkupInfoJson = JsonConvert.SerializeObject(SearchDetails.Itinerary.MarkupInfo);
                }

                oTrack.PageTrack(System.Web.HttpContext.Current, SearchDetails.Itinerary.Sectors[0].Departure.AirportCityCode,
    SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityCode, SearchDetails.flightFareSearchRQ.Segments[0].Date,
    SearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip ? SearchDetails.flightFareSearchRQ.Segments[1].Date : "",
    SearchDetails.flightFareSearchRQ.HAP, sb.ToString(), SearchDetails.flightFareSearchRQ.CompanyID, q, "", MarkupInfoJson);

                string sdetails = JsonConvert.SerializeObject(SearchDetails);
                string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + q.ToString() + ".txt");
                ReadWriteFile.SaveFile(filePath, sdetails);
            }
            catch (Exception ex)
            {
                string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/Exceptions/" + q.ToString() + ".txt");
                ReadWriteFile.SaveFile(filePath, Convert.ToString(ex));
            }
            return View(confirm);
        }
    }
}