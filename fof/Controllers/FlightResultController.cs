using DataModel;
using Elmah.ContentSyndication;
using fof.Models;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Parser.SyntaxTree;

namespace fof.Controllers
{
    public class FlightResultController : Controller
    {
        private string emailContent2;
        public string soucre = string.Empty;
        string Airv = "";
        string price = "";
        SearchDetails oSearchDetails = null;
        FlightSearchResult SearchResult = new FlightSearchResult();
        string takeoffromorigin = "";
        string takeofffromdestination = "";
        string retuenorigin = "";
        string returndestination = "";
        string FatestTimingString = "";
        string FatestTimingStringfilter = "";
        string FatestTimingPriceString = "";
        string searchId = "";
        string searchFromResult = "";
        string headorigin = "";
        string MarkupInfoJson = "";
        string campaign = "";
    
        public string faresOO { set; get; }

        common com = new common();
        Dictionary<int, double> stops = new Dictionary<int, double>();
        public ActionResult Index(string id)
        {

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");

            if (String.IsNullOrEmpty(id) || id== "flightresult")
            {
                if (!String.IsNullOrEmpty(Request.QueryString["amp;searchID"]))
                {
                    id = Request.QueryString["amp;searchID"].ToString();

                }
            }
            try
            {
                soucre = "DIR";
                searchId = id;
                oSearchDetails = SearchDetails.Current(id);
                modifysearchclass modify = new modifysearchclass();
                if (oSearchDetails == null)
                {
                    try
                    {
                        string fileUrll = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/SearchDetailsSession/" + id + ".txt");

                        if (System.IO.File.Exists(fileUrll))
                        {
                            string result = System.IO.File.ReadAllText(fileUrll);
                            System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            jsSerializer.MaxJsonLength = Int32.MaxValue;
                            oSearchDetails = jsSerializer.Deserialize<SearchDetails>(result);
                            SearchDetails.SetCurrentSession(id, oSearchDetails);
                        }

                    }
                    catch (Exception nx)
                    {
                        // ErrorSignal.FromCurrentContext().Raise(nx);
                    }
                }


                if (oSearchDetails != null)
                {
                    campaign = oSearchDetails.flightFareSearchRQ.HAP;

                    //oSearchDetails.flightFareSearchRQ.HAP = campaign.ToLower();
                    SearchResult.HAP = campaign;
                    
                    bindSearchSummary();
                    bingResult(id, campaign);
                    PageTracker oTrack = new PageTracker();
                    oTrack.PageTrack(System.Web.HttpContext.Current, oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityCode,
                     oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityCode, oSearchDetails.flightFareSearchRQ.Segments[0].Date,
                     oSearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip ? oSearchDetails.flightFareSearchRQ.Segments[1].Date : "",
                     oSearchDetails.flightFareSearchRQ.HAP, "", oSearchDetails.flightFareSearchRQ.CompanyID, id, "", MarkupInfoJson);
                    string sdetails = JsonConvert.SerializeObject(oSearchDetails);
                    string filePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetailsSession/" + id.ToString() + ".txt");
                    ReadWriteFile.SaveFile(filePath, sdetails);
                }
                else
                {
                    return Redirect(Url.Action("index", "Home"));
                }
                //updateSearch start
                string hgsa = searchFromResult;

                if (string.IsNullOrEmpty(searchFromResult))
                {
                    headorigin = oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
                    searchFromResult = oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + ", "+ oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName+", " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportName + " [" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCode + "]" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName;
                }
                modify.origin = headorigin;
                //modify.TxtFlyingFromm = oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + "-" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportName + ":[" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCode + "]" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName;
                modify.TxtFlyingFromm = searchFromResult;

                //London, United Kingdom Heathrow   LHR   LHR - London, United Kingdom

                modify.txtflyfrom = oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + "-" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportName + ":[" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCode + "]" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName;
                modify.TxtGoingToo = oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCountryName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportName + " [" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode + "]" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCountryName;
                modify.txtgoto = oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityName + "-" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportName + ":[" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode + "]" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCountryName;
                modify.destination = oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityName;

                modify.searchID = id;

                modify.TxtDepartureDatee = Convert.ToDateTime(oSearchDetails.flightFareSearchRQ.Segments[0].Date).ToString("dd MMM yyyy");
                modify.txtfromdatechange = oSearchDetails.flightFareSearchRQ.Segments[0].Date;
                if (oSearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip)
                {

                    modify.TxtReturnDatee = Convert.ToDateTime(oSearchDetails.flightFareSearchRQ.Segments[1].Date).ToString("dd MMM yyyy");
                    modify.txttodatechange = oSearchDetails.flightFareSearchRQ.Segments[1].Date;
                    modify.hdnTripType = "R";

                    modify.topheaddate = Convert.ToDateTime(oSearchDetails.flightFareSearchRQ.Segments[0].Date).ToString("ddd d MMM") + " - " + Convert.ToDateTime(oSearchDetails.flightFareSearchRQ.Segments[1].Date).ToString("ddd d MMM");
                }
                else
                {
                    modify.hdnTripType = "O";
                    modify.TxtReturnDatee = "";
                    modify.txttodatechange = "";
                    modify.topheaddate = Convert.ToDateTime(oSearchDetails.flightFareSearchRQ.Segments[0].Date).ToString("ddd d MMM");
                }
                modify.hdnClassType = oSearchDetails.flightFareSearchRQ.Get_CabinClass(oSearchDetails.flightFareSearchRQ.CabinClass);
                var classtype = oSearchDetails.flightFareSearchRQ.Get_CabinClass(oSearchDetails.flightFareSearchRQ.CabinClass);

                if (classtype == "F")
                {
                    modify.ddlclasstype = "First Class";
                }
                else if (classtype == "W")
                {
                    modify.ddlclasstype = "Primium Economy";
                }
                else if (classtype == "C")
                {
                    modify.ddlclasstype = "Business";
                }
                else
                {
                    modify.ddlclasstype = "Economy";
                }
                if (campaign.ToLower().Contains("ffc_vj"))
                {
                    if (classtype == "F")
                    {
                        modify.ddlclasstype = "Primera clase";
                    }
                    else if (classtype == "W")
                    {
                        modify.ddlclasstype = "Premium económica";
                    }
                    else if (classtype == "C")
                    {
                        modify.ddlclasstype = "Negocios";
                    }
                    else
                    {
                        modify.ddlclasstype = "Económica";
                    }
                }

                modify.AdultPassenger = oSearchDetails.flightFareSearchRQ.Adults.ToString();
                modify.AdultPassengerCount = oSearchDetails.flightFareSearchRQ.Adults.ToString();
                modify.ChildPassenger = oSearchDetails.flightFareSearchRQ.Children.ToString();
                modify.ChildPassengerCount = oSearchDetails.flightFareSearchRQ.Children.ToString();
                modify.InfantPassenger = oSearchDetails.flightFareSearchRQ.Infants.ToString();
                modify.InfantPassengerCount = oSearchDetails.flightFareSearchRQ.Infants.ToString();


                var totalpax = Convert.ToInt32(oSearchDetails.flightFareSearchRQ.Adults.ToString()) + Convert.ToInt32(oSearchDetails.flightFareSearchRQ.Children) + Convert.ToInt32(oSearchDetails.flightFareSearchRQ.Infants.ToString());

                if (totalpax > 1)
                {
                    modify.btnTravellers = totalpax + " Travellers";
                }
                else
                {
                    modify.btnTravellers = "1 Traveller";
                }
                if (campaign.ToLower().Contains("ffc_vj"))
                {
                    if (totalpax > 1)
                    {
                        modify.btnTravellers = totalpax + " Viajeros";
                    }
                    else
                    {
                        modify.btnTravellers = "1 Viajero";
                    }
                }

                SearchResult.modifysearch = modify;
                SearchResult.modifysearch.HAP = campaign;
                //updateSearch end


                string[] takeoffromoriginvalues = takeoffromorigin.Split(',');
                SearchResult.DepartureFromMin = takeoffromoriginvalues.Skip(1).Min();
                SearchResult.DepartureFromMax = takeoffromoriginvalues.Skip(1).Max();

                string[] takeofffromdestinationvalues = takeofffromdestination.Split(',');
                SearchResult.DepartureToMin = takeofffromdestinationvalues.Skip(1).Min();
                SearchResult.DepartureToMax = takeofffromdestinationvalues.Skip(1).Max();

                string[] retuenoriginvalues = retuenorigin.Split(',');
                SearchResult.AriivalFromMin = retuenoriginvalues.Skip(1).Min();
                SearchResult.AriivalFromMax = retuenoriginvalues.Skip(1).Max();

                string[] returndestinationvalues = returndestination.Split(',');
                SearchResult.AriivalToMin = returndestinationvalues.Skip(1).Min();
                SearchResult.AriivalToMax = returndestinationvalues.Skip(1).Max();
                SearchResult.DepartureCode = oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCode;
                SearchResult.DestinationCode = oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode;
                SearchResult.TripTypeForFilter = "OneWay";
                if (oSearchDetails.flightFareSearchRQ.JourneyType == Trip_Type.Return_Trip)
                {
                    SearchResult.TripTypeForFilter = "RoundTrip";
                }
                string[] FastestTiming = FatestTimingString.Split(',');
                string[] timeslabchanges = FatestTimingStringfilter.Split(',');
                string[] pricelabchanges = FatestTimingPriceString.Split(',');
                SearchResult.FatestTiming = FastestTiming[1];
                SearchResult.FatestPrice = pricelabchanges[1];

                string Timing = timeslabchanges[1];

                int count = 0;
                foreach (var price in timeslabchanges)
                {
                    count++;
                    if (!string.IsNullOrEmpty(price) && Convert.ToDouble(Timing) > Convert.ToDouble(price))
                    {
                        Timing = price;
                        SearchResult.FatestTiming = FastestTiming[Convert.ToInt32(count) - 1];
                        SearchResult.FatestPrice = pricelabchanges[Convert.ToInt32(count) - 1];
                    }
                }
                string BestFareType = (SearchResult.CheapestValue + SearchResult.CheapestTiming).Replace(".", "").Replace("h ", "").Replace("m", "");
                string BestFareType2 = (SearchResult.FatestPrice + SearchResult.FatestTiming).Replace(".", "").Replace("h ", "").Replace("m", "");


                //Itinerary_Sector itne1 = new Itinerary_Sector();

                string fileUrl = Path.Combine(Server.MapPath("~/App_Data/Result/" + (id) + ".txt"));
                if (System.IO.File.Exists(fileUrl))
                {
                    string result = System.IO.File.ReadAllText(fileUrl);
                    System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                    jsSerializer.MaxJsonLength = Int32.MaxValue;
                    Itineraries itin = jsSerializer.Deserialize<Itineraries>(result);
                    if (itin.Items.Count > 1)
                    {
                        HttpCookie nameCookie = new HttpCookie("SiteCurrency");
                        nameCookie.Values["SiteCurrency"] = itin.Items[0].CurrencySymble;

                        nameCookie.Expires = DateTime.Now.AddHours(6);
                        
                        double cheapestPrice = Math.Round(
                            (Convert.ToDouble(itin.Items[0].GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate))
                            / (itin.Items[0].AdultInfo.NoAdult + itin.Items[0].ChildInfo.NoChild + itin.Items[0].InfantInfo.NoInfant), 2);

                        Itinerary fastestItin = itin.Items
                            .Where(x => x.Sectors != null && x.Sectors.Count > 0)
                            .OrderBy(x => {
                                var t = x.Sectors[0].ElapsedTime ?? "";
                                var hm = System.Text.RegularExpressions.Regex.Match(t, @"(\d+)h.*?(\d+)m");
                                return hm.Success ? int.Parse(hm.Groups[1].Value) * 60 + int.Parse(hm.Groups[2].Value) : 9999;
                            })
                            .FirstOrDefault() ?? itin.Items[0];

                        double fastestPrice = Math.Round(
                            (Convert.ToDouble(fastestItin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate))
                            / (fastestItin.AdultInfo.NoAdult + fastestItin.ChildInfo.NoChild + fastestItin.InfantInfo.NoInfant), 2);

                        string fastestAirline = fastestItin.Sectors[0].AirV;

                        Itinerary bestItin = itin.Items
                            .Where(x => x.Sectors != null && x.Sectors.Count(s => !s.IsReturn) - 1 == 1)
                            .OrderBy(x => x.GrandTotal)
                            .FirstOrDefault() ?? itin.Items[0];

                        double bestPrice = Math.Round(
                            (Convert.ToDouble(bestItin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate))
                            / (bestItin.AdultInfo.NoAdult + bestItin.ChildInfo.NoChild + bestItin.InfantInfo.NoInfant), 2);

                        string bestAirline = bestItin.Sectors[0].AirV;
                        string cheapestAirline = itin.Items[0].Sectors[0].AirV;
                        string currSym = itin.Items[0].CurrencySymble;

                        SearchResult.BestFaresFilter = "<div class='sortingbar'>" +
                            "<ul class='sortinglist'>" +
                                "<li class='sortingheading'>Sort By:</li>" +
                                "<li class='sortingbox cheapest'>" +
                                    "<input type='radio' id='CheapestFlight' name='fltsort' onclick='AirlineFilterByPriceStops(\"cheapest\")' />" +
                                    "<label for='CheapestFlight'>" +
                                        "<span class='icon'><i class='icons cheapesticon'></i></span>" +
                                        "<span class='sortprice'>Cheapest <strong>" + currSym + cheapestPrice.ToString("0.00") + "</strong></span>" +
                                        "<span class='sortairline'><img src='../AirlinesLogo/" + cheapestAirline + ".png' /></span>" +
                                    "</label>" +
                                "</li>" +
                                "<li class='sortingbox fastest'>" +
                                    "<input type='radio' id='fastestFlight' name='fltsort' onclick='AirlineFilterByPriceStops(\"fastest\")' />" +
                                    "<label for='fastestFlight'>" +
                                        "<span class='icon'><i class='icons fastesticon'></i></span>" +
                                        "<span class='sortprice'>Fastest <strong>" + currSym + fastestPrice.ToString("0.00") + "</strong></span>" +
                                        "<span class='sortairline'><img src='../AirlinesLogo/" + fastestAirline + ".png' /></span>" +
                                    "</label>" +
                                "</li>" +
                                "<li class='sortingbox bestvalue'>" +
                                    "<input type='radio' id='bestbalueflight' name='fltsort' onclick='AirlineFilterByPriceStops(\"best\")' />" +
                                    "<label for='bestbalueflight'>" +
                                        "<span class='icon'><i class='icons bestvalueicon'></i></span>" +
                                        "<span class='sortprice'>Best Value <strong>" + currSym + bestPrice.ToString("0.00") + "</strong></span>" +
                                        "<span class='sortairline'><img src='../AirlinesLogo/" + bestAirline + ".png' /></span>" +
                                    "</label>" +
                                "</li>" +
                            "</ul>" +
                        "</div>";
                    }
                }

            }
            catch (NullReferenceException nx)
            {
                //ErrorSignal.FromCurrentContext().Raise(nx);
            }
            catch (Exception ex)
            {
                //ErrorSignal.FromCurrentContext().Raise(ex);
            }

            return View(SearchResult);
        }

        public string bingResult(string Guid, string campaign)
        {
            try
            {

                string fileUrl = Path.Combine(Server.MapPath("~/App_Data/Result/" + (Guid) + ".txt"));
                if (System.IO.File.Exists(fileUrl))
                {
                    string result = System.IO.File.ReadAllText(fileUrl);
                    System.Web.Script.Serialization.JavaScriptSerializer jsSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                    jsSerializer.MaxJsonLength = Int32.MaxValue;
                    Itineraries itin = jsSerializer.Deserialize<Itineraries>(result);

                    oSearchDetails.ExchangeCurrencyRate = "1";
                    oSearchDetails.ExchangeCurrency = itin.Items[0].Currency;
                    if (campaign.ToLower().Contains("ffc_vj"))
                    {
                        try
                        {
                            DataTable dt = new DataTable();
                            if (campaign.ToLower().Contains("ffc_vj_mx"))
                            {
                                dt = GetExchangeRate(itin.Items[0].Currency, "MXN");

                            }

                            if (campaign.ToLower().Contains("ffc_vj_ar"))
                            {
                                dt = GetExchangeRate(itin.Items[0].Currency, "ARS");
                            }
                            if (dt != null)
                            {
                                if (dt.Rows.Count > 0)
                                {
                                    oSearchDetails.ExchangeCurrencyRate = dt.Rows[0]["ExchangeRate"].ToString();
                                    oSearchDetails.ExchangeCurrency = dt.Rows[0]["ExchangeCurrency"].ToString();

                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }

                    }
                    if (!string.IsNullOrEmpty(Request.QueryString["amp;medium"]))
                    {
                        CheckChoosenFare(itin, Request.QueryString["amp;price"].ToString(), Request.QueryString["amp;valcar"].ToString(), Request.QueryString["amp;index"].ToString());
                    }
                    if (itin.Items.Count > 1)
                    {

                        bindFares(itin, Guid);
                        bindFlightFilter(itin, campaign);
                     
                        searchFromResult = oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportName + " [" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCode + "]" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName;
                    
                    searchFromResult = itin.Items[0].Sectors[0].Departure.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName +", "+ itin.Items[0].Sectors[0].Departure.AirportName + " [" + itin.Items[0].Sectors[0].Departure.AirportCode + "]" + itin.Items[0].Sectors[0].Departure.AirportCountryName;
                        headorigin = itin.Items[0].Sectors[0].Departure.AirportCityName;
                    }
                    else
                    {
                        if (campaign.ToLower().Contains("ffc_vj"))
                        {
                            FareNotFoundSPN();
                        }
                        else
                        {
                            FareNotFound();
                        }

                    }
                }
                else
                {
                    if (campaign.ToLower().Contains("ffc_vj"))
                    {
                        FareNotFoundSPN();
                    }
                    else
                    {
                        FareNotFound();
                    }
                    return "";
                }
            }
            catch (NullReferenceException nx)
            {
            }
            catch (Exception ex)
            {
            }
            return "";
        }

        private void bindFlightFilter(Itineraries itins, string campaign)
        {
            var tdirect = fof.Models.UTM.FCcontentEN.direct;
            var tstop = fof.Models.UTM.FCcontentEN.stop;
            var tstops = fof.Models.UTM.FCcontentEN.stops;
            var select = fof.Models.UTM.FCcontentEN.stops;

            if (campaign.ToLower().Contains("ffc_vj"))
            {
                tdirect = fof.Models.UTM.FCcontentSPN.direct;
                tstop = fof.Models.UTM.FCcontentSPN.stop;
                tstops = fof.Models.UTM.FCcontentSPN.stops;
                select = fof.Models.UTM.FCcontentSPN.select;
            }

            // Get unique airlines
            var obj = itins.Items.GroupBy(m => new { m.Sectors[0].AirV }).Select(a => a.FirstOrDefault()).ToList();

            // Bind stops filter
            bindStops(itins, campaign);

            // Reset matrixFilter string
            SearchResult.matrixFilter = string.Empty;

            // Get all stop counts
            var allStopCounts = stops.Keys.OrderBy(x => x).ToList();

            // Create dynamic column headers HTML
            SearchResult.MatrixHeaderColumns = string.Empty;
            foreach (var stopCount in allStopCounts)
            {
                string columnLabel = GetStopColumnLabel(stopCount, tdirect, tstop, tstops);
                string columnClass = (stopCount <= 1) ? "matrix_flt_price flt_adj" : "matrix_multistop_price";

                SearchResult.MatrixHeaderColumns += "<div class='" + columnClass + " flt_adj'>" +
                                                    "<spam class='matrix_label'>" + columnLabel + "</spam>" +
                                                    "</div>";
            }

            // Bind airlines filter
            SearchResult.airlinesFilter = string.Empty;
            foreach (var iti in obj.ToList())
            {
                string airlineCode = "airline_" + iti.Sectors[0].AirV.ToUpper();

                SearchResult.airlinesFilter += "<li>" +
                    "<div class='md-checkbox'>" +
                        //"<input type='checkbox' id='" + airlineCode + "' onclick='filterAirlin(this.id)'>" +
                        "<input type='checkbox' id='" + airlineCode + "' name='filterAirlins' checked='true' onclick='filterAirlin(this.id)'>" +
                        "<label for='" + airlineCode + "'>" +
                            "<span class='labeltext'>" + iti.Sectors[0].AirlineName + "</span>" +
                            "<span class='only'>Only</span>" +
                            "<span class='price'>" + iti.CurrencySymble + " " + Math.Round(((Convert.ToDouble(iti.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (iti.AdultInfo.NoAdult + iti.ChildInfo.NoChild + iti.InfantInfo.NoInfant)), 2) + "</span>" +
                        "</label>" +
                    "</div>" +
                "</li>";
            }

            // Create matrix rows for each airline
            SearchResult.matrixRows = string.Empty;

            foreach (var iti in obj.ToList())
            {
                string airlineCode = iti.Sectors[0].AirV.ToUpper();
                string airlineName = iti.Sectors[0].AirlineName;
                string logoPath = "../AirlinesLogo/" + airlineCode + ".png";

                // Calculate per passenger price
                double perPassengerPrice = Math.Round(((Convert.ToDouble(iti.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) /
                    (iti.AdultInfo.NoAdult + iti.ChildInfo.NoChild + iti.InfantInfo.NoInfant)), 2);

                // 🔴 YAHAN PE data-airline-code DALNA HAI
                string airlineRow = "<div class='item' data-airline-code='" + airlineCode + "'>" +
                                    "<div class='fltmatrixblock'>" +
                                        "<div class='fltmatrixairline'>" +
                                            "<img src='" + logoPath + "' alt='" + airlineCode + "' title='" + airlineCode + "' />" +
                                            "<spam class='matrix_airline'>" + airlineName + "</spam>" +
                                        "</div>";

                // Add columns for each stop count
                foreach (var stopCount in allStopCounts)
                {
                    string priceForStop = GetPriceForStop(iti, stopCount, perPassengerPrice);
                    string stopClass = (stopCount <= 1) ? "matrix_flt_price flt_adj" : "matrix_multistop_price";
                    string clickId = airlineCode + "_" + stopCount + "stop";

                    if (!string.IsNullOrEmpty(priceForStop) && priceForStop != "-")
                    {
                        airlineRow += "<div class='" + stopClass + "'>" +
                                          "<a href='javascript:void(0)' " +
                                              "class='matrix-price-link' " +
                                              "data-airline='" + airlineCode + "' " +
                                              "data-stop='" + stopCount + "' " +
                                              "data-filter-id='" + clickId + "'>" +
                                              iti.CurrencySymble + " " + priceForStop +
                                          "</a>" +
                                      "</div>";
                    }
                    else
                    {
                        airlineRow += "<div class='" + stopClass + "'>" +
                                          "<span class='matrix-price-na'>-</span>" +
                                      "</div>";
                    }
                }

                airlineRow += "</div></div>";  // Close fltmatrixblock and item
                SearchResult.matrixRows += airlineRow;
            }
        }

        // Helper method to get price for specific stop
        private string GetPriceForStop(Itinerary iti, int targetStopCount, double perPassengerPrice)
        {
            var outboundSectors = iti.Sectors.Where(s => !s.IsReturn).ToList();
            int actualStops = outboundSectors.Count - 1;

            if (actualStops == targetStopCount)
            {
                return perPassengerPrice.ToString("F2");
            }

            return null;
        }

        // Helper method for stop column label
        private string GetStopColumnLabel(int stopCount, string tdirect, string tstop, string tstops)
        {
            if (stopCount == 0)
                return tdirect;
            else if (stopCount == 1)
                return "1 " + tstop;
            else
                return stopCount + " " + tstops;
        }

        private void bindStops(Itineraries itins, string campaign)
        {
            var tdirect = fof.Models.UTM.FCcontentEN.direct;
            var tstop = fof.Models.UTM.FCcontentEN.stop;
            var tstops = fof.Models.UTM.FCcontentEN.stops;
            var select = fof.Models.UTM.FCcontentEN.select;
            var BookThisPhonefare = fof.Models.UTM.FCcontentEN.BookThisPhonefare;

            if (campaign.ToLower().Contains("ffc_vj"))
            {
                tdirect = fof.Models.UTM.FCcontentSPN.direct;
                tstop = fof.Models.UTM.FCcontentSPN.stop;
                tstops = fof.Models.UTM.FCcontentSPN.stops;
                select = fof.Models.UTM.FCcontentSPN.select;
                BookThisPhonefare = fof.Models.UTM.FCcontentSPN.BookThisPhonefare;
            }

            string currencySymble = itins.Items[0].CurrencySymble;

            // Reset values
            SearchResult.stopOversFilter = string.Empty;
            SearchResult.MatrixStops = "<div class='fares-table-al'><a>Airlines</a></div>";
            string str = string.Empty;

            foreach (KeyValuePair<int, double> stp in stops.OrderBy(x => x.Key))
            {
                str = (stp.Key == 0) ? fof.Models.UTM.FCcontentEN.direct.Replace(" ", "") : stp.Key + fof.Models.UTM.FCcontentEN.stop.Replace(" ", "");

                // Filter list items
                SearchResult.stopOversFilter += "<li>";
                SearchResult.stopOversFilter += "<div class='md-checkbox'>";
                SearchResult.stopOversFilter += "<input type='checkbox' name='filterStops' checked='true' onclick='filterStop(this.id)' class='filterCheckbox' id='" + str + "' value='" + stp.Key + "'>";
                SearchResult.stopOversFilter += "<label for='" + str + "'>";
                SearchResult.stopOversFilter += "<span class='labeltext'>";
                SearchResult.stopOversFilter += (stp.Key == 0) ? "Non Stop" : (stp.Key == 1) ? "1 Stop" : stp.Key + " Stops";
                SearchResult.stopOversFilter += "</span>";
                SearchResult.stopOversFilter += "<span class='price'>" + currencySymble + " " + stp.Value.ToString("F2") + "</span>";
                SearchResult.stopOversFilter += "</label>";
                SearchResult.stopOversFilter += "</div>";
                SearchResult.stopOversFilter += "</li>";

                // Matrix Stops
                string stopText = (stp.Key == 0) ? tdirect : stp.Key + tstop;
                SearchResult.MatrixStops += "<div onclick='filterStop(\"" + str + "\")' class='fares-table-1s ng-scope'><a>" + stopText + "</a></div>";
            }
        }
        private string GetAirlineStopLabel(Itinerary iti, int stopCount)
        {
            var sectors = iti.Sectors.Where(s => !s.IsReturn).ToList();
            int actualStops = sectors.Count - 1;

            if (actualStops == stopCount)
                return "Available";
            else
                return null;
        }

  
        private void bindSearchSummary()
        {
            SearchResult.searchSummary += @"<div class='top_headline'>" +
                        oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + "  to " + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityName + "<br />" +
                        "<span style='font-size: 13px;'>" + oSearchDetails.flightFareSearchRQ.Segments[0].Date;

            if (oSearchDetails.flightFareSearchRQ.Segments.Count() == 2)
            {
                SearchResult.searchSummary += "- " + oSearchDetails.flightFareSearchRQ.Segments[1].Date;
            }
            SearchResult.searchSummary += ", " + (oSearchDetails.flightFareSearchRQ.Adults + oSearchDetails.flightFareSearchRQ.Children + oSearchDetails.flightFareSearchRQ.Infants) + " Passenger(s) | " + oSearchDetails.flightFareSearchRQ.CabinClass + " </span>" +
                    "</div>";
        }
        private void FareNotFound()
        {
            SearchResult.fares = "<div  style='background:#FFF; padding:15px;'>" +
              "<div style='float:left; margin-bottom:10px; color:#036; font-weight:bold; font-size:18px;'><i class='fa fa-search'></i>" +
                          "You Search for.....</div>" +
                                  "<div style='border:#e0e0e1 solid 1px; float:left; width:100%; margin-bottom:15px; border-radius:5px 5px 0px 0px;'>" +
                                  "<div style='float:left; border-bottom:#e0e0e1 dashed 2px; padding:10px; width:100%; color:#09429b; font-size:16px;'><p><strong style='color:#00275d;'>Depart:</strong> " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName + "," + oSearchDetails.flightFareSearchRQ.Segments[0].Date + "</p></div>";
            if (oSearchDetails.flightFareSearchRQ.Segments.Count == 2)
            {
                SearchResult.fares += "<div style='float:left; padding:10px; width:100%; color:#09429b; font-size:16px;'><p><strong style='color:#00275d;'>Return:</strong> " + oSearchDetails.flightFareSearchRQ.Segments[1].Origin.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[1].Origin.AirportCountryName + "," + oSearchDetails.flightFareSearchRQ.Segments[1].Date + "</p></div>";
            }
            SearchResult.fares += "</div>" +
            "<div style='float:left; background:#fcf8e3; border:#faebcc solid 1px; width:100%; padding:10px; font-size:16px; color:#a66d3b;'><i class='fa fa-exclamation-triangle'></i> " +
                       "We Couldn't Find Any Flights Matching Your Criteria  <p>If your travel in next 3 days, please call us at <strong>" + WebsiteStaticData.ContactNo1 + "</strong> for further assistance </p></div>" +
                       "<div style='float:left; width:100%; background:#f7f7f9; border:#e1e1e8 solid 1px; padding:15px 30px;'>" +
                       "<h4>From here, you can choose one of the following options</h4>" +
                       "<p><strong>1.</strong> Confirm that your information is correct, and try searching again</p>" +
                       "<p><strong>2.</strong> Enter new search Criteria</p>" +
                       "<p><strong>3.</strong> Call us at <strong>" + WebsiteStaticData.ContactNo1 + "</strong> for further assistance</p>" +
                       "<p>&nbsp;</p><p>&nbsp;</p><p>&nbsp;</p>" +
                       "<h3>Thank you for choosing Galaxyflight</h3>" +
                       "</div>" +
                    "<div class='clearfix'></div>" +
    "</div>";
        }

        private void FareNotFoundSPN()
        {
            SearchResult.fares = "<div  style='background:#FFF; padding:15px;'>" +
              "<div style='float:left; margin-bottom:10px; color:#036; font-weight:bold; font-size:18px;'><i class='fa fa-search'></i>" +
                          "Usted busca.....</div>" +
                                  "<div style='border:#e0e0e1 solid 1px; float:left; width:100%; margin-bottom:15px; border-radius:5px 5px 0px 0px;'>" +
                                  "<div style='float:left; border-bottom:#e0e0e1 dashed 2px; padding:10px; width:100%; color:#09429b; font-size:16px;'><p><strong style='color:#00275d;'>Partir:</strong> " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCountryName + "," + oSearchDetails.flightFareSearchRQ.Segments[0].Date + "</p></div>";
            if (oSearchDetails.flightFareSearchRQ.Segments.Count == 2)
            {
                SearchResult.fares += "<div style='float:left; padding:10px; width:100%; color:#09429b; font-size:16px;'><p><strong style='color:#00275d;'>Regresar:</strong> " + oSearchDetails.flightFareSearchRQ.Segments[1].Origin.AirportCityName + ", " + oSearchDetails.flightFareSearchRQ.Segments[1].Origin.AirportCountryName + "," + oSearchDetails.flightFareSearchRQ.Segments[1].Date + "</p></div>";
            }
            SearchResult.fares += "</div>" +
            "<div style='float:left; background:#fcf8e3; border:#faebcc solid 1px; width:100%; padding:10px; font-size:16px; color:#a66d3b;'><i class='fa fa-exclamation-triangle'></i> " +
                       "No pudimos encontrar ningún vuelo que coincida con sus criterios  <p>Si su viaje es en los próximos 3 días, por favor llámenos al <strong>" + WebsiteStaticData.ContactNo1 + "</strong> para obtener más ayuda </p></div>" +
                       "<div style='float:left; width:100%; background:#f7f7f9; border:#e1e1e8 solid 1px; padding:15px 30px;'>" +
                       "<h4>Desde aquí, puede elegir una de las siguientes opciones</h4>" +
                       "<p><strong>1.</strong> Confirme que su información es correcta y vuelva a intentar la búsqueda</p>" +
                       "<p><strong>2.</strong> Ingrese nuevos criterios de búsqueda</p>" +
                       "<p><strong>3.</strong> Llámenos al <strong>" + WebsiteStaticData.ContactNo1 + "</strong> para obtener más ayuda</p>" +
                       "<p>&nbsp;</p><p>&nbsp;</p><p>&nbsp;</p>" +
                       "<h3>Gracias por elegir Findflightcost</h3>" +
                       "</div>" +
                    "<div class='clearfix'></div>" +
    "</div>";
        }
        private void CheckChoosenFare(Itineraries items, string totalPrice, string valCarrier, string index)
        {
            List<Itinerary> iten = null;
            string gds = string.Empty;
            string indx = string.Empty;
            string O_fltNum = Request.QueryString["amp;O_fltNum"].ToString();
            string O_DepartAirportCode = Request.QueryString["amp;O_DepartAirportCode"].ToString();
            string O_ArrivalAirportCode = Request.QueryString["amp;O_ArrivalAirportCode"].ToString();
            string O_DepartTime = Request.QueryString["amp;O_DepartTime"].ToString();
            string O_ArrivalTime = Request.QueryString["amp;O_ArrivalTime"].ToString();

            if (O_fltNum != null && O_ArrivalAirportCode != null && O_DepartAirportCode != null)
            {
                if (oSearchDetails.flightFareSearchRQ.Segments.Count == 1)
                {
                    iten = (from Itinerary i in items.Items
                            where
                            //Convert.ToDouble(i.GrandTotal).ToString("f2") == Convert.ToDouble(totalPrice).ToString("f2") &&
                            i.ValCarrier.ToUpper() == valCarrier.ToUpper() && i.Sectors[0].FltNum == O_fltNum &&
                            i.Sectors[0].Departure.AirportCode == O_DepartAirportCode && i.Sectors[0].Arrival.AirportCode == O_ArrivalAirportCode &&
                            i.Sectors[0].Departure.Time == O_DepartTime && i.Sectors.Last().Arrival.Time == O_ArrivalTime
                            select i).ToList();
                }
                else if (oSearchDetails.flightFareSearchRQ.Segments.Count == 2)
                {

                    string R_fltNum = Request.QueryString["amp;R_fltNum"].ToString();
                    string R_DepartAirportCode = Request.QueryString["amp;R_DepartAirportCode"].ToString();
                    string R_ArrivalAirportCode = Request.QueryString["amp;R_ArrivalAirportCode"].ToString();
                    string R_DepartTime = Request.QueryString["amp;R_DepartTime"].ToString();
                    string R_ArrivalTime = Request.QueryString["amp;R_ArrivalTime"].ToString();

                    iten = (from Itinerary i in items.Items
                            where
                            //Convert.ToDouble(i.GrandTotal).ToString("f2") == Convert.ToDouble(totalPrice).ToString("f2") &&
                            i.ValCarrier.ToUpper() == valCarrier.ToUpper() && i.Sectors[0].FltNum == O_fltNum &&
                            i.Sectors[0].Departure.AirportCode == O_DepartAirportCode && i.Sectors[0].Arrival.AirportCode == O_ArrivalAirportCode
                              && i.Sectors.Any(s => s.IsReturn == true && s.FltNum == R_fltNum && s.Departure.AirportCode == R_DepartAirportCode && s.Arrival.AirportCode == R_ArrivalAirportCode) &&
                               i.Sectors[0].Departure.Time == O_DepartTime && i.Sectors.Last(s => s.IsReturn == false).Arrival.Time == O_ArrivalTime
                               && i.Sectors.First(s => s.IsReturn).Departure.Time == R_DepartTime && i.Sectors.Last(s => s.IsReturn == true).Arrival.Time == R_ArrivalTime
                            select i).ToList();
                }
            }
            else if (index.Contains('|'))
            {
                gds = index.Split('|')[1];
                indx = index.Split('|')[0];
                index = indx;
                iten = (from Itinerary i in items.Items
                        where
                        //Convert.ToDouble(i.GrandTotal).ToString("f2") == Convert.ToDouble(totalPrice).ToString("f2") &&
                        i.ValCarrier.ToUpper() == valCarrier.ToUpper()
                        && i.IndexNumber == Convert.ToInt16(indx) && i.Provider == gds
                        select i).ToList();
            }
            else if (iten == null || iten.Count == 0)
            {
                iten = (from Itinerary i in items.Items
                        where
                        //Convert.ToDouble(i.GrandTotal).ToString("f2") == Convert.ToDouble(totalPrice).ToString("f2") &&
                        i.ValCarrier.ToUpper() == valCarrier.ToUpper() && i.IndexNumber == Convert.ToInt16(index)
                        select i).ToList();
            }
            if (iten == null || iten.Count == 0)
            {

                iten = (from Itinerary i in items.Items
                        where
                        //Convert.ToDouble(i.GrandTotal).ToString("f2") == Convert.ToDouble(totalPrice).ToString("f2") &&
                        i.ValCarrier.ToUpper() == valCarrier.ToUpper()
                        select i).ToList();
            }
            if (iten.Count > 0)
            {

                MarkupInfoJson = JsonConvert.SerializeObject(iten[0].MarkupInfo);
                Response.Redirect("/passengerdetails?id=" + searchId + "&inx=" + iten[0].IndexNumber + "&sup=" + iten[0].Provider, false);
            }

        }
        private void bindFares(Itineraries itins, string Guid)
        {
             
            var BookThisPhonefare = fof.Models.UTM.FCcontentEN.BookThisPhonefare;
            var Whatisphonefare = fof.Models.UTM.FCcontentEN.Whatisphonefare;
            var Seatavailblityoninlinepopup = fof.Models.UTM.FCcontentEN.Seatavailblityoninlinepopup;
            var GetAnInstantCallback = fof.Models.UTM.FCcontentEN.GetAnInstantCallback;
            var OR = fof.Models.UTM.FCcontentEN.OR;
            var PleaseEnterYourNumber = fof.Models.UTM.FCcontentEN.PleaseEnterYourNumber;
            var CallOnlyOffer = fof.Models.UTM.FCcontentEN.CallOnlyOffer;
            var callnow = fof.Models.UTM.FCcontentEN.callnow;
            var Callme = fof.Models.UTM.FCcontentEN.Callme;
            var withMajorairlines = fof.Models.UTM.FCcontentEN.withMajorairlines;
            var ExclusiveDeals = fof.Models.UTM.FCcontentEN.ExclusiveDeals;
            var PricePerAdult = fof.Models.UTM.FCcontentEN.PricePerAdult;
            var departure = fof.Models.UTM.PCcontentEN.departure;
            var Return = fof.Models.UTM.PCcontentEN.Return;
            var roundtrip = fof.Models.UTM.FCcontentEN.roundtrip;
            var oneway = fof.Models.UTM.FCcontentEN.oneway;
            var farecss = "";
            var newtrip = "";
            var cabinclass = itins.Items[0].Sectors[0].CabinClass.Name;

            var cabinclass1 = itins.Items[0].Sectors[0].Class;
            if (campaign.ToLower().Contains("ffc_vj"))
            {

                if (itins.Items[0].Sectors[0].CabinClass.Name == "First Class")
                {
                    cabinclass = "Primera clase";
                }
                else if (itins.Items[0].Sectors[0].CabinClass.Name == "Premium Economy")
                {
                    cabinclass = "Premium económica";
                }
                else if (itins.Items[0].Sectors[0].CabinClass.Name == "Business")
                {
                    cabinclass = "Negocios";
                }
                else
                {
                    cabinclass = "Económica";
                }

            }
            if (campaign.ToLower().Contains("ffc_vj"))
            {
                BookThisPhonefare = fof.Models.UTM.FCcontentSPN.BookThisPhonefare;
                Whatisphonefare = fof.Models.UTM.FCcontentSPN.Whatisphonefare;
                Seatavailblityoninlinepopup = fof.Models.UTM.FCcontentSPN.Seatavailblityoninlinepopup;
                GetAnInstantCallback = fof.Models.UTM.FCcontentSPN.GetAnInstantCallback;
                OR = fof.Models.UTM.FCcontentSPN.OR;
                PleaseEnterYourNumber = fof.Models.UTM.FCcontentSPN.PleaseEnterYourNumber;
                CallOnlyOffer = fof.Models.UTM.FCcontentSPN.CallOnlyOffer;
                callnow = fof.Models.UTM.FCcontentSPN.callnow;
                Callme = fof.Models.UTM.FCcontentSPN.Callme;
                withMajorairlines = fof.Models.UTM.FCcontentSPN.withMajorairlines;
                ExclusiveDeals = fof.Models.UTM.FCcontentSPN.ExclusiveDeals;
                PricePerAdult = fof.Models.UTM.FCcontentSPN.PricePerAdult;
                departure = fof.Models.UTM.PCcontentSPN.departure;
                Return = fof.Models.UTM.PCcontentSPN.Return;
                roundtrip = fof.Models.UTM.FCcontentSPN.roundtrip;
                oneway = fof.Models.UTM.FCcontentSPN.oneway;
                farecss = "style=font-size:12px;";
            }
            string currencySymbole = itins.Items[0].CurrencySymble.ToString();
            List<Itinerary> distinctItins = itins.Items.GroupBy(m => new { m.ValCarrier, m.GrandTotal }).Select(a => a.FirstOrDefault()).ToList();

            decimal originalGrandTotal = (decimal)Math.Round(((Convert.ToDouble(distinctItins[0].GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate))/ (distinctItins[0].AdultInfo.NoAdult + distinctItins[0].ChildInfo.NoChild + distinctItins[0].InfantInfo.NoInfant)), 2);
            decimal tenPercentDiscount = originalGrandTotal - 10m;
            decimal popupPercentDiscount = originalGrandTotal - 20m;
            var totalCharge = tenPercentDiscount.ToString("0.00");
            var PupupFare = popupPercentDiscount.ToString("0.00");

            SearchResult.PhoneFares = "";
            SearchResult.popupFare = "";
            //var campaignID = "";
            if (HttpContext.Request.Cookies["TD_SourceMedia"] != null)
            {
                SearchResult.PhoneFares = @"<div class='offer_head'>" +
                              "<a href='tel:" + WebsiteStaticData.ContactNo1 + "' class='offer_section'>" +
                               "<div class='content_'>" +
                                 "<h4 " + farecss + ">" + BookThisPhonefare + " <br /><span>(" + withMajorairlines + ")</span></h4>" +
                                 "<div class='call_num'>" +
                                  "<h3>" + callnow + " &nbsp;" + WebsiteStaticData.ContactNo1 + "</h3>" +
                                 "<p>" + Whatisphonefare + "</p>" +
                                 "</div>" +
                                 "<div class='price_div'>" +
                                     "<span class='zoom-in-out-box'>" +
                                     "<img src='/Images/phone-callOffer.png' style='height: 25px; height: 25px; vertical-align: text-top;' />" +
                                     " </span>" +
                                      "<h3>" +
                                      "&nbsp;&nbsp;" + currencySymbole + totalCharge +
                                     " </h3>" +
                                 " </div></div> " +
                              "</a>" +
                          "<div class='loader_'></div>" +
                      "</div>";

                var TripType = "OneWay";
                newtrip = "OneWay";
                var Returndate = "OneWay";
                if (oSearchDetails.flightFareSearchRQ.Segments.Count == 2)
                {
                    TripType = "RoundTrip";
                    newtrip = "RoundTrip";
                    Returndate = oSearchDetails.flightFareSearchRQ.Segments[1].Date.ToString();

                }
                if (campaign.ToLower().Contains("ffc_vj"))
                {
                    newtrip = oneway;
                    if (oSearchDetails.flightFareSearchRQ.Segments.Count == 2)
                    {
                        newtrip = roundtrip;
                    }
                }

                SearchResult.popupFare = @"<div class='fare-popup-container' id='Modal_popup'>" +
"<div class='fare-popup'>" +
"<div class='close-btn'><i class='fa fa-times' aria-hidden='true' style='font-size:18px;padding:2px;color: white;'></i> </div>" +
"<div class='pop-header'>" +
"<div class='log-section'>" +
"<img src='../Images/logo.png' alt='logo' style='height:45px; width:auto;' />" +
"</div>" +
//"<div class='timmer-section text-end'>" +
//"<div class='timmerCon'>Book The Deal!</div>" +
//"<p onload='startCountdown(600)'>Ends In " +
//"<body onload='startCountdown(300);'>" +
//"<span id='min-pop'></span></body>" +
//"</p>" +
//"</div>" +
"</div>" +
" <div class='price-deal-section'>" +
" <div class='deals-dest'>" + ExclusiveDeals + " <br><span>" + itins.Items[0].Sectors[0].Departure.AirportCityName + "<span style='color:#363636;'> - </span>" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityName + "</span></div>" +
"<div class='section-price text-end'>" + CallOnlyOffer + "<br> <span class='ng-binding'>"+ distinctItins[0].CurrencySymble + PupupFare + "</span> <br> " + PricePerAdult + "</div>" +
" </div>" +
 "<div class='section-types-class'>" + newtrip + ", <span>" + cabinclass + "</span></div>" +
 " <div class=' px-2 py-1'>" +
 "<div class='depart_and_return'>" +
 " <div class='col-md-5'>" +
 "<div class='section-flight-destination'>" +
 "<div class='dep-ret'>" + departure + "</div>" +
 " <div class='dest-code'>" + itins.Items[0].Sectors[0].Departure.AirportCode + "</div>" +
 //"<div class='dest-name'>" + oSearchDetails.flightFareSearchRQ.Segments[0].Origin.AirportCityName + "</div>" +

 "<div class='dest-date'><b>" + oSearchDetails.flightFareSearchRQ.Segments[0].Date.ToString() + "</b></div>" +
 "</div>" +
 "</div>" +
 "<div class='col-md-2 '>" +
 "<i class='fa fa-exchange' aria-hidden='true' style='font-size:25px;color: #363636;'></i>" +
 "</div>" +
 "<div class='col-md-5 text-end'>" +
 "<div class='section-flight-destination'>";
                if (TripType != "OneWay")
                {
                    SearchResult.popupFare += "<div class='dep-ret'>" + Return + "</div>";
                }
                else
                {
                    SearchResult.popupFare += "<div class='dep-ret'>&nbsp;</div>";
                }
                SearchResult.popupFare += "<div class='dest-code'>" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode + "</div>" +
                 //"<div class='dest-name'>" + oSearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCityName + "</div>" +
                 " <div class='dest-date'><b>" + Returndate + "</b></div>" +
                 " </div>" +
                 " </div>" +
                 " </div>" +
                 "</div>" +
                 "<div class='call-section-b py-2'>" +
                 "<a href='tel:" + WebsiteStaticData.ContactNo1 + "'>" + callnow + " &nbsp;" +
                 "<i class='fa fa-phone phoneicon zoom-in-out-box'></i> " + WebsiteStaticData.ContactNo1 + "</a>" +
                 "</div>" +
                 "<p>" + Seatavailblityoninlinepopup + "</p>" +
                 " <div class='or-col my-1'>" + OR + "</div>" +
                 "<div class='num-call'>" + GetAnInstantCallback + "</div>" +
                 "<div class='form-input input-box px-2 mb-4'>" +
                 "<input type='text' id='contactnumber' name='text'  onkeypress='return isNumberKey(event)' class='input-num' maxlength='12' placeholder=" + PleaseEnterYourNumber + ">" +
                 "<button type='button' class='btn-call' onclick='return emailad();'>" + Callme + "</button>" +
                 " </div>" +
                 "</div>" +
                 "</div>";
            }

            int ItinCount = 0;
            foreach (Itinerary itin in distinctItins)
            {

                int AlternateTiming = itins.Items.Count(c => (c.ValCarrier == itin.ValCarrier) && (c.GrandTotal == itin.GrandTotal));
                ItinCount++;
                SearchResult.fares += bindFares(itins, itin, AlternateTiming, ItinCount, Guid);
                FatestTimingPriceString += "," + Math.Round((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant), 2).ToString();

            }
            SearchResult.CheapestValue = Math.Round(((Convert.ToDouble(distinctItins[0].GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itins.Items[0].AdultInfo.NoAdult + itins.Items[0].ChildInfo.NoChild + itins.Items[0].InfantInfo.NoInfant)), 2).ToString();
            SearchResult.MinValue = Math.Round((Convert.ToDouble(distinctItins[0].GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itins.Items[0].AdultInfo.NoAdult + itins.Items[0].ChildInfo.NoChild + itins.Items[0].InfantInfo.NoInfant)).ToString();
            SearchResult.MaxValue = Math.Round((Convert.ToDouble(distinctItins[distinctItins.Count - 1].GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itins.Items[0].AdultInfo.NoAdult + itins.Items[0].ChildInfo.NoChild + itins.Items[0].InfantInfo.NoInfant)).ToString();
            Itinerary_Sector sectOut1 = itins.Items[0].Sectors.Find(
                 delegate (Itinerary_Sector sect)
                 {
                     return sect.IsReturn != true;
                 }
                 );

            Itinerary_Sector sectOut2 = itins.Items[0].Sectors.FindLast(
                delegate (Itinerary_Sector sect)
                {
                    return sect.IsReturn != true;
                }
                );
            if (sectOut1 != null && sectOut2 != null)
            {
                SearchResult.CheapestTiming = com.GetTotalJourneyTime(itins.Items[0], "Outbound");
            }
        }
        private string bindFares(Itineraries itins, Itinerary itin, int AlternateTiming, int ItinCount, string Guid)
        {
            var tdirect = fof.Models.UTM.FCcontentEN.direct;
            var tstop = fof.Models.UTM.FCcontentEN.stop;
            var tstops = fof.Models.UTM.FCcontentEN.stops;
            var select = fof.Models.UTM.FCcontentEN.select;
            var person = fof.Models.UTM.FCcontentEN.person;
            var roundtrip = fof.Models.UTM.FCcontentEN.roundtrip;
            var oneway = fof.Models.UTM.FCcontentEN.oneway;
            var flightdeatils = fof.Models.UTM.FCcontentEN.flightdetails;
            var moreflights = fof.Models.UTM.FCcontentEN.moreflights;

            if (campaign.ToLower().Contains("ffc_vj"))
            {
                tdirect = fof.Models.UTM.FCcontentSPN.direct;
                tstop = fof.Models.UTM.FCcontentSPN.stop;
                tstops = fof.Models.UTM.FCcontentSPN.stops;
                select = fof.Models.UTM.FCcontentSPN.select;
                person = fof.Models.UTM.FCcontentSPN.person;
                roundtrip = fof.Models.UTM.FCcontentSPN.roundtrip;
                oneway = fof.Models.UTM.FCcontentSPN.oneway;
                flightdeatils = fof.Models.UTM.FCcontentSPN.flightdetails;
                moreflights = fof.Models.UTM.FCcontentSPN.moreflights;
            }

            string journeyType = string.Empty;
            string journeyTypeclass = "";
            string Departurefrom = "";
            string Departureto = "";
            string Arivelfrom = "";
            string Arivelto = "";

            Itinerary_Sector sectRet = itin.Sectors.Find(
                  delegate (Itinerary_Sector sect)
                  {
                      return sect.Group == "1";
                  }
                  );

            Itinerary_Sector sectOut1 = itin.Sectors.Find(
                delegate (Itinerary_Sector sect)
                {
                    return sect.IsReturn != true;
                }
                );

            Itinerary_Sector sectOut2 = itin.Sectors.FindLast(
                delegate (Itinerary_Sector sect)
                {
                    return sect.IsReturn != true;
                }
                );

            Itinerary_Sector sectIn1 = itin.Sectors.Find(
               delegate (Itinerary_Sector sect)
               {
                   return sect.IsReturn == true;
               }
               );

            Itinerary_Sector sectIn2 = itin.Sectors.FindLast(
                delegate (Itinerary_Sector sect)
                {
                    return sect.IsReturn == true;
                }
                );

            if (sectOut1 != null && sectOut2 != null)
            {
                var DepartFrom = sectOut1.Departure.Time;
                var a = DepartFrom.Split(':');
                var DepartFromMin = Convert.ToInt32(a[0]) * 60 + Convert.ToInt32(a[1]);

                Departurefrom = "data-departurefrom='" + DepartFromMin + "'";

                var RetuenTo = sectOut2.Arrival.Time;
                var b = RetuenTo.Split(':');
                var RetuenToMin = Convert.ToInt32(b[0]) * 60 + Convert.ToInt32(b[1]);
                Arivelto = "data-arivelto='" + RetuenToMin + "'";
            }

            if (sectIn1 != null && sectIn2 != null)
            {
                var DepartTo = sectIn1.Departure.Time;
                var a = DepartTo.Split(':');
                var DepartToMin = Convert.ToInt32(a[0]) * 60 + Convert.ToInt32(a[1]);
                Departureto = "data-departureto='" + DepartToMin + "'";

                var ReturnTo = sectIn2.Arrival.Time;
                var b = ReturnTo.Split(':');
                var RetuenFromMin = Convert.ToInt32(b[0]) * 60 + Convert.ToInt32(b[1]);
                Arivelfrom = "data-arivelfrom='" + RetuenFromMin + "'";
            }

            if (sectRet != null)
            {
                journeyType = roundtrip;
            }
            else
            {
                journeyTypeclass = "flightresultboxoneW";
                journeyType = oneway;
                faresOO = oSearchDetails.ExchangeCurrency + itin.CurrencySymble + "" + Math.Round(((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2).ToString() + "<small style='font-weight:normal; font-size:12px;font-weight:300;display: inline !important;'>/" + person + "</small><small style='font-weight:normal; font-size:12px;font-weight:600;display: block;'>" + oSearchDetails.ExchangeCurrency + itin.CurrencySymble + (Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) + " Total</small>";
            }
;

            string str = string.Empty;
            str = com.GetStopOvers(itin, "Outbound", ref stops, "");
            str = "clas" + str.Replace(" ", "");
            str = (str == "clas2stops") ? "clas2stop" : str;

            List<Itinerary> distinctItins = itins.Items.FindAll(m => m.Provider == itin.Provider && m.ValCarrier == itin.ValCarrier && Math.Round(m.GrandTotal, 2) == Convert.ToDouble(itin.GrandTotal)).ToList();

            string style = !string.IsNullOrEmpty(soucre) ? "display: none;" : "";
            string triptype = sectRet != null ? roundtrip : oneway;
            string BestFareType = (Math.Round(((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2) + com.GetTotalJourneyTime(itin, "Outbound")).Replace(".", "").Replace("h ", "").Replace("m", "");
            string BestFareType2 = "cls" + (Math.Round(((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2) + com.GetTotalJourneyTime(itin, "Outbound")).Replace(".", "").Replace("h ", "").Replace("m", "");

            string dataPricemin = (itin.Sectors[0].AirV + Math.Round((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant), 2)).Replace(".", "");

            // 🔴🔴🔴 SIRF YAHAN SE CHANGE HUA HAI 🔴🔴🔴
            // Calculate per person price
            double perPersonPrice = Math.Round((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant), 2);

            // Calculate total price
            // Calculate total amount
            double totalAmount = Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate);
            double totalPrice = Math.Round(totalAmount, 2);

            // Total passengers count
            int totalPassengers = itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant;

            // 🔴 As Low As = Total Amount / Total Passengers (Per Person Price)
            double perPersonPriceForAsLowAs = Math.Round(totalAmount / totalPassengers, 2);

            // As Low As div - sirf 1 se zyada passengers par dikhega
            string asLowAsDiv = string.Empty;
            if (totalPassengers > 1)
            {
                asLowAsDiv = @"<div class='_aslows' data-toggle='tooltip' data-placement='bottom' title='As Low as " + itin.CurrencySymble + " " + perPersonPriceForAsLowAs.ToString("0.00") + @"/ Per Pax'>
        <span class='icons aslowas_icon'></span> As Low as " + itin.CurrencySymble + " " + perPersonPriceForAsLowAs.ToString("0.00") + @" <span class='icons info_icon'></span>
    </div>";
            }

            string airlineCode = itin.Sectors[0].AirV.ToUpper();
            int stopCount = itin.Sectors.Count(s => !s.IsReturn) - 1;

            string fare = @"<div " + Departurefrom + " " + Arivelto + " " + Departureto + " " + Arivelfrom +
                          " data-price='" + perPersonPrice.ToString() +
                          "' data-airline='" + airlineCode +
                          "' data-stops='" + stopCount +
                          "' class='flight-list-v2 mb-15 " + BestFareType2 + " " + BestFareType + " " + dataPricemin + " cls" + itin.Sectors[0].AirV + " " + str + "' id='scr" + itin.IndexNumber + "'>";
                    //string fare = "";

            fare += "<div class=\"flight_block\"> <div class=\"_flt_block_top\"><div class=\"_flt_info roundtripblock\">"
                    + outboundSummary(itin) +
                    inboundSummary(itin, AlternateTiming, ItinCount) +
                    "</div>" +

            @"<div class='_flt_price'>
    <div class='_fltfareWrapper'>
        <div class='_fltamount'>
            " + itin.CurrencySymble + "" + totalPrice.ToString("0.00") + @"
        </div>
        " + asLowAsDiv + @"
        <a href='/passengerDetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + @"' class='btn flt_book_btn'>Book Now</a>
    </div>
</div>" +

            "</div>" +

            // 🔻 FOOTER SAME RAKHA (sirf onclick fix kiya)
            @"<div class='_flt_block_footer'>
    <div class='_left'>
        <div class='flight-booking-detail'>
            <div class='flight-booking-detail-header'>
                <a href='javascript:;' class='_fltlink _blue' onclick='showflightdetails(" + itin.IndexNumber + @")'>
                    Show Details
                    <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'>
                        <path d='M7.41 8.59L12 13.17l4.59-4.58L18 10l-6 6-6-6 1.41-1.41z'></path>
                        <path fill='none' d='M0 0h24v24H0V0z'></path>
                    </svg>
                </a>
            </div>
        </div>
    </div>

</div>";

            // 🔥 YEH SABSE IMPORTANT HAI (flightDetails inject)
            fare += "<div id='fd_" + itin.IndexNumber + "' style='display:none;'>";

            fare += flightDetails(itin, "outbound");

            if (sectRet != null)
            {
                fare += flightDetails(itin, "inbound");
            }
            // 🔥 FOOTER SIRF EK BAAR YAHAN
            fare += "<div class='details-footer'>" +
                        "<button class='close_button' type='button' data-dismiss='modal'>Close</button>" +
                        "<div class='popup-price-section'>" +
                        "<div class='total_price'>" +
                    itin.CurrencySymble + " " + totalPrice.ToString("0.00") +
                    "<em> total <span>for all travellers</span></em>" +
                "</div>"+
                           "<input type='button' value='Book' class='pop-book_button' onclick=\"window.location.href='/passengerDetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "'\">"+
                        "</div>" +
                    "</div>";

         
            fare += "</div>";

            fare += "</div></div>";

            FatestTimingString += "," + com.GetTotalJourneyTime(itin, "Outbound");
            string FatestTimingStrings = com.GetTotalJourneyTime(itin, "Outbound").Replace("h", "").Replace(" ", ".").Replace("m", "");
            string[] timingstring = FatestTimingStrings.Split('.');
            string hours = timingstring[0];
            string Minuts = timingstring[1];
            if (timingstring[0].Length == 1)
            {
                hours = "0" + timingstring[0];
            }
            if (timingstring[1].Length == 1)
            {
                Minuts = "0" + timingstring[1];
            }

            FatestTimingStringfilter += "," + hours + "." + Minuts;
            return fare;
        }



        private string inboundSummary(Itinerary itin, int AlternateTiming, int ItinCount)
        {
            try
            {
                string fare = string.Empty;
                Itinerary_Sector sectIn1 = itin.Sectors.Find(
                   delegate (Itinerary_Sector sect)
                   {
                       return sect.IsReturn == true;
                   }
                   );

                Itinerary_Sector sectIn2 = itin.Sectors.FindLast(
                    delegate (Itinerary_Sector sect)
                    {
                        return sect.IsReturn == true;
                    }
                    );

                if (sectIn1 != null && sectIn2 != null)
                {
                    var daysadd = ((DateTimeOffset.Parse(sectIn2.Arrival.DateTimeStamp)).Day) - ((DateTimeOffset.Parse(sectIn1.Departure.DateTimeStamp)).Day);
                    List<Itinerary_Sector> sects = null;
                    sects = com.GetSectores(itin, "inbound", ref stops);

                    string stopsTooltip = "";
                    int stopCount = 0;

                    foreach (Itinerary_Sector sect in sects)
                    {
                        if (sect.TransitTime != "" && sect.TransitTime != "00h:00m")
                        {
                            stopCount++;
                            string layoverTime = sect.TransitTime.Replace("Layover - ", "");
                            string airportCode = sect.Arrival.AirportCode;
                            stopsTooltip += airportCode + "      " + layoverTime + "";
                        }
                    }

                    string totalJourneyTime = itin.Sectors[itin.Sectors.Count - 1].ElapsedTime;
                    totalJourneyTime = totalJourneyTime.Replace("h", "h ").Replace("m", "m");

                    string stopText = stopCount == 0 ? "Direct": stopCount == 1 ? "1 Stop" : stopCount + " Stops";

                    string tooltipText = stopCount > 0 ? "Stop Layover Time" + stopsTooltip : "Direct Flight";

                    fare = @"<div class='_fltsector onreturn'>
    <div class='_fltAirDt'>
        <img src='../AirlinesLogo/" + sectIn1.AirV + @".png' />
        <span class='_fltAirlineName'>" + sectIn1.AirV + @"</span>
    </div>
    <div class='_flt_leg_options'>
        <div class='_flt_leg_block'>
          
            <div class='_flt_timmings'>
                <div class='city_time'>
                    <div class='_fltHour'>" + DateTime.Parse(sectIn1.Departure.Time).ToString("HH:mm") + @"</div>
                    <div class='_fltCity'>" + sectIn1.Departure.AirportCode + @"</div>
                </div>
                <div class='_flt_splitter'>
                    <div class='_stopdot'>";
                                fare += @"
                        <div class='_stop'>
                            <span class='stopat' data-toggle='tooltip' data-html='true' title='" + tooltipText + @"'>" + stopText + @"</span>
                            <span class='stoptime'>" + totalJourneyTime + @"</span>
                        </div>";

                    fare += @"
                    </div>
                    <span class='_ftline'></span>
                </div>
                <div class='city_time'>
                    <div class='_fltHour'>" + DateTime.Parse(sectIn2.Arrival.Time).ToString("HH:mm");

                    if (daysadd > 0)
                    {
                        fare += "<sup>+" + daysadd + "</sup>";
                    }

                    fare += @"</div>
                    <div class='_fltCity'>" + sectIn2.Arrival.AirportCode + @"</div>
                </div>
            </div>
        </div>
    </div>
</div>";

                    return fare;
                }
                else
                {
                    return "";
                }
            }
            catch { return ""; }
        }
        private string outboundSummary(Itinerary itin)
        {
            try
            {
                string fareo = string.Empty;
                Itinerary_Sector sectOut1 = itin.Sectors.Find(
                  delegate (Itinerary_Sector sect)
                  {
                      return sect.IsReturn != true;
                  }
                  );

                Itinerary_Sector sectOut2 = itin.Sectors.FindLast(
                    delegate (Itinerary_Sector sect)
                    {
                        return sect.IsReturn != true;
                    }
                    );

                if (sectOut1 != null && sectOut2 != null)
                {
                    var daysadd = ((DateTimeOffset.Parse(sectOut2.Arrival.DateTimeStamp)).Day) - ((DateTimeOffset.Parse(sectOut1.Departure.DateTimeStamp)).Day);
                    List<Itinerary_Sector> sects = null;
                    sects = com.GetSectores(itin, "outbound", ref stops);

                    string stopsTooltip = "";
                    int stopCount = 0;

                    foreach (Itinerary_Sector sect in sects)
                    {
                        if (sect.TransitTime != "" && sect.TransitTime != "00h:00m")
                        {
                            stopCount++;
                            string layoverTime = sect.TransitTime.Replace("Layover - ", "");
                            string airportCode = sect.Arrival.AirportCode;
                            stopsTooltip += airportCode + "      " + layoverTime + " ";
                        }
                    }

                    string totalJourneyTime = itin.Sectors[0].ElapsedTime;
                    totalJourneyTime = totalJourneyTime.Replace("h", "h ").Replace("m", "m");

                    string stopText = stopCount == 0 ? "Direct" : stopCount == 1 ? "1 Stop" : stopCount + " Stops";
                    string tooltipText = stopCount > 0 ? "Stop Layover Time" + stopsTooltip : "Direct Flight";

                    fareo = @"<div class='_fltsector onward'>
    <div class='_fltAirDt'>
        <img src='../AirlinesLogo/" + sectOut1.AirV + @".png' />
        <span class='_fltAirlineName'>" + sectOut1.AirV + @"</span>
    </div>
    <div class='_flt_leg_options'>
        <div class='_flt_leg_block'>

            <div class='_flt_timmings'>
                <div class='city_time'>
                    <div class='_fltHour'>" + DateTime.Parse(sectOut1.Departure.Time).ToString("HH:mm") + @"</div>
                    <div class='_fltCity'>" + sectOut1.Departure.AirportCode + @"</div>
                </div>
                <div class='_flt_splitter'>
                    <div class='_stopdot'>";

                   
                                fareo += @"
                        <div class='_stop'>
                            <span class='stopat'  data-toggle='tooltip' data-html='true' title='" + tooltipText + @"'>" + stopText + @"</span>
                            <span class='stoptime'>" + totalJourneyTime + @"</span>
                        </div>";

                    fareo += @"
                    </div>
                    <span class='_ftline'></span>
                </div>
                <div class='city_time'>
                    <div class='_fltHour'>" + DateTime.Parse(sectOut2.Arrival.Time).ToString("HH:mm");

                    if (daysadd > 0)
                    {
                        fareo += "<sup>+" + daysadd + "</sup>";
                    }

                    fareo += @"</div>
                    <div class='_fltCity'>" + sectOut2.Arrival.AirportCode + @"</div>
                </div>
            </div>
           
        </div>
    </div>
</div>";

                    return fareo;
                }
                else
                {
                    return "";
                }
            }
            catch { return ""; }
        }
        private string flightDetails(Itinerary itin, string type)
        {
            string html = "";
            var sects = com.GetSectores(itin, type, ref stops);

            string wayType = type == "outbound" ? "Outbound" : "Inbound";

            string journeyDate = DateTime.Parse(sects[0].Departure.DateTimeStamp)
                                .ToString("ddd dd MMM yy");

            string fromCode = sects[0].Departure.AirportCode;
            string fromCity = sects[0].Departure.AirportName;

            string toCode = sects[sects.Count - 1].Arrival.AirportCode;
            string toCity = sects[sects.Count - 1].Arrival.AirportName;

            string duration = sects[0].ElapsedTime;

            html += "<article class='details-content'>";

            html += "<div class='airline-summary_details'>" +
                    "<div class='icon-area'>" +
                        "<div class='icon'><i class='fa fa-plane fa-rotate-45'></i></div>" +
                        "<div class='date-summary'>" +
                            "<i class='fa fa-plane fa-rotate-45'></i>" +
                            "<div class='way-type'>" + wayType + "</div>" +
                            "<div class='journey-date'>" + journeyDate + "</div>" +
                        "</div>" +
                    "</div>" +

                    "<div class='detail-area'>" +
                        "<div class='depart-summary'>" +
                            "<div class='iata-code'>" + fromCode + "</div>" +
                            "<div class='port-name'>" + fromCity + "</div>" +
                        "</div>" +

                        "<div class='divider-area'><div class='divider'></div></div>" +

                        "<div class='arrive-summary'>" +
                            "<div class='iata-code'>" + toCode + "</div>" +
                            "<div class='port-name'>" + toCity + "</div>" +
                        "</div>" +
                    "</div>" +

                    "<div class='tjourney-area'>" +
                        "<div class='text-content'>" +
                            "<strong>Journey duration</strong>" +
                            "<em>" + duration + "</em>" +
                        "</div>" +
                    "</div>" +
                "</div>";

            foreach (var sect in sects)
            {
                string baggageText = "1 Pc, Cabin: 7 KG";

                if (sect.CabinClass.Name != null)
                {
                    string cabinClass = sect.CabinClass.Name.ToLower();

                    if (cabinClass.Contains("business") || cabinClass.Contains("first"))
                    {
                        baggageText = "0 Pc, Cabin: 7 KG";
                    }
                }

                html += "<div class='detail-container'>" +

                    "<div class='airline-summary'>" +
                        "<div class='alogo'>" +
                            "<img src='../AirlinesLogo/" + sect.AirV + ".png'>" +
                        "</div>" +
                        "<div class='summary-text'>" +
                            "<span class='airline-code'>" + sect.AirV + "-" + sect.FltNum + "</span>" +
                            "<span class='airline-name'>" + sect.AirV + "</span>" +
                            "<span class='cabin-class'>" + sect.CabinClass.Name + "</span>" +
                        "</div>" +
                    "</div>" +

                    "<div class='detail-summary'>" +

                        "<div class='depart-info'>" +
                            "<div class='time-section'>" +
                                "<div class='depart-time'>" + sect.Departure.Time + "</div>" +
                            "</div>" +
                            "<div class='place-details'>" +
                                "<div class='rounded-circle'></div>" +
                                "<div class='port-wrapper'>" +
                                    "<div class='port-name'>" +
                                        "<span class='iata-code'>" + sect.Departure.AirportCode + "</span> " +
                                        sect.Departure.AirportName +
                                        "<em>" + DateTime.Parse(sect.Departure.DateTimeStamp).ToString("dd MMM") +
                                        (string.IsNullOrEmpty(sect.Departure.Terminal) ? "" : " Terminal " + sect.Departure.Terminal) +
                                        "</em>" +
                                    "</div>" +
                                "</div>" +
                            "</div>" +
                        "</div>" +

                        "<div class='blank-info'></div>" +

                        "<div class='arrive-info'>" +
                            "<div class='time-section'>" +
                                "<div class='depart-time'>" + sect.Arrival.Time + "</div>" +
                            "</div>" +
                            "<div class='place-details'>" +
                                "<div class='rounded-circle'></div>" +
                                "<div class='port-wrapper'>" +
                                    "<div class='port-name'>" +
                                        "<span class='iata-code'>" + sect.Arrival.AirportCode + "</span> " +
                                        sect.Arrival.AirportName +
                                        "<em>" + DateTime.Parse(sect.Arrival.DateTimeStamp).ToString("dd MMM") +
                                        (string.IsNullOrEmpty(sect.Arrival.Terminal) ? "" : "Terminal  " + sect.Arrival.Terminal) +
                                        "</em>" +
                                    "</div>" +
                                "</div>" +
                            "</div>" +
                        "</div>" +

                    "</div>" +

                    // 🔥 STATIC BAGGAGE
                    "<div class='baggage-summary'>" +
                        "<div class='baggage-details'>" + baggageText + "</div>" +
                    "</div>" +

                "</div>";

            }

            html += "</article>";

            return html;
        }
        [HttpPost]
        public JsonResult CallBack(string Contact)
        {
            try
            {
                emailContent2 += @"<table class='table'> <tbody>" +
                  "<tr>" +
                        "<td>Call back Request on</td>" +
                         "<td>:</td>" +
                        "<td>" + Contact + "</td>" +
                      "</tr>" +
                    "</tbody>" +
                  "</table>";
                object mailsent = GetSetDatabase.Sendcustomermail(WebsiteStaticData.SendMail, WebsiteStaticData.EmailID1,
                                                                           "Findflightcost Call Back Request",
                                                                           emailContent2,
                                                                            "",
                                                                           "");

                return Json(new { data = Contact });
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

        private DataTable GetExchangeRate(string baseCurrency, string requestedCurrency)
        {
            DataSet DS = null;
            try
            {
                using (SqlConnection SqlConn = DataConnection.GetConnection())
                {
                    SqlConn.Open();
                    using (SqlCommand SqlCmd = new SqlCommand("GET_SET_Exchange_Rate", SqlConn))
                    {
                        using (SqlDataAdapter SqlDA = new SqlDataAdapter())
                        {

                            SqlCmd.Parameters.Add(new SqlParameter("@paramBaseCurrency", baseCurrency));
                            SqlCmd.Parameters.Add(new SqlParameter("@paramExchangeCurrency", requestedCurrency));
                            SqlCmd.Parameters.Add(new SqlParameter("@paramCounter", "Select"));

                            SqlCmd.CommandType = CommandType.StoredProcedure;
                            SqlDA.SelectCommand = SqlCmd;
                            DS = new DataSet();
                            SqlDA.Fill(DS);
                            SqlConn.Close();
                            if (DS.Tables.Count > 0)
                            { return DS.Tables[0]; }
                            else
                                return null;
                        }
                    }
                }

            }
            catch
            {
                return null;
            }

        }

    }

}
