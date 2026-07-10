using DataModel;
using fof.Models;
using fof.Models;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Parser.SyntaxTree;
using static System.Collections.Specialized.BitVector32;

namespace fof.Controllers
{
    public class passengerDetailsController : Controller
    {
        SearchDetails SearchDetails = null;
        passengerSearchDetails paxSearchResult = new passengerSearchDetails();
        common com = new common();

        string MarkupInfoJson = "";

        public static string Itineraryfares { get; set; }
        public static string hddnvalueresult { get; set; }
        public static string campaign { get; set; }
        public ActionResult Index()
        {

            string guid = Request.QueryString.Get("id");
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            try
            {
                if (Request.QueryString.Get("id") == null)
                {
                    Response.Redirect("~/");
                }
                paxSearchResult.hdnResultId = guid;
                SearchDetails = SearchDetails.Current(guid);
                if (SearchDetails == null)
                {
                    try
                    {
                        string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + Request.QueryString.Get("id") + ".txt");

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
                                    SearchDetails = SearchDetails.SetCurrentSession(Request.QueryString.Get("id"), SearchDetails);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log the exception
                            }
                        }
                        else
                        {
                            string message = "The requested file does not exist. ID: " + Request.QueryString.Get("id");
                            string newFilePath = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/InlineLog/Log_" + Request.QueryString.Get("id") + ".txt");
                            System.IO.File.WriteAllText(newFilePath, message);
                        }


                        //if (System.IO.File.Exists(fileUrl))
                        //{
                        //    string result = System.IO.File.ReadAllText(fileUrl);
                        //    System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                        //    jsSerializer.MaxJsonLength = Int32.MaxValue;
                        //    SearchDetails = jsSerializer.Deserialize<SearchDetails>(result);
                        //    SearchDetails = SearchDetails.SetCurrentSession(Request.QueryString.Get("id"), SearchDetails);
                        //}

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
                System.IO.File.WriteAllText(Pth, txtSearchDetails);

                if (SearchDetails != null && Request.QueryString.Get("inx") != null && Request.QueryString.Get("sup") != null)
                {
                    SearchDetails.IndexNo = Convert.ToInt32(Request.QueryString.Get("inx"));
                    SearchDetails.Provider = Request.QueryString.Get("sup").ToString();
                    if (System.IO.File.Exists(Server.MapPath("~/App_Data/Result/" + (guid) + ".txt")))
                    {
                        System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                        jsSerializer.MaxJsonLength = Int32.MaxValue;
                        Itineraries items = jsSerializer.Deserialize<Itineraries>(System.IO.File.ReadAllText(Server.MapPath("~/App_Data/Result/" + (guid) + ".txt")));

                        SearchDetails.Itinerary = (from Itinerary i in items.Items
                                                   where i.IndexNumber == SearchDetails.IndexNo && i.Provider == SearchDetails.Provider
                                                   select i).ToList()[0];

                        int AlternateTiming = items.Items.Count(c => (c.ValCarrier == SearchDetails.Itinerary.ValCarrier) && (c.GrandTotal == SearchDetails.Itinerary.GrandTotal));
                        BindFlight(AlternateTiming);

                        bindPassenger();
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
                        if (SearchDetails.Itinerary.MarkupInfo.InfantMarkupInfo != null || SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo != null || SearchDetails.Itinerary.MarkupInfo.ChildMarkupInfo != null)
                        {
                            MarkupInfoJson = JsonConvert.SerializeObject(SearchDetails.Itinerary.MarkupInfo);
                        }
                        oTrack.PageTrack(System.Web.HttpContext.Current, SearchDetails.Itinerary.Sectors[0].Departure.AirportCityCode,
                            SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityCode, SearchDetails.flightFareSearchRQ.Segments[0].Date,
                            SearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip ? SearchDetails.flightFareSearchRQ.Segments[1].Date : "",
                            SearchDetails.flightFareSearchRQ.HAP, sb.ToString(), SearchDetails.flightFareSearchRQ.CompanyID, guid, Convert.ToString(RuleId), MarkupInfoJson);
                        string sdetails = JsonConvert.SerializeObject(SearchDetails);
                        string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + guid.ToString() + ".txt");
                        ReadWriteFile.SaveFile(filePath, sdetails);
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

            passengerSearchDetails oSearch = SearchAsynch.SetPaxDetails(guid, paxSearchResult);

            return View(paxSearchResult);
        }
        private void BindFlight(int AlternateTiming)
        {
            Itineraryfares = bindItineraryFares(SearchDetails.Itinerary, AlternateTiming);
            paxSearchResult.faresortDetails = FareSortDetails(SearchDetails.Itinerary);
            paxSearchResult.fares = bindPaxFares(SearchDetails.Itinerary, AlternateTiming);
            Pricing_Summary(SearchDetails.Itinerary);
            ItineraryPricing_Summary(SearchDetails.Itinerary);
        }
        public string FareSortDetails(Itinerary iti)
        {
            string Html = "";
            int PAXcOUNT = (iti?.AdultInfo?.NoAdult ?? 0) + (iti?.ChildInfo?.NoChild ?? 0) + (iti?.InfantInfo?.NoInfant ?? 0);
            Itinerary_Sector sectOut1 = com.getFirstOUT_IN_Sectors(iti, "outbound");

            //last sector
            Itinerary_Sector sectOut2 = com.getLastOUT_IN_Sectors(iti, "outbound");

            List<Itinerary_Sector> sectsIn = com.getAllOUT_IN_Sectors(iti, "inbound");

            string formattedDate = DateTimeOffset.Parse(sectOut1.Departure.DateTimeStamp).ToString("ddd, MMM dd");

            string formattedDate2 = DateTimeOffset.Parse(sectOut2.Arrival.DateTimeStamp).ToString("ddd, MMM dd");
            if (sectsIn.Count > 0)
            {
                formattedDate2 = DateTimeOffset.Parse(sectsIn[sectsIn.Count - 1].Arrival.DateTimeStamp).ToString("ddd, MMM dd");
            }



            Html += "<div class='flight-search-box'>" +
                //"<div class='left-icon'>" +
                //    "<i class='fa fa-arrow-left' aria-hidden='true'></i>" +
                //"</div>" +

                "<div class='center-details'>" +
                    "<div class='route-text'>" +
                        "<span>" + sectOut1.Departure.AirportCityName + " - " + sectOut2.Arrival.AirportCityName + " | </span>" +
                        "<span>" + sectOut1.CabinClass.Name + "</span>" +
                    "</div>" +
                    "<div class='details-text'>" +
                        "<span>" + formattedDate + " - " + formattedDate2 + " | </span>" +
                        "<span>Pax: " + PAXcOUNT + "</span>" +
                    "</div>" +
                "</div>" +
            "</div>";

            return Html;
        }
        private void bindPassenger()
        {
            SearchDetails.AddPassenger();

            var paxcount = SearchDetails.Passenger.Count;
            var adultcount = 0;
            var chindcount = 0;
            var infantcount = 0;
            foreach (var pax in SearchDetails.Passenger)
            {
                if (pax.PaxType == "Adult")
                {
                    adultcount = adultcount + 1;
                }
                if (pax.PaxType == "Child")
                {
                    chindcount = chindcount + 1;
                }
                if (pax.PaxType == "Infant")
                {
                    infantcount = infantcount + 1;
                }
            }
            paxSearchResult.SearchDetails = SearchDetails;
            paxSearchResult.paxcount = paxcount.ToString();
            paxSearchResult.adultcount = adultcount.ToString();
            paxSearchResult.chindcount = chindcount.ToString();
            paxSearchResult.infantcount = infantcount.ToString();
            //paxSearchResult.HAP = SearchDetails.flightFareSearchRQ.HAP;
            SearchDetails.Passenger.ForEach(passenger => passenger.Hap = SearchDetails.flightFareSearchRQ.HAP);

            //SearchDetails.Passenger[0].Hap= SearchDetails.flightFareSearchRQ.HAP;

        }
        private string bindItineraryFares(Itinerary itin, int AlternateTiming)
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
            }
            string journeyType = string.Empty;
            Itinerary_Sector sectRet = itin.Sectors.Find(
                  delegate (Itinerary_Sector sect) { return sect.Group == "1"; });
            if (sectRet != null)
            { journeyType = "Round Trip"; }
            else { journeyType = "One way"; }
            string fare = Itineraryoutbound(itin) + Itineraryinbound(itin);
            fare += string.IsNullOrEmpty(itin.Sectors[0].BaggageInfo) ? "" : "<table style='width:100%;color: #dd7f0a;padding-left: 10px; padding-bottom: 4px;padding-top: 4px; font-size: 12px; background: #f7f2ed;'><tbody><tr><td style='text-align:center;'>" + Baggage + ": " + itin.Sectors[0].BaggageInfo + "</td></tr></tbody></table>";
            return fare;

        }
        private string bindPaxFares(Itinerary itin, int AlternateTiming)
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
            }
            string journeyType = string.Empty;
            Itinerary_Sector sectRet = itin.Sectors.Find(
                  delegate (Itinerary_Sector sect) { return sect.Group == "1"; });
            if (sectRet != null)
            { journeyType = "Round Trip"; }
            else { journeyType = "One way"; }
            string fare = outbound(itin) + inbound(itin);
            // fare += string.IsNullOrEmpty(itin.Sectors[0].BaggageInfo) ? "" : "<div class='text-center bg-gray bdr-top-grey pt-td-5'>" + Baggage + ": " + itin.Sectors[0].BaggageInfo + "</div>";
            return fare;

        }
        private string outbound(Itinerary itin)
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
            var Duration = fof.Models.UTM.FCcontentEN.Duration;
            var layover = fof.Models.UTM.FCcontentEN.Layover;
            var Return = fof.Models.UTM.FCcontentEN.Return;

            if (SearchDetails.flightFareSearchRQ.HAP.ToLower().Contains("ffc_vj"))
            {
                layover = fof.Models.UTM.FCcontentSPN.Layover;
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
                Duration = fof.Models.UTM.FCcontentSPN.Duration;
                Return = fof.Models.UTM.FCcontentSPN.Return;
            }

            string trTime = string.Empty;
            try
            {
                string outboundSectors = string.Empty;

                //all sectors                
                List<Itinerary_Sector> sectsOut = com.getAllOUT_IN_Sectors(itin, "outbound");

                if (sectsOut != null && sectsOut.Count > 0)
                {
                    // First and last sector for header info
                    Itinerary_Sector firstSector = sectsOut[0];
                    Itinerary_Sector lastSector = sectsOut[sectsOut.Count - 1];

                    // Total journey time
                    string totalJourneyTime = com.GetTotalJourneyTime(itin, "outbound");
                    string baggageInfo = itin.Sectors[0]?.BaggageInfo ?? "";
                    string departureDate = DateTimeOffset.Parse(firstSector.Departure.DateTimeStamp).ToString("ddd, dd MMM");

                    // ========== START NEW HTML STRUCTURE ==========
                    outboundSectors = @"<div class='_flightreviewbox'>
                <div class='_reviewheader'>
                    <div class='_left'>
                      <div class='icon'>
                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'>
                                <path d='M2.5 19h19v2h-19zm7.18-5.73l4.35 1.16 5.31 1.42c.8.21 1.62-.26 1.84-1.06.21-.8-.26-1.62-1.06-1.84l-5.31-1.42-2.76-9.02L10.12 2v8.28L5.15 8.95l-.93-2.32-1.45-.39v5.17l1.6.43 5.31 1.43z' />
                            </svg>
                        </div>
                        <div class='_fltStr'>DEPARTURE <span class='_flydate'>" + departureDate + @"</span></div>
                    </div>
                    <div class='_right'>
                        <div class='_rules_time'>Total Time: " + sectsOut[sectsOut.Count - 1].ElapsedTime + @" | Non-Refundable</div>
                       
                    </div>
                </div>";

                    //<a href='javascript:;' onclick='showfarerules();'>
                    //    Fare Rules
                    //    <svg width='24px' height='24px' viewBox='0 0 24 24'>
                    //        <path fill='none' d='M0,0h24v24H0V0z' />
                    //        <path fill='#FFFFFF' stroke='#000000' d='M12,2C6.48,2,2,6.48,2,12c0,5.52,4.48,10,10,10c5.52,0,10-4.48,10-10C22,6.48,17.52,2,12,2z' />
                    //        <path d='M13,17h-2v-6h2V17z M13,9h-2V7h2V9z' />
                    //    </svg>
                    //</a>

                    int SecCount = 0;
                    foreach (Itinerary_Sector sect in sectsOut)
                    {
                        // Add layover info if not first sector
                        if (SecCount > 0)
                        {
                            Itinerary_Sector prevSector = sectsOut[SecCount - 1];
                            if (!string.IsNullOrEmpty(prevSector.TransitTime) && prevSector.TransitTime != "00h:00m")
                            {
                                outboundSectors += @"
                <div class='_reviewLayoverAt'>
                    <div class='_reviewLayoverbox'>
                        <strong>Change of Planes</strong> | <strong>" + prevSector.TransitTime + @"</strong> layover in <strong>" + prevSector.Arrival.AirportCityName + @", " + prevSector.Arrival.AirportCountryCode + @"</strong>
                    </div>
                </div>";
                            }
                        }

                        // Departure terminal
                        string departureTerminal = !string.IsNullOrEmpty(sect.Departure.Terminal) ? ", T-" + sect.Departure.Terminal : "";
                        string arrivalTerminal = !string.IsNullOrEmpty(sect.Arrival.Terminal) ? ", T-" + sect.Arrival.Terminal : "";

                        // Operated by text
                        string operatedBy = "";
                        if (sect.AirV != sect.OptrCarrierDes && !string.IsNullOrEmpty(sect.OptrCarrierDes))
                        {
                            operatedBy = "<div class='operated_by'>Operated By : " + sect.OptrCarrierDes + "</div>";
                        }

                        // Cabin class
                        string cabinClass = sect.CabinClass?.Name ?? "Economy";

                        // Baggage display
                        string baggageDisplay = "1 PC";

                        string cabinClassName = sect.CabinClass?.Name?.ToLower() ?? "";

                        if (cabinClassName.Contains("business") || cabinClassName.Contains("first"))
                        {
                            baggageDisplay = "0 PC";
                        }
                        else
                        {
                            baggageDisplay = "1 PC";
                        }

                    

                        // ========== FLIGHT LEG ==========
                        outboundSectors += @"
                <div class='_reviewLeg'>
                    <div class='_reviewAirDT'>
                        <img src='../AirlinesLogo/" + sect.AirV + @".png' class='_airlogo' onerror=""this.src='assets/images/icons/default.png'"" />
                        <span class='_airlineName'>" + (sect.AirlineName ?? sect.AirV) + @"</span>
                        <span class='_airline_no'>" + sect.AirV + @" - " + sect.FltNum + @"</span>
                       
                    </div>
                    <div class='_review_fltDT'>
                        <div class='_review_timingDt'>
                            <div class='_review_flyhourDT _depart'>
                                <div class='_review_flyCity'>" + sect.Departure.AirportCityName + @", " + sect.Departure.AirportCountryCode + @"</div>
                                <div class='_review_flyHour'>" + sect.Departure.Time + @"</div>
                                <div class='_review_flyDate'>" + DateTimeOffset.Parse(sect.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy") + @"</div>
                                <div class='_review_flyAirport'>" + sect.Departure.AirportName + departureTerminal + @"</div>
                            </div>
                            <div class='_review_flytime_dt'>
                                <span class='_review_total_flytime'>" + sect.ActualTime + @"</span>
                                <span class='_divider'></span>
                                <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'>
                                    <path d='M21 16v-2l-8-5V3.5c0-.83-.67-1.5-1.5-1.5S10 2.67 10 3.5V9l-8 5v2l8-2.5V19l-2 1.5V22l3.5-1 3.5 1v-1.5L13 19v-5.5l8 2.5z' />
                                    <path d='M0 0h24v24H0z' fill='none' />
                                </svg>
                            </div>
                            <div class='_review_flyhourDT _arrival'>
                                <div class='_review_flyCity'>" + sect.Arrival.AirportCityName + @", " + sect.Arrival.AirportCountryCode + @"</div>
                                <div class='_review_flyHour'>" + sect.Arrival.Time + @"</div>
                                <div class='_review_flyDate'>" + DateTimeOffset.Parse(sect.Arrival.DateTimeStamp).ToString("ddd, dd MMM yyyy") + @"</div>
                                <div class='_review_flyAirport'>" + sect.Arrival.AirportName + arrivalTerminal + @"</div>
                            </div>
                        </div>
                        <div class='_review_baggageDt'>
                            <div class='_rvbagTitle'>Baggage information</div>
                            <div class='_rvbagType'>" + baggageDisplay + @"</div>
                           
                        </div>
                    </div>
                </div>";

                        SecCount++;
                    }

                    outboundSectors += @"
            </div>";
                    // ========== END NEW HTML STRUCTURE ==========

                    return outboundSectors;
                }
                else
                {
                    return "";
                }
            }
            catch { return ""; }
        }
        private string inbound(Itinerary itin)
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
            var Return = fof.Models.UTM.FCcontentEN.Return;
            var Duration = fof.Models.UTM.FCcontentEN.Duration;
            var layover = fof.Models.UTM.FCcontentEN.Layover;

            if (SearchDetails.flightFareSearchRQ.HAP.ToLower().Contains("ffc_vj"))
            {
                layover = fof.Models.UTM.FCcontentSPN.Layover;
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
                Return = fof.Models.UTM.FCcontentSPN.Return;
                Duration = fof.Models.UTM.FCcontentSPN.Duration;
            }

            string trTime = string.Empty;
            string inboundSectors = string.Empty;

            try
            {
                // Get all inbound sectors
                List<Itinerary_Sector> sectsIn = com.getAllOUT_IN_Sectors(itin, "inbound");

                if (sectsIn != null && sectsIn.Count > 0)
                {
                    // First and last sector for header info
                    Itinerary_Sector firstSector = sectsIn[0];
                    Itinerary_Sector lastSector = sectsIn[sectsIn.Count - 1];

                    // Total journey time
                    string totalJourneyTime = com.GetTotalJourneyTime(itin, "inbound");
                    string baggageInfo = itin.Sectors[0]?.BaggageInfo ?? "";

                    // ========== START NEW HTML STRUCTURE ==========
                    inboundSectors = @"<div class='_flightreviewbox return'>
                <div class='_reviewheader'>
                    <div class='_left'>
                        <div class='icon'>
                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'>
                                <path d='M2.5 19h19v2h-19zm7.18-5.73l4.35 1.16 5.31 1.42c.8.21 1.62-.26 1.84-1.06.21-.8-.26-1.62-1.06-1.84l-5.31-1.42-2.76-9.02L10.12 2v8.28L5.15 8.95l-.93-2.32-1.45-.39v5.17l1.6.43 5.31 1.43z' />
                            </svg>
                        </div>
                        <div class='_fltStr'>" + Return + @" <span class='_flydate'>" + DateTimeOffset.Parse(firstSector.Departure.DateTimeStamp).ToString("ddd, dd MMM") + @"</span></div>
                    </div>
                    <div class='_right'>
                        <div class='_rules_time'>Total Time: " + sectsIn[sectsIn.Count - 1].ElapsedTime  + @" | Non-Refundable</div>

                    </div>
                </div>";
                    //<a href='javascript:;' onclick='showfarerules();'>
                    //    Fare Rules
                    //    <svg width='24px' height='24px' viewBox='0 0 24 24'>
                    //        <path fill='none' d='M0,0h24v24H0V0z' />
                    //        <path fill='#FFFFFF' stroke='#000000' d='M12,2C6.48,2,2,6.48,2,12c0,5.52,4.48,10,10,10c5.52,0,10-4.48,10-10C22,6.48,17.52,2,12,2z' />
                    //        <path d='M13,17h-2v-6h2V17z M13,9h-2V7h2V9z' />
                    //    </svg>
                    //</a>

                    int SecCount = 0;
                    foreach (Itinerary_Sector sect in sectsIn)
                    {
                        // Add layover info if not first sector
                        if (SecCount > 0)
                        {
                            Itinerary_Sector prevSector = sectsIn[SecCount - 1];
                            if (!string.IsNullOrEmpty(prevSector.TransitTime) && prevSector.TransitTime != "00h:00m")
                            {
                                inboundSectors += @"
                <div class='_reviewLayoverAt'>
                    <div class='_reviewLayoverbox'>
                        <strong>Change of Planes</strong> | <strong>" + prevSector.TransitTime + @"</strong> layover in <strong>" + prevSector.Arrival.AirportCityName + @", " + prevSector.Arrival.AirportCountryCode + @"</strong>
                    </div>
                </div>";
                            }
                        }

                        // ========== FLIGHT LEG ==========
                        string departureTerminal = !string.IsNullOrEmpty(sect.Departure.Terminal) ? ", T-" + sect.Departure.Terminal : "";
                        string arrivalTerminal = !string.IsNullOrEmpty(sect.Arrival.Terminal) ? ", T-" + sect.Arrival.Terminal : "";
                        string operatedBy = "";
                        // Baggage display
                        string baggageDisplay = "1 PC";

                        string cabinClassName = sect.CabinClass?.Name?.ToLower() ?? "";

                        if (cabinClassName.Contains("business") || cabinClassName.Contains("first"))
                        {
                            baggageDisplay = "0 PC";
                        }
                        else
                        {
                            baggageDisplay = "1 PC";
                        }

                      
                        if (sect.AirV != sect.OptrCarrierDes && !string.IsNullOrEmpty(sect.OptrCarrierDes))
                        {
                            operatedBy = "<div class='operated_by'>Operated By : " + sect.OptrCarrierDes + "</div>";
                        }

                        inboundSectors += @"
                <div class='_reviewLeg'>
                    <div class='_reviewAirDT'>
                        <img src='../AirlinesLogo/" + sect.AirV + @".png' class='_airlogo' onerror=""this.src='assets/images/icons/default.png'"" />
                        <span class='_airlineName'>" + (sect.AirlineName ?? sect.AirV) + @"</span>
                        <span class='_airline_no'>" + sect.AirV + @" - " + sect.FltNum + @"</span>
                     
                    </div>
                    <div class='_review_fltDT'>
                        <div class='_review_timingDt'>
                            <div class='_review_flyhourDT _depart'>
                                <div class='_review_flyCity'>" + sect.Departure.AirportCityName + @", " + sect.Departure.AirportCountryCode + @"</div>
                                <div class='_review_flyHour'>" + sect.Departure.Time + @"</div>
                                <div class='_review_flyDate'>" + DateTimeOffset.Parse(sect.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy") + @"</div>
                                <div class='_review_flyAirport'>" + sect.Departure.AirportName + departureTerminal + @"</div>
                            </div>
                            <div class='_review_flytime_dt'>
                                <span class='_review_total_flytime'>" + sect.ActualTime + @"</span>
                                <span class='_divider'></span>
                                <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'>
                                    <path d='M21 16v-2l-8-5V3.5c0-.83-.67-1.5-1.5-1.5S10 2.67 10 3.5V9l-8 5v2l8-2.5V19l-2 1.5V22l3.5-1 3.5 1v-1.5L13 19v-5.5l8 2.5z' />
                                    <path d='M0 0h24v24H0z' fill='none' />
                                </svg>
                            </div>
                            <div class='_review_flyhourDT _arrival'>
                                <div class='_review_flyCity'>" + sect.Arrival.AirportCityName + @", " + sect.Arrival.AirportCountryCode + @"</div>
                                <div class='_review_flyHour'>" + sect.Arrival.Time + @"</div>
                                <div class='_review_flyDate'>" + DateTimeOffset.Parse(sect.Arrival.DateTimeStamp).ToString("ddd, dd MMM yyyy") + @"</div>
                                <div class='_review_flyAirport'>" + sect.Arrival.AirportName + arrivalTerminal + @"</div>
                            </div>
                        </div>
                        <div class='_review_baggageDt'>
                            <div class='_rvbagTitle'>Baggage information</div>
                            <div class='_rvbagType'>" + baggageDisplay + @"</div>                            
                        </div>
                    </div>
                </div>";

                        SecCount++;
                    }

                    inboundSectors += @"
            </div>";
                    // ========== END NEW HTML STRUCTURE ==========

                    return inboundSectors;
                }
                else
                {
                    return "";
                }
            }
            catch { return ""; }
        }


        private void Pricing_Summary(Itinerary itin)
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
            double grandTotal = baseFareTotal ;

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

            // Adult fare breakdown
            if (itin.AdultInfo.NoAdult > 0)
            {
                double adultTotal = Math.Round(perAdt * itin.AdultInfo.NoAdult, 2);
                sb.AppendLine("                            <div class='FareBrakup _row'>");
                sb.AppendLine("                                <span class='title'>Adult x " + itin.AdultInfo.NoAdult + "</span>");
                sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + adultTotal.ToString() + "</span>");
                sb.AppendLine("                            </div>");
            }

            // Child fare breakdown
            if (itin.ChildInfo.NoChild > 0)
            {
                double childTotal = Math.Round(perChd * itin.ChildInfo.NoChild, 2);
                sb.AppendLine("                            <div class='FareBrakup _row'>");
                sb.AppendLine("                                <span class='title'>Child x " + itin.ChildInfo.NoChild + "</span>");
                sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + childTotal.ToString() + "</span>");
                sb.AppendLine("                            </div>");
            }

            // Infant fare breakdown
            if (itin.InfantInfo.NoInfant > 0)
            {
                double infantTotal = Math.Round(perInf * itin.InfantInfo.NoInfant, 2);
                sb.AppendLine("                            <div class='FareBrakup _row'>");
                sb.AppendLine("                                <span class='title'>Infant x " + itin.InfantInfo.NoInfant + "</span>");
                sb.AppendLine("                                <span class='_right price'>" + itin.CurrencySymble + infantTotal.ToString() + "</span>");
                sb.AppendLine("                            </div>");
            }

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
            sb.AppendLine("                            <span class='TotalPayable'>" + itin.CurrencySymble + Math.Round(grandTotal, 2).ToString() + "</span>");
            sb.AppendLine("                        </div>");
            sb.AppendLine("                    </li>");
            sb.AppendLine("                </ul>");
            sb.AppendLine("            </div>");
            sb.AppendLine("        </div>");
            sb.AppendLine("        <div class='btn-make-payment'>");
            sb.AppendLine("            <button type='button' class='btn' onclick='return validatePaxDetails();'>Payment</button>");
            sb.AppendLine("        </div>");
            sb.AppendLine("    </div>");
            sb.AppendLine("</div>");

            paxSearchResult.PricingSummary = sb.ToString();
        }
        private static DataTable GetMetaRaules(int RuleID)
        {
            GetSetDatabase objGetSetDatabase = new GetSetDatabase();
            DataTable dataTable = new DataTable();
            dataTable = objGetSetDatabase.GetRuleID(RuleID);
            return dataTable;
        }
        private string Itineraryinbound(Itinerary itin)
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
            var Return = fof.Models.UTM.FCcontentEN.Return;
            var Duration = fof.Models.UTM.FCcontentEN.Duration;
            var layover = fof.Models.UTM.FCcontentEN.Layover;
            if (SearchDetails.flightFareSearchRQ.HAP.ToLower().Contains("ffc_vj"))
            {
                layover = fof.Models.UTM.FCcontentSPN.Layover;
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
                Return = fof.Models.UTM.FCcontentSPN.Return;
                Duration = fof.Models.UTM.FCcontentSPN.Duration;
            }
            string trTime = string.Empty;
            string inboundSectors = string.Empty;
            try
            {
                #region
                //fist sector
                Itinerary_Sector sectIn1 = com.getFirstOUT_IN_Sectors(itin, "inbound");

                //last sector
                Itinerary_Sector sectIn2 = com.getLastOUT_IN_Sectors(itin, "inbound");
                //all sectors
                List<Itinerary_Sector> sectsIn = com.getAllOUT_IN_Sectors(itin, "inbound");


                #endregion

                if (sectIn1 != null && sectIn2 != null)
                {


                    //InBoundTripSummary = inboundTripSummary(sectIn1, sectIn2);

                    inboundSectors = "<table style='width:100%;color: #dd7f0a;padding-left: 10px; padding-bottom: 4px;padding-top: 4px; font-size: 12px; background: #f7f2ed;'><tbody><tr>" +
                        "<td style='text-align: left;'> <span class='jtype'>&nbsp;" + Return + "</span> </td>" +
                        "<td style='text-align: right;'> <span>" + Journeytime + " " + com.GetTotalJourneyTime(itin, "inbound") + "</span> </td>" +
                      "</tr></tbody></table>";
                    foreach (Itinerary_Sector sect in sectsIn)
                    {

                        if (sect.TransitTime != "")
                        {
                            trTime = "<table style='width:100%;'><tbody><tr> <td style='color: #fff;background-color: #000;text-align:center;border-bottom: 1px solid antiquewhite; border-top: 1px solid #e2e2e2;  font-size: 12px;font-weight: 700; '><span class='jtype'>" + sect.TransitTime.Replace("Layover", layover) + "</span> </td></tr></tbody></table>";
                        }
                        inboundSectors += trTime;
                        inboundSectors += "<table style='width:100%;'><tbody><tr>" +
                    "<td style='vertical-align: top;text-align: center;'> <img class='rp_flightimg' src='../AirlinesLogo/" + sect.AirV + ".png' style='width:100px;' alt='" + sect.AirV + "'>" +
                    "<div><b>" + sect.AirV + sect.FltNum + "</b></div>" +
                          "<div> " + sect.CabinClass.Name + " </div>";
                        if (sect.AirV != sect.OptrCarrierDes)
                        {
                            if (!string.IsNullOrEmpty(sect.OptrCarrierDes))
                            {
                                inboundSectors += "<div>Operated By : " + sect.OptrCarrierDes + "</div>";
                            }
                        }
                        inboundSectors += "</td>" +
                        "<td> " +
                          "<h3 class='rp_destination_name'><i class='fa fa-plane  mr-5'></i> " + sect.Departure.AirportCode + " " + sect.Departure.Time + "</h3>" +
                          "<h5 class='bold dtabold'>" + DateTimeOffset.Parse(sect.Departure.Date).ToString("ddd, dd MMM yy") + "</h5>" +
                          "<h5>" + sect.Departure.AirportName + ", " + sect.Departure.AirportCountryCode + "</h5>";
                        if (!string.IsNullOrEmpty(sect.Departure.Terminal))
                        {
                            inboundSectors += "<span class='font11'>Terminal " + sect.Departure.Terminal + "</span>";

                        }

                        inboundSectors += "</td>" +
                                "<td>" +
                                    "<span class='refund bgallwnc'> <span>" + Duration + " <i class='fa fa-clock' aria-hidden='true'></i>&nbsp;" + sect.ActualTime + "</span> </span> </td>" +
                                "<td>" +
                                  "<h3 class='rp_destination_name'><i class='fa fa-plane  mr-5'></i> " + sect.Arrival.AirportCode + " " + sect.Arrival.Time + "</h3>" +
                                  "<h5 class='bold dtabold'>" + DateTimeOffset.Parse(sect.Arrival.Date).ToString("ddd, dd MMM yy") + "</h5>" +
                                  "<h5>" + sect.Arrival.AirportName + ", " + sect.Arrival.AirportCountryCode + "</h5>";
                        if (!string.IsNullOrEmpty(sect.Arrival.Terminal))
                        {
                            inboundSectors += "<span class='font11'>Terminal : " + sect.Arrival.Terminal + "</span>";
                        }
                        inboundSectors += "</td></tr></tbody></table>";

                    }

                    return inboundSectors;
                }
                else
                {
                    //no inbound sectors found
                    return "";
                }
            }
            catch { return ""; }
        }
        private string Itineraryoutbound(Itinerary itin)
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
            var Duration = fof.Models.UTM.FCcontentSPN.Duration;
            var layover = fof.Models.UTM.FCcontentEN.Layover;
            if (SearchDetails.flightFareSearchRQ.HAP.ToLower().Contains("ffc_vj"))
            {
                layover = fof.Models.UTM.FCcontentSPN.Layover;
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
                Duration = fof.Models.UTM.FCcontentSPN.Duration;
            }
            string trTime = string.Empty;
            try
            {
                string outboundSectors = string.Empty;
                #region
                //fist sector
                Itinerary_Sector sectOut1 = com.getFirstOUT_IN_Sectors(itin, "outbound");

                //last sector
                Itinerary_Sector sectOut2 = com.getLastOUT_IN_Sectors(itin, "outbound");


                //all sectors                
                List<Itinerary_Sector> sectsOut = com.getAllOUT_IN_Sectors(itin, "outbound");

                #endregion


                if (sectOut1 != null && sectOut2 != null)

                {
                    //OutBoundTripSummary = outboundTripSummary(sectOut1, sectOut2);
                    outboundSectors = "<table style='width:100%;color: #dd7f0a;padding-left: 10px; padding-bottom: 4px;padding-top: 4px; font-size: 12px; background: #f7f2ed;'><tbody><tr>" +
                        "<td style='text-align: left;'>&nbsp;" + Departure + "</td>" +
                        "<td  style='text-align: right;'>" + Journeytime + " " + com.GetTotalJourneyTime(itin, "outbound") + "<td>" +
                      "</tr></tbody></table>";

                    foreach (Itinerary_Sector sect in sectsOut)
                    {
                        if (sect.TransitTime != "")
                        {
                            trTime = "<table style='width:100%;'><tbody><tr><td style='color: #fff;background-color: #000;text-align:center;border-bottom: 1px solid antiquewhite; border-top: 1px solid #e2e2e2;  font-size: 12px;font-weight: 700; '>" + sect.TransitTime.Replace("Layover", layover) + "</td></tr></tbody></table>";

                        }
                        outboundSectors += trTime;
                        outboundSectors += "<table style='width:100%;'><tbody><tr><td style='vertical-align: top;text-align: center;'> <img class='rp_flightimg' src='../AirlinesLogo/" + sect.AirV + ".png' style='width:100px' alt='" + sect.AirV + "'>" +
                    "<div><span><b>" + sect.AirV + sect.FltNum + "</b></span></div><div><span>" + sect.CabinClass.Name +
                          "</span></div>";
                        if (!string.IsNullOrEmpty(sect.OptrCarrierDes))
                        {
                            outboundSectors += "<div><span>Operated By : " + sect.OptrCarrierDes + "</span></div>";
                        }
                        outboundSectors += "</td>" +
                        "<td>" +
                          "<h3 class='rp_destination_name Anil-Test' ><i class='fa fa-plane  mr-5'></i> " + sect.Departure.AirportCode + " " + sect.Departure.Time + "</h3>" +
                          "<h5 class='bold dtabold'>" + DateTimeOffset.Parse(sect.Departure.Date).ToString("ddd, dd MMM yy") + "</h5>" +
                          "<h5>" + sect.Departure.AirportName + ", " + sect.Departure.AirportCountryCode + "</h5>";
                        if (!string.IsNullOrEmpty(sect.Departure.Terminal))
                        {
                            outboundSectors += "<span class='font11'>Terminal : " + sect.Departure.Terminal + "</span>";
                        }

                        outboundSectors += "</td>" +
                                "<td> <span>" + Duration + " <i class='fa fa-clock' aria-hidden='true'></i>&nbsp;" + sect.ElapsedTime + "</span> </td>" +
                                "<td><i class='fa fa-plane  mr-5'></i> " + sect.Arrival.AirportCode + " " + sect.Arrival.Time + "</h3>" +
                                  "<h5 class='bold dtabold'>" + DateTimeOffset.Parse(sect.Arrival.Date).ToString("ddd, dd MMM yy") + "</h5>" +
                                  "<h5>" + sect.Arrival.AirportName + ", " + sect.Arrival.AirportCountryCode + "</h5>";
                        if (!string.IsNullOrEmpty(sect.Arrival.Terminal))
                        {
                            outboundSectors += "<span class='font11'>Terminal : " + sect.Arrival.Terminal + "</span>";
                        }
                        outboundSectors += "</td></tr></tbody></table>";
                    }
                    return outboundSectors;
                }

                else
                { return ""; }
            }
            catch { return ""; }

        }
        private void ItineraryPricing_Summary(Itinerary itin)
        {
            double perAdt = itin.AdultInfo.AdtBFare + itin.AdultInfo.AdTax + itin.AdultInfo.MarkUp + itin.AdultInfo.Commission + itin.AdultInfo.Safi;
            double perChd = itin.ChildInfo.ChdBFare + itin.ChildInfo.CHTax + itin.ChildInfo.MarkUp + itin.ChildInfo.Commission + itin.ChildInfo.Safi;
            double perInf = itin.InfantInfo.InfBFare + itin.InfantInfo.InTax + itin.InfantInfo.MarkUp + itin.InfantInfo.Commission + itin.InfantInfo.Safi;

            paxSearchResult.ItineraryPricingDetails = @"<table style='width:100%'><tbody><tr>" +

                    "<td colspan='2'>" +
                    "<p style='text-align: center;border-bottom: 1px dashed #ccc;'>FLIGHT PRICING DETAILS INCLUDED BOOKING FEE  </p> " +
                    "</td></tr>" +
                    "<tr><td style='text-align: left;border-bottom: 1px dashed #ccc;'>" +
                    " <span>Class</span>" +
                    "</td>" +
                    "<td style='text-align: right;border-bottom: 1px dashed #ccc;'>" +
                    "<span>" + itin.Sectors[0].CabinClass.Name + "</span>" +
                    "</td> " +
                    "</tr> " +

                    "<tr><td style='text-align: left;border-bottom: 1px dashed #ccc;'> " +
                    " <span>" + itin.AdultInfo.NoAdult + " Adult</span>  " +
                    "</td> " +

                    "<td style='text-align: right;border-bottom: 1px dashed #ccc;'> " +
                    "<span>" + itin.CurrencySymble + " " + Math.Round(perAdt * itin.AdultInfo.NoAdult, 2) + "</span>" +
                    "</td> " +
                    "</tr>   " +

                    "<tr><td style='text-align: left;border-bottom: 1px dashed #ccc;'>" +
                    "<span>" + itin.ChildInfo.NoChild + " Child</span>  " +
                    "</td>" +

                    "<td style='text-align: right;border-bottom: 1px dashed #ccc;'>" +
                    "<span>" + itin.CurrencySymble + " " + Math.Round(perChd * itin.ChildInfo.NoChild, 2) + "</span>  " +
                    "</td>   " +
                    "</tr> " +

                    "<tr><td style='text-align: left;border-bottom: 1px dashed #ccc;'>" +
                    "<span>" + itin.InfantInfo.NoInfant + " Infant</span> " +
                    "</td> " +

                    "<td style='text-align: right;border-bottom: 1px dashed #ccc;'>" +
                    "<span>" + itin.CurrencySymble + " " + Math.Round(perInf * itin.InfantInfo.NoInfant, 2) + "</span>   " +
                    "</td> " +
                    "</tr> " +


                    "<tr><td style='text-align: left;'>" +
                    "<span style='font-size: 17px;text-transform: capitalize; letter-spacing: 0.03em;font-weight: 600; '>Total Price </span>" +
                    "<small style='font-size: 10px;color: #838383;'>(Incl. Tax & Booking Fee)</small>   " +
                    "</td> " +

                    "<td style='text-align: right;'>" +
                    "<p style='color: #24d2f5;font-size: 1.833em;text-transform: capitalize;letter-spacing: 0.03em; font-weight: 600; text-align: right; '>" + itin.CurrencySymble + "" + ((perAdt * itin.AdultInfo.NoAdult) + (perChd * itin.ChildInfo.NoChild) + (perInf * itin.InfantInfo.NoInfant)) + "</p> " +
                    "</td>" +
                    "</tr>" +
                    "</tbody></table>";

        }
        public void BindBudget()
        {
            GetSetDatabase objgetset = new GetSetDatabase();
            string result = objgetset.CheckBudget(
                "", "", "", "0.00", "", "0.00", "Select"
            );

            if (!string.IsNullOrEmpty(result))
            {
                DataTable dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(result);

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (!dt.Columns.Contains("ShowMessage"))
                    {
                        dt.Columns.Add("ShowMessage", typeof(string));
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        decimal leftBudget = Convert.ToDecimal(row["LeftBudget"]);

                        if (leftBudget <= 0)
                        {
                            string campaignName = Convert.ToString(row["Campaign"]);
                            objgetset.CheckBudget(
                                "", campaignName, "", "0.00", "", "0.00", "Stop"
                            );

                            row["ShowMessage"] = "Campaign stopped due to zero budget. Please add more budget.";
                        }
                        else
                        {
                            row["ShowMessage"] = "";
                        }
                    }

                    //rptrBudget.DataSource = dt;
                    //rptrBudget.DataBind();
                }
                else
                {
                    //rptrBudget.DataSource = null;
                    //rptrBudget.DataBind();
                }
            }
        }
        [HttpPost]
        //[ValidateAntiForgeryToken()]
        public ActionResult SavePaxDetailsIn(string PaxType, string TITTLEDETAIL, string GENDERDETAIL, string FIRSTNAME, string LASTNAME, string DDLDAY,
     string DDLMONTH, string DDLYEAR, string ContactNumber, string Email, string MobileNumber, string hdnResultId)
        {
            string[] Pax = PaxType.Split(',');
            string[] Tittle = TITTLEDETAIL.Split(',');
            string[] Gender = GENDERDETAIL.Split(',');
            string[] First = FIRSTNAME.Split(',');
            string[] Last = LASTNAME.Split(',');
            string[] Day = DDLDAY.Split(',');
            string[] Month = DDLMONTH.Split(',');
            string[] Year = DDLYEAR.Split(',');

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            passengerSearchDetails paxSearchResult = new passengerSearchDetails();
            paxSearchResult = SearchAsynch.GetPaxDetails(hdnResultId);

            SearchDetails = paxSearchResult.SearchDetails;
            //paxSearchResultnew = (passengerSearchDetails)Session["SearchDetails"];
            PassengerDetails paxcarddetails = new PassengerDetails();
            string txtEmail = Email;
            var status = "";
            var hidGUID = hdnResultId;
            hddnvalueresult = hdnResultId;

            if (SearchDetails == null)
            {
                try
                {
                    string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + hidGUID + ".txt");

                    if (System.IO.File.Exists(fileUrl))
                    {
                        string result = System.IO.File.ReadAllText(fileUrl);
                        System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                        jsSerializer.MaxJsonLength = Int32.MaxValue;
                        paxSearchResult = jsSerializer.Deserialize<passengerSearchDetails>(result);
                        paxSearchResult.SearchDetails = SearchDetails;
                        SearchDetails = SearchDetails.SetCurrentSession(hidGUID, paxSearchResult.SearchDetails);

                        if (SearchDetails.Itinerary.Sectors.Count == 0)
                        {
                            var referrer = Request.UrlReferrer;
                            string id = null, sup = null;
                            int inx = 0;

                            if (referrer != null)
                            {
                                var query = System.Web.HttpUtility.ParseQueryString(referrer.Query);

                                id = query["id"];
                                sup = query["sup"];
                                int.TryParse(query["inx"], out inx);
                            }
                            Itineraries items = jsSerializer.Deserialize<Itineraries>(System.IO.File.ReadAllText(Server.MapPath("~/App_Data/Result/" + (hidGUID) + ".txt")));

                            SearchDetails.Itinerary = (from Itinerary i in items.Items
                                                       where i.IndexNumber == inx && i.Provider == sup
                                                       select i).ToList()[0];
                        }
                    }
                }
                catch (Exception nx)
                {
                    status = "Not saved";
                    string filerrPath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentError/" + hidGUID + ".txt");
                    ReadWriteFile.SaveFile(filerrPath, Convert.ToString(nx));
                }
            }

            paxSearchResult.SearchDetails = SearchDetails;

            paxSearchResult.SearchDetails.EmailID = Email;
            paxSearchResult.SearchDetails.PhoneNo = ContactNumber;
            paxSearchResult.SearchDetails.MobileNo = MobileNumber;

            try
            {
                var pax = SearchDetails.Passenger;

                for (int i = 0; i < Tittle.Length; i++)
                {
                    pax[i].Title = Tittle[i];
                    pax[i].FirstName = First[i];
                    pax[i].LastName = Last[i];
                    pax[i].Gender = Gender[i];
                    string dateString = Month[i] + "-" + Day[i] + "-" + Year[i];
                    string dateformat = "MM-dd-yyyy";
                    pax[i].DOB = DateTime.ParseExact(dateString, dateformat, CultureInfo.InvariantCulture);
                }

                GetSetDatabase _SaveInDB = new GetSetDatabase();
                if (_SaveInDB.SaveBookingInDB(hidGUID, Convert.ToBoolean("false"), paxSearchResult.SearchDetails))
                {
                    FlightsBL flights = new FlightsBL();
                    bool mailsent2 = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1, "Booking Alert", flights.BookingDetailsAsync(hidGUID, paxSearchResult.SearchDetails), "", "");

                    string txtSearchDetails = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(paxSearchResult.SearchDetails);
                    string Pth = Server.MapPath(@"~/App_Data/SearchDetailsSession\" + hidGUID + ".txt");
                    System.IO.File.WriteAllText(Pth, txtSearchDetails);

                    string sdetails = JsonConvert.SerializeObject(paxSearchResult.SearchDetails);
                    string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + hidGUID.ToString() + ".txt");
                    ReadWriteFile.SaveFile(filePath, sdetails);
                    
                    status = "Success";
                }
                else
                {
                    status = "Not saved";
                }
            }
            catch (Exception ex)
            {
                status = ex.ToString();
            }

            return Json(status, JsonRequestBehavior.AllowGet);
        }





    }
}