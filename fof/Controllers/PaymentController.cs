using DataModel;
using Elmah.ContentSyndication;
using fof.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Web.Hosting;
using System.Web.Mvc;

namespace fof.Controllers
{
    public class PaymentController : Controller
    {
        common com = new common();
        Payments pricingpax = new Payments();
        string guid = "";
        string MarkupInfoJson = "";
        private static readonly HttpClient client;
        private static readonly MemoryCache _cache = MemoryCache.Default;
        private const string TokenCacheKey = "ApiAuthToken";
        static PaymentController()
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            client = new HttpClient(handler);
            client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate");
        }
        public ActionResult Index()
        {

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            passengerSearchDetails paxSearchResult = new passengerSearchDetails();
            guid = Request.QueryString.Get("fID");
            paxSearchResult = SearchAsynch.GetPaxDetails(guid);

            SearchDetails SearchDetails = null;
            SearchDetails = paxSearchResult.SearchDetails;

            if (SearchDetails == null)
            {
                try
                {

                    string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + guid + ".txt");


                    if (System.IO.File.Exists(fileUrl))
                    {
                        string result = System.IO.File.ReadAllText(fileUrl);
                        System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                        jsSerializer.MaxJsonLength = Int32.MaxValue;
                        SearchDetails = jsSerializer.Deserialize<SearchDetails>(result);
                        SearchDetails.SetCurrentSession(guid, SearchDetails);
                        //camp = SearchDetails.flightFareSearchRQ.HAP;
                        pricingpax.Hap = SearchDetails.flightFareSearchRQ.HAP;
                    }

                }
                catch (Exception nx)
                {
                    // ErrorSignal.FromCurrentContext().Raise(nx);
                }
            }
            SearchDetails.IndexNo = Convert.ToInt32(Request.QueryString.Get("inx"));
            SearchDetails.Provider = Request.QueryString.Get("Provider").ToString();
            pricingpax.Hap = SearchDetails.flightFareSearchRQ.HAP;
            pricingpax.hdnResultId = guid;
            if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Result/" + (guid) + ".txt")))
            {
                System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                jsSerializer.MaxJsonLength = Int32.MaxValue;
                Itineraries items = jsSerializer.Deserialize<Itineraries>(System.IO.File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Result/" + (guid) + ".txt")));

                SearchDetails.Itinerary = (from Itinerary i in items.Items
                                           where i.IndexNumber == SearchDetails.IndexNo && i.Provider == SearchDetails.Provider
                                           select i).ToList()[0];


                pricingpax.PricingSummary = pricingSummary(SearchDetails.Itinerary, SearchDetails);
                #region Page Track
                pricingpax.RefBooking = SearchDetails.BookingID;
                PageTracker oTrack = new PageTracker();
                StringBuilder sb = new StringBuilder();
                sb.Append("Airline = " + SearchDetails.Itinerary.Sectors[0].AirV);
                sb.Append("; Class = " + SearchDetails.Itinerary.Sectors[0].Class);
                sb.Append("; PaxType = " + "Adult");
                try
                {
                    sb.Append("; BaseFare = " + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare)));
                }
                catch { sb.Append("; BaseFare = NA"); }
                sb.Append("; Taxes = " + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax)));
                sb.Append("; Markup = " + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.MarkUp)));
                try
                {
                    sb.Append("; Total = " + ((Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax)) + (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.MarkUp))).ToString("f2"));
                }
                catch { sb.Append("; Total = NA"); }
                sb.Append("; No of Pax: " + "Adult = " + SearchDetails.Itinerary.AdultInfo.NoAdult + "; Child = " + SearchDetails.Itinerary.ChildInfo.NoChild + "; Infant = " + SearchDetails.Itinerary.InfantInfo.NoInfant);

                sb.Append("; All Total" + (Convert.ToDouble(SearchDetails.Itinerary.GrandTotal)));
                if (SearchDetails.Itinerary.MarkupInfo.InfantMarkupInfo != null || SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo != null || SearchDetails.Itinerary.MarkupInfo.ChildMarkupInfo != null)
                {
                    MarkupInfoJson = JsonConvert.SerializeObject(SearchDetails.Itinerary.MarkupInfo);
                }
                oTrack.PageTrack(System.Web.HttpContext.Current, SearchDetails.Itinerary.Sectors[0].Departure.AirportCityCode,
                    SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode, SearchDetails.flightFareSearchRQ.Segments[0].Date,// OLD SearchDetails.Itinerary.Sectors[0].Departure.DateTimeStamp
                    SearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip ? SearchDetails.flightFareSearchRQ.Segments[1].Date : "",
                    SearchDetails.flightFareSearchRQ.HAP, sb.ToString(), SearchDetails.flightFareSearchRQ.CompanyID, guid, "", MarkupInfoJson);

                //string sdetails = JsonConvert.SerializeObject(SearchDetails);
                //string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + guid.ToString() + ".txt");
                //ReadWriteFile.SaveFile(filePath, sdetails);
                #endregion
            }
            pricingpax.SearchDetails = SearchDetails;
            return View(pricingpax);
        }
        private string pricingSummary(Itinerary itin, SearchDetails SearchDetails)
        {
            var Adult = fof.Models.UTM.FCcontentEN.Adult;
            var Child = fof.Models.UTM.FCcontentEN.Child;
            var infant = fof.Models.UTM.FCcontentEN.infant;
            var TotalPrice = fof.Models.UTM.FCcontentEN.TotalPrice;
            var ExchangeCurrency = "";

            if (pricingpax.Hap.ToLower().Contains("ffc_vj"))
            {
                Adult = fof.Models.UTM.FCcontentSPN.Adult;
                Child = fof.Models.UTM.FCcontentSPN.Child;
                infant = fof.Models.UTM.FCcontentSPN.infant;
                TotalPrice = fof.Models.UTM.FCcontentSPN.TotalPrice;
                ExchangeCurrency = SearchDetails.ExchangeCurrency;
            }

            double perAdt = (Convert.ToDouble(itin.AdultInfo.AdtBFare)) + (Convert.ToDouble(itin.AdultInfo.AdTax)) + (Convert.ToDouble(itin.AdultInfo.MarkUp)) + (Convert.ToDouble(itin.AdultInfo.Commission)) + (Convert.ToDouble(itin.AdultInfo.Safi));
            double perChd = (Convert.ToDouble(itin.ChildInfo.ChdBFare)) + (Convert.ToDouble(itin.ChildInfo.CHTax)) + (Convert.ToDouble(itin.ChildInfo.MarkUp)) + (Convert.ToDouble(itin.ChildInfo.Commission)) + (Convert.ToDouble(itin.ChildInfo.Safi));
            double perInf = (Convert.ToDouble(itin.InfantInfo.InfBFare)) + (Convert.ToDouble(itin.InfantInfo.InTax)) + (Convert.ToDouble(itin.InfantInfo.MarkUp)) + (Convert.ToDouble(itin.InfantInfo.Commission)) + (Convert.ToDouble(itin.InfantInfo.Safi));

            double totalBaseFare = (itin.AdultInfo.NoAdult * perAdt) + (itin.ChildInfo.NoChild * perChd) + (itin.InfantInfo.NoInfant * perInf);
            int totalTravellers = itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant;

            // Calculate Fee & Surcharges (Tax + MarkUp + Commission + Safi)
            double feeSurcharges = 0;

            double adultFee = Convert.ToDouble(itin.AdultInfo.AdTax) + Convert.ToDouble(itin.AdultInfo.MarkUp) + Convert.ToDouble(itin.AdultInfo.Commission) + Convert.ToDouble(itin.AdultInfo.Safi);
            double childFee = Convert.ToDouble(itin.ChildInfo.CHTax) + Convert.ToDouble(itin.ChildInfo.MarkUp) + Convert.ToDouble(itin.ChildInfo.Commission) + Convert.ToDouble(itin.ChildInfo.Safi);
            double infantFee = Convert.ToDouble(itin.InfantInfo.InTax) + Convert.ToDouble(itin.InfantInfo.MarkUp) + Convert.ToDouble(itin.InfantInfo.Commission) + Convert.ToDouble(itin.InfantInfo.Safi);

            feeSurcharges = (itin.AdultInfo.NoAdult * adultFee) + (itin.ChildInfo.NoChild * childFee) + (itin.InfantInfo.NoInfant * infantFee);

            double totalAmount = Convert.ToDouble(itin.GrandTotal);

            double totalMarkup = (itin.AdultInfo.NoAdult * Convert.ToDouble(itin.AdultInfo.MarkUp)) + (itin.ChildInfo.NoChild * Convert.ToDouble(itin.ChildInfo.MarkUp)) + (itin.InfantInfo.NoInfant * Convert.ToDouble(itin.InfantInfo.MarkUp));

            double iataFare = totalAmount - totalMarkup;

            double baggageAmount = Math.Max(
     0,
     Math.Round(totalAmount * 0.03, 2)
 );

            double refundFare = Math.Round(totalAmount * 0.05, 2);

            int pounds = (int)refundFare;
            int pence = (int)((refundFare - pounds) * 100);

            string PricingSummary = $@"

        <div class='sidebar_faresummary' id='stickyboxy'>
            <div class='_fltreview_heading'>Fare Summary</div>
            <div>
                <div class='_fareBox'>
                    <ul class='list cmnone'>
                        <li>
                            <div class='_row'>
                                <span class='_left cursor-pointer under-link' data-toggle='collapse' data-target='#ShowBaseFareDt' aria-expanded='true' aria-controls='ShowBaseFareDt'>
                                    <span class='title'>Base Fare</span>
                                    <span class='gray-light'>({totalTravellers} Travellers)</span>
                                    <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'><path d='M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z' /><path fill='none' d='M0 0h24v24H0V0z' /></svg>
                                </span>
                                <span class='_right price'>{itin.CurrencySymble}{Math.Round(totalBaseFare, 2)}</span>
                            </div>
                            <div class='collapse show' id='ShowBaseFareDt'>
                                <div class='FareBrakup _row '>
                                    <span class='title'>Adult x {itin.AdultInfo.NoAdult}</span>
                                    <span class='_right price'>{itin.CurrencySymble}{Math.Round(itin.AdultInfo.NoAdult * perAdt, 2)}</span>
                                </div>";

            if (itin.ChildInfo.NoChild > 0)
            {
                PricingSummary += $@"
                                <div class='FareBrakup _row '>
                                    <span class='title'>Child x {itin.ChildInfo.NoChild}</span>
                                    <span class='_right price'>{itin.CurrencySymble}{Math.Round(itin.ChildInfo.NoChild * perChd, 2)}</span>
                                </div>";
            }

            if (itin.InfantInfo.NoInfant > 0)
            {
                PricingSummary += $@"
        <div class='FareBrakup _row '>
            <span class='title'>Infant x {itin.InfantInfo.NoInfant}</span>
            <span class='_right price'>{itin.CurrencySymble}{Math.Round(itin.InfantInfo.NoInfant * perInf, 2)}</span>
        </div>";
            }

            //            PricingSummary += $@"
            //    <div class='FareBrakup _row' id='refundFareRow' >
            //        <span class='title'>Refund x <span id='refundPaxCount'></span></span>
            //        <span class='_right price' id='refundFareAmount'>{itin.CurrencySymble}0.00</span>
            //    </div>
            //<div class='FareBrakup _row' id='baggageFareRow' >
            //    <span class='title'>Baggage</span>
            //    <span class='_right price' id='baggageFareAmount'>{itin.CurrencySymble}0.00</span>
            //</div>";

            PricingSummary += $@"
                            </div>
                        </li>
                        <li class='youpay'>
                            <div class='_row'>
                                <span class='title_bold'>Total Amount:</span>
                                <span class='TotalPayable' id='totalAmountText' data-base-total='{Math.Round(totalAmount, 2)}' data-pax-count='{totalTravellers}' data-baggage-amount='{baggageAmount}'>{itin.CurrencySymble}{Math.Round(totalAmount, 2)}</span>
                            </div>
                        </li>
                    </ul>
                </div>
            </div>
            <div class='btn-make-payment'>
                <button class='btn' onclick='return validatePaxDetails();'>Payment</button>
            </div>
      
    </div>";

            return PricingSummary;
        }
        [HttpPost]
        //[ValidateAntiForgeryToken()]
        public async Task<ActionResult> SavePaymentDetailsInAsync(string Add1, string Add2, string City, string Country, string Postal, string State, string CardholderName, string CardNo, string cvc, string ExpMonth, string expYear, string RefBooking, string hdnResultId)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            passengerSearchDetails paxSearchResult = new passengerSearchDetails();
            SearchDetails SearchDetails = null;

            paxSearchResult = SearchAsynch.GetPaxDetails(hdnResultId);

            //SearchDetails = SearchDetails.Current(formSessionInfo["hdnResultId"]);
            SearchDetails SearchDetailsnew = null;
            SearchDetailsnew = paxSearchResult.SearchDetails;

            bool mailsent6 = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1, "Booking Card Details - " + RefBooking, cardDetails(RefBooking, Add1, Add2, City, Country, Postal, State, CardholderName, CardNo, cvc, ExpMonth, expYear), "", "hrishi@Cloudtrip.us");

            paxSearchResult.PricingSummary = null;
            paxSearchResult.adultcount = null;
            paxSearchResult.chindcount = null;
            paxSearchResult.fares = null;
            paxSearchResult.hdnResultId = hdnResultId;
            paxSearchResult.infantcount = null;
            paxSearchResult.ItineraryPricingDetails = null;
            paxSearchResult.paxcount = null;
            paxSearchResult.PricingDetails = null;
            paxSearchResult.PricingSummaryU = null;
            paxSearchResult.PricingSummary_2 = null;
            paxSearchResult.SearchAgain = null;
            paxSearchResult.totalAmount = null;
            paxSearchResult.totalCharge = null;
            var status = "";
            var hidGUID = "Error";
            try
            {

                hidGUID = hdnResultId;

                try
                {
                    string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + hidGUID + ".txt");

                    if (System.IO.File.Exists(fileUrl))
                    {
                        string result = System.IO.File.ReadAllText(fileUrl);
                        System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                        jsSerializer.MaxJsonLength = Int32.MaxValue;
                        SearchDetails = jsSerializer.Deserialize<SearchDetails>(result);
                        SearchDetails.flightFareSearchRQ = SearchDetailsnew.flightFareSearchRQ;
                        SearchDetails.SetCurrentSession(hidGUID, SearchDetails);
                        paxSearchResult.SearchDetails = SearchDetails;
                    }

                }
                catch (Exception nx)
                {
                    status = "Not saved";
                    string filerrPath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentError/" + hidGUID + ".txt");
                    ReadWriteFile.SaveFile(filerrPath, Convert.ToString(nx));
                }


                string sdetails = JsonConvert.SerializeObject(paxSearchResult.SearchDetails);
                string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentPageResult/" + hidGUID + ".txt");
                ReadWriteFile.SaveFile(filePath, sdetails);

                paxSearchResult.SearchDetails.NameOnCard = CardholderName;
                paxSearchResult.SearchDetails.CardNumber = CardNo;
                paxSearchResult.SearchDetails.CardExpireMonth = ExpMonth;
                paxSearchResult.SearchDetails.CardExpireYear = expYear;
                paxSearchResult.SearchDetails.CardCVV = cvc;

                paxSearchResult.SearchDetails.Address1 = Add1;
                paxSearchResult.SearchDetails.Address2 = Add2;
                paxSearchResult.SearchDetails.City = City;
                paxSearchResult.SearchDetails.PostalCode = Postal;
                paxSearchResult.SearchDetails.Country = Country;

                try
                {
                    string sdetailss = JsonConvert.SerializeObject(paxSearchResult.SearchDetails);
                    string filePathh = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentDetails/" + hidGUID + ".txt");
                    ReadWriteFile.SaveFile(filePathh, sdetailss);
                }
                catch (Exception ex)
                {
                    status = "Not saved";
                    string filerrPath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentError/" + hidGUID + ".txt");
                    ReadWriteFile.SaveFile(filerrPath, Convert.ToString(ex));
                }

                try
                {

                    //bool mailsent6 = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1, "Booking Card Details - " + paxSearchResult.SearchDetails.BookingID, cardDetails(paxSearchResult.SearchDetails.BookingID, Add1, Add2, City, Country, Postal, CardholderName, CardNo, cvc, ExpMonth, expYear), "", "hrishi@Cloudtrip.us");

                    FlightsBL bFl = new FlightsBL();
                    GetSetDatabase _SaveInDB = new GetSetDatabase();
                    //SearchDetails SearchDetails = SearchDetails.Current(hidGUID);
                    var ExpriryE = $"{expYear}/{ExpMonth}";
                    var Fulladdresss = $"{Add1},{Add2}";
                    var Trsid = GetSetDatabase.GenerateIDs("TRS");

                    _SaveInDB._SavePaymentDetail(paxSearchResult.SearchDetails.BookingID, CardNo, CardholderName, cvc, ExpriryE, Fulladdresss, City, State, Country, Postal, Trsid, SearchDetails.Itinerary.GrandTotal.ToString(), SearchDetails.Itinerary.Currency, SearchDetails.DocketID, SearchDetails.EmailID);
                    _SaveInDB._SavePaymentDetailmaster(paxSearchResult.SearchDetails.BookingID, "Card", "OK", SearchDetails.Itinerary.Currency, SearchDetails.Itinerary.GrandTotal.ToString(), Fulladdresss, City, State, Country, Postal, Trsid);
                    //bool mailsent = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, paxSearchResult.SearchDetails.EmailID, "Booking Confirm - " + paxSearchResult.SearchDetails.BookingID, bFl.BookingDetailsAsync(hidGUID), "", "");

                    string ssdetails = JsonConvert.SerializeObject(paxSearchResult.SearchDetails);
                    string ffilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + hidGUID + ".txt");
                    ReadWriteFile.SaveFile(ffilePath, ssdetails);
                    status = "Success";
                }
                catch (Exception ex)
                {
                    status = "Not saved";
                    string fileePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentError/" + hidGUID + ".txt");
                    ReadWriteFile.SaveFile(fileePath, Convert.ToString(ex));
                }



            }

            catch (Exception ex)
            {
                status = "Not saved";
                string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/PaymentError/" + hidGUID + ".txt");
                ReadWriteFile.SaveFile(filePath, Convert.ToString(ex));
            }

            return Json(status, JsonRequestBehavior.AllowGet);
        }
        private string cardDetails(string BookingID, string Add1, string Add2, string City, string Country, string Postal, string State, string CardholderName, string CardNo, string cvc, string ExpMonth, string expYear)
        {
            return @"<table class='table'>    <tbody>" +
                 "<tr>" +
                        "<td>Booking Ref</td>" +
                        "<td>" + BookingID + "</td>" +
                        "<td></td>" +
                        "<td></td>" +
                      "</tr>" +

                      "<tr>" +
                        "<td>Card Holder</td><td>:</td>" +
                        "<td>" + CardholderName + "</td>" +
                        "</tr><tr><td>Card No.</td><td>:</td>" +
                        "<td>" + CardNo + "</td>" +
                      "</tr><tr>" +
                        "<td>Cvc</td><td>:</td>" +
                        "<td>" + cvc + "</td>" +
                        "</tr><tr><td>Exp Date</td><td>:</td>" +
                        "<td>" + ExpMonth + "/" + expYear + "</td>" +
                      "</tr><tr>" +
                        "<td>Add 1</td><td>:</td>" +
                        "<td> " + Add1 + "</td>" +
                        "</tr><tr><td>Add 2</td><td>:</td>" +
                        "<td>" + Add2 + "</td>" +
                      "</tr>" +
                       "<tr><td>State</td><td>:</td>" +
                        "<td>" + State + "</td>" +
                      "</tr>" +
                       "<tr>" +
                        "<td>City/Country</td><td>:</td>" +
                        "<td>" + City + "/" + Country + "</td>" +
                        "</tr>" +
                        "<tr><td>Postal</td><td>:</td>" +
                        "<td>" + Postal + "</td>" +
                      "</tr>" +
                    "</tbody>" +
                  "</table>";

        }
        public ActionResult addservice()
        {
            return View();
        }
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

        #region Aviate Match Itin
        public void StoreUniqueId(HttpResponseBase response, string key, string uniqueId)
        {
            HttpCookie cookie = new HttpCookie(key, uniqueId)
            {
                Expires = DateTime.Now.AddDays(2)
            };
            response.Cookies.Add(cookie);
        }
        [HttpPost]
        public async Task<ActionResult> SaveUpgradeFare(string FareType, string Fare, int DocketID)
        {
            string status = "";
            try
            {
                GetSetDatabase _SaveInDB = new GetSetDatabase();
                bool statu = _SaveInDB.SaveUpgradeFare(FareType, Fare, DocketID);

                StoreUniqueId(Response, "AddOnAmount" + DocketID, Fare.ToString());
                StoreUniqueId(Response, "Type" + DocketID, FareType.ToString());
                status = "saved";
            }
            catch (Exception)
            {
                status = "Not saved";
                throw;
            }
            return Json(status, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetAviateResponse(string inx, string Provider, string id)
        {
            //string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchRequest/5de469a3-6477-4191-a27d-1d58b6b69383.txt");
            Task.Run(() =>
            {
                try
                {
                    ProcessAviateResponse(inx, Provider, id);
                }
                catch (Exception ex)
                {
                    // Log Error
                }
            });

            return Json("Started", JsonRequestBehavior.AllowGet);
        }

        private void ProcessAviateResponse(string inx, string Provider, string id)
        {
            //string fileUrl = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchRequest/" + id + ".txt");
            string fileUrl = HostingEnvironment.MapPath("~/App_Data/SearchRequest/" + id + ".txt");

            var searchData = new searchengine();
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
                        searchData = jsSerializer.Deserialize<searchengine>(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception
                }
            }

            string flightRequest = $@"{{
                ""ReqSearchFares"": {{
                    ""Search"": {{
                        ""SessionID"": ""FSPFFC56756"",
                        ""Origin"": ""{GetAirport(searchData.TxtFlyingFrom)}"",
                        ""Destination"": ""{GetAirport(searchData.TxtGoingTo)}"",
                        ""DepartDate"": ""{searchData.TxtDepartureDatee}"",
                        ""ReturnDate"": ""{searchData.TxtReturnDatee}"",
                        ""Adult"": ""{searchData.AdultPaxCount}"",
                        ""Child"": ""{searchData.ChildPaxCount}"",
                        ""Infant"": ""{searchData.InfantLapPaxCount}"",
                        ""CabinClass"": ""F"",
                        ""Direct"": ""false"",
                        ""JourneyType"": ""{searchData.hdnTripType}"",
                        ""IsFlexible"": ""false"",
                        ""Airlines"": """",
                        ""Currency"": ""USD"",
                        ""Company"": ""GFS"",
                        ""MSource"": ""GFS_UK""
                    }},
                    ""Authentication"": {{
                        ""AuthCode"": ""6894963656""
                    }}
                }}
            }}";

            Root myRequest = JsonConvert.DeserializeObject<Root>(flightRequest);

            string cacheKey = BuildCacheKey(flightRequest);
            var cache = MemoryCache.Default;
            var itineraries = cache.Get(cacheKey) as List<ct.Models.CommonFormat.Itinerary>;

            SearchDetails SearchDetails = new SearchDetails();
            SearchDetails.IndexNo = Convert.ToInt32(inx);
            SearchDetails.Provider = Provider;

            FindLowFares(myRequest, SearchDetails, id);

            try
            {
                string sdetails = JsonConvert.SerializeObject(itineraries, Formatting.Indented);
                string folderPath = HostingEnvironment.MapPath("~/App_Data/AviateResult/");
                string filePath = Path.Combine(folderPath, cacheKey.Replace("lowfares:", "").ToString() + ".txt");

                // Ensure directory exists
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                ReadWriteFile.SaveFile(filePath, sdetails);
            }
            catch (Exception)
            {
                throw;
            }
            string status = "Done";
        }
        private static string BuildCacheKey(string json)
        {
            var minified = JsonConvert.SerializeObject(JToken.Parse(json), Formatting.None);

            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(minified));
                // Hex without dashes, lowercase
                return "lowfares:" + BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }
        public async void FindLowFares(Root flightFare, SearchDetails SearchDetails, string id)
        {
            string cachedData = HttpRuntime.Cache[id] as string;
            try
            {
                if (string.IsNullOrEmpty(cachedData))
                {

                    string Token = await GetAuthTokenAsync();
                    var SubscriptionKey = "18d8651dd1334da1a2e9575321a9cfc8";
                    var client = new HttpClient();
                    var request = new HttpRequestMessage(HttpMethod.Post,
                        "https://api.travelInnovationgroup.com/Book/v7/api/Flight/FindLowFares");

                    request.Headers.Add("Authorization", $"Bearer {Token}");
                    request.Headers.Add("Ocp-Apim-Subscription-Key", SubscriptionKey);
                    request.Headers.Add("Cookie", "tig-identity=1756121198.079.1457.409155|ce38ab48bd96b02a890f3bf2944b89df");

                    // Helper function to parse date with multiple formats
                    string ParseDate(string dateString)
                    {
                        if (string.IsNullOrEmpty(dateString))
                            return null;

                        string[] formats = { "MM/dd/yyyy", "M/d/yyyy", "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" };
                        DateTime parsedDate;

                        foreach (string format in formats)
                        {
                            if (DateTime.TryParseExact(dateString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                            {
                                return parsedDate.ToString("yyyy-MM-dd");
                            }
                        }

                        // Fallback
                        if (DateTime.TryParse(dateString, out parsedDate))
                            return parsedDate.ToString("yyyy-MM-dd");

                        return DateTime.Now.ToString("yyyy-MM-dd");
                    }

                    // ✨ Use the helper function
                    string depDate = ParseDate(flightFare.ReqSearchFares.Search.DepartDate);
                    string arrDate = !string.IsNullOrEmpty(flightFare.ReqSearchFares.Search.ReturnDate)
                        ? ParseDate(flightFare.ReqSearchFares.Search.ReturnDate)
                        : depDate;

                    // ✨ JSON body create
                    string TripType = flightFare.ReqSearchFares.Search.JourneyType == "R" ? "Return" : "OneWay";

                    string json = $@"
            {{
                ""FlightRequestType"": ""{TripType}"",
                ""RequestedFlights"": [
                    {{
                        ""DepartureLocation"": {{
                            ""AirportId"": ""{flightFare.ReqSearchFares.Search.Origin}""
                        }},
                        ""ArrivalLocation"": {{
                            ""AirportId"": ""{flightFare.ReqSearchFares.Search.Destination}""
                        }},
                        ""DepartureDateTime"": ""{depDate}"",
                        ""RequestedCabins"": [
                            {{
                                ""CabinId"": ""{flightFare.ReqSearchFares.Search.CabinClass}""
                            }}
                        ]
                    }}{(flightFare.ReqSearchFares.Search.JourneyType == "R" ? $@",
                    {{
                        ""DepartureLocation"": {{
                            ""AirportId"": ""{flightFare.ReqSearchFares.Search.Destination}""
                        }},
                        ""ArrivalLocation"": {{
                            ""AirportId"": ""{flightFare.ReqSearchFares.Search.Origin}""
                        }},
                        ""DepartureDateTime"": ""{arrDate}"",
                        ""RequestedCabins"": [
                            {{
                                ""CabinId"": ""{flightFare.ReqSearchFares.Search.CabinClass}""
                            }}
                        ]
                    }}" : "")}
                ],
                ""PassengerCount"": {{
                    ""PassengerTypeCount"": {{
                        ""ADT"": {flightFare.ReqSearchFares.Search.Adult},
                        ""CHD"": {flightFare.ReqSearchFares.Search.Child},
                        ""INF"": {flightFare.ReqSearchFares.Search.Infant}
                    }},
                    ""AdultAges"": []
                }},
                ""FareTypes"": [
                    ""ITR"",
                    ""PBL""
                ],    
                ""IncludeTaxes"": true,
                ""IncludeFees"": true,
                ""IncludeBaggageOnlyFares"": false,
                ""IncludeSemiDeferredFares"": false,
                ""IncludeAlternateRoutes"": false,
                ""IncludeCorporateFares"": false,
                ""IncludeInstantTicketingFares"": false
            }}";

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    request.Content = content;
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    Console.WriteLine(await response.Content.ReadAsStringAsync());

                    var data = await response.Content.ReadAsStringAsync();

                    // Deserialize the InfiniteAPI response
                    var infiniteAPIViewModel = JsonConvert.DeserializeObject<InfiniteAPIViewModel>(data);

                    // Create container
                    var itineraries = new List<ct.Models.CommonFormat.Itinerary>();

                    int index = 1;

                    if (infiniteAPIViewModel.LowFareResult != null && infiniteAPIViewModel.LowFareResult.Recommendations.Count() > 0)
                    {
                        foreach (var rec in infiniteAPIViewModel.LowFareResult.Recommendations) // rec = your recommendation object
                        {
                            var adult = rec.Passengers.FirstOrDefault(p => p.RequestedTypeId == "ADT");
                            var child = rec.Passengers.FirstOrDefault(p => p.RequestedTypeId == "CHD");
                            var infant = rec.Passengers.FirstOrDefault(p => p.RequestedTypeId == "INF");

                            //var flights = new List<API.Models.Flight>();
                            //var routeCombo = rec.RouteCombinations.First(); 
                            var BaggageAllowance = rec.Passengers[0].Fares[0].BaggageAllowance.NumberOfPieces;
                            var flights = new List<(Flight Flight, bool IsReturn)>();
                            var routeCombo = rec.RouteCombinations.First();

                            foreach (var rg in infiniteAPIViewModel.LowFareResult.RouteGroups)
                            {
                                foreach (var route in rg.Routes.Where(r => routeCombo.RouteIds.Contains(r.RouteId)))
                                {
                                    foreach (var fid in route.FlightIds)
                                    {
                                        var flight = infiniteAPIViewModel.LowFareResult.Flights
                                                         .First(f => f.FlightId == fid);

                                        flights.Add((flight, rg.IsInbound));  // attach IsReturn info here
                                    }
                                }
                            }

                            var itinerary = new ct.Models.CommonFormat.Itinerary
                            {
                                IndexNumber = index++,
                                ValCarrier = flights.Any() ? flights.First().Flight.MarketingAirlineId : string.Empty,
                                BaseFare = rec.Fare,
                                Taxes = rec.Total - rec.Fare,
                                TotalPrice = rec.Total,
                                Currency = "GBP",
                                Provider = "I1", // put actual provider
                                Passengers = new List<ct.Models.CommonFormat.Passenger>(),
                                Sectors = new List<ct.Models.CommonFormat.Sector>()
                            };

                            // --- Add Passengers ---
                            if (adult != null)
                            {
                                itinerary.Passengers.Add(new ct.Models.CommonFormat.Passenger
                                {
                                    PassengerType = "ADT",
                                    NoOfPassenger = adult.TypeCount,
                                    BaseFare = adult.Fare,
                                    Taxes = adult.Total - adult.Fare
                                });
                            }
                            if (child != null)
                            {
                                itinerary.Passengers.Add(new ct.Models.CommonFormat.Passenger
                                {
                                    PassengerType = "CHD",
                                    NoOfPassenger = child.TypeCount,
                                    BaseFare = child.Fare,
                                    Taxes = child.Total - child.Fare
                                });
                            }
                            if (infant != null)
                            {
                                itinerary.Passengers.Add(new ct.Models.CommonFormat.Passenger
                                {
                                    PassengerType = "INF",
                                    NoOfPassenger = infant.TypeCount,
                                    BaseFare = infant.Fare,
                                    Taxes = infant.Total - infant.Fare
                                });
                            }
                            try
                            {
                                // --- Add Sectors (flight legs) ---
                                foreach (var f in flights)
                                {
                                    var elapsed = f.Flight.ArrivalDateTime - f.Flight.DepartureDateTime;
                                    var elapsedTime = $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";

                                    var departure = f.Flight.DepartureDateTime;  // jo aapke Flight class me exist karta hai
                                    var arrival = f.Flight.ArrivalDateTime;      // jo aapke Flight class me exist karta hai

                                    var totalDuration = arrival - departure;

                                    var actualTime = $"{(int)totalDuration.TotalHours:D2}:{totalDuration.Minutes:D2}:{totalDuration.Seconds:D2}";

                                    itinerary.Sectors.Add(new ct.Models.CommonFormat.Sector
                                    {
                                        AirV = f.Flight.MarketingAirlineId,
                                        AirlineName = f.Flight.MarketingAirlineId,  // you may lookup full airline name if you have mapping
                                        AirlineLogoPath = "",                      // TODO: set logo if available
                                        Class = f.Flight.Cabins.First().AirlineCabinId,
                                        CabinClass = new ct.Models.CabinClass
                                        {
                                            Code = f.Flight.Cabins.First().GenericCabinId,
                                            Name = infiniteAPIViewModel.LowFareResult.Cabins
                                               .FirstOrDefault(c => c.CabinId == f.Flight.Cabins.First().GenericCabinId)?.CabinName
                                        },
                                        NoSeats = 0, // unless seats available info exists
                                        FltNum = f.Flight.FlightNumber,
                                        EquipType = f.Flight.AircraftType,
                                        ElapsedTime = $"{(int)(f.Flight.ArrivalDateTime - f.Flight.DepartureDateTime).TotalHours:D2}:{(f.Flight.ArrivalDateTime - f.Flight.DepartureDateTime).Minutes:D2}",
                                        ActualTime = $"{(int)(f.Flight.ArrivalDateTime - f.Flight.DepartureDateTime).TotalHours:D2}:{(f.Flight.ArrivalDateTime - f.Flight.DepartureDateTime).Minutes:D2}", // not provided
                                        TechStopOver = 0,
                                        Status = "",
                                        IsReturn = f.IsReturn,
                                        OptrCarrier = f.Flight.OperatingAirlineId ?? f.Flight.MarketingAirlineId,
                                        OptrCarrierDes = f.Flight.OperatingAirlineId ?? f.Flight.MarketingAirlineId,
                                        MrktCarrier = f.Flight.MarketingAirlineId,
                                        MrktCarrierDes = f.Flight.MarketingAirlineId,
                                        BaggageInfo = BaggageAllowance + " Pcs", // TODO: if baggage info exists in API, map it
                                        TransitTime = "",
                                        Key = "",
                                        Distance = "",
                                        ETicket = "true", // default unless you have a flag from API
                                        ChangeOfPlane = "",
                                        ParticipantLevel = "",
                                        OptionalServicesIndicator = true,
                                        AvailabilitySource = "",
                                        Group = f.IsReturn ? "1" : "0",
                                        LinkAvailability = "",
                                        PolledAvailabilityOption = "",

                                        Departure = new ct.Models.Departure
                                        {
                                            Terminal = f.Flight.DepartureTerminal,
                                            Date = f.Flight.DepartureDateTime.ToString("dd-MM-yyyy"),
                                            Time = f.Flight.DepartureDateTime.ToString("HH:mm"),
                                            DateTimeStamp = f.Flight.DepartureDateTime.ToString("yyyy-MM-ddTHH:mm"),
                                            AirportCode = f.Flight.DepartureAirportId
                                        },

                                        Arrival = new ct.Models.Arrival
                                        {
                                            Terminal = f.Flight.ArrivalTerminal,
                                            Date = f.Flight.ArrivalDateTime.ToString("dd-MM-yyyy"),
                                            Time = f.Flight.ArrivalDateTime.ToString("HH:mm"),
                                            DateTimeStamp = f.Flight.ArrivalDateTime.ToString("yyyy-MM-ddTHH:mm"),
                                            AirportCode = f.Flight.ArrivalAirportId
                                        }
                                    });
                                }


                            }
                            catch (Exception ex)
                            {

                                throw;
                            }

                            // Add itinerary to container
                            itineraries.Add(itinerary);
                        }
                    }

                    System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();

                    jsSerializer.MaxJsonLength = Int32.MaxValue;
                    //DataModel.Itineraries items = jsSerializer.Deserialize<DataModel.Itineraries>(System.IO.File.ReadAllText(Server.MapPath("~/App_Data/Result/5de469a3-6477-4191-a27d-1d58b6b69383.txt")));
                    DataModel.Itineraries items = jsSerializer.Deserialize<DataModel.Itineraries>(System.IO.File.ReadAllText(HostingEnvironment.MapPath("~/App_Data/Result/" + (id) + ".txt")));

                    SearchDetails.Itinerary = (from DataModel.Itinerary i in items.Items
                                               where i.IndexNumber == SearchDetails.IndexNo && i.Provider == SearchDetails.Provider
                                               select i).ToList()[0];
                    List<ct.Models.CommonFormat.Itinerary> iten = null;
                    if (flightFare.ReqSearchFares.Search.JourneyType == "R")
                    {

                        iten = (from ct.Models.CommonFormat.Itinerary i in itineraries
                                where
                                i.ValCarrier.ToUpper() == SearchDetails.Itinerary.ValCarrier.ToUpper() &&
                                i.Sectors[0].FltNum == SearchDetails.Itinerary.Sectors[0].FltNum &&
                                i.Sectors[0].Departure.AirportCode == SearchDetails.Itinerary.Sectors[0].Departure.AirportCode &&
                                i.Sectors[0].Arrival.AirportCode == SearchDetails.Itinerary.Sectors[0].Arrival.AirportCode &&
                                i.Sectors.Any(s => s.IsReturn == true &&
                                                  s.FltNum == SearchDetails.Itinerary.Sectors.First(d => d.IsReturn == true).FltNum &&
                                                  s.Departure.AirportCode == SearchDetails.Itinerary.Sectors.First(d => d.IsReturn == true).Departure.AirportCode &&
                                                  s.Arrival.AirportCode == SearchDetails.Itinerary.Sectors.First(d => d.IsReturn == true).Arrival.AirportCode) &&
                                i.Sectors[0].Departure.Time == SearchDetails.Itinerary.Sectors[0].Departure.Time &&
                                i.Sectors.Last(s => s.IsReturn == false).Arrival.Time == SearchDetails.Itinerary.Sectors.Last(s => s.IsReturn == false).Arrival.Time &&
                                i.Sectors.First(s => s.IsReturn == true).Departure.Time == SearchDetails.Itinerary.Sectors.First(s => s.IsReturn == true).Departure.Time &&
                                i.Sectors.Last(s => s.IsReturn == true).Arrival.Time == SearchDetails.Itinerary.Sectors.Last(s => s.IsReturn == true).Arrival.Time
                                select i).ToList();
                    }
                    else
                    {
                        iten = (from ct.Models.CommonFormat.Itinerary i in itineraries
                                where
                                i.ValCarrier.ToUpper() == SearchDetails.Itinerary.ValCarrier.ToUpper() &&
                                i.Sectors[0].FltNum == SearchDetails.Itinerary.Sectors[0].FltNum &&
                                i.Sectors[0].Departure.AirportCode == SearchDetails.Itinerary.Sectors[0].Departure.AirportCode &&
                                i.Sectors[0].Arrival.AirportCode == SearchDetails.Itinerary.Sectors[0].Arrival.AirportCode &&
                                i.Sectors[0].Departure.Time == SearchDetails.Itinerary.Sectors[0].Departure.Time &&
                                i.Sectors.Last(s => !s.IsReturn).Arrival.Time == SearchDetails.Itinerary.Sectors.Last(s => !s.IsReturn).Arrival.Time
                                select i).ToList();
                    }

                    string folderPath = HostingEnvironment.MapPath("~/App_Data/Cachdata/");


                    // Ensure directory exists
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string sdetails = JsonConvert.SerializeObject(iten);

                    if (!iten[0].Sectors[0].BaggageInfo.Contains("0 Pcs"))
                    {
                        HttpRuntime.Cache.Insert(
                        id,
                        sdetails,
                        null,
                        DateTime.Now.AddHours(2),
                        System.Web.Caching.Cache.NoSlidingExpiration
                    );

                        string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/Cachdata/" + id + ".txt");
                        ReadWriteFile.SaveFile(filePath, sdetails);
                    }
                    else
                    {
                        HttpRuntime.Cache.Insert(
                            id,
                            "",
                            null,
                            DateTime.Now.AddHours(2),
                            System.Web.Caching.Cache.NoSlidingExpiration
                        );
                    }


                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async static Task<string> GetAuthTokenAsync()
        {
            // check from cache
            if (_cache.Contains(TokenCacheKey))
            {
                return _cache.Get(TokenCacheKey) as string;
            }

            // if not cached → fetch new
            var newToken = await FetchNewToken();

            return newToken;
        }
        private async static Task<string> FetchNewToken()
        {
            var SubscriptionKey = "18d8651dd1334da1a2e9575321a9cfc8";
            var password = "GFlights@202511858";
            var UserName = "WHAU06414A";

            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            using (var client = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.travelInnovationgroup.com/Book/v7/Auth/Token");
                request.Headers.Add("Ocp-Apim-Subscription-Key", SubscriptionKey);

                var collection = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("grant_type", "password"),
                    new KeyValuePair<string, string>("Username", UserName),
                    new KeyValuePair<string, string>("Password", password)
                };

                request.Content = new FormUrlEncodedContent(collection);

                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var data = await response.Content.ReadAsStringAsync();
                var token = JsonConvert.DeserializeObject<TokenClass>(data);

                string accessToken = token.access_token;

                // store in cache with expiration
                var cachePolicy = new CacheItemPolicy
                {
                    AbsoluteExpiration = DateTimeOffset.UtcNow.AddSeconds(token.expires_in - 60)
                    // refresh 1 min before expiry
                };

                MemoryCache.Default.Set(TokenCacheKey, accessToken, cachePolicy);

                return accessToken;
            }
        }
        public class TokenClass
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string token_type { get; set; }
            public string scope { get; set; }
            public string Username { get; set; }

            [JsonProperty(".issued")]
            public string issued { get; set; }

            [JsonProperty(".expires")]
            public string expires { get; set; }
        }
        public class Search
        {
            public string SessionID { get; set; }
            public string Origin { get; set; }
            public string Destination { get; set; }
            public string DepartDate { get; set; }
            public string ReturnDate { get; set; }
            public string Adult { get; set; }
            public string Child { get; set; }
            public string Infant { get; set; }
            public string CabinClass { get; set; }
            public string Direct { get; set; }
            public string JourneyType { get; set; }
            public string IsFlexible { get; set; }
            public string Airlines { get; set; }
            public string Currency { get; set; }
            public string Company { get; set; }
            public string MSource { get; set; }
        }
        public class Authentication
        {
            public string AuthCode { get; set; }
        }
        public class ReqSearchFares
        {
            public Search Search { get; set; }
            public Authentication Authentication { get; set; }
        }
        public class Root
        {
            public ReqSearchFares ReqSearchFares { get; set; }
        }

        #endregion Aviate Match Itin
    }
}
