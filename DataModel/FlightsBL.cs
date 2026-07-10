using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Linq;
using Formatting = Newtonsoft.Json.Formatting;

namespace DataModel
{ 
    
    public class FlightsBL
    {
        public double TotalPriceADT { get; set; }
        public double TotalPriceCHD { get; set; }
        public double TotalPriceINF { get; set; }
        public double GrandTotal { get; set; }


        public void LowFareSearch(string Origin, string Destination, string DepartDate, string ReturnDate,
          Trip_Type TripType, string CabinClassCode, int Adults, int Children, int Infants, bool DirectFlight,
          int CalenderSearchDays, string PreferedAirelines, string CompanyID, string CredentialID, string CredentialPwd,
          string CredentialType, string Guid, string RedirectId, object state)
        {

            SearchDetails _SearchDetails = SearchDetails.SetCurrent(Guid, state);
            _SearchDetails.setSearchDetails(ref Origin, ref Destination, ref DepartDate, ref ReturnDate, TripType,
                ref CabinClassCode, ref PreferedAirelines, ref Adults, ref Children, ref Infants, ref CalenderSearchDays,
                ref DirectFlight, ref CompanyID, ref CredentialID, ref CredentialPwd, ref CredentialType, ref RedirectId);
            SearchDetails _SearchDetails1 = SearchDetails.SetCurrent(Guid, _SearchDetails);

        }
        public void CallLowFareSearch(SearchDetails _SearchDetails, string path, string SearchGUID)
        {
            Itineraries Iten = ParseLowFareResult(CallFlightService(Get_Search_SOAP_Request(_SearchDetails.flightFareSearchRQ), "GetLowFares"));
            string sResponse = JsonConvert.SerializeObject(Iten);
            string json = JsonConvert.SerializeObject(Iten.Items[0].MarkupInfo, Formatting.Indented);
            ReadWriteFile.SaveFile(path, sResponse);

            string sdetails = JsonConvert.SerializeObject(_SearchDetails);
            //string sdetails = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(_SearchDetails);

            string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + SearchGUID.ToString() + ".txt");
            ReadWriteFile.SaveFile(filePath, sdetails);

        }
        public string BookingDetailsAsync(string Guid, SearchDetails SearchDetails)
        {
            GetSetDatabase GetSetDatabase = new GetSetDatabase();
            string Title = string.Empty;
            string Address = SearchDetails.Address1;

            // Title logic
            Title = !string.IsNullOrWhiteSpace(Address) ? "BOOKING ACKNOWLEDGEMENT" : "BOOKING LEAD";

            // Generate Booking ID
            var BookingID = SearchDetails.BookingID;
            if (string.IsNullOrEmpty(SearchDetails.BookingID))
            {
                BookingID = GetSetDatabase.GenerateIDs("GFS");
            }

            // Split Sectors
            List<Itinerary_Sector> SectorDept = new List<Itinerary_Sector>();
            List<Itinerary_Sector> SectorRet = new List<Itinerary_Sector>();

            for (int j = 0; j < SearchDetails.Itinerary.Sectors.Count; j++)
            {
                if (SearchDetails.Itinerary.Sectors[j].IsReturn)
                    SectorRet.Add(SearchDetails.Itinerary.Sectors[j]);
                else
                    SectorDept.Add(SearchDetails.Itinerary.Sectors[j]);
            }

            // Payment Calculations
            double perAdt = (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.MarkUp)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Commission)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Safi));

            double perChd = (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.ChdBFare)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.CHTax)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.MarkUp)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Commission)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Safi));

            double perInf = (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InfBFare)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InTax)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.MarkUp)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Commission)) +
                            (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Safi));

            // Get form values
            string Refund = HttpContext.Current.Request.Form["RefundAmount"];
            string Baggage = HttpContext.Current.Request.Form["hfBaggage"];
            string AddOnAmount = HttpContext.Current.Request.Cookies["AddOnAmount" + SearchDetails.DocketID]?.Value;
            string Type = HttpContext.Current.Request.Cookies["Type" + SearchDetails.DocketID]?.Value;

            decimal refundValue = 0;
            decimal baggageValue = 0;
            decimal.TryParse(Refund, out refundValue);
            decimal.TryParse(Baggage, out baggageValue);

            // Calculate totals
            double perAdtTotal = SearchDetails.Itinerary.AdultInfo.NoAdult * perAdt;
            double perChdTotal = SearchDetails.Itinerary.ChildInfo.NoChild * perChd;
            double perInfTotal = SearchDetails.Itinerary.InfantInfo.NoInfant * perInf;
            double Total = perAdtTotal + perChdTotal + perInfTotal;

            if (refundValue > 0) Total += Convert.ToDouble(refundValue);
            if (baggageValue > 0) Total += Convert.ToDouble(baggageValue);

            decimal AddOnAmountValue = 0;
            if (!string.IsNullOrEmpty(AddOnAmount) && decimal.TryParse(AddOnAmount, out AddOnAmountValue) && AddOnAmountValue > 0)
            {
                Total += Convert.ToDouble(AddOnAmountValue);
            }

            string ExchangeCurrency = "$";
            int totalPassengers = SearchDetails.Itinerary.AdultInfo.NoAdult +
                                  SearchDetails.Itinerary.ChildInfo.NoChild +
                                  SearchDetails.Itinerary.InfantInfo.NoInfant;

            string PassengerCount = $"{SearchDetails.Itinerary.AdultInfo.NoAdult} Adult(s), {SearchDetails.Itinerary.ChildInfo.NoChild} Child(s), {SearchDetails.Itinerary.InfantInfo.NoInfant} Infant(s)";

            // Format dates - with safe null checks
            string departDate = "";
            string returnDate = "";

            if (SectorDept.Count > 0 && !string.IsNullOrEmpty(SectorDept[0].Departure.DateTimeStamp))
            {
                try { departDate = DateTimeOffset.Parse(SectorDept[0].Departure.DateTimeStamp).ToString("ddd dd MMM"); }
                catch { departDate = "Wed 14 Aug"; }
            }

            if (SectorRet.Count > 0 && !string.IsNullOrEmpty(SectorRet[0].Departure.DateTimeStamp))
            {
                try { returnDate = DateTimeOffset.Parse(SectorRet[0].Departure.DateTimeStamp).ToString("ddd dd MMM"); }
                catch { returnDate = "Thu 15 Aug"; }
            }

            // Build HTML
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(@"<section class=""flightreview flt-confirmation"">");
            sb.AppendLine(@"    <div class=""container"">");
            sb.AppendLine(@"        <div class=""row"">");
            sb.AppendLine(@"            <div class=""col-xl-10 col-lg-100 offset-xl-1"">");
            sb.AppendLine(@"                <div class=""_fltreview_top"">");
            sb.AppendLine(@"                    <div class=""_fltreview_heading"">Flight Booking Details</div>");
            sb.AppendLine(@"                    <a href=""javascript:;"" class=""btn backtoflight"">Back</a>");
            sb.AppendLine(@"                </div>");

            // Confirmation Text
            string originCity = "London";
            string destinationCity = "New York";

            if (SectorDept.Count > 0 && SectorDept[0].Departure != null)
            {
                originCity = SectorDept[0].Departure.AirportName ?? "London";
            }
            if (SectorDept.Count > 0 && SectorDept[SectorDept.Count - 1].Arrival != null)
            {
                destinationCity = SectorDept[SectorDept.Count - 1].Arrival.AirportName ?? "New York";
            }
            if (SectorRet.Count > 0 && SectorRet[SectorRet.Count - 1].Arrival != null)
            {
                destinationCity += "-" + SectorRet[SectorRet.Count - 1].Arrival.AirportName;
            }

            sb.AppendLine(@"                <div class=""flt_confirmationtxt"">");
            sb.AppendLine($@"                    <p>Your flight ticket for {originCity}-{destinationCity} is confirm. Your ticket is attached along with the email.</p>");
            sb.AppendLine($@"                    <p>Your Booking ID is <strong>{BookingID}</strong>. Please use it for any further communication with us.</p>");
            sb.AppendLine(@"                </div>");

            sb.AppendLine(@"                <div class=""_reviewDOM"">");

            // ================ OUTBOUND FLIGHTS ================
            if (SectorDept.Count > 0)
            {
                sb.AppendLine(@"                    <div class=""_flightreviewbox onward"">");
                sb.AppendLine(@"                        <div class=""_reviewheader"">");
                sb.AppendLine(@"                            <div class=""_left"">");
                sb.AppendLine(@"                                <div class=""icon"">");
                sb.AppendLine(@"                                    <svg xmlns=""http://www.w3.org/2000/svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"" width=""24"" height=""24"" viewBox=""0 0 24 24""><defs><path id=""a"" d=""M0 0h24v24H0V0z"" /></defs><clipPath id=""b""><use xlink:href=""#a"" overflow=""visible"" /></clipPath><path d=""M2.5 19h19v2h-19zm19.57-9.36c-.21-.8-1.04-1.28-1.84-1.06L14.92 10l-6.9-6.43-1.93.51 4.14 7.17-4.97 1.33-1.97-1.54-1.45.39 1.82 3.16.77 1.33 1.6-.43 5.31-1.42 4.35-1.16L21 11.49c.81-.23 1.28-1.05 1.07-1.85z"" clip-path=""url(#b)"" /><path clip-path=""url(#b)"" fill=""none"" d=""M0 0h24v24H0V0z"" /></svg>");
                sb.AppendLine(@"                                </div>");
                sb.AppendLine(@"                                <div class=""_fltStr"">");
                sb.AppendLine(@"                                    DEPART");
                sb.AppendLine($@"                                    <span class=""_flydate"">{departDate}</span>");
                sb.AppendLine(@"                                </div>");
                sb.AppendLine(@"                            </div>");
                sb.AppendLine(@"                            <div class=""_right"">");
                sb.AppendLine(@"                                <div class=""_rules_time"">Total Time: 7h 10m | Non-Refundable</div>");
                sb.AppendLine(@"                                <a href=""javascript:;"" onclick=""showfarerules();"">");
                sb.AppendLine(@"                                    Fare Rules");
                sb.AppendLine(@"                                    <svg version=""1.1"" id=""Layer_1"" xmlns:x=""&ns_extend;"" xmlns:i=""&ns_ai;"" xmlns:graph=""&ns_graphs;"" xmlns=""http://www.w3.org/2000/svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"" x=""0px"" y=""0px"" width=""24px"" height=""24px"" viewBox=""0 0 24 24"" enable-background=""new 0 0 24 24"" xml:space=""preserve""><path fill=""none"" d=""M0,0h24v24H0V0z"" /><path fill=""#FFFFFF"" stroke=""#000000"" stroke-miterlimit=""10"" d=""M12,2C6.48,2,2,6.48,2,12c0,5.52,4.48,10,10,10 c5.52,0,10-4.48,10-10C22,6.48,17.52,2,12,2z"" /><path d=""M13,17h-2v-6h2V17z M13,9h-2V7h2V9z"" /></svg>");
                sb.AppendLine(@"                                </a>");
                sb.AppendLine(@"                            </div>");
                sb.AppendLine(@"                        </div>");

                // Loop through each outbound sector
                for (int j = 0; j < SectorDept.Count; j++)
                {
                    var sector = SectorDept[j];

                    // Safe date parsing
                    string departureTime = "08:30";
                    string departureDateFull = "Wed, 14 Aug 2019";
                    string arrivalTime = "20:40";
                    string arrivalDateFull = "Thu, 15 Aug 2019";

                    if (!string.IsNullOrEmpty(sector.Departure.DateTimeStamp))
                    {
                        try
                        {
                            departureTime = DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("HH:mm");
                            departureDateFull = DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy");
                        }
                        catch { }
                    }

                    if (!string.IsNullOrEmpty(sector.Arrival.DateTimeStamp))
                    {
                        try
                        {
                            arrivalTime = DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("HH:mm");
                            arrivalDateFull = DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("ddd, dd MMM yyyy");
                        }
                        catch { }
                    }

                    string airlineName = sector.AirlineName ?? "American";
                    string flightNumber = sector.FltNum ?? "937";
                    string airlineCode = !string.IsNullOrEmpty(airlineName) ? airlineName.Substring(0, Math.Min(2, airlineName.Length)).ToUpper() : "AA";

                    // Static for now - will be dynamic later
                    string aircraftType = "Boeing 767-400";
                    string departureAirport = sector.Departure.AirportName ?? "John F. Kennedy Int";
                    string departureCode = sector.Departure.AirportCode ?? "JFK";
                    string departureTerminal = "T3";
                    string arrivalAirport = sector.Arrival.AirportName ?? "Heathrow";
                    string arrivalCode = sector.Arrival.AirportCode ?? "LHR";
                    string arrivalTerminal = "T-2";
                    string countryCode = "US";

                    // Baggage info
                    string checkinBaggage = "1 PIECE / person";
                    string cabinBaggage = "7 KG / person";

                    sb.AppendLine(@"                        <div class=""_reviewLeg"">");
                    sb.AppendLine(@"                            <div class=""_reviewAirDT"">");
                    sb.AppendLine($@"                               <img style='border-radius:5px;border:2px solid #DDD;padding:2px;' src='" + WebsiteStaticData.WebsiteUrl + "/AirlinesLogo/" + SearchDetails._iten.Sectors[0].AirV + ".png' height='35' alt='Logo' />");
                    sb.AppendLine($@"                                <span class=""_airlineName"">{airlineName}</span>");
                    sb.AppendLine($@"                                <span class=""_airline_no"">{airlineCode} - {flightNumber}</span>");
                    sb.AppendLine($@"                                <span class=""_airline_plane"">{aircraftType}</span>");
                    sb.AppendLine(@"                            </div>");
                    sb.AppendLine(@"                            <div class=""_review_fltDT"">");
                    sb.AppendLine(@"                                <div class=""_review_timingDt"">");
                    sb.AppendLine(@"                                    <div class=""_review_flyhourDT _depart"">");
                    sb.AppendLine($@"                                        <div class=""_review_flyCity"">{departureAirport}, {countryCode}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyHour"">{departureTime}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyDate"">{departureDateFull}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyAirport"">{departureAirport}, {departureTerminal}</div>");
                    sb.AppendLine(@"                                    </div>");
                    sb.AppendLine(@"                                    <div class=""_review_flytime_dt"">");
                    sb.AppendLine(@"                                        <span class=""_review_total_flytime"">07h30m</span>");
                    sb.AppendLine(@"                                        <span class=""_divider""></span>");
                    sb.AppendLine(@"                                        <svg xmlns=""http://www.w3.org/2000/svg"" width=""24"" height=""24"" viewBox=""0 0 24 24""><path d=""M21 16v-2l-8-5V3.5c0-.83-.67-1.5-1.5-1.5S10 2.67 10 3.5V9l-8 5v2l8-2.5V19l-2 1.5V22l3.5-1 3.5 1v-1.5L13 19v-5.5l8 2.5z"" /><path d=""M0 0h24v24H0z"" fill=""none"" /></svg>");
                    sb.AppendLine(@"                                    </div>");
                    sb.AppendLine(@"                                    <div class=""_review_flyhourDT _arrival"">");
                    sb.AppendLine($@"                                        <div class=""_review_flyCity"">{arrivalAirport}, GB</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyHour"">{arrivalTime}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyDate"">{arrivalDateFull}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyAirport"">{arrivalAirport}, {arrivalTerminal}</div>");
                    sb.AppendLine(@"                                    </div>");
                    sb.AppendLine(@"                                </div>");
                    sb.AppendLine(@"                                <div class=""_review_baggageDt"">");
                    sb.AppendLine(@"                                    <div class=""_rvbagTitle"">Baggage information</div>");
                    sb.AppendLine($@"                                    <div class=""_rvbagType"">Check-in: {checkinBaggage}</div>");
                    sb.AppendLine($@"                                    <div class=""_rvbagType"">Cabin: {cabinBaggage}</div>");
                
                    sb.AppendLine(@"                                </div>");
                    sb.AppendLine(@"                            </div>");
                    sb.AppendLine(@"                        </div>");

                    // Show layover info if not last sector
                    if (j < SectorDept.Count - 1)
                    {
                        sb.AppendLine(@"                        <div class=""_reviewLayoverAt"">");
                        sb.AppendLine(@"                            <div class=""_reviewLayoverbox"">");
                        sb.AppendLine($@"                                <strong>Change of Planes</strong> | <strong>4h 5m</strong> layover in <strong>{arrivalAirport}, GB</strong>");
                        sb.AppendLine(@"                            </div>");
                        sb.AppendLine(@"                        </div>");
                    }
                }

                sb.AppendLine(@"                    </div>");
            }

            // ================ RETURN FLIGHTS ================
            if (SectorRet.Count > 0)
            {
                sb.AppendLine(@"                    <div class=""_flightreviewbox return"">");
                sb.AppendLine(@"                        <div class=""_reviewheader"">");
                sb.AppendLine(@"                            <div class=""_left"">");
                sb.AppendLine(@"                                <div class=""icon"">");
                sb.AppendLine(@"                                    <svg xmlns=""http://www.w3.org/2000/svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"" width=""24"" height=""24"" viewBox=""0 0 24 24""><defs><path id=""a"" d=""M0 0h24v24H0V0z"" /></defs><defs><path id=""c"" d=""M0 0h24v24H0V0z"" /></defs><clipPath id=""b""><use xlink:href=""#a"" overflow=""visible"" /></clipPath><clipPath id=""d"" clip-path=""url(#b)""><use xlink:href=""#c"" overflow=""visible"" /></clipPath><path d=""M2.5 19h19v2h-19zm7.18-5.73l4.35 1.16 5.31 1.42c.8.21 1.62-.26 1.84-1.06.21-.8-.26-1.62-1.06-1.84l-5.31-1.42-2.76-9.02L10.12 2v8.28L5.15 8.95l-.93-2.32-1.45-.39v5.17l1.6.43 5.31 1.43z"" clip-path=""url(#d)"" /></svg>");
                sb.AppendLine(@"                                </div>");
                sb.AppendLine(@"                                <div class=""_fltStr"">");
                sb.AppendLine(@"                                    RETURN");
                sb.AppendLine($@"                                    <span class=""_flydate"">{returnDate}</span>");
                sb.AppendLine(@"                                </div>");
                sb.AppendLine(@"                            </div>");
                sb.AppendLine(@"                            <div class=""_right"">");
                sb.AppendLine(@"                                <div class=""_rules_time"">Total Time: 7h 10m | Non-Refundable</div>");
                sb.AppendLine(@"                                <a href=""javascript:;"" onclick=""showfarerules();"">");
                sb.AppendLine(@"                                    Fare Rules");
                sb.AppendLine(@"                                    <svg version=""1.1"" id=""Layer_1"" xmlns:x=""&ns_extend;"" xmlns:i=""&ns_ai;"" xmlns:graph=""&ns_graphs;"" xmlns=""http://www.w3.org/2000/svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"" x=""0px"" y=""0px"" width=""24px"" height=""24px"" viewBox=""0 0 24 24"" enable-background=""new 0 0 24 24"" xml:space=""preserve""><path fill=""none"" d=""M0,0h24v24H0V0z"" /><path fill=""#FFFFFF"" stroke=""#000000"" stroke-miterlimit=""10"" d=""M12,2C6.48,2,2,6.48,2,12c0,5.52,4.48,10,10,10 c5.52,0,10-4.48,10-10C22,6.48,17.52,2,12,2z"" /><path d=""M13,17h-2v-6h2V17z M13,9h-2V7h2V9z"" /></svg>");
                sb.AppendLine(@"                                </a>");
                sb.AppendLine(@"                            </div>");
                sb.AppendLine(@"                        </div>");

                // Loop through each return sector
                for (int j = 0; j < SectorRet.Count; j++)
                {
                    var sector = SectorRet[j];

                    // Safe date parsing
                    string departureTime = "20:40";
                    string departureDateFull = "Thu, 15 Aug 2019";
                    string arrivalTime = "08:30";
                    string arrivalDateFull = "Wed, 14 Aug 2019";

                    if (!string.IsNullOrEmpty(sector.Departure.DateTimeStamp))
                    {
                        try
                        {
                            departureTime = DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("HH:mm");
                            departureDateFull = DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy");
                        }
                        catch { }
                    }

                    if (!string.IsNullOrEmpty(sector.Arrival.DateTimeStamp))
                    {
                        try
                        {
                            arrivalTime = DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("HH:mm");
                            arrivalDateFull = DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("ddd, dd MMM yyyy");
                        }
                        catch { }
                    }

                    string airlineName = sector.AirlineName ?? "Virgin Atlantic";
                    string flightNumber = sector.FltNum ?? "937";
                    string airlineCode = !string.IsNullOrEmpty(airlineName) ? airlineName.Substring(0, Math.Min(2, airlineName.Length)).ToUpper() : "VS";

                    // Static for now - will be dynamic later
                    string aircraftType = "Boeing 767-400";
                    string departureAirport = sector.Departure.AirportName ?? "Heathrow";
                    string departureCode = sector.Departure.AirportCode ?? "LHR";
                    string departureTerminal = "T-2";
                    string arrivalAirport = sector.Arrival.AirportName ?? "John F. Kennedy Int";
                    string arrivalCode = sector.Arrival.AirportCode ?? "JFK";
                    string arrivalTerminal = "T3";
                    string countryCode = "GB";

                    // Baggage info
                    string checkinBaggage = "1 PIECE / person";
                    string cabinBaggage = "7 KG / person";

                    sb.AppendLine(@"                        <div class=""_reviewLeg"">");
                    sb.AppendLine(@"                            <div class=""_reviewAirDT"">");
                    sb.AppendLine($@"                               <img style='border-radius:5px;border:2px solid #DDD;padding:2px;' src='" + WebsiteStaticData.WebsiteUrl + "/AirlinesLogo/" + SearchDetails._iten.Sectors[0].AirV + ".png' height='35' alt='Logo' />");
                    sb.AppendLine($@"                                <span class=""_airlineName"">{airlineName}</span>");
                    sb.AppendLine($@"                                <span class=""_airline_no"">{airlineCode} - {flightNumber}</span>");
                    sb.AppendLine($@"                                <span class=""_airline_plane"">{aircraftType}</span>");
                    sb.AppendLine(@"                            </div>");
                    sb.AppendLine(@"                            <div class=""_review_fltDT"">");
                    sb.AppendLine(@"                                <div class=""_review_timingDt"">");
                    sb.AppendLine(@"                                    <div class=""_review_flyhourDT _depart"">");
                    sb.AppendLine($@"                                        <div class=""_review_flyCity"">{departureAirport}, {countryCode}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyHour"">{departureTime}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyDate"">{departureDateFull}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyAirport"">{departureAirport}, {departureTerminal}</div>");
                    sb.AppendLine(@"                                    </div>");
                    sb.AppendLine(@"                                    <div class=""_review_flytime_dt"">");
                    sb.AppendLine(@"                                        <span class=""_review_total_flytime"">07h30m</span>");
                    sb.AppendLine(@"                                        <span class=""_divider""></span>");
                    sb.AppendLine(@"                                        <svg xmlns=""http://www.w3.org/2000/svg"" width=""24"" height=""24"" viewBox=""0 0 24 24""><path d=""M21 16v-2l-8-5V3.5c0-.83-.67-1.5-1.5-1.5S10 2.67 10 3.5V9l-8 5v2l8-2.5V19l-2 1.5V22l3.5-1 3.5 1v-1.5L13 19v-5.5l8 2.5z"" /><path d=""M0 0h24v24H0z"" fill=""none"" /></svg>");
                    sb.AppendLine(@"                                    </div>");
                    sb.AppendLine(@"                                    <div class=""_review_flyhourDT _arrival"">");
                    sb.AppendLine($@"                                        <div class=""_review_flyCity"">{arrivalAirport}, US</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyHour"">{arrivalTime}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyDate"">{arrivalDateFull}</div>");
                    sb.AppendLine($@"                                        <div class=""_review_flyAirport"">{arrivalAirport}, {arrivalTerminal}</div>");
                    sb.AppendLine(@"                                    </div>");
                    sb.AppendLine(@"                                </div>");
                    sb.AppendLine(@"                                <div class=""_review_baggageDt"">");
                    sb.AppendLine(@"                                    <div class=""_rvbagTitle"">Baggage information</div>");
                    sb.AppendLine($@"                                    <div class=""_rvbagType"">Check-in: {checkinBaggage}</div>");
                    sb.AppendLine($@"                                    <div class=""_rvbagType"">Cabin: {cabinBaggage}</div>");
                 
                    sb.AppendLine(@"                                </div>");
                    sb.AppendLine(@"                            </div>");
                    sb.AppendLine(@"                        </div>");

                    // Show layover info if not last sector
                    if (j < SectorRet.Count - 1)
                    {
                        sb.AppendLine(@"                        <div class=""_reviewLayoverAt"">");
                        sb.AppendLine(@"                            <div class=""_reviewLayoverbox"">");
                        sb.AppendLine($@"                                <strong>Change of Planes</strong> | <strong>4h 5m</strong> layover in <strong>{arrivalAirport}, US</strong>");
                        sb.AppendLine(@"                            </div>");
                        sb.AppendLine(@"                        </div>");
                    }
                }

                sb.AppendLine(@"                    </div>");
            }

            sb.AppendLine(@"                </div>");

            // ================ PASSENGER DETAILS ================
            sb.AppendLine(@"                <div class=""_fltreview_heading mtb20"">Traveller(s) Details</div>");
            sb.AppendLine(@"                <div class=""_reviewDOM"">");
            sb.AppendLine(@"                    <div class=""_fltCheckoutbox"">");
            sb.AppendLine($@"                        <div class=""fltchkheading"">Passengers: <span>{PassengerCount}</span></div>");
            sb.AppendLine(@"                        <div class=""table-responsive"">");
            sb.AppendLine(@"                            <table class=""bookingPaxTable table"">");
            sb.AppendLine(@"                                <tr><td>Passenger</td><td>Airline</td><td>Status</td><td>Sector</td><td>AirLine PNR</td><td>Ticket Number</td></tr>");

            // Passenger rows
            for (int i = 0; i < SearchDetails.Passenger.Count; i++)
            {
                var passenger = SearchDetails.Passenger[i];
                string passengerName = $"{passenger.Title}. {passenger.FirstName} {passenger.LastName}";

                // Static for now - will be dynamic later
                string airlineName = SectorDept.Count > 0 ? (SectorDept[0].AirlineName ?? "Virgin Atlantic") : "Virgin Atlantic";
                string sector = SectorDept.Count > 0 ? $"{SectorDept[0].Departure.AirportCode}-{SectorDept[SectorDept.Count - 1].Arrival.AirportCode}" : "JFK-LON";

                // Ticket number will be BookingID + passenger index
                string ticketNum = $"{BookingID}/1/{i + 1}";
                string pnr = "CJZMXD"; // Static for now

                sb.AppendLine($@"                                <tr><td>{passengerName}</td><td>{airlineName}</td><td>Confirm</td><td>{sector}</td><td>{pnr}</td><td>{ticketNum}</td></tr>");
            }

            sb.AppendLine(@"                            </table>");
            sb.AppendLine(@"                        </div>");

            // ================ FARE SUMMARY ================
            sb.AppendLine(@"                        <div class=""_fltconffaredt"">");
            sb.AppendLine(@"                            <div class=""sidebar_faresummary"">");
            sb.AppendLine(@"                                <div class=""_fltreview_heading"">Fare Summary</div>");
            sb.AppendLine(@"                                <div>");
            sb.AppendLine(@"                                    <div class=""_fareBox"">");
            sb.AppendLine(@"                                        <ul class=""list cmnone"">");

            // Base Fare
            double baseFareTotal = perAdtTotal + perChdTotal + perInfTotal;

            sb.AppendLine(@"                                            <li>");
            sb.AppendLine(@"                                                <div class=""_row"">");
            sb.AppendLine(@"                                                    <span class=""_left cursor-pointer under-link"" data-toggle=""collapse"" data-target=""#ShowBaseFareDt"" aria-expanded=""true"" aria-controls=""ShowBaseFareDt"">");
            sb.AppendLine(@"                                                        <span class=""title"">Base Fare</span>");
            sb.AppendLine($@"                                                        <span class=""gray-light"">({totalPassengers} Travellers)</span>");
            sb.AppendLine(@"                                                        <svg xmlns=""http://www.w3.org/2000/svg"" width=""24"" height=""24"" viewBox=""0 0 24 24""><path d=""M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z"" /><path fill=""none"" d=""M0 0h24v24H0V0z"" /></svg>");
            sb.AppendLine(@"                                                    </span>");
            sb.AppendLine($@"                                                    <span class=""_right price"">{ExchangeCurrency}{baseFareTotal.ToString("F2")}</span>");
            sb.AppendLine(@"                                                </div>");
            sb.AppendLine(@"                                                <div class=""collapse show"" id=""ShowBaseFareDt"">");

            if (SearchDetails.Itinerary.AdultInfo.NoAdult > 0)
            {
                sb.AppendLine($@"                                                    <div class=""FareBrakup _row"">");
                sb.AppendLine($@"                                                        <span class=""title"">Adult x {SearchDetails.Itinerary.AdultInfo.NoAdult}</span>");
                sb.AppendLine($@"                                                        <span class=""_right price"">{ExchangeCurrency}{perAdtTotal.ToString("F2")}</span>");
                sb.AppendLine(@"                                                    </div>");
            }
            if (SearchDetails.Itinerary.ChildInfo.NoChild > 0)
            {
                sb.AppendLine($@"                                                    <div class=""FareBrakup _row"">");
                sb.AppendLine($@"                                                        <span class=""title"">Child x {SearchDetails.Itinerary.ChildInfo.NoChild}</span>");
                sb.AppendLine($@"                                                        <span class=""_right price"">{ExchangeCurrency}{perChdTotal.ToString("F2")}</span>");
                sb.AppendLine(@"                                                    </div>");
            }
            if (SearchDetails.Itinerary.InfantInfo.NoInfant > 0)
            {
                sb.AppendLine($@"                                                    <div class=""FareBrakup _row"">");
                sb.AppendLine($@"                                                        <span class=""title"">Infant x {SearchDetails.Itinerary.InfantInfo.NoInfant}</span>");
                sb.AppendLine($@"                                                        <span class=""_right price"">{ExchangeCurrency}{perInfTotal.ToString("F2")}</span>");
                sb.AppendLine(@"                                                    </div>");
            }

            sb.AppendLine(@"                                                </div>");
            sb.AppendLine(@"                                            </li>");

            // Fee & Surcharges
            double feeTotal = (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax) * SearchDetails.Itinerary.AdultInfo.NoAdult) +
                              (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.CHTax) * SearchDetails.Itinerary.ChildInfo.NoChild) +
                              (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InTax) * SearchDetails.Itinerary.InfantInfo.NoInfant);

            double fuelSurcharge = feeTotal * 0.6;
            double serviceFee = feeTotal * 0.4;

            //sb.AppendLine(@"                                            <li>");
            //sb.AppendLine(@"                                                <div class=""_row"">");
            //sb.AppendLine(@"                                                    <span class=""_left cursor-pointer under-link"" data-toggle=""collapse"" data-target=""#ShowFeeBreakupDt"" aria-expanded=""false"" aria-controls=""ShowFeeBreakupDt"">");
            //sb.AppendLine(@"                                                        <span class=""title"">Fee & Surcharges</span>");
            //sb.AppendLine(@"                                                        <svg xmlns=""http://www.w3.org/2000/svg"" width=""24"" height=""24"" viewBox=""0 0 24 24""><path d=""M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z"" /><path fill=""none"" d=""M0 0h24v24H0V0z"" /></svg>");
            //sb.AppendLine(@"                                                    </span>");
            //sb.AppendLine($@"                                                    <span class=""_right price"">{ExchangeCurrency}{feeTotal.ToString("F2")}</span>");
            //sb.AppendLine(@"                                                </div>");
            //sb.AppendLine(@"                                                <div class=""collapse show"" id=""ShowFeeBreakupDt"">");
            //sb.AppendLine(@"                                                    <div class=""FareBrakup _row"">");
            //sb.AppendLine($@"                                                        <span class=""title"">Airline Fuel Surcharges</span>");
            //sb.AppendLine($@"                                                        <span class=""_right price"">{ExchangeCurrency}{fuelSurcharge.ToString("F2")}</span>");
            //sb.AppendLine(@"                                                    </div>");
            //sb.AppendLine(@"                                                    <div class=""FareBrakup _row"">");
            //sb.AppendLine($@"                                                        <span class=""title"">Passenger Service Fee</span>");
            //sb.AppendLine($@"                                                        <span class=""_right price"">{ExchangeCurrency}{serviceFee.ToString("F2")}</span>");
            //sb.AppendLine(@"                                                    </div>");
            //sb.AppendLine(@"                                                </div>");
            //sb.AppendLine(@"                                            </li>");

            // Refund if any
            if (refundValue > 0)
            {
                sb.AppendLine(@"                                            <li>");
                sb.AppendLine(@"                                                <div class=""_row"">");
                sb.AppendLine(@"                                                    <span class=""_left"">");
                sb.AppendLine(@"                                                        <span class=""title"">Refund Charges</span>");
                sb.AppendLine(@"                                                    </span>");
                sb.AppendLine($@"                                                    <span class=""_right price"">{ExchangeCurrency}{refundValue.ToString("F2")}</span>");
                sb.AppendLine(@"                                                </div>");
                sb.AppendLine(@"                                            </li>");
            }

            // Baggage if any
            if (baggageValue > 0)
            {
                sb.AppendLine(@"                                            <li>");
                sb.AppendLine(@"                                                <div class=""_row"">");
                sb.AppendLine(@"                                                    <span class=""_left"">");
                sb.AppendLine(@"                                                        <span class=""title"">Baggage Charges</span>");
                sb.AppendLine(@"                                                    </span>");
                sb.AppendLine($@"                                                    <span class=""_right price"">{ExchangeCurrency}{baggageValue.ToString("F2")}</span>");
                sb.AppendLine(@"                                                </div>");
                sb.AppendLine(@"                                            </li>");
            }

            // AddOn if any
            if (AddOnAmountValue > 0)
            {
                string addOnType = !string.IsNullOrEmpty(Type) ? Type : "AddOn";
                string cabinClass = SectorDept.Count > 0 ? (SectorDept[0].CabinClass?.Name ?? "Economy") : "Economy";

                sb.AppendLine(@"                                            <li>");
                sb.AppendLine(@"                                                <div class=""_row"">");
                sb.AppendLine($@"                                                    <span class=""_left"">");
                sb.AppendLine($@"                                                        <span class=""title"">{cabinClass} {addOnType}</span>");
                sb.AppendLine(@"                                                    </span>");
                sb.AppendLine($@"                                                    <span class=""_right price"">{ExchangeCurrency}{AddOnAmountValue.ToString("F2")}</span>");
                sb.AppendLine(@"                                                </div>");
                sb.AppendLine(@"                                            </li>");
            }

            // Total
            sb.AppendLine(@"                                            <li class=""youpay"">");
            sb.AppendLine(@"                                                <div class=""_row"">");
            sb.AppendLine(@"                                                    <span class=""title_bold"">Total Amount:</span>");
            sb.AppendLine($@"                                                    <span class=""TotalPayable"">{ExchangeCurrency}{Total.ToString("F2")}</span>");
            sb.AppendLine(@"                                                </div>");
            sb.AppendLine(@"                                            </li>");

            sb.AppendLine(@"                                        </ul>");
            sb.AppendLine(@"                                    </div>");
            sb.AppendLine(@"                                </div>");
            sb.AppendLine(@"                            </div>");
            sb.AppendLine(@"                        </div>");

            // ================ TERMS & CONDITIONS ================
            sb.AppendLine(@"                        <div class=""_fltbookingterms"">");
            sb.AppendLine(@"                            <div class=""_fltreview_heading"">Terms & Conditions</div>");
            sb.AppendLine(@"                            <ul>");
            sb.AppendLine(@"                                <li>All passengers, including children and infants, have to present their valid ID proof at the time of check-in.</li>");
            sb.AppendLine(@"                                <li>We recommend you checkin at least 2 hours prior to departure of your domestic flight and 3 hours prior to your international flight</li>");
            sb.AppendLine(@"                                <li>Carriage and other facilities provided by the carrier are subject to their Terms and Condition. We are not liable for missing any facility of the carrier.</li>");
            sb.AppendLine(@"                                <li>To cancel tickets in less than 6 hours prior to departure, please contact the airlines directly. We are not at all responsible for any losses on receiving the request in such cases.</li>");
            sb.AppendLine(@"                                <li>Recheck your baggage with your respective airline before travelling for hassle-free travel experience.</li>");
            sb.AppendLine(@"                                <li>Due to the security reasons and Government regulations, passengers flying on destination like Jammu and Srinagar are not allowed to carry any Hand Baggage.</li>");
            sb.AppendLine(@"                                <li>Free baggage allowance: 15KG checked baggage and 7 KG cabin baggage-OutBound</li>");
            sb.AppendLine(@"                                <li>Free baggage allowance: 15KG checked baggage and 7 KG cabin baggage-InBound</li>");
            sb.AppendLine(@"                                <li>Baggage more than specified units is subject to a charge to be paid at the airport during check-in. (Baggage allowance differ for infants)</li>");
            sb.AppendLine(@"                                <li>Partial cancellation is not allowed for Round-trip fares.</li>");
            sb.AppendLine(@"                                <li>Partial cancellation is not allowed for tickets booked under Friends & Family fares.</li>");
            sb.AppendLine(@"                                <li>The No Show refund* should be collected within 90 days from date of departure.</li>");
            sb.AppendLine(@"                                <li>Group Booking Rules will be applicable if passengers are 9 or more in numbers.</li>");
            sb.AppendLine(@"                                <li>Company is not responsible for any delay or cancellation of flights from airline's end.</li>");
            sb.AppendLine(@"                                <li>Kindly contact the airline at least 24 hrs before to reconfirm your flight details giving reference of Airline PNR Number.</li>");
            sb.AppendLine(@"                                <li>All reservations done through our website are as per the terms and conditions of the concerned airlines. Any modification, cancellation and refund of the airline tickets shall be strictly as per the policy of the concerned airlines and we deny all liability in connection thereof.</li>");
            sb.AppendLine(@"                                <li>Unaccompanied Child: Children below the age of 12 will not be accepted for carriage unless they are accompanied by a person of at least 18 years of age. Such child/children must be seated next to the accompanying adult. The accompanying adult is solely responsible for the well-being of the child/children traveling together with him/her. This also includes ensuring that seats are booked to ensure child/children and an accompanying adult are seated together.</li>");
            sb.AppendLine(@"                                <li>All time indicated are the local times (in 24 hrs. format) at the relevant airport.</li>");
            sb.AppendLine(@"                                <li>Cancellation and date change fees are applicable before departure and per passenger basis. In case of amendment, along with the airline and EMT fees, you will also have to pay fare difference, if any.</li>");
            sb.AppendLine(@"                                <li>Please reference the Airline PNR Number when communicating with the airline regarding this booking.</li>");
            sb.AppendLine(@"                                <li>Some airports have multiple terminals catering to domestic/international flights, please check the departure/arrival terminal of your flight with the airlines before reaching airport.</li>");
            sb.AppendLine(@"                            </ul>");
            sb.AppendLine(@"                        </div>");

            sb.AppendLine(@"                    </div>");
            sb.AppendLine(@"                </div>");
            sb.AppendLine(@"            </div>");
            sb.AppendLine(@"        </div>");
            sb.AppendLine(@"    </div>");
            sb.AppendLine(@"</section>");

            return sb.ToString();
        }
        //public string BookingDetailsAsync(string Guid, SearchDetails SearchDetails)
        //{
        //    GetSetDatabase GetSetDatabase = new GetSetDatabase();
        //    string Title = string.Empty;
        //    string Address = SearchDetails.Address1;
        //    if (!string.IsNullOrWhiteSpace(Address))
        //    {
        //        Title = "BOOKING ACKNOWLEDGEMENT";
        //    }
        //    else
        //    {
        //        Title = "BOOKING LEAD";
        //    }

        //    var BookingID = SearchDetails.BookingID;
        //    if (string.IsNullOrEmpty(SearchDetails.BookingID))
        //    {
        //        BookingID = GetSetDatabase.GenerateIDs("GFS");
        //    }

        //    List<Itinerary_Sector> SectorDept = new List<Itinerary_Sector>();
        //    List<Itinerary_Sector> SectorRet = new List<Itinerary_Sector>();

        //    for (int j = 0; j < SearchDetails.Itinerary.Sectors.Count; j++)
        //    {
        //        if (SearchDetails.Itinerary.Sectors[j].IsReturn)
        //            SectorRet.Add(SearchDetails.Itinerary.Sectors[j]);
        //        else
        //            SectorDept.Add(SearchDetails.Itinerary.Sectors[j]);
        //    }

        //    var Adult = "Adults";
        //    var Child = "Childs";
        //    var infant = "Infants";
        //    var ExchangeCurrency = "£";

        //    double perAdt = (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.MarkUp)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Commission)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Safi));
        //    double perChd = (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.ChdBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.CHTax)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.MarkUp)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Commission)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Safi));
        //    double perInf = (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InfBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InTax)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.MarkUp)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Commission)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Safi));

        //    string Refund = HttpContext.Current.Request.Form["RefundAmount"];
        //    string Baggage = HttpContext.Current.Request.Form["hfBaggage"];

        //    decimal refundValue = 0;
        //    decimal baggageValue = 0;

        //    decimal.TryParse(Refund, out refundValue);
        //    decimal.TryParse(Baggage, out baggageValue);

        //    string AddOnAmount = HttpContext.Current.Request.Cookies["AddOnAmount" + SearchDetails.DocketID]?.Value;
        //    string Type = HttpContext.Current.Request.Cookies["Type" + SearchDetails.DocketID]?.Value;

        //    string baggageText = baggageValue > 0 ? @" <span style=""font-family:'Calibri', sans-serif; line-height:20px; padding-left:5px;""><strong>Baggage:</strong> 1 Piece</span>" : "";

        //    StringBuilder sb = new StringBuilder();

        //    // ======================== COMPLETE HTML DESIGN ========================

        //    sb.AppendLine(@"<table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");

        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td><table width=""750"" border=""0"" cellspacing=""0"" cellpadding=""0"" align=""center"">");
        //    sb.AppendLine(@"<tr bgcolor=""#FFFFFF"">");
        //    sb.AppendLine(@"<td style=""border:solid 1px #999; border-top:0;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr align=""center"">");
        //    sb.AppendLine(@"<td colspan=""2""><p style=""font-size:18px; background:#eee; color:#333; margin:0; padding:6px 0; font-family:'Calibri', sans-serif; font-weight:bold;"">Your booking confirmation</p></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td colspan=""2"" style=""padding:10px 10px 5px;""><p style=""font-size:14px; color:#343434; margin:0; padding:0; font-weight:600; font-family:'Calibri', sans-serif;"">Dear " + SearchDetails.Passenger[0].Title + " " + SearchDetails.Passenger[0].FirstName + " " + SearchDetails.Passenger[0].LastName + @",</p>");
        //    sb.AppendLine(@"<p style=""font-size:14px; color:#555; margin:0; padding:4px 0 0; font-family:'Calibri', sans-serif;"">Thank you for booking with Galaxy Flights.</p>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td colspan=""2"" height=""4"" align=""left"" valign=""top""></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td width=""200"" style=""padding:0px 0px 0 10px; vertical-align:middle;""><span style=""font-size:14px; color:#555; font-family:'Calibri', sans-serif;"">Phone: " + WebsiteStaticData.ContactNo1.Replace(" ", "") + @"</span></td>");
        //    sb.AppendLine(@"<td width=""582"" style=""padding:0px 10px 0 0px; vertical-align:middle;"">&nbsp;&nbsp;<span style=""font-size:14px; color:#555; font-family:'Calibri', sans-serif;"">Email: <a href=""mailto:" + SearchDetails.EmailID + @""" style=""color:#555; font-family:'Calibri', sans-serif;"">" + SearchDetails.EmailID + @"</a></span></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td colspan=""2"" height=""10"" align=""left"" valign=""top""></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"<td align=""right"" width=""30%"" style=""padding:10px;"">");
        //    sb.AppendLine(@"<p style=""margin: 0px;""><img src=""" + WebsiteStaticData.WebsiteUrl + @"assets/images/barcode.png"" width=""100"" height=""45"" alt=""barcode""></p>");
        //    sb.AppendLine(@"<p style=""font-size:18px; color:#ea851c; margin:0; padding:0; font-family:'Calibri', sans-serif; line-height:24px;"">Booking Reference: <span style=""font-weight:bold;"">" + BookingID + @"</span></p>");
        //    //sb.AppendLine(@"<p style=""font-size:18px; color:#ea851c; margin:0; padding:0; font-family:'Calibri', sans-serif; line-height:24px;"">PNR: <span style=""font-weight:bold;"">NR8IRD</span></p></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td height=""20"" align=""left"" valign=""top""></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td><table width=""750"" border=""0"" cellspacing=""0"" cellpadding=""0"" align=""center"">");
        //    sb.AppendLine(@"<tr bgcolor=""#FFFFFF"">");
        //    sb.AppendLine(@"<td style=""border: solid 1px #999;"" valign=""top""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""padding-left:10px; font-size:18px; color:#333333; border-bottom:solid 1px #999; vertical-align:middle; height:40px; font-family:'Calibri', sans-serif;"">Passengers details</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""padding:0px 10px; border-bottom:solid 1px #999;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td height=""10"" valign=""top""></td>");
        //    sb.AppendLine(@"</tr>");

        //    // Passenger Loop
        //    for (int i = 0; i < SearchDetails.Passenger.Count; i++)
        //    {
        //        string passengerLabel = (i == 0) ? "Lead Passenger" : "Passenger";
        //        string borderStyle = (i != SearchDetails.Passenger.Count - 1) ? "border-bottom:dashed 1px #a4a4a4; padding-bottom:10px;" : "padding-bottom:10px; padding-top:10px;";

        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""" + borderStyle + @"""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""width:55%; vertical-align:top; line-height:16px;""><span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555;"">" + passengerLabel + @"</span><br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#555; font-weight:bold; line-height:20px;"">" + SearchDetails.Passenger[i].Title + " " + SearchDetails.Passenger[i].FirstName + " " + SearchDetails.Passenger[i].LastName + @"</span><br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555;"">" + SearchDetails.Passenger[i].DOB.ToString("dd-MMM-yyyy") + @"</span></td>");
        //        sb.AppendLine(@"<td style=""width:15%; vertical-align:top; line-height:16px;""><span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#333;"">Meal Request</span><br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:12px; color:#555;"">No Preference</span></td>");
        //        sb.AppendLine(@"<td style=""width:15%; vertical-align:top; line-height:16px;""><span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#333;"">Assistance</span><br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:12px; color:#555;"">No Preference</span></td>");
        //        sb.AppendLine(@"<td style=""width:15%; vertical-align:top; line-height:16px;""><span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#333;"">Seat Request</span><br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:12px; color:#555;"">No Preference</span></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //    }


        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr bgcolor=""#efefef"">");
        //    sb.AppendLine(@"<td style=""padding: 0px 10px;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:18px; color:#555; font-weight:bold; padding:15px 0 6px;"">Flight details</td>");
        //    sb.AppendLine(@"</tr>");

        //    // Outbound Flights
        //    if (SectorDept.Count > 0)
        //    {
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""background-color: #fff; border: solid 1px #888;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""padding:8px 10px; border-bottom:double 3px #999; vertical-align:middle;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""width:30px;""><img src=""" + WebsiteStaticData.WebsiteUrl + @"assets/images/outbound-icon.jpg"" width=""24"" height=""24"" alt=""outbound""></td>");
        //        sb.AppendLine(@"<td style=""width:70%; font-family:'Calibri', sans-serif; font-size:16px; font-weight:bold; color:#333; line-height:16px;""> Outbound<br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; font-weight:normal; color:#555; line-height:16px;"">" + SectorDept[0].Departure.AirportName + " (" + SectorDept[0].Departure.AirportCode + ") to " + SectorDept[SectorDept.Count - 1].Arrival.AirportName + " (" + SectorDept[SectorDept.Count - 1].Arrival.AirportCode + @")</span></td>");
        //        sb.AppendLine(@"<td style=""width:25%; text-align:right; font-family:'Calibri', sans-serif; font-size:14px; color:#333; line-height:16px;"" align=""right""> Journey duration<br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555;"">11h 50m</span></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""padding:0px 10px;"">");

        //        for (int j = 0; j < SectorDept.Count; j++)
        //        {
        //            var sector = SectorDept[j];
        //            string borderTop = (j > 0) ? "border-top:dashed 1px #a4a4a4; " : "";
        //            string bottomPadding = (j != SectorDept.Count - 1) ? "padding-bottom:10px;" : "";

        //            sb.AppendLine(@"<table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""" + borderTop + bottomPadding + @"""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""padding:10px 0px 5px;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""width:35%; font-family:'Calibri', sans-serif; font-size:15px; color:#000; line-height:16px; font-weight:bold;"">" + sector.FltNum + @"<br>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#555; font-weight:normal;"">" + sector.AirlineName + @"</span></td>");
        //            sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""width:42%; line-height:16px;"" align=""left"" valign=""top""><span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#343434; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("dd-MMM-yy") + @"</span>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:15px; color:#000; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("HH:mm") + @"</span><br>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#343434; font-weight:normal;"">" + sector.Departure.AirportName + " (" + sector.Departure.AirportCode + @")<br />");
        //            sb.AppendLine(@"Terminal 5</span></td>");
        //            sb.AppendLine(@"<td style=""width:16%; vertical-align:top;"" align=""center"" valign=""top"">&rarr;</td>");
        //            sb.AppendLine(@"<td style=""width:42%; line-height:16px;"" valign=""top"" align=""right""><span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#343434; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("dd-MMM-yy") + @"</span>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:15px; color:#000; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("HH:mm") + @"</span><br>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#343434; font-weight:normal;"">" + sector.Arrival.AirportName + " (" + sector.Arrival.AirportCode + @")<br />");
        //            sb.AppendLine(@"Terminal N</span></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:13px; color:#343434; line-height:16px;""><strong>Class:</strong> " + sector.CabinClass.Name + baggageText);
        //            //sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; line-height:20px; padding-left:5px;""><strong>Status:</strong> Confirmed</span></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table>");
        //        }

        //        sb.AppendLine(@"</td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td height=""20"" valign=""top""></td>");
        //        sb.AppendLine(@"</tr>");
        //    }

        //    // Inbound Flights
        //    if (SectorRet.Count > 0)
        //    {
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""background-color: #fff; border: solid 1px #888;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""padding:8px 10px; border-bottom:double 3px #999; vertical-align:middle;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""width:30px;""><img src=""" + WebsiteStaticData.WebsiteUrl + @"assets/images/inbound-icon.jpg"" width=""24"" height=""24"" alt=""inbound""></td>");
        //        sb.AppendLine(@"<td style=""width:70%; font-family:'Calibri', sans-serif; font-size:16px; font-weight:bold; color:#333; line-height:16px;""> Inbound<br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; font-weight:normal; color:#555; line-height:16px;"">" + SectorRet[0].Departure.AirportName + " (" + SectorRet[0].Departure.AirportCode + ") to " + SectorRet[SectorRet.Count - 1].Arrival.AirportName + " (" + SectorRet[SectorRet.Count - 1].Arrival.AirportCode + @")</span></td>");
        //        sb.AppendLine(@"<td style=""width:25%; text-align:right; font-family:'Calibri', sans-serif; font-size:14px; color:#333; line-height:16px;"" align=""right""> Journey duration<br>");
        //        sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555;"">14h 15m</span></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""padding:0px 10px;"">");

        //        for (int j = 0; j < SectorRet.Count; j++)
        //        {
        //            var sector = SectorRet[j];
        //            string borderTop = (j > 0) ? "border-top:dashed 1px #a4a4a4; " : "";
        //            string bottomPadding = (j != SectorRet.Count - 1) ? "padding-bottom:10px;" : "";

        //            sb.AppendLine(@"<table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""" + borderTop + bottomPadding + @"""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""padding:10px 0px 5px;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""width:35%; font-family:'Calibri', sans-serif; font-size:15px; color:#000; line-height:16px; font-weight:bold;"">" + sector.FltNum + @"<br>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#555; font-weight:normal;"">" + sector.AirlineName + @"</span></td>");
        //            sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""width:42%; line-height:16px;"" align=""left"" valign=""top""><span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#343434; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("dd-MMM-yy") + @"</span>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:15px; color:#000; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Departure.DateTimeStamp).ToString("HH:mm") + @"</span><br>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#343434; font-weight:normal;"">" + sector.Departure.AirportName + " (" + sector.Departure.AirportCode + @")<br />");
        //            sb.AppendLine(@"Terminal 3</span></td>");
        //            sb.AppendLine(@"<td style=""width:16%; vertical-align:top;"" align=""center"" valign=""top"">&rarr;</td>");
        //            sb.AppendLine(@"<td style=""width:42%; line-height:16px;"" valign=""top"" align=""right""><span style=""font-family:'Calibri', sans-serif; font-size:14px; color:#343434; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("dd-MMM-yy") + @"</span>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:15px; color:#000; font-weight:bold;"">" + DateTimeOffset.Parse(sector.Arrival.DateTimeStamp).ToString("HH:mm") + @"</span><br>");
        //            sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; font-size:13px; color:#343434; font-weight:normal;"">" + sector.Arrival.AirportName + " (" + sector.Arrival.AirportCode + @")<br />");
        //            sb.AppendLine(@"Terminal N</span></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //            sb.AppendLine(@"<tr>");
        //            sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:13px; color:#343434; line-height:16px;""><strong>Class:</strong> " + sector.CabinClass.Name + baggageText);
        //            //sb.AppendLine(@"<span style=""font-family:'Calibri', sans-serif; line-height:20px; padding-left:5px;""><strong>Status:</strong> Ticketed</span></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table></td>");
        //            sb.AppendLine(@"</tr>");
        //            sb.AppendLine(@"</table>");
        //        }

        //        sb.AppendLine(@"</td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td height=""5"" valign=""top""></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td><p style=""font-family:'Calibri', sans-serif; margin:0px; padding:4px 0 0px; font-size:16px; color:#fc0202;"">*Last ticketing date is : " + DateTime.Now.ToString("dd/MM/yyyy") + @"</p></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td height=""15"" valign=""top""></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</table></td>");
        //        sb.AppendLine(@"</tr>");
        //        sb.AppendLine(@"</tr>");
        //    }

        //    // Payment Calculations
        //    double Total = 0;
        //    double perAdtTotal = SearchDetails.Itinerary.AdultInfo.NoAdult * perAdt;
        //    double perChdTotal = SearchDetails.Itinerary.ChildInfo.NoChild * perChd;
        //    double perInfTotal = SearchDetails.Itinerary.InfantInfo.NoInfant * perInf;

        //    Total = perAdtTotal + perChdTotal + perInfTotal;

        //    if (refundValue > 0)
        //    {
        //        Total += Convert.ToDouble(refundValue);
        //    }

        //    if (baggageValue > 0)
        //    {
        //        Total += Convert.ToDouble(baggageValue);
        //    }

        //    // Payment Section
        //    sb.AppendLine(@"<tr bgcolor=""#20487a"">");
        //    sb.AppendLine(@"<td><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""padding-left:10px; font-size:18px; color:#fff; border-bottom:solid 1px #656a6e; font-weight:bold; vertical-align:middle; height:40px; font-family:'Calibri', sans-serif;"">Payments (In GBP)</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""padding:5px 10px;""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">Total for flight services:</td>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">" + ExchangeCurrency + perAdtTotal.ToString("F2") + @"</td>");
        //    sb.AppendLine(@"</tr>");


        //    if (!string.IsNullOrEmpty(Refund))
        //    {
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">Refund Charges:</td>");
        //        sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">" + ExchangeCurrency + Refund + @"</td>");
        //        sb.AppendLine(@"</tr>");
        //    }

        //    //if (baggageValue > 0)
        //    //{
        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">Baggage Charges:</td>");
        //        sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">" + ExchangeCurrency + baggageValue.ToString("F2") + @"</td>");
        //        sb.AppendLine(@"</tr>");
        //    //}
        //    if (!string.IsNullOrEmpty(AddOnAmount) && decimal.TryParse(AddOnAmount, out decimal AddOnAmountValue) && AddOnAmountValue > 0)
        //    {

        //        double AddAmount = 0;
        //        double.TryParse(AddOnAmount, out AddAmount);

        //        Total += AddAmount;

        //        sb.AppendLine(@"<tr>");
        //        sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">"+ SearchDetails.Itinerary.Sectors[0].CabinClass.Name + " "+ Type + ":</td>");
        //        sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">" + ExchangeCurrency + AddOnAmountValue.ToString("F2") + @"</td>");
        //        sb.AppendLine(@"</tr>");

        //    }
        //        sb.AppendLine(@"<tr>");
        //    //sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">Economy Basic (selected)</td>");
        //    //sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">" + ExchangeCurrency + perAdtTotal.ToString("F2") + @"</td>");
        //    sb.AppendLine(@"</tr>");
        //    // sb.AppendLine(@"<td>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">Total amount:</td>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">" + ExchangeCurrency + Total.ToString("F2") + @"</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"">Form of payment:</td>");
        //    sb.AppendLine(@"<td style=""font-family:'Calibri', sans-serif; font-size:14px; color:#fff; line-height:30px; height:30px; vertical-align:middle;"" align=""right"">Visa</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"<td height=""20"" align=""left"" valign=""top""> </td>");
        //    sb.AppendLine(@"</tr>");

        //    // Terms and Conditions - COMPLETE
        //    sb.AppendLine(@"<tr bgcolor=""#FFFFFF"">");
        //    sb.AppendLine(@"<td style=""border:solid 1px #e0e4e8; padding:12px 10px 10px;"" valign=""top""><table width=""100%"" border=""0"" cellspacing=""0"" cellpadding=""0"">");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<td><p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Please note – We recommend rechecking with the respective Airlines for any Covid restrictions or any other formalities to be fulfilled (including VISAs, Passport, health, and the country-wise quarantine restrictions) before your departure, we as a company hold no obligation on the denial boarding because of any these reasons.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">The fare is subjected to the availability &amp; it cannot be guaranteed until the tickets are issued.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">All the tickets are non-changeable &amp; non-refundable unless specified. Please contact your travel agent to get the detailed description about your ticket conditions.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">The local authorities in certain countries may impose additional taxes (tourist tax, etc.), which generally have to be paid locally. The Customer is exclusively responsible for paying such additional taxes. The amount of taxes can change between booking and stay dates. In the event that taxes have increased as at your stay date, you will be liable to pay taxes at the new higher rate.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">It is your responsibility to ensure that your travel documentation is in order. Please note that if you are travelling on a one-way ticket, most countries will not allow you to enter without relevant visas or documentation. If you have a connecting flight via a third country, you may also require a transit visa. For further information, please contact the consulate of the country you are travelling through. For the most up to date information on visas, passports, health and travel advice worldwide, please see the following web sites for UK Visas, Home Office and Foreign and Commonwealth Office.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">We advise you to reconfirm your flight 72 Hours prior to departure</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">According to European law, we strongly recommend you to buy insurance before travelling.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Kindly reconfirm all the terms and conditions regarding your reservation before confirming with our travel consultant.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">The tickets will be issued as electronically. Please get your VISA if required before travelling.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">An electronic ticket (e-ticket) is a paperless ticketing method. Because your electronic ticket is held in the airlines computer, you cannot forget it or lose it. More importantly, your electronic ticket cannot be stolen, saving you the cost of a replacement ticket. When you arrive at the airline check in desk, you will be required to present the following to receive your boarding pass, an official form of identification i.e. your passport, a print out of your confirmation email to show to the airline.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>Please note that you must have a valid Passport with a minimum of 6 months on it or you will not be able to travel. Your passport must also be in excellent condition - the presentation of damaged passports may mean you are unable to travel. It is mandatory to carry a machine readable passport or valid visa for travel to USA; otherwise you will be denied boarding.</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>Check in Times:</b> Due to security measures we currently recommend 3 hours for intercontinental flights and 2 hours for European and Domestic flights.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Check-in will normally close 1 Hour before scheduled departure so please allow sufficient time to get to the airport in time.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Seats where possible, we will send your seat request to the airline, please note that not all airlines will pre-assign seats and actual seat allocation is entirely at the airlines discretion and an early check-in will help you the most in getting the seat you want. Exit row and extra leg room seats cannot normally be requested in advance and are usually only assigned at check-in.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Meal Requests if you haven't already done so please let us know and we will send the forward the request to the airline but remember meal requests are not guaranteed but the airline will make every effort to meet your request.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>BOOKING CONDITIONS</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CONDITIONS A</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">RESERVING YOUR FLIGHT OR HOLIDAY</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">On receipt of your request and deposit we will confirm your booking and from that point cancellation charges will apply and we'll send you a confirmation with details of your arrangements.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Please note that a telephone booking confirmation is a firm booking as if it were made or confirmed in writing.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">PRICE GUARANTEE</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CHARTER FLIGHT ARRANGEMENTS:</b> - The price shown on this confirmation invoice will not be subject to any surcharges.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>SCHEDULED FLIGHT ARRANGEMENTS:</b> - As scheduled airlines reserve the right to increase prices at any time the price shown on this confirmation invoice will ONLY be guaranteed once full payment is received. The payment of a deposit guarantees your seat, not the price.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>GOVERNMENT ACTION:</b> - Our Price Guarantee cannot cover increases due to direct Government action. E.g. the imposition of VAT or Passenger Levy.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>MINOR CHANGES TO YOUR HOLIDAY</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">If we are obliged to make any minor change in the arrangements for your holiday, we will inform you as soon as possible.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>MAJOR CHANGES TO YOUR HOLIDAY</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">If we are obliged to make any major changes to your holiday arrangements prior to the departure e.g. change of departure time of more than 12 hours, change of airport (but excluding changes between airports in the London region, aircraft type or airline) it will only be because we are forced to do so by circumstances usually beyond our control. In such an unlikely event we will inform you immediately and our objective will be to minimize your inconvenience. We will wherever possible offer you alternative arrangements as close as possible to your original choice. <br> You will then have a choice of accepting, taking another available holiday of similar price or canceling. Should you choose to cancel you will be reimbursed all monies paid to us.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>GROUP HOLIDAYS</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Some of our holidays are based on minimum number of participants and in the unlikely event that these numbers are not reached we reserve the right to cancel the tour and refund all payments made, Prices are subject to increase if the group size is reduced.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>FLIGHTS</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Details of airlines, flight numbers/schedules and destination airport will be shown on your invoice/confirmation. Please note that a flight described as quote 'direct' will not necessarily be non-stop. Flight schedules may change at any time and we will advise you of any changes prior to departure. However, we strongly suggest you to reconfirm your reservation on any flights during your journey at least 72 hours prior to departure. We cannot accept any responsibility for delays or missed flights.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>INSURANCE</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">The Company strongly recommends that the Client takes out adequate insurance. The Client is herewith recommended to read the terms of any insurance to satisfy them as to the fitness of cover. The Company will be pleased to quote you for insurance.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>MAKING A BOOKING</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">The person, who makes the booking, must be aged 18 years or over, accepts these conditions on behalf of all members of the party and is responsible for all payments due from the party.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>DEPOSIT</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">No booking will be confirmed unless the required deposit has been received by The Company. Deposits do not guarantee price only confirmation of seats. Deposits are non-refundable.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CHANGING YOUR ARRANGEMENTS</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">If you wish to change any item - other than increasing the number of persons in your party - and providing we can accommodate the change, you will have to confirm the change in writing and pay amendment fee of £35 per booking + the airline/supplier charges depending upon the terms &amp; conditions of your ticket. From time to time we are required to collect additional taxes. You will be informed of any additional taxes prior to ticket issuance. Once the ticket is issued, most airlines do not allow changes.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CANCELLATION BEFORE TICKET ISSUE</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Should you or any member of your party be forced to cancel your flight or holiday, we must be notified, in writing, by the person who made the booking and who is therefore, responsible for the payment of the cancellation charges.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CANCELLATION AFTER TICKET ISSUE:</b> Cancellation will result in loss of 100% of total cost of all travel arrangements in most cases. Please consult your travel consultant. Charter flights carry a 100% cancellation fee both before and after ticket issuance.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>NAME CHANGE/CORRECTION</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">In any case, the complete name change is not possible which means we cannot transfer the ticket to someone else. However, name correction can be done depending upon the supplier/airline's conditions.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>LEGAL JURISDICTION</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">We accept the jurisdiction of the Courts in part of the UK in which the client is domiciled. For clients not domiciled in the UK the Courts of England shall have sole jurisdiction.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CONDITIONS B</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Please read the following terms and conditions carefully as they apply to all bookings made. No variations shall be valid unless agreed and confirmed in writing by a Director of The Company. A verbal variation will not be valid. <br> The Company act as agents only in transactions relating to flights, car hire, accommodation, package holidays etc. and book those facilities for you (the client) on behalf of the Supplier or Operator (the Principal). The Company are not the Principal and do not act as the Principal nor shall they be construed as being such by inference or otherwise. This confirmation does not constitute a contract. Your contract is with the Principal named overleaf. The Company is not liable for the Principal's actions, failures or omissions. <br> No booking will be confirmed unless the required deposit has been received by The Company. Principals reserve the right to increase prices up to the date on which they receive the balance. Payment of a deposit guarantees your seat, not the price. <br> Bookings made will be immediately subject to the Principal's terms and conditions and The Company have no authority to vary them in the Client's favor. <br> All amendments/cancellations will incur charges.<br> Please note that a telephone booking confirmation is as firmly confirmed as if it were made/confirmed in writing at that time. <br>The Company will attempt to fulfill Client's requirements to the best of its ability and in the event of a complaint, will pass such complaints to the Principal concerned on the Client's behalf, as agent only. The Company will not be able to commit the Principal as to their correct course of actions. <br> The Company strongly recommends that the Client takes out adequate insurance whether or not it is a Principal's condition of booking. The Client is herewith recommended to read the terms of any insurance to satisfy them as to the fitness of cover. The Company will be pleased to quote you for insurance. Should insurance be declined you will be asked to sign our indemnity form.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CONDITIONS APPLYING TO A AND B</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Please remember that the person making the booking accepts ALL the booking Conditions and is liable for any amendment fees, payments or cancellation charges that arise on behalf of ALL the passengers in their party. In addition they are also responsible for checking this and all future documentation and for advising us immediately if anything is missing or incorrect. The details overleaf are given in good faith based on information from the Principal at the time of booking. Should it transpire that any of these details differ you will be advised immediately.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>PAYMENT</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">You must pay the balance by the due date shown on the confirmation. Please note that for some telephone bookings full payment may be required IMMEDIATELY i.e. before you receive confirmation. If this applies, you will be advised when the booking is made. It is very important that you pay balance when due as failure to do so may lead to the cancellation of your holiday and still leave you liable to the cancellation charges. Where an extra 'booking charge ' is applicable, you will be advised at the time of booking. Credit card payments are subject to a minimum of 3% extra charge. Payment by Debit cards are accepted without any additional surcharges. However, a late payment fee of £20 will be applied to your balance where cancellation can be avoided by the Principal.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>PASSPORTS, VISA AND HEALTH REQUIREMENTS</b> – Though we are happy to provide general information about the passport and visa requirements related to your trip, it is entirely your responsibility to get them confirmed from the relevant Embassies and/or Consulates. Please take special note that for all air travel within the British Isles, airlines require photographic identification of a specific type.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Passport and Visa: Passports normally need to be valid for at least 6 months beyond the period of your stay. If you are traveling to the USA you must have a machine readable passport. You must insure that your passport and visas are valid for all destinations on your journey, this includes transiting airports. Please consult the relevant Embassy or Consulate for this information. We regret that neither we nor the principal(s) or supplier(s) accept any responsibility if you are denied to board any flight or to enter any country due to failure on your part to carry the correct passport, visa or other documents required by any airline, authority or country.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>Health:</b> Recommended inoculations for travel may change at any time. It is your responsibility to ensure that you obtain all recommended inoculations, take all recommended medication and follow all medical advice in relation to your trip.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>SPECIAL REQUESTS AND MEDICAL PROBLEMS</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">If you have any special requests, please advise us at time of booking. Although we will endeavor topass any such request on to the relevant supplier, we regret we cannot guarantee any request will be met. Infant meals must be requested by the client at the time of booking. Failure to meet any special request will not be a breach of contract on our part. If you have any medical problem or disability which may affect your booked arrangements, you must advise us in writing at the time of booking with full details. If we are unable to properly accommodate your particular need, we reserve the right to decline/cancel your booking.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>FORCE MAJEURE</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">We accept no responsibility for and shall not be liable in respect of any loss or damage or alterations, delays or changes arising from unusual and unforeseen circumstances beyond our control, such as war or threat of war, riot, civil strife, industrial dispute including air traffic control disputes, terrorist activity, natural and nuclear disaster, fire or adverse weather conditions, technical problems with transport, closure or congestion of airports or ports, cancellations of schedules by scheduled airlines. You can check the current position on any country by contacting the Foreign and Commonwealth Office.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>CANCELLATIONS / AMENDMENTS BY THE TRAVEL SUPPLIER</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Airlines reserve the right to make time changes, or in rare cases, to cancel flights, for operational reasons. Whilst we are not responsible for, and has no control over, such changes, we will do our best to assist when such situations arise.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">In the unlikely event that your flight is cancelled by the airline or tour operator, your rights and remedies will be governed by the supplier's conditions/ airline's conditions of carriage. As a result you may be entitled to: <br> <br> (a) carriage on another flight with the same airline;<br> (b) re-routing to your destination with another carrier;<br> (c) some other right or remedy (like credit note or vouchers etc.). <br> <br> In the event of schedule changes made prior to commencement of your journey, it is not always necessary to have your tickets reissued or revalidated, but we will advise you should this be necessary. we take no responsibility for any flight rescheduling en route.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>Hotel Booking Terms and Conditions</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">(1.) <b>Quotation Only:</b> This document is a quotation provided for your reference and does not constitute a confirmed booking. No reservations have been made or held at this time.<br> (2.) <b>Dynamic Rates:</b> The rates quoted are dynamic and subject to change at any time without prior notice. We strongly recommend that you confirm your booking at the earliest opportunity to secure the quoted rate.<br> (3.) <b>Confirmation Required:</b> To proceed with the booking, we require a formal confirmation from you. The rates and availability are not guaranteed until the booking has been confirmed and payment has been received.<br> (4.) <b>City Council Tax:</b> Please note that the quoted rates do not include the city council tax, which is mandated by local authorities. This tax is collected directly by the property upon your arrival and is not included in the initial quotation.<br> (5.) <b>Payment Terms:</b> Upon confirmation of your booking, you will be required to make a payment as per the terms agreed. Failure to do so may result in the loss of your reservation and the quoted rate.<br> (6.) <b>Cancellation Policy:</b> Any cancellations or modifications to the booking must be communicated to us in writing and will be subject to the property's cancellation policy.<br> (7.) <b>Acceptance of Terms:</b> By confirming the booking, you acknowledge and agree to these terms and conditions.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>RECONFIRMING RETURN/ONWARD FLIGHTS</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">It is your responsibility to ensure that you follow ALL RECONFIRMATION INSTRUCTIONS which will be shown EITHER on the FRONT of this invoice or on your travel documents. However, we strongly recommend you to reconfirm all the flights 72hrs prior to the departure. Should there be any changes to the schedule, the company will not be liable for any additional costs due to your failure to reconfirm your flights.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;""><b>DOCUMENT DISPATCH</b></p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Most airline tickets are now 'e-tickets' and as such will normally be e-mailed, or a copy posted, within 48hrs of receipt of full payment. 'E-tickets' can also be collected at the departure airport. All other documentation, payment receipts, hotel vouchers, transfers etc. will be sent at the same time either by e-mail or to the address of the person paying for tickets. It is the customer's responsibility for any documents lost in the post; therefore we strongly suggest that all documents are sent by recorded delivery. Prices can be obtained while booking.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">Have a great trip, if you need any other travel arrangements. Let us know as it's our pleasure to assist you.</p>");
        //    sb.AppendLine(@"<p style=""font-family:'Calibri', sans-serif; font-size:13px; color:#555; line-height:18px; text-align:justify; margin:0px; padding:0px 0px 10px;"">For full terms and conditions please use this link <a href=""/terms"">https://galaxyflights.co.uk/terms</a></p>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");
        //    sb.AppendLine(@"<td height=""50"" valign=""middle"" align=""center""><img src=""" + WebsiteStaticData.WebsiteUrl + @"assets/images/iata.png"" alt=""iata""></td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"<tr>");

        //    sb.AppendLine(@"</table>");
        //    sb.AppendLine(@"</td>");
        //    sb.AppendLine(@"</tr>");
        //    sb.AppendLine(@"</table>");

        //    return sb.ToString();
        //}

        //public string BookingDetailsAsync(string Guid, SearchDetails SearchDetails)
        //{
        //    GetSetDatabase GetSetDatabase = new GetSetDatabase();
        //    string Title = string.Empty;
        //    string Address = SearchDetails.Address1;
        //    if (!string.IsNullOrWhiteSpace(Address))
        //    {
        //        Title = "BOOKING ACKNOWLEDGEMENT";
        //    }
        //    else
        //    {
        //        Title = "BOOKING LEAD";
        //    }


        //    var BookingID = SearchDetails.BookingID;
        //    if (string.IsNullOrEmpty(SearchDetails.BookingID))
        //    {
        //        BookingID = GetSetDatabase.GenerateIDs("GFS");
        //    }

        //    List<Itinerary_Sector> SectorDept = new List<Itinerary_Sector>();
        //    List<Itinerary_Sector> SectorRet = new List<Itinerary_Sector>();

        //    for (int j = 0; j < SearchDetails.Itinerary.Sectors.Count; j++)
        //    {
        //        if (SearchDetails.Itinerary.Sectors[j].IsReturn)
        //            SectorRet.Add(SearchDetails.Itinerary.Sectors[j]);
        //        else
        //            SectorDept.Add(SearchDetails.Itinerary.Sectors[j]);
        //    }

        //    var Adult = "Adults";
        //    var Child = "Childs";
        //    var infant = "Infants";
        //    var ExchangeCurrency = "£";

        //    //double perAdt = SearchDetails.Itinerary.AdultInfo.AdtBFare + SearchDetails.Itinerary.AdultInfo.AdTax + SearchDetails.Itinerary.AdultInfo.MarkUp + SearchDetails.Itinerary.AdultInfo.Commission + SearchDetails.Itinerary.AdultInfo.Safi;
        //    //double perChd = SearchDetails.Itinerary.ChildInfo.ChdBFare + SearchDetails.Itinerary.ChildInfo.CHTax + SearchDetails.Itinerary.ChildInfo.MarkUp + SearchDetails.Itinerary.ChildInfo.Commission + SearchDetails.Itinerary.ChildInfo.Safi;
        //    //double perInf = SearchDetails.Itinerary.InfantInfo.InfBFare + SearchDetails.Itinerary.InfantInfo.InfBFare + SearchDetails.Itinerary.InfantInfo.MarkUp + SearchDetails.Itinerary.InfantInfo.Commission + SearchDetails.Itinerary.InfantInfo.Safi;

        //    double perAdt = (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.MarkUp)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Commission)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Safi));
        //    double perChd = (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.ChdBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.CHTax)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.MarkUp)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Commission)) + (Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Safi));
        //    double perInf = (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InfBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InTax)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.MarkUp)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Commission)) + (Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Safi));

        //    StringBuilder sb = new StringBuilder();

        //    sb.Append("<div class=\"clearfix\" bis_skin_checked=\"1\"></div>\n");
        //    sb.Append("<section class=\"pt-30 pb-30 mt-60\">\n");
        //    sb.Append("<div class=\"container\" style=\"max-width:830px;\" bis_skin_checked=\"1\">\n");
        //    sb.Append("<div class=\"wraper1\" bis_skin_checked=\"1\">\n");
        //    sb.Append("<div class=\"table-responsive\" bis_skin_checked=\"1\">\n");
        //    sb.Append("<div id=\"print\" style=\"width: 100%; background-color: #ffffff; float: left; \" bis_skin_checked=\"1\">\n");
        //    sb.Append("<span id=\"MainContent_lblDetails\">\n");
        //    sb.Append("<table width=\"800\" border=\"0\" align=\"center\" cellpadding=\"0\" cellspacing=\"0\" style=\"font-size: 12px; font-family: Arial, Helvetica, sans-serif; color:#000;\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td style=\"padding: 0px; border: #e6e6e6 solid 1px;\">\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"top\">\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/logo.png\" style=\"height: 50px;\" alt=\"logo\">\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td valign=\"top\" style=\"font-size: 11px; font-family: Arial, Helvetica, sans-serif; padding-left: 10px;\">Regal Court Centre, 42-44 High St, </br>Slough SL1 1EL, United Kingdom<br>\n");
        //    sb.Append("<small class=\"pink-text\">Company:</small>GALAXY TRAVEL LTD <br>\n");
        //    sb.Append("<small class=\"pink-text\">Registration:</small> Company Regd no. 12535908 (Regd in England) <br>\n");
        //    sb.Append("<small class=\"pink-text\">Telephone: </small>" + WebsiteStaticData.ContactNo1 + "\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("<td width=\"20\" align=\"left\" valign=\"top\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"right\" valign=\"middle\" style=\"font-size: 16px; font-weight: bold; color: #333333; font-family: Arial, Helvetica, sans-serif; text-transform: uppercase;\">ONLINE BOOKING ACKNOWLEDGEMENT FOR FLIGHT</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>&nbsp;</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td style=\"font-weight: bold; padding-left: 10px;\">Your booking is under process of Airline confirmation. Please accept our apologies for the inconvenience. Our Sales team will contact you. Or call our customer care team for more information on " + WebsiteStaticData.ContactNo1 + "</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>&nbsp;</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td width=\"32\" align=\"left\" valign=\"middle\">\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/airplane-ico.png\" style=\"width:32px; height:32px;\">\n");
        //    sb.Append("</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\" style=\"font-size: 18px; color: #333333; font-weight: bold;\">Booking Request Details</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"top\" style=\"background: #e6e6e6;\">\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"top\" style=\"background: #333333; border-bottom: #FFF solid 1px; color: #FFF; padding: 5px 10px; font-size: 12px; font-weight: bold; font-family: Arial, Helvetica, sans-serif;\">Booking Request Number</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"top\" style=\"padding: 10px;\">\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"center\" valign=\"middle\" style=\"background: #FFF; border: #000 solid 1px; color: #14add9; font-size: 18px; font-weight: bold; text-transform: uppercase; padding: 5px 10px;\">" + BookingID + "</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"center\" valign=\"middle\">\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/barcode.png\" style=\"width:100px; height:45px;\">\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">Name</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">:</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">" + SearchDetails.Passenger[0].Title + " " + SearchDetails.Passenger[0].FirstName + " " + SearchDetails.Passenger[0].LastName + "</td>\n");
        //    sb.Append("</tr>\n");
        //    //sb.Append("<tr>\n");
        //    //sb.Append("<td align=\"left\" valign=\"middle\"></td>\n");
        //    //sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">:</td>\n");
        //    //sb.Append("<td align=\"left\" valign=\"middle\"></td>\n");
        //    //sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">Phone No</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">:</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">" + SearchDetails.PhoneNo + "</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">Email Address</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">:</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">" + SearchDetails.EmailID + "</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">Booking Date</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">:</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\">" + DateTime.Now.Date.ToString("ddd, dd MMM yy") + "</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"top\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"top\" style=\"background: #e6e6e6;\">\n");

        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<thead>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<th style=\"width: 70%; background: #14add9; border-bottom: #FFF solid 1px; color: #FFF; padding: 5px 10px; font-size: 12px; font-weight: bold; font-family: Arial, Helvetica, sans-serif;\">Name of Passenger(s)</th>\n");
        //    sb.Append("<th style=\"width: 30%; background: #14add9; border-bottom: #FFF solid 1px; color: #FFF; padding: 5px 10px; font-size: 12px; font-weight: bold; font-family: Arial, Helvetica, sans-serif;\">DOB</th>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</thead>\n");
        //    sb.Append("<tbody>\n");

        //    for (int i = 0; i < SearchDetails.Passenger.Count; i++)
        //    {
        //        sb.Append("<tr>\n");
        //        sb.Append("<td height=\"30\" align=\"left\" valign=\"middle\">\n");
        //        sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/pax.png\" width=\"24\" height=\"24\">&nbsp;&nbsp;" + SearchDetails.Passenger[i].Title + " " + SearchDetails.Passenger[i].FirstName + " " + SearchDetails.Passenger[i].LastName + "\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td height=\"30\" align=\"left\" valign=\"middle\">" + SearchDetails.Passenger[i].DOB.ToString("dd MMM yyyy") + "</td>\n");
        //        sb.Append("</tr>\n");
        //    }

        //    sb.Append("</tbody>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</table>\n");

        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>&nbsp;</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td>\n");
        //    sb.Append("<table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td width=\"32\" align=\"left\" valign=\"middle\">\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/airplane-ico.png\" style=\"width:32px; height:32px;\">\n");
        //    sb.Append("</td>\n");
        //    sb.Append("<td width=\"10\" align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\" style=\"font-size: 18px; color: #333333; font-weight: bold;\">Your flight itinerary</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</tbody>\n");
        //    sb.Append("</table>\n");
        //    sb.Append("</td>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td style=\"background: #eeeeee;\">\n");
        //    sb.Append("<table class=\"table table-bordered\" width=\"100%\" cellpadding=\"5\">\n");
        //    sb.Append("<thead>\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Date</th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Flight Number</th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Departing</th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Arriving</th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Cabin</th>\n");
        //    sb.Append("</tr>\n");
        //    sb.Append("</thead>\n");
        //    sb.Append("<tbody>\n");
        //    sb.Append("\n");

        //    #region Itinery
        //    foreach (Itinerary_Sector Its in SearchDetails.Itinerary.Sectors)
        //    {
        //        //sb.Append("<tr>\n");
        //        //sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        //sb.Append("<strong>" + DateTimeOffset.Parse(Its.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy") + "</strong>\n");
        //        //sb.Append("<br>\n");
        //        //sb.Append("<img src=\""+ WebsiteStaticData.WebsiteUrl + "assets/images/barcode.png\" style=\"width:100px height:45px\">\n");
        //        //sb.Append("</td>\n");
        //        //sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        //sb.Append("<p>" + Its.AirlineName + "</p>" + Its.FltNum + "\n");
        //        //sb.Append("</td>\n");
        //        //sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        //sb.Append("<strong>" + Its.Departure.AirportName + "</strong>\n");
        //        //sb.Append("<p>" + Its.Departure.AirportName + "(" + Its.Departure.AirportCode + ") <br><strong>" + DateTimeOffset.Parse(Its.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy") + "</strong></p>\n");
        //        //sb.Append("</td>\n");
        //        //sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        //sb.Append("<strong>" + Its.Arrival.AirportName + "</strong>\n");
        //        //sb.Append("<p>" + Its.Arrival.AirportName + "(" + Its.Arrival.AirportCode + ") <br>" + DateTimeOffset.Parse(Its.Arrival.DateTimeStamp).ToString("ddd, dd MMM yyyy") + "</p>n");
        //        //sb.Append("</td>\n");
        //        //sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        //sb.Append("<strong>" + Its.CabinClass.Name + "</strong>\n");
        //        //sb.Append("</td>\n");
        //        //sb.Append("</tr>\n");

        //        /////////////////////////////////////////////Faiz Only work this section Date-23/05/2025///////////////////////////////////////////////////////////

        //        sb.Append("<tr>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + DateTimeOffset.Parse(Its.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy") + "</strong>\n");
        //        sb.Append("<br>\n");
        //        sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/barcode.png\" style=\"width:100px height:45px\">\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<p>" + Its.AirlineName + "</p>" + Its.FltNum + "\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + Its.Departure.AirportName + "</strong>\n");
        //        sb.Append("<p>" + Its.Departure.AirportName + "(" + Its.Departure.AirportCode + ") <br><strong>" + DateTimeOffset.Parse(Its.Departure.DateTimeStamp).ToString("HH:mm") + "</strong></p>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + Its.Arrival.AirportName + "</strong>\n");
        //        sb.Append("<p>" + Its.Arrival.AirportName + "(" + Its.Arrival.AirportCode + ") <br><strong>" + DateTimeOffset.Parse(Its.Arrival.DateTimeStamp).ToString("HH:mm") + "</strong></p>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + Its.CabinClass.Name + "</strong>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("</tr>\n");
        //        /////////////////////////////////////////////Faiz Only work this section  Date-23/05/2025///////////////////////////////////////////////////////////
        //    }
        //    #endregion Itinery

        //    sb.Append("\n");
        //    sb.Append("<tr>\n");
        //    sb.Append("<td colspan=\"4\" align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //    sb.Append("<strong>Baggage Included : </strong> 1 Pcs (Cabin Baggage)\n");
        //    sb.Append("</td></tr>");

        //    double Total = 0;

        //    string Refund = HttpContext.Current.Request.Cookies["Refund" + Guid]?.Value;
        //    string Baggage = HttpContext.Current.Request.Cookies["Baggage" + Guid]?.Value;

        //    if (!string.IsNullOrEmpty(Refund) && decimal.TryParse(Refund, out decimal refundValue) && refundValue > 0)
        //    {

        //        double RefundAmount = 0;
        //        double.TryParse(Refund, out RefundAmount);

        //        Total += RefundAmount;


        //        sb.Append("<tr>\n");
        //        sb.Append("<td colspan=\"4\" align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        if (RefundAmount == 50)
        //        {
        //            sb.Append("<strong>Cooling Off Period : </strong> " + SearchDetails.Itinerary.CurrencySymble + Refund + "\n");
        //        }
        //        else
        //        {
        //            sb.Append("<strong>Refund Charges : </strong> " + SearchDetails.Itinerary.CurrencySymble + Refund + "\n");
        //        }
        //        sb.Append("</td></tr>");

        //    }
        //    if (!string.IsNullOrEmpty(Baggage) && decimal.TryParse(Baggage, out decimal BaggageValue) && BaggageValue > 0)
        //    {
        //        sb.Append("<tr>\n");
        //        sb.Append("<td colspan=\"4\" align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>Baggage Charges : </strong> " + SearchDetails.Itinerary.CurrencySymble + Baggage + "\n");
        //        sb.Append("</td></tr>");

        //        double baggageAmount = 0;
        //        double.TryParse(Baggage, out baggageAmount);

        //        Total += baggageAmount;
        //        //Total += Convert.ToInt32(Baggage);
        //    }

        //    sb.Append("</tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr><td><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody><tr><td width=\"32\" align=\"left\" valign=\"middle\">\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/pax.png\" width=\"24\" height=\"24\">\n");
        //    sb.Append("</td><td width=\"10\" align=\"left\" valign=\"middle\">&nbsp;</td>\n");
        //    sb.Append("<td align=\"left\" valign=\"middle\" style=\"font-size: 18px; color: #333333; font-weight: bold;\">Pricing Details</td>\n");
        //    sb.Append("</tr></tbody></table></td></tr><tr>\n");
        //    sb.Append("<td style=\"background: #eeeeee;\"><table class=\"table table-bordered\" width=\"100%\" cellpadding=\"5\"><thead><tr>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Fare Type</th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Fare Per Person </th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">No. of Passenger</th>\n");
        //    sb.Append("<th align=\"left\" valign=\"middle\" style=\"background: #14add9\">Total Fare </th>\n");
        //    sb.Append("</tr></thead><tbody>\n");
        //    sb.Append("\n");




        //    #region Fare
        //    if (SearchDetails.Itinerary.AdultInfo.NoAdult > 0)
        //    {
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">" + Adult + "</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">" + SearchDetails.Itinerary.CurrencySymble + perAdt + " </td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + SearchDetails.Itinerary.AdultInfo.NoAdult + " </strong>\n");
        //        sb.Append("<p></p>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + SearchDetails.Itinerary.CurrencySymble + (SearchDetails.Itinerary.AdultInfo.NoAdult * perAdt) + " </strong>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("</tr>\n");
        //        Total += (SearchDetails.Itinerary.AdultInfo.NoAdult * perAdt);
        //    }
        //    if (SearchDetails.Itinerary.ChildInfo.NoChild > 0)
        //    {
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">" + Child + "</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">" + SearchDetails.Itinerary.CurrencySymble + perChd + " </td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + SearchDetails.Itinerary.ChildInfo.NoChild + " </strong>\n");
        //        sb.Append("<p></p>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + SearchDetails.Itinerary.CurrencySymble + (SearchDetails.Itinerary.ChildInfo.NoChild * perChd) + " </strong>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("</tr>\n");
        //        Total += (SearchDetails.Itinerary.ChildInfo.NoChild * perChd);
        //    }
        //    if (SearchDetails.Itinerary.InfantInfo.NoInfant > 0)
        //    {
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">" + infant + "</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">" + SearchDetails.Itinerary.CurrencySymble + perInf + " </td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-right: #FFF solid 1px; border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + SearchDetails.Itinerary.InfantInfo.NoInfant + " </strong>\n");
        //        sb.Append("<p></p>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("<td align=\"left\" valign=\"top\" style=\"border-bottom: #FFF solid 1px;\">\n");
        //        sb.Append("<strong>" + SearchDetails.Itinerary.CurrencySymble + (SearchDetails.Itinerary.InfantInfo.NoInfant * perInf) + " </strong>\n");
        //        sb.Append("</td>\n");
        //        sb.Append("</tr>\n");
        //        Total += (SearchDetails.Itinerary.InfantInfo.NoInfant * perInf);
        //    }

        //    #endregion Fare

        //    sb.Append("</tbody></table></td></tr><tr><td>&nbsp;</td></tr><tr>\n");
        //    sb.Append("<td valign=\"top\" align=\"left\" style=\"background: #FFF; padding: 5px; border: #dedcda solid 1px; padding: 5px; font-size: 13px;\">\n");
        //    sb.Append("<table width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tbody><tr><td height=\"10\" colspan=\"2\"></td></tr><tr>\n");
        //    sb.Append("<td width=\"21%\" class=\"black_conf\"><strong>Total</strong></td><td width=\"79%\">" + SearchDetails.Itinerary.CurrencySymble + "" + Total + " <span></span></td></tr><tr>\n");
        //    sb.Append("<td height=\"10\" colspan=\"2\"></td></tr><tr><td><strong><span></span>&nbsp;Card Charge </strong></td><td>£0 <span></span></td></tr><tr><td height=\"10\" colspan=\"2\"></td>\n");
        //    sb.Append("</tr><tr><td class=\"black_conf\"><strong>Total for Services</strong></td><td>" + SearchDetails.Itinerary.CurrencySymble + Total + " <span></span></td></tr></tbody></table></td></tr>\n");


        //    sb.Append("<tr><td>&nbsp;</td></tr><tr><td align=\"center\" valign=\"middle\"><p>&nbsp;</p><p><strong>\n");
        //    sb.Append("<strong>Please note – We recommend rechecking with the respective Airlines for any Covid restrictions or any other formalities to be fulfilled (including VISAs, Passport, health, and the country-wise quarantine restrictions) before your departure, we as a company hold no obligation on the denial boarding because of any these reasons.</strong>\n");
        //    sb.Append("</strong></p><p><strong><strong><u>Brief Terms &amp; Conditions-</u></strong></strong></p><ul>\n");
        //    sb.Append("<li>The fare is subjected to the availability &amp; it cannot be guaranteed until the tickets are issued.</li>\n");
        //    sb.Append("<li>All the tickets are non-changeable &amp; non-refundable unless specified. Please contact your travel agent to get the detailed description about your ticket conditions.</li>\n");
        //    sb.Append("<li>The local authorities in certain countries may impose additional taxes (tourist tax, etc.), which generally have to be paid locally. The Customer is exclusively responsible for paying such additional taxes. The amount of taxes can change between booking and stay dates. In the event that taxes have increased as at your stay date, you will be liable to pay taxes at the new higher rate.</li>\n");
        //    sb.Append("<li>It is your responsibility to ensure that your&nbsp;travel documentation&nbsp;is in order. Please note that if you are travelling on a&nbsp;one-way ticket, most countries will not allow you to enter without&nbsp;relevant visas&nbsp;or documentation. If you have a connecting flight&nbsp;via a third country, you may also require a transit visa. For further information, please contact the consulate of the country you are travelling through. For the most up to date information on visas, passports, health and&nbsp;travel advice&nbsp;worldwide, please see the following web sites for UK Visas, Home Office and Foreign and Commonwealth Office.&nbsp;</li>\n");
        //    sb.Append("</ul><table width=\"100% \"><tbody><tr><td><p><strong><strong>We advise you to&nbsp;reconfirm your flight 72 Hours prior to departure</strong></strong>&nbsp;</p></td></tr></tbody></table>\n");
        //    sb.Append("<p>According to European law, we strongly recommend you to buy insurance before travelling.</p>\n");
        //    sb.Append("<p>Kindly&nbsp;reconfirm&nbsp;all the terms and conditions regarding your reservation before confirming with our&nbsp;travel consultant.</p>\n");
        //    sb.Append("<p>The tickets will be issued as electronically. Please get your VISA if required before travelling.&nbsp;</p><table><tbody><tr><td>\n");
        //    sb.Append("<p>An&nbsp;electronic ticket&nbsp;(e-ticket) is a paperless ticketing method. Because your electronic ticket is held in the airlines computer, you cannot forget it or lose it. More importantly, your electronic ticket cannot be stolen, saving you the cost of a replacement ticket. When you arrive at the airline check in desk, you will be required to present the following to receive your boarding pass, an official form of identification i.e. your passport, a print out of your confirmation email to show to the airline.&nbsp;</p>\n");
        //    sb.Append("</td></tr></tbody></table><p><strong>\n");
        //    sb.Append("<strong>Please note that you must have a valid Passport with a minimum of 6 months on it or you will not be able to travel. Your passport must also be in excellent condition - the presentation of damaged passports may mean you are unable to travel. It is mandatory to carry a machine readable passport or valid visa for travel to USA; otherwise you will be denied boarding.</strong>\n");
        //    sb.Append("</strong><br><br><strong><strong><u>Check in Times</u>:&nbsp; </strong></strong>Due to security measures we currently recommend 3 hours for intercontinental flights and 2 hours for European and Domestic flights.</p>\n");
        //    sb.Append("<p>Check-in will normally close 1 Hour before scheduled departure so please allow sufficient time to get to the airport in time.</p>\n");
        //    sb.Append("<p>Seats where possible, we will send your seat request to the airline, please note that not all airlines will pre-assign seats and actual seat allocation is entirely at the airlines discretion and an early check-in will help you the most in getting the seat you want. Exit row and extra leg room seats cannot normally be requested in advance and are usually only assigned at check-in.</p>\n");
        //    sb.Append("<p>Meal Requests if you haven’t already done so please let us know and we will send the forward the request to the airline but remember meal requests are not guaranteed but the airline will make every effort to meet your request.&nbsp;&nbsp;</p>\n");
        //    sb.Append("<p><strong><strong><em>BOOKING CONDITIONS</em></strong></strong></p><p>&nbsp;</p><p><strong><strong><u>CONDITIONS A&nbsp;</u>\n");
        //    sb.Append("</strong></strong></p><ol><li><u> RESERVING YOUR FLIGHT OR HOLIDAY</u></li></ol>\n");
        //    sb.Append("<p>On receipt of your request and deposit we will confirm your booking and from that point cancellation charges will apply and we’ll send you a confirmation with details of your arrangements.</p>\n");
        //    sb.Append("<p>Please note that a telephone booking confirmation is a firm booking as if it were made or confirmed in writing.</p>\n");
        //    sb.Append("<ol start=\"2 \"><li><u> PRICE GUARANTEE</u></li></ol>\n");
        //    sb.Append("<p>CHARTER FLIGHT ARRANGEMENTS: - The price shown on this confirmation invoice will not be subject to any surcharges.</p>\n");
        //    sb.Append("<p>SCHEDULED FLIGHT ARRANGEMENTS: - As scheduled airlines reserve the right to increase prices at any time the price shown on this confirmation invoice will ONLY be guaranteed once full payment is received. The payment of a deposit guarantees your seat, not the price.</p>\n");
        //    sb.Append("<p>GOVERNMENT ACTION: - Our Price Guarantee cannot cover increases due to direct Government action. E.g. the imposition of VAT or Passenger Levy.</p>\n");
        //    sb.Append("<ol start=\"3 \"><li><u> MINOR CHANGES TO YOUR HOLIDAY</u></li></ol>\n");
        //    sb.Append("<p>If we are obliged to make any minor change in the arrangements for your holiday, we will inform you as soon as possible.</p>\n");
        //    sb.Append("<ol start=\"4 \"><li><u> MAJOR CHANGES TO YOUR HOLIDAY</u></li></ol>\n");
        //    sb.Append("<p>If we are obliged to make any major changes to your holiday arrangements prior to the departure e.g. change of departure time of more than 12 hours, change of airport (but excluding changes between airports in the London region, aircraft type or airline) it will only be because we are forced to do so by circumstances usually beyond our control. In such an unlikely event we will inform you immediately and our objective will be to minimize your inconvenience. We will wherever possible offer you alternative arrangements as close as possible to your original choice.</p>\n");
        //    sb.Append("<p>You will then have a choice of accepting, taking another available holiday of similar price or canceling. Should you choose to cancel you will be reimbursed all monies paid to us.</p>\n");
        //    sb.Append("<ol start=\"5 \"><li><u> GROUP HOLIDAYS</u></li></ol>\n");
        //    sb.Append("<p>Some of our holidays are based on minimum number of participants and in the unlikely event that these numbers are not reached we reserve the right to cancel the tour and refund all payments made, Prices are subject to increase if the group size is reduced.</p>\n");
        //    sb.Append("<ol start=\"6 \"><li><u> FLIGHTS</u></li></ol>\n");
        //    sb.Append("<p>Details of airlines, flight numbers/schedules and destination airport will be shown on your invoice/confirmation. Please note that a flight described as quote ‘direct’ will not necessarily be non-stop. Flight schedules may change at any time and we will advise you of any changes prior to departure. However, we strongly suggest you to reconfirm your reservation on any flights during your journey at least 72 hours prior to departure. We cannot accept any responsibility for delays or missed flights.&nbsp;</p>\n");
        //    sb.Append("<ol start=\"7\"><li><u> INSURANCE</u></li></ol>\n");
        //    sb.Append("<p>The Company strongly recommends that the Client takes out adequate insurance. The Client is herewith recommended to read the terms of any insurance to satisfy them as to the fitness of cover. The Company will be pleased to quote you for insurance.</p>\n");
        //    sb.Append("<ol start=\"8\"><li><u> MAKING A BOOKING</u></li></ol>\n");
        //    sb.Append("<p>The person, who makes the booking, must be aged 18 years or over, accepts these conditions on behalf of all members of the party and is responsible for all payments due from the party.</p>\n");
        //    sb.Append("<ol start=\"9\"><li><u> DEPOSIT</u></li></ol>\n");
        //    sb.Append("<p>No booking will be confirmed unless the required deposit has been received by The Company. Deposits do not guarantee price only confirmation of seats. Deposits are non-refundable.</p>\n");
        //    sb.Append("<ol start=\"10\"><li><u> CHANGING YOUR ARRANGEMENTS</u></li></ol>\n");
        //    sb.Append("<p>If you wish to change any item - other than increasing the number of persons in your party - and providing we can accommodate the change, you will have to confirm the change in writing and pay amendment fee of £35 per booking + the airline/supplier charges depending upon the terms &amp; conditions of your ticket. From time to time we are required to collect additional taxes. You will be informed of any additional taxes prior to ticket issuance. Once the ticket is issued, most airlines do not allow changes.</p>\n");
        //    sb.Append("<ol start=\"11\"><li><u> CANCELLATION BEFORE TICKET ISSUE</u></li></ol>\n");
        //    sb.Append("<p>Should you or any member of your party be forced to cancel your flight or holiday, we must be notified, in writing, by the person who made the booking and who is therefore, responsible for the payment of the cancellation charges. </p>\n");
        //    sb.Append("<p>CANCELLATION AFTER TICKET ISSUE: Cancellation will result in loss of 100% of total cost of all travel arrangements in most cases. Please consult your travel consultant. Charter flights carry a 100% cancellation fee both before and after ticket issuance.</p>\n");
        //    sb.Append("<ol start=\"12\"><li><u> NAME CHANGE/CORRECTION</u></li></ol>\n");
        //    sb.Append("<p>In any case, the complete name change is not possible which means we cannot transfer the ticket to someone else. However, name correction can be done depending upon the supplier/airline’s conditions.</p><ol start=\"13\"><li><u> LEGAL JURISDICTION</u></li></ol>\n");
        //    sb.Append("<p>We accept the jurisdiction of the Courts in part of the UK in which the client is domiciled. For clients not domiciled in the UK the Courts of England shall have sole jurisdiction.</p>\n");
        //    sb.Append("<p><strong><strong><u>CONDITIONS B</u></strong></strong></p><p>&nbsp;</p>\n");
        //    sb.Append("<p>Please read the following terms and conditions carefully as they apply to all bookings made. No variations shall be valid unless agreed and confirmed in writing by a Director of The Company. A verbal variation will not be valid.</p>\n");
        //    sb.Append("<p>The Company act as agents only in transactions relating to flights, car hire, accommodation, package holidays etc. and book those facilities for you (the client) on behalf of the Supplier or Operator (the Principal). The Company are not the Principal and do not act as the Principal nor shall they be construed as being such&nbsp; <em>by&nbsp;</em>inference or otherwise. This confirmation does not constitute a contract. Your contract is with the Principal named overleaf. The Company is not liable for the Principal’s actions, failures or omissions. </p>\n");
        //    sb.Append("<p>No booking will be confirmed unless the required deposit has been received by The Company. Principals reserve the right to increase prices up to the date on which they receive the balance. Payment of a deposit guarantees your seat, not the price.</p>\n");
        //    sb.Append("<p>Bookings made will be immediately subject to the Principal's terms and conditions and The Company have no authority to vary them in the Client's favor.</p>\n");
        //    sb.Append("<p>All amendments/cancellations will incur charges.</p>\n");
        //    sb.Append("<p>Please note that a telephone booking confirmation is as firmly confirmed as if it were made/confirmed in writing at that time.</p>\n");
        //    sb.Append("<p>The Company will attempt to fulfill Client’s requirements to the best of its ability and in the event of a complaint, will pass such complaints to the Principal concerned on the Client’s behalf, as agent only. The Company will not be able to commit the Principal as to their correct course of actions.</p>\n");
        //    sb.Append("<p>The Company strongly recommends that the Client takes out adequate insurance whether or not it is a Principal's condition of booking. The Client is herewith recommended to read the terms of any insurance to satisfy them as to the fitness of cover. The Company will be pleased to quote you for insurance. Should insurance be declined you will be asked to sign our indemnity form.</p>\n");
        //    sb.Append("<p><strong><strong><u>CONDITIONS APPLYING TO A AND B</u></strong></strong></p><p>\n");
        //    sb.Append("<em>Please remember that the person making the booking accepts ALL the booking Conditions and is liable for any amendment fees, payments or cancellation charges that arise on behalf of ALL the passengers in their party. In addition they are also responsible for checking this and all future documentation and for advising us immediately if anything is missing&nbsp;</em>or&nbsp; <em>incorrect.&nbsp;</em>The details overleaf are given in good faith based on information from the Principal at the time of booking. Should it transpire that any of these details differ you will be advised immediately.\n");
        //    sb.Append("</p><p><strong><strong><u>PAYMENT</u></strong></strong></p>\n");
        //    sb.Append("<p>You must pay the balance by the due date shown on the confirmation. Please note that for some telephone bookings full payment may be required IMMEDIATELY i.e. before you receive confirmation. If this applies, you will be advised when the booking is made. It is very important that you pay balance when due as failure to do so may lead to the cancellation of your holiday and still leave you liable to the cancellation charges. Where an extra 'booking charge ' is applicable, you will be advised at the time of booking. Credit card payments are subject to a minimum of 3% extra charge. Payment by Debit cards are accepted without any additional surcharges. However, a late payment fee of £20 will be applied to your balance where cancellation can be avoided by the Principal.</p>\n");
        //    sb.Append("<p><strong><strong><u>PASSPORTS, VISA AND HEALTH REQUIREMENTS</u></strong>\n");
        //    sb.Append("</strong>&nbsp;– Though we are happy to provide general information about the passport and visa requirements related to your trip, it is entirely your responsibility to get them confirmed from the relevant Embassies and/or Consulates. Please take special note that for all air travel within the British Isles, airlines require photographic identification of a specific type.</p><p>\n");
        //    sb.Append("<em>Passport and Visa:&nbsp;</em>Passports normally need to be valid for at least 6 months beyond the period of your stay. If you are traveling to the USA you must have a machine readable passport. You must insure that your passport and visas are valid for all destinations on your journey, this includes transiting airports. Please consult the relevant Embassy or Consulate for this information. We regret that neither we nor the principal(s) or supplier(s) accept any responsibility if you are denied to board any flight or to enter any country due to failure on your part to carry the correct passport, visa or other documents required by any airline, authority or country.</p><p>\n");
        //    sb.Append("<em>Health:&nbsp;</em>Recommended inoculations for travel may change at any time. It is your responsibility to ensure that you obtain all recommended inoculations, take all recommended medication and follow all medical advice in relation to your trip.\n");
        //    sb.Append("</p><p><strong><strong><u>SPECIAL REQUESTS AND MEDICAL PROBLEMS</u></strong></strong></p>\n");
        //    sb.Append("<p>If you have any special requests, please advise us at time of booking. Although we will endeavor topass any such request on to the relevant supplier, we regret we cannot guarantee any request will be met. Infant meals must be requested by the client at the time of booking. Failure to meet any special request will not be a breach of contract on our part. If you have any medical problem or disability which may affect your booked arrangements, you must advise us in writing at the time of booking with full details. If we are unable to properly accommodate your particular need, we reserve the right to decline/cancel your booking.</p>\n");
        //    sb.Append("<p><strong><strong><u>FORCE MAJEURE</u></strong></strong></p>\n");
        //    sb.Append("<p>We accept no responsibility for and shall not be liable in respect of any loss or damage or alterations, delays or changes arising from unusual and unforeseen circumstances beyond our control, such as war or threat of war, riot, civil strife, industrial dispute including air traffic control disputes, terrorist activity, natural and nuclear disaster, fire or adverse weather conditions, technical problems with transport, closure or congestion of airports or ports, cancellations of schedules by scheduled airlines. You can check the current position on any country by contacting the Foreign and Commonwealth Office.</p>\n");
        //    sb.Append("<table width=\"100%\"><tbody><tr><td><p><strong><strong><u>CANCELLATIONS / AMENDMENTS BY THE TRAVEL SUPPLIER</u></strong></strong></p></td></tr><tr><td>\n");
        //    sb.Append("<p>Airlines reserve the right to make time changes, or in rare cases, to cancel flights, for operational reasons. Whilst we are not responsible for, and has no control over, such changes, we will do our best to assist when such situations arise.</p><p>\n");
        //    sb.Append("<br>In the unlikely event that your flight is cancelled by the airline or tour operator, your rights and remedies will be governed by the supplier's conditions/ airline's conditions of carriage. As a result you may be entitled to:</p><p>\n");
        //    sb.Append("<br>(a) carriage on another flight with the same airline; <br>(b) re-routing to your destination with another carrier; <br>(c) some other right or remedy (like credit note or vouchers etc.).\n");
        //    sb.Append("</p><p><br>In the event of schedule changes made prior to commencement of your journey, it is not always necessary to have your tickets reissued or revalidated, but we will advise you should this be necessary. we take no responsibility for any flight rescheduling en route.\n");
        //    sb.Append("</p></td></tr></tbody></table><br><br><table width=\"100%\"><tbody><tr><td><p><strong><strong><u>Hotel Booking Terms and Conditions</u></strong></strong></p></td></tr><tr><td>\n");
        //    sb.Append("<p> (1.) Quotation Only: This document is a quotation provided for your reference and does not constitute a confirmed booking. No reservations have been made or held at this time. <br> (2.) Dynamic Rates: The rates quoted are dynamic and subject to change at any time without prior notice. We strongly recommend that you confirm your booking at the earliest opportunity to secure the quoted rate. <br> (3.) Confirmation Required: To proceed with the booking, we require a formal confirmation from you. The rates and availability are not guaranteed until the booking has been confirmed and payment has been received. <br> (4.) City Council Tax: Please note that the quoted rates do not include the city council tax, which is mandated by local authorities. This tax is collected directly by the property upon your arrival and is not included in the initial quotation. <br> (5.) Payment Terms: Upon confirmation of your booking, you will be required to make a payment as per the terms agreed. Failure to do so may result in the loss of your reservation and the quoted rate. <br> (6.) Cancellation Policy: Any cancellations or modifications to the booking must be communicated to us in writing and will be subject to the property's cancellation policy. <br> (7.) Acceptance of Terms: By confirming the booking, you acknowledge and agree to these terms and conditions. <br>\n");
        //    sb.Append("</p></td></tr></tbody></table><br><br><p><strong><strong><u>RECONFIRMING RETURN/ONWARD FLIGHTS</u></strong></strong></p>\n");
        //    sb.Append("<p>It is your responsibility to ensure that you follow ALL RECONFIRMATION INSTRUCTIONS which will be shown EITHER on the FRONT of this invoice or on your travel documents. However, we strongly recommend you to reconfirm all the flights 72hrs prior to the departure. Should there be any changes to the schedule, the company will not be liable for any additional costs due to your failure to reconfirm your flights.</p>\n");
        //    sb.Append("<p><strong><strong><u>DOCUMENT DISPATCH</u></strong></strong></p>\n");
        //    sb.Append("<p>Most airline tickets are now ‘e-tickets’ and as such will normally be e-mailed, or a copy posted, within 48hrs of receipt of full payment. ‘E-tickets’ can also be collected at the departure airport. All other documentation, payment receipts, hotel vouchers, transfers etc. will be sent at the same time either by e-mail or to the address of the person paying for tickets. It is the customer’s responsibility for any documents lost in the post; therefore we strongly suggest that all documents are sent by recorded delivery. Prices can be obtained while booking.</p>\n");
        //    sb.Append("<p>Have a great trip, if you need any other travel arrangements. Let us know as it’s our pleasure to assist you.</p></td></tr><tr>\n");
        //    sb.Append("<td align=\"left\" valign=\"top\">For full terms and conditions please use this link <a href=\"https://galaxyflights.co.uk/terms\">https://galaxyflights.co.uk/terms</a>\n");
        //    sb.Append("</td></tr><tr><td style=\"padding: 10px 0px;\"><table width=\"100%\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\">\n");
        //    sb.Append("<tbody><tr><td width=\"250\" align=\"left\" valign=\"middle\">\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/booking-home.png\" style=\"width:90px; height:34px;\" border=\"0\"></td><td align=\"right\">\n");
        //    sb.Append("<img src=\"" + WebsiteStaticData.WebsiteUrl + "assets/images/another-booking.png\" style=\"width:213px; height:34px;\" border=\"0\">\n");
        //    sb.Append("</td></tr></tbody></table></td></tr></tbody></table></td></tr></tbody></table></span></div></div></div></div></section>\n");


        //    return sb.ToString();


        //}



        private string Get_Search_SOAP_Request(FlightFareSearchRQ _searchRQ)
        {
            string query = "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
                      "<soap:Body>" +
                        "<GetLowFares xmlns=\"http://tempuri.org/\">" +
                          "<FligthSearchRQ> <![CDATA[" + SearchXmlRQ(_searchRQ) + "]]></FligthSearchRQ>" +
                        "</GetLowFares>" +
                      "</soap:Body>" +
                    "</soap:Envelope>";
            return query;

        }
        private string SearchXmlRQ(FlightFareSearchRQ _searchRQ)
        {
            string xmlSearchRQ = string.Empty;

            xmlSearchRQ = "<AirFareSearchRQ>" +
          "<Authentication>" +
              //"<CompanyId>" + _searchRQ.CompanyID + "</CompanyId>" +
              "<CompanyId>" + _searchRQ.CompanyID + "</CompanyId>" +
              "<CredentialId>" + _searchRQ.HAP + "</CredentialId>" +
              "<CredentialPassword>" + _searchRQ.HAP_Password + "</CredentialPassword>" +
              "<CredentialType>" + _searchRQ.HAP_Type + "</CredentialType>" +
          "</Authentication>" +
          "<JourneyType>" + _searchRQ.getJourneyType() + "</JourneyType>" +
          "<Segments>" +
              segmentXML(_searchRQ) +
          "</Segments>" +
          "<PaxDetail>" +
              "<NoAdult>" + _searchRQ.Adults + "</NoAdult>" +
              "<NoChild>" + _searchRQ.Children + "</NoChild>" +
              "<NoInfant>" + _searchRQ.Infants + "</NoInfant>" +
          "</PaxDetail>" +
          "<Flexi>" + _searchRQ.FlexiSearch + "</Flexi>" +
          "<Direct>" + (_searchRQ.DirectFlight ? 1 : 0) + "</Direct>" +
          "<Cabin>" +
              "<Class>" + _searchRQ.Get_CabinClass(_searchRQ.CabinClass) + "</Class>" +
          "</Cabin>" +
          "<Airlines>" +
              "<Airline>" + _searchRQ.Airline.AirlineCode + "</Airline>" +
          "</Airlines>" +
      "</AirFareSearchRQ>";
            return xmlSearchRQ;
        }
        private string segmentXML(FlightFareSearchRQ _searchRQ)
        {
            string segments = string.Empty;
            foreach (Segment seg in _searchRQ.Segments)
            {
                string formattedDate = string.Empty ;

                // Check if date is already in dd/MM/yyyy format
                if (DateTime.TryParseExact(seg.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                    // Already in correct format, use as is
                    formattedDate = seg.Date;
                }
                else
                {
                    DateTime dt;
                    if (DateTime.TryParseExact(seg.Date, "dd MMM yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out dt))
                    {
                        formattedDate = dt.ToString("dd/MM/yyyy");
                    }
                }

                segments += "<Segment id='" + seg.ID + "'>" +
                          "<Origin>" + seg.Origin.AirportCode + "</Origin>" +
                          "<Destination>" + seg.Destination.AirportCode + "</Destination>" +
                          "<Date>" + formattedDate.Replace("-","/") + "</Date>" +
                      "</Segment>";
            }
            return segments;
        }
        private Itineraries ParseLowFareResult(string result)
        {
            result = result.Replace(" xmlns=\"http://tempuri.org/\"", "");
            Itineraries Itineraries = new Itineraries();
            TextReader tr = new StringReader(result);
            XDocument doc = XDocument.Load(tr);
            List<Itinerary> oItineraries = new List<Itinerary>();
            int ctr = 0;
            foreach (XElement xItinerary in doc.Element("GetLowFaresResponse").Element("Itineraries").Elements("Itinerary"))
            {
                Itinerary oItin = new Itinerary();
                foreach (XElement node in xItinerary.Elements())
                {
                    switch (node.Name.LocalName)
                    {
                        case "MarkupInfo":
                            oItin.MarkupInfo.Airline = node.Element("Airline")?.Value;
                            oItin.MarkupInfo.Class = node.Element("Class")?.Value;
                            oItin.MarkupInfo.CabinClass = node.Element("CabinClass")?.Value;
                            foreach (XElement node1 in node.Elements())
                            {
                                if (oItin.MarkupInfo == null)
                                    oItin.MarkupInfo = new MarkupInfo();
                                switch (node1.Name.LocalName) // Use switch here instead of case directly
                                {
                                    case "AdultMarkupInfo":
                                        if (oItin.MarkupInfo.AdultMarkupInfo == null)
                                            oItin.MarkupInfo.AdultMarkupInfo = new AdultMarkupInfo();
                                        oItin.MarkupInfo.AdultMarkupInfo.CommisionType = node1.Element("CommisionType")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.CommisionValue = node1.Element("CommisionValue")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.BaseFare = node1.Element("BaseFare")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.Tax = node1.Element("Tax")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.MarkupType = node1.Element("MarkupType")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.MarkupValue = node1.Element("MarkupValue")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.RuleName = node1.Element("RuleName")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.CreatedOn = node1.Element("CreatedOn")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.CreatedBy = node1.Element("CreatedBy")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.NoOfPassanger = node1.Element("NoOfPassanger")?.Value;
                                        oItin.MarkupInfo.AdultMarkupInfo.CalculatedMarkupValue = node1.Element("CalculatedMarkupValue")?.Value;
                                        break;

                                    case "ChildMarkupInfo":
                                        if (oItin.MarkupInfo.ChildMarkupInfo == null)
                                            oItin.MarkupInfo.ChildMarkupInfo = new ChildMarkupInfo();
                                        oItin.MarkupInfo.ChildMarkupInfo.CommisionType = node1.Element("CommisionType")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.CommisionValue = node1.Element("CommisionValue")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.BaseFare = node1.Element("BaseFare")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.Tax = node1.Element("Tax")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.MarkupType = node1.Element("MarkupType")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.MarkupValue = node1.Element("MarkupValue")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.RuleName = node1.Element("RuleName")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.CreatedOn = node1.Element("CreatedOn")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.CreatedBy = node1.Element("CreatedBy")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.NoOfPassanger = node1.Element("NoOfPassanger")?.Value;
                                        oItin.MarkupInfo.ChildMarkupInfo.CalculatedMarkupValue = node1.Element("CalculatedMarkupValue")?.Value;
                                        break;

                                    case "InfantMarkupInfo":
                                        if (oItin.MarkupInfo.InfantMarkupInfo == null)
                                            oItin.MarkupInfo.InfantMarkupInfo = new InfantMarkupInfo();
                                        oItin.MarkupInfo.InfantMarkupInfo.CommisionType = node1.Element("CommisionType")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.CommisionValue = node1.Element("CommisionValue")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.BaseFare = node1.Element("BaseFare")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.Tax = node1.Element("Tax")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.MarkupType = node1.Element("MarkupType")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.MarkupValue = node1.Element("MarkupValue")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.RuleName = node1.Element("RuleName")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.CreatedOn = node1.Element("CreatedOn")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.CreatedBy = node1.Element("CreatedBy")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.NoOfPassanger = node1.Element("NoOfPassanger")?.Value;
                                        oItin.MarkupInfo.InfantMarkupInfo.CalculatedMarkupValue = node1.Element("CalculatedMarkupValue")?.Value;
                                        break;
                                }
                            }
                            break;
                        case "Key":
                            oItin.Key = node.Value;
                            break;
                        case "ApproximateBasePrice":
                            oItin.ApproximateBasePrice = Convert.ToDouble(node.Value);
                            break;
                        case "ApproximateTotalPrice":
                            oItin.ApproximateTotalPrice = Convert.ToDouble(node.Value);
                            break;
                        case "ApproximateCurrency":
                            oItin.ApproximateCurrency = node.Value;
                            break;
                        case "CurrencyExchange":
                            oItin.CurrencyExchange.BaseCurrency = node.Attribute("BaseCurrency").Value;
                            oItin.CurrencyExchange.RequestedCurrency = node.Attribute("RequestedCurrency").Value;
                            oItin.CurrencyExchange.ExchangeRate = Convert.ToDecimal(node.Attribute("ExchangeRate").Value);
                            oItin.Currency = oItin.CurrencyExchange.RequestedCurrency;
                            break;
                        case "Currency":
                            oItin.Currency = node.Value;
                            break;
                        case "FareType":
                            oItin.FareType = node.Value;
                            break;
                        case "IndexNumber":
                            oItin.IndexNumber = ctr++; //Convert.ToInt32(node.Value);
                            break;
                        case "Provider":
                            oItin.Provider = node.Value;
                            break;
                        case "ValCarrier":
                            oItin.ValCarrier = node.Value;
                            break;
                        case "LastTicketingDate":
                            oItin.LastTicketingDate = node.Value;
                            break;
                        case "PCC":
                            oItin.PCC = node.Value;
                            break;

                        case "OfferType":
                            oItin.OfferType = node.Value;
                            break;

                        case "Passengers":
                            SetPassengers(ref oItin, node);
                            break;
                        case "AdultInfo":
                            AdultInfo(ref oItin, node);

                            break;
                        case "ChildInfo":
                            ChildrenInfo(ref oItin, node);
                            break;
                        case "InfantInfo":
                            InfantInfo(ref oItin, node);
                            break;
                        case "FareBasisCodes":
                            oItin.LastTicketingDate = node.Value;
                            break;
                        case "Sectors":
                        case "_Sectors":
                            Sectors(ref oItin, node);
                            break;
                    }
                }
                oItineraries.Add(oItin);
            }
            Itineraries.Items = oItineraries;
            return (Itineraries);

        }
        private string CallFlightService(string RQ, string SOAPActionName)
        {
            //return "";
            HttpWebRequest Request;
            try
            {
                Request = (HttpWebRequest)WebRequest.Create(ConfigurationSettings.AppSettings["FlightBookingEngine"].ToString());
                Request.Credentials = CredentialCache.DefaultCredentials;
                Request.Proxy = null;
                Request.Headers.Add("Accept-Encoding: gzip");
                Request.Headers.Add("SOAPAction: \"http://tempuri.org/" + SOAPActionName + "\"");
                Request.ContentType = "text/xml;charset=UTF-8";
                Request.Method = "POST";
                Stream s = Request.GetRequestStream();
                s.Write(System.Text.Encoding.ASCII.GetBytes(RQ.ToString()), 0, RQ.ToString().Length);

                s.Close();

                XmlDocument XMLdoc = new XmlDocument();
                try
                {
                    HttpWebResponse Response = (HttpWebResponse)Request.GetResponse();
                    Stream compressedStream = Response.GetResponseStream();

                    Stream decompressedStream = null;
                    if (Response.ContentEncoding.ToLower().Contains("gzip"))
                    {
                        decompressedStream = new GZipStream(compressedStream, CompressionMode.Decompress);
                    }
                    else
                    {
                        decompressedStream = compressedStream;
                    }

                    XMLdoc.Load(decompressedStream);

                    XmlNode filteredResponse = XMLdoc.SelectSingleNode("//*[local-name()='Body']/*");

                    return filteredResponse.OuterXml;

                    // return XMLdoc.OuterXml;

                }
                catch (WebException EX)
                {
                    Stream receiveStream = null;

                    if (EX.Response != null)
                    {
                        receiveStream = EX.Response.GetResponseStream();
                        StreamReader streamReader = new StreamReader(receiveStream, Encoding.UTF8);
                        string result = streamReader.ReadToEnd();
                        XmlDocument responseXmlDocument = new XmlDocument();
                        XmlDocument filteredDocument = null;
                        responseXmlDocument.LoadXml(result);
                        XmlNode filteredResponse = responseXmlDocument.SelectSingleNode("//*[local-name()='Body']/*");
                        filteredDocument = new XmlDocument();
                        return filteredResponse.OuterXml;
                    }
                    else
                    {
                        return null;
                    }
                }

            }
            catch (Exception ex)
            {
                return null;
            }


        }
        private void SetPassengers(ref Itinerary oItin, XElement Passengers)
        {

            foreach (XElement node in Passengers.Elements("Passenger"))
            {
                switch (node.Element("PassengerType").Value)
                {
                    case "ADT":
                        AdultInfo(ref oItin, node);
                        break;
                    case "CNN":
                    case "CHD":
                        ChildrenInfo(ref oItin, node);
                        break;
                    case "INF":
                        InfantInfo(ref oItin, node);
                        break;
                }
            }
        }

        private void AdultInfo(ref Itinerary oItin, XElement AdultInfo)
        {
            foreach (XElement node in AdultInfo.Elements())
            {
                switch (node.Name.LocalName)
                {
                    case "NoOfPassenger":
                        oItin.AdultInfo.NoAdult = Convert.ToInt32(node.Value);
                        break;
                    case "BaseFare":
                        oItin.AdultInfo.AdtBFare = Convert.ToDouble(node.Value);
                        break;
                    case "Taxes":
                        oItin.AdultInfo.AdTax = Convert.ToDouble(node.Value);
                        break;
                    case "MarkUp":
                        oItin.AdultInfo.MarkUp = Convert.ToDouble(node.Value);
                        break;
                    case "Commission":
                        oItin.AdultInfo.Commission = Convert.ToDouble(node.Value);
                        break;
                    case "Safi":
                        oItin.AdultInfo.Safi = Convert.ToDouble(node.Value);
                        break;
                }
            }
        }

        private void ChildrenInfo(ref Itinerary oItin, XElement ChildrenInfo)
        {
            foreach (XElement node in ChildrenInfo.Elements())
            {
                switch (node.Name.LocalName)
                {
                    case "NoOfPassenger":
                        oItin.ChildInfo.NoChild = Convert.ToInt32(node.Value);
                        break;
                    case "BaseFare":
                        oItin.ChildInfo.ChdBFare = Convert.ToDouble(node.Value);
                        break;
                    case "Taxes":
                        oItin.ChildInfo.CHTax = Convert.ToDouble(node.Value);
                        break;
                    case "MarkUp":
                        oItin.ChildInfo.MarkUp = Convert.ToDouble(node.Value);
                        break;
                    case "Commission":
                        oItin.ChildInfo.Commission = Convert.ToDouble(node.Value);
                        break;
                    case "Safi":
                        oItin.ChildInfo.Safi = Convert.ToDouble(node.Value);
                        break;
                }
            }
        }

        private void InfantInfo(ref Itinerary oItin, XElement InfantInfo)
        {
            foreach (XElement node in InfantInfo.Elements())
            {
                switch (node.Name.LocalName)
                {
                    case "NoOfPassenger":
                        oItin.InfantInfo.NoInfant = Convert.ToInt32(node.Value);
                        break;
                    case "BaseFare":
                        oItin.InfantInfo.InfBFare = Convert.ToDouble(node.Value);
                        break;
                    case "Taxes":
                        oItin.InfantInfo.InTax = Convert.ToDouble(node.Value);
                        break;
                    case "MarkUp":
                        oItin.InfantInfo.MarkUp = Convert.ToDouble(node.Value);
                        break;
                    case "Commission":
                        oItin.InfantInfo.Commission = Convert.ToDouble(node.Value);
                        break;
                    case "Safi":
                        oItin.InfantInfo.Safi = Convert.ToDouble(node.Value);
                        break;
                }
            }
        }
        private void Sectors(ref Itinerary oItin, XElement Sectors)
        {

            foreach (XElement nodeSector in Sectors.Elements("Sector"))
            {
                Itinerary_Sector oISector = new Itinerary_Sector();
                foreach (XElement node in nodeSector.Elements())
                {
                    switch (node.Name.LocalName)
                    {
                        case "AirV":
                            oISector.AirV = node.Value;
                            break;
                        case "AirlineLogoPath":
                            oISector.AirlineLogoPath = node.Value;
                            break;
                        case "Class":
                            oISector.Class = node.Value;
                            break;
                        case "CabinClass":
                            CabinCalss(ref oISector, node);
                            break;
                        case "NoSeats":
                            oISector.NoSeats = Convert.ToInt16(node.Value);
                            break;
                        case "FltNum":
                            oISector.FltNum = node.Value;
                            break;
                        case "Departure":
                            Departure(ref oISector, node);
                            break;
                        case "Arrival":
                            Arrival(ref oISector, node);
                            break;
                        case "EquipType":
                            oISector.EquipType = node.Value;
                            break;
                        case "ElapsedTime":
                            oISector.ElapsedTime = node.Value;
                            break;
                        case "ActualTime":
                            oISector.ActualTime = node.Value;
                            break;
                        case "TechStopOver":
                            oISector.TechStopOver = Convert.ToInt16(node.Value);
                            break;
                        case "Status":
                            oISector.Status = node.Value;
                            break;
                        case "IsReturn":
                            oISector.IsReturn = Convert.ToBoolean(node.Value);
                            break;
                        case "OptrCarrier":
                            oISector.OptrCarrier = node.Value;
                            break;
                        case "OptrCarrierDes":
                            oISector.OptrCarrierDes = node.Value;
                            break;
                        case "MrktCarrier":
                            oISector.MrktCarrier = node.Value;
                            break;
                        case "MrktCarrierDes":
                            oISector.MrktCarrierDes = node.Value;
                            break;
                        case "BaggageInfo":
                            oISector.BaggageInfo = node.Value;
                            break;
                        case "TransitTime":
                            oISector.TransitTime = node.Value;
                            break;
                        case "Key":
                            oISector.Key = node.Value;
                            break;
                        case "Distance":
                            oISector.Distance = node.Value;
                            break;
                        case "ETicket":
                            oISector.ETicket = node.Value;
                            break;
                        case "ChangeOfPlane":
                            oISector.ChangeOfPlane = node.Value;
                            break;
                        case "ParticipantLevel":
                            oISector.ParticipantLevel = node.Value;
                            break;
                        case "OptionalServicesIndicator":
                            oISector.OptionalServicesIndicator = Convert.ToBoolean(node.Value);
                            break;
                        case "AvailabilitySource":
                            oISector.AvailabilitySource = node.Value;
                            break;
                        case "Group":
                            oISector.Group = node.Value;
                            break;
                        case "LinkAvailability":
                            oISector.LinkAvailability = node.Value;
                            break;
                        case "PolledAvailabilityOption":
                            oISector.PolledAvailabilityOption = node.Value;
                            break;
                    }
                }
                oItin.Sectors.Add(oISector);
            }
        }

        private void CabinCalss(ref Itinerary_Sector oItin, XElement CClass)
        {
            foreach (XElement node in CClass.Elements())
            {
                switch (node.Name.LocalName)
                {
                    case "Name":
                        oItin.CabinClass.Name = node.Value;
                        break;
                }
            }
        }

        private void Departure(ref Itinerary_Sector oItin, XElement Dept)
        {
            foreach (XElement node in Dept.Elements())
            {
                switch (node.Name.LocalName)
                {
                    case "AirportCode":
                        oItin.Departure.AirportCode = node.Value;
                        break;
                    case "AirportName":
                        oItin.Departure.AirportName = node.Value;
                        break;
                    case "AirportCityCode":
                        oItin.Departure.AirportCityCode = node.Value;
                        break;

                    case "AirportCityName":
                        oItin.Departure.AirportCityName = node.Value;
                        break;

                    case "AirportCountryCode":
                        oItin.Departure.AirportCountryCode = node.Value;
                        break;
                    case "AirportCountryName":
                        oItin.Departure.AirportCountryName = node.Value;
                        break;

                    case "GeoLocation":
                        oItin.Departure.GeoLocation = node.Value;
                        break;
                    case "Terminal":
                        oItin.Departure.Terminal = node.Value;
                        break;
                    case "Date":
                        oItin.Departure.DateTimeStamp = node.Value;
                        //oItin.Departure.Day = Convert.ToDateTime(node.Value).ToString("ddd");
                        break;
                    case "Time":
                        oItin.Departure.Time = node.Value;
                        break;
                    case "DateTimeStamp":
                        oItin.Departure.DateTimeStamp = node.Value;
                        break;
                }
            }
        }

        private void Arrival(ref Itinerary_Sector oItin, XElement Ariv)
        {
            foreach (XElement node in Ariv.Elements())
            {
                switch (node.Name.LocalName)
                {
                    case "AirportCode":
                        oItin.Arrival.AirportCode = node.Value;
                        break;
                    case "AirportName":
                        oItin.Arrival.AirportName = node.Value;
                        break;
                    case "AirportCityCode":
                        oItin.Arrival.AirportCityCode = node.Value;
                        break;

                    case "AirportCityName":
                        oItin.Arrival.AirportCityName = node.Value;
                        break;

                    case "AirportCountryCode":
                        oItin.Arrival.AirportCountryCode = node.Value;
                        break;
                    case "AirportCountryName":
                        oItin.Arrival.AirportCountryName = node.Value;
                        break;
                    case "GeoLocation":
                        oItin.Arrival.GeoLocation = node.Value;
                        break;
                    case "Terminal":
                        oItin.Arrival.Terminal = node.Value;
                        break;
                    case "Date":
                        oItin.Arrival.DateTimeStamp = node.Value;
                        break;
                    case "Time":
                        oItin.Arrival.Time = node.Value;
                        break;
                    case "DateTimeStamp":
                        oItin.Arrival.DateTimeStamp = node.Value;
                        break;
                }
            }
        }
    }
}
