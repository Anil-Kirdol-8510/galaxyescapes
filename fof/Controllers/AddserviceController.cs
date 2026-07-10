using ct.Models.CommonFormat;
using DataModel;
using Elmah.ContentSyndication;
using fof.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Caching;
using System.Web.Mvc;
namespace fof.Controllers
{
    public class AddserviceController : Controller
    {
        private static readonly HttpClient client;
        private static readonly MemoryCache _cache = MemoryCache.Default;
        private const string TokenCacheKey = "ApiAuthToken";

        static AddserviceController()
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            client = new HttpClient(handler);
            client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate");
        }
        // GET: SiteMap
        public string GetAirport(string Code)
        {
            string AirportCode = "";
            if (Code.Length == 3)
            {
                AirportCode = Code;
            }
            else
            {
                int startIndex = Code.LastIndexOf("[");
                string sub = Code.Substring(startIndex + 1);
                if (sub.Length >= 3)
                {

                    AirportCode = sub.Substring(0, 3).ToUpper();
                }
                else { AirportCode = sub.ToUpper(); }
            }
            return AirportCode;
        }
        SearchDetails SearchDetails = null;
        passengerSearchDetails paxSearchResult = new passengerSearchDetails();
        public ActionResult Index()
        {
            string guid = Request.QueryString.Get("fID");
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            try
            {
                if (Request.QueryString.Get("fID") == null)
                {
                    Response.Redirect("~/");
                }
                paxSearchResult.hdnResultId = guid;
                //SearchDetails = SearchDetails.Current(guid);
                if (SearchDetails == null)
                {
                    try
                    {
                        string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + Request.QueryString.Get("fID") + ".txt");

                        if (System.IO.File.Exists(fileUrl))
                        {
                            try
                            {
                                string result = System.IO.File.ReadAllText(fileUrl);
                                // Check if result is not null or empty
                                if (!string.IsNullOrEmpty(result))
                                {
                                    System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                                    jsSerializer.MaxJsonLength = Int32.MaxValue;
                                    SearchDetails = jsSerializer.Deserialize<SearchDetails>(result);
                                    SearchDetails = SearchDetails.SetCurrentSession(Request.QueryString.Get("fID"), SearchDetails);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log the exception
                            }
                        }
                        else
                        {
                            string message = "The requested file does not exist. ID: " + Request.QueryString.Get("fID");
                            string newFilePath = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/InlineLog/Log_" + Request.QueryString.Get("fID") + ".txt");
                            System.IO.File.WriteAllText(newFilePath, message);
                        }
                    }
                    catch (Exception nx)
                    {
                        // ErrorSignal.FromCurrentContext().Raise(nx);
                    }
                }

                if (SearchDetails == null)
                {
                    RedirectToAction("Index", "Home");
                    Response.Redirect("~/");
                }
                string tripType = "false";
                string ReturnDate = "";
                string CabinClass = "Y";
                if (SearchDetails != null)
                {
                    if (SearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip)
                    {
                        tripType = "true";
                        ReturnDate = SearchDetails.flightFareSearchRQ.Segments[1].Date;
                    }
                    if (SearchDetails.flightFareSearchRQ.CabinClass == Cabin_Class.PremiumEconomy)
                    {
                        CabinClass = "W";
                    }

                    if (SearchDetails.flightFareSearchRQ.CabinClass == Cabin_Class.Business)
                    {
                        CabinClass = "C";
                    }
                    if (SearchDetails.flightFareSearchRQ.CabinClass == Cabin_Class.First)
                    {
                        CabinClass = "F";
                    }
                }

                //paxSearchResult.SearchAgain = domainName + "/fltdeeplink.aspx?org=" + SearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityCode + "&dest=" + SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityCode + "&departDate=" + SearchDetails.flightFareSearchRQ.Segments[0].Date + "&returnDate=" + ReturnDate + "&adt=" + SearchDetails.flightFareSearchRQ.Adults + "&chd=" + SearchDetails.flightFareSearchRQ.Children + "&inf=" + SearchDetails.flightFareSearchRQ.Infants + "&classType=" + CabinClass + "&airline=&isReturn=" + tripType + "&DFlights=false&isFlx=false&campaign=&company=";

                string txtSearchDetails = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(SearchDetails);
                string Pth = Server.MapPath(@"~\App_Data\SearchDetailsSession\" + guid + ".txt");
                //System.IO.File.WriteAllText(Pth, txtSearchDetails);

                if (SearchDetails != null && Request.QueryString.Get("inx") != null && Request.QueryString.Get("Provider") != null)
                {
                    SearchDetails.IndexNo = Convert.ToInt32(Request.QueryString.Get("inx"));
                    SearchDetails.Provider = Request.QueryString.Get("Provider").ToString();
                    if (System.IO.File.Exists(Server.MapPath("~/App_Data/Result/" + (guid) + ".txt")))
                    {
                        System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                        jsSerializer.MaxJsonLength = Int32.MaxValue;
                        DataModel.Itineraries items = jsSerializer.Deserialize<DataModel.Itineraries>(System.IO.File.ReadAllText(Server.MapPath("~/App_Data/Result/" + (guid) + ".txt")));

                        SearchDetails.Itinerary = (from DataModel.Itinerary i in items.Items
                                                   where i.IndexNumber == SearchDetails.IndexNo && i.Provider == SearchDetails.Provider
                                                   select i).ToList()[0];

                        int AlternateTiming = items.Items.Count(c => (c.ValCarrier == SearchDetails.Itinerary.ValCarrier) && (c.GrandTotal == SearchDetails.Itinerary.GrandTotal));
                        BindFlight(AlternateTiming);

                        string RuleId = "";

                        if (!string.IsNullOrEmpty(SearchDetails?.Itinerary?.MarkupInfo?.AdultMarkupInfo?.RuleName))
                        {
                            RuleId = SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo.RuleName;
                            //System.Data.DataTable dt = GetMetaRaules(RuleId);
                            //if (dt.Rows.Count > 0)
                            //    RuleId = Convert.ToInt32(dt.Rows[0]["RullLog"]);
                        }
                        #region Page Track
                        paxSearchResult.HAP = SearchDetails.flightFareSearchRQ.HAP;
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

                        sb.Append("; All Total = " + SearchDetails.Itinerary.GrandTotal);
                        oTrack.PageTrack(System.Web.HttpContext.Current, SearchDetails.Itinerary.Sectors[0].Departure.AirportCityCode,
                            SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityCode, SearchDetails.flightFareSearchRQ.Segments[0].Date,
                            SearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip ? SearchDetails.flightFareSearchRQ.Segments[1].Date : "",
                            SearchDetails.flightFareSearchRQ.HAP, sb.ToString(), SearchDetails.flightFareSearchRQ.CompanyID, guid, Convert.ToString(RuleId), "");
                        //string sdetails = JsonConvert.SerializeObject(SearchDetails);
                        //string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + guid.ToString() + ".txt");
                        //ReadWriteFile.SaveFile(filePath, sdetails);
                        #endregion
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {

            }
            ViewBag.PriceSummary = paxSearchResult.PricingSummary;
            ViewBag.ITAFare = Convert.ToDecimal(SearchDetails.Itinerary.TotalPrice);
            ViewBag.Markup = Convert.ToDecimal(SearchDetails.Itinerary.MarkUp);
            ViewBag.CurrentFare = Convert.ToDecimal(SearchDetails.Itinerary.GrandTotal);
            ViewBag.hdnResultId = paxSearchResult.hdnResultId;
            ViewBag.DocketID = SearchDetails.DocketID;
            ViewBag.Cabin = SearchDetails.Itinerary.Sectors[0].CabinClass.Name;

            return View();
        }
        private void BindFlight(int AlternateTiming)
        {
            Pricing_Summary(SearchDetails.Itinerary);
        }
        private void Pricing_Summary(DataModel.Itinerary itin)
        {
            var SearchFlights = fof.Models.UTM.FCcontentEN.SearchFlights;
            var Departure = fof.Models.UTM.FCcontentEN.Departure;
            var Journeytime = fof.Models.UTM.FCcontentEN.Journeytime;
            var Baggageinsurance = fof.Models.UTM.FCcontentEN.Baggageinsurance;
            var ContactDetails = fof.Models.UTM.FCcontentEN.ContactDetails;
            var LeadPassenger = fof.Models.UTM.FCcontentEN.LeadPassenger;
            var Email = fof.Models.UTM.FCcontentEN.Email;
            var VerifyEmailAddress = fof.Models.UTM.FCcontentEN.VerifyEmailAddress;
            var MainContactNumber = fof.Models.UTM.FCcontentEN.MainContactNumber;
            var MobileNumber = fof.Models.UTM.FCcontentEN.MobileNumber;
            var Baggage = fof.Models.UTM.FCcontentEN.Baggage;
            var Bookingdetails = fof.Models.UTM.FCcontentEN.Bookingdetails;
            var Returnflight = fof.Models.UTM.FCcontentEN.Returnflight;
            var takeoff = fof.Models.UTM.FCcontentEN.takeoff;
            var landing = fof.Models.UTM.FCcontentEN.landing;
            var Flight = fof.Models.UTM.FCcontentEN.Flight;
            var PricingDetails = fof.Models.UTM.FCcontentEN.PricingDetails;
            var Bookingfeeincluded = fof.Models.UTM.FCcontentEN.Bookingfeeincluded;
            var Class = fof.Models.UTM.FCcontentEN.Class;
            var Adult = fof.Models.UTM.FCcontentEN.Adult;
            var Child = fof.Models.UTM.FCcontentEN.Child;
            var infant = fof.Models.UTM.FCcontentEN.infant;
            var TotalPrice = fof.Models.UTM.FCcontentEN.TotalPrice;
            var InclBookingFee = fof.Models.UTM.FCcontentEN.InclBookingFee;
            var Payable = fof.Models.UTM.FCcontentEN.Payable;
            var cabinclass = itin.Sectors[0].CabinClass.Name;
            var ExchangeCurrency = "";
            var viajala = "";

            if (SearchDetails.flightFareSearchRQ.HAP.ToLower().Contains("ffc_vj"))
            {
                SearchFlights = fof.Models.UTM.FCcontentSPN.SearchFlights;
                Departure = fof.Models.UTM.FCcontentSPN.Departure;
                Journeytime = fof.Models.UTM.FCcontentSPN.Journeytime;
                Baggageinsurance = fof.Models.UTM.FCcontentSPN.Baggageinsurance;
                ContactDetails = fof.Models.UTM.FCcontentSPN.ContactDetails;
                LeadPassenger = fof.Models.UTM.FCcontentSPN.LeadPassenger;
                Email = fof.Models.UTM.FCcontentSPN.Email;
                VerifyEmailAddress = fof.Models.UTM.FCcontentSPN.VerifyEmailAddress;
                MainContactNumber = fof.Models.UTM.FCcontentSPN.MainContactNumber;
                MobileNumber = fof.Models.UTM.FCcontentSPN.MobileNumber;
                Baggage = fof.Models.UTM.FCcontentSPN.Baggage;
                Bookingdetails = fof.Models.UTM.FCcontentSPN.Bookingdetails;
                Returnflight = fof.Models.UTM.FCcontentSPN.Returnflight;
                takeoff = fof.Models.UTM.FCcontentSPN.takeoff;
                landing = fof.Models.UTM.FCcontentSPN.landing;
                Flight = fof.Models.UTM.FCcontentSPN.Flight;
                PricingDetails = fof.Models.UTM.FCcontentSPN.PricingDetails;
                Bookingfeeincluded = fof.Models.UTM.FCcontentSPN.Bookingfeeincluded;
                Class = fof.Models.UTM.FCcontentSPN.Class;
                Adult = fof.Models.UTM.FCcontentSPN.Adult;
                Child = fof.Models.UTM.FCcontentSPN.Child;
                infant = fof.Models.UTM.FCcontentSPN.infant;
                TotalPrice = fof.Models.UTM.FCcontentSPN.TotalPrice;
                InclBookingFee = fof.Models.UTM.FCcontentSPN.InclBookingFee;
                Payable = fof.Models.UTM.FCcontentSPN.Payable;
                ExchangeCurrency = SearchDetails.ExchangeCurrency;
                viajala = "";

                if (itin.Sectors[0].CabinClass.Name == "First Class")
                {
                    cabinclass = "Primera clase";
                }
                else if (itin.Sectors[0].CabinClass.Name == "Premium Economy")
                {
                    cabinclass = "Premium económica";
                }
                else if (itin.Sectors[0].CabinClass.Name == "Business")
                {
                    cabinclass = "Negocios";
                }
                else
                {
                    cabinclass = "Económica";
                }
            }

            // Calculate per passenger prices
            double perAdt = (Convert.ToDouble(itin.AdultInfo.AdtBFare)) + (Convert.ToDouble(itin.AdultInfo.AdTax)) + (Convert.ToDouble(itin.AdultInfo.MarkUp)) + (Convert.ToDouble(itin.AdultInfo.Commission)) + (Convert.ToDouble(itin.AdultInfo.Safi));
            double perChd = (Convert.ToDouble(itin.ChildInfo.ChdBFare)) + (Convert.ToDouble(itin.ChildInfo.CHTax)) + (Convert.ToDouble(itin.ChildInfo.MarkUp)) + (Convert.ToDouble(itin.ChildInfo.Commission)) + (Convert.ToDouble(itin.ChildInfo.Safi));
            double perInf = (Convert.ToDouble(itin.InfantInfo.InfBFare)) + (Convert.ToDouble(itin.InfantInfo.InTax)) + (Convert.ToDouble(itin.InfantInfo.MarkUp)) + (Convert.ToDouble(itin.InfantInfo.Commission)) + (Convert.ToDouble(itin.InfantInfo.Safi));

            int totalTravellers = itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant;
            double baseFareTotal = (perAdt * itin.AdultInfo.NoAdult) + (perChd * itin.ChildInfo.NoChild) + (perInf * itin.InfantInfo.NoInfant);

            // Calculate fees
            double fuelSurcharge = Math.Round(baseFareTotal * 0.15, 2);
            double serviceFee = Math.Round(baseFareTotal * 0.08, 2);
            double totalFees = fuelSurcharge + serviceFee;
            double grandTotal = baseFareTotal;

            // ========== CLEAN HTML - NO SYNTAX ERRORS ==========
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("<div class='col-xl-3 col-lg-100'>");
            sb.AppendLine("    <div class='sidebar_faresummary' id='stickyboxy'>");
            sb.AppendLine("        <div class='_fltreview_heading'>Fare Summary</div>");
            sb.AppendLine("        <div>");
            sb.AppendLine("            <div class='_fareBox'>");
            sb.AppendLine("                <ul class='list cmnone'>");
            sb.AppendLine("                    <li>");
            sb.AppendLine("                        <div class='_row'>");
            sb.AppendLine("                            <span class='_left cursor-pointer under-link' data-toggle='collapse' data-target='#ShowBaseFareOt' aria-expanded='true' aria-controls='ShowBaseFareOt'>");
            sb.AppendLine("                                <span class='title'>Base Fare</span>");
            sb.AppendLine("                                <span class='gray-light'>(" + totalTravellers + " Travellers)</span>");
            sb.AppendLine("                                <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'><path d='M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z' /></svg>");
            sb.AppendLine("                            </span>");
            sb.AppendLine("                            <span class='_right price'>" + itin.CurrencySymble + Math.Round(baseFareTotal, 2).ToString() + "</span>");
            sb.AppendLine("                        </div>");
            sb.AppendLine("                        <div class='collapse show' id='ShowBaseFareOt'>");

            double Total = 0;
            // Adult fare breakdown
            if (itin.AdultInfo.NoAdult > 0)
            {
                double adultTotal = Math.Round(perAdt * itin.AdultInfo.NoAdult, 2);
                //Total = adultTotal;
                sb.AppendLine("                            <div class='FareBrakup _row'>");
                sb.AppendLine("                                <span class='title'>Adult x " + itin.AdultInfo.NoAdult + "</span>");
                sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + adultTotal.ToString() + "</span>");
                sb.AppendLine("                            </div>");
            }

            // Child fare breakdown
            if (itin.ChildInfo.NoChild > 0)
            {
                double childTotal = Math.Round(perChd * itin.ChildInfo.NoChild, 2);
                //Total += childTotal;
                sb.AppendLine("                            <div class='FareBrakup _row'>");
                sb.AppendLine("                                <span class='title'>Child x " + itin.ChildInfo.NoChild + "</span>");
                sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + childTotal.ToString() + "</span>");
                sb.AppendLine("                            </div>");
            }

            // Infant fare breakdown
            if (itin.InfantInfo.NoInfant > 0)
            {
                double infantTotal = Math.Round(perInf * itin.InfantInfo.NoInfant, 2);

                //Total += infantTotal;
                sb.AppendLine("                            <div class='FareBrakup _row'>");
                sb.AppendLine("                                <span class='title'>Infant x " + itin.InfantInfo.NoInfant + "</span>");
                sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + infantTotal.ToString() + "</span>");
                sb.AppendLine("                            </div>");
            }

            sb.AppendLine("<div class='FareBrakup _row'>");
            sb.AppendLine("<span class='title' id='hffaretype'>Bacis</span>");
            sb.AppendLine("<span class='_right price' id='fare_display'>" + itin.CurrencySymble + Total + "</span>");
            sb.AppendLine("</div>");

            sb.AppendLine("                        </div>");
            sb.AppendLine("                    </li>");
            //sb.AppendLine("                    <li>");
            //sb.AppendLine("                        <div class='_row'>");
            //sb.AppendLine("                            <span class='_left cursor-pointer under-link' data-toggle='collapse' data-target='#ShowFeeBreakupOt' aria-expanded='false' aria-controls='ShowFeeBreakupOt'>");
            //sb.AppendLine("                                <span class='title'>Fee & Surcharges</span>");
            //sb.AppendLine("                                <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'><path d='M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z' /></svg>");
            //sb.AppendLine("                            </span>");
            //sb.AppendLine("                            <span class='_right price'>" + itin.CurrencySymble + totalFees.ToString() + "</span>");
            //sb.AppendLine("                        </div>");
            //sb.AppendLine("                        <div class='collapse show' id='ShowFeeBreakupOt'>");
            //sb.AppendLine("                            <div class='FareBrakup _row'>");
            //sb.AppendLine("                                <span class='title'>Airline Fuel Surcharges</span>");
            //sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + fuelSurcharge.ToString() + "</span>");
            //sb.AppendLine("                            </div>");
            //sb.AppendLine("                            <div class='FareBrakup _row'>");
            //sb.AppendLine("                                <span class='title'>Passenger Service Fee</span>");
            //sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + serviceFee.ToString() + "</span>");
            //sb.AppendLine("                            </div>");
            //sb.AppendLine("                        </div>");
            //sb.AppendLine("                    </li>");
            sb.AppendLine("                    <li class='youpay'>");
            sb.AppendLine("                        <div class='_row'>");
            sb.AppendLine("                            <span class='title_bold'>Total Amount:</span>");
            sb.AppendLine("                            <span class='TotalPayable' id='TotalPayable_display'>" + itin.CurrencySymble + Math.Round(grandTotal, 2).ToString() + "</span>");
            sb.AppendLine("                        </div>");
            sb.AppendLine("                    </li>");
            sb.AppendLine("                </ul>");
            sb.AppendLine("            </div>");
            sb.AppendLine("        </div>");
            sb.AppendLine("        <div class='btn-make-payment'>");
            sb.AppendLine("           <button class='btn' id='btnContinue'>Continue To Book</button>");
            sb.AppendLine("        </div>");
            sb.AppendLine("    </div>");
            sb.AppendLine("</div>");

            paxSearchResult.PricingSummary = sb.ToString();
        }
        
    }
}