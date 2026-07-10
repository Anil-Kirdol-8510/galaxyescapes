using DataModel;
using Elmah.ContentSyndication;
using fof.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace fof.Controllers
{
    public class MoreResultController : Controller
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
        string MarkupInfoJson = "";
        string campaign = "";

        public string faresOO { set; get; }

        common com = new common();
        Dictionary<int, double> stops = new Dictionary<int, double>();


        public ActionResult Index(string id)
        {
            Airv = Request.QueryString.Get("valc");
            price = Request.QueryString.Get("frc").Replace("d", ".");
            soucre = "DIR";
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");

            if (String.IsNullOrEmpty(id))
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
                    SearchResult.HAP = campaign;

                    bingMoreResult(id, Airv, price, campaign);
                    PageTracker oTrack = new PageTracker();
                    if (oSearchDetails.Itinerary.MarkupInfo.InfantMarkupInfo != null || oSearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo != null || oSearchDetails.Itinerary.MarkupInfo.ChildMarkupInfo != null)
                    {
                        MarkupInfoJson = JsonConvert.SerializeObject(oSearchDetails.Itinerary.MarkupInfo);
                    }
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

        public string bingMoreResult(string Guid, string Airv, string price, string campaign)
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
                    if (itin.Items.Count > 1)
                    {
                        bindMoreFares(itin, Guid, Airv, price);
                    }
                    else
                    {
                        FareNotFound();
                    }
                }
                else
                {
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
        private void bindFlightFilter(Itineraries itins)
        {

            var obj = itins.Items.GroupBy(m => new { m.Sectors[0].AirV }).Select(a => a.FirstOrDefault()).ToList();
            bindStops(itins);
            foreach (var iti in obj.ToList())
            {
                string airlineCode = "cls" + (iti.Sectors[0].AirV).ToUpper();
                string stopscount = com.GetStopOvers(iti, "outbound", ref stops, campaign);
                SearchResult.airlinesFilter += "<li><input type='checkbox' name='filterAirlins' checked='true' class='filterCheckbox' onclick='filterAirlin(this.id)' id='" + iti.Sectors[0].AirV + "' value='" + iti.Sectors[0].AirV + "'>" +
                                   "<span class='Up_filter'>&nbsp;" + iti.Sectors[0].AirlineName + "</span></li>";
                SearchResult.matrixFilter += "<div class='item ng-scope'>" +
                   "<div class='fares-table-col airlinebgclr'>" +
                       "<div class='fares-table-al'>" +
                           "<a class='ng-binding' onclick='AirlineFilterByAirlines(this.id)' id='" + airlineCode + "' >" +
                               "<img src = '../AirlinesLogo/" + iti.Sectors[0].AirV + ".png' alt='" + iti.Sectors[0].AirV + "' title='" + iti.Sectors[0].AirV + "' class='img-fluid' /> " +
                               " " + iti.Sectors[0].AirlineName + "</a>" +

                       "</div>";
                foreach (KeyValuePair<int, double> stp in stops.OrderBy(x => x.Key))
                {
                    string str = (stp.Key == 0) ? "direct" : stp.Key + " stop";
                    string StopairlineCode = (iti.Sectors[0].AirV.ToUpper() + Math.Round((iti.GrandTotal / (iti.AdultInfo.NoAdult + iti.ChildInfo.NoChild + iti.InfantInfo.NoInfant)), 2).ToString().Replace(".", ""));
                    if (stp.Key > 1)
                    {
                        str = stp.Key + " stops";
                    }
                    if (str == com.GetStopOvers(iti, "outbound", ref stops, campaign))
                    {
                        SearchResult.matrixFilter += " <div class='fares-table-ns ng-scope'><a id='" + StopairlineCode + "' onclick='AirlineFilterByPriceStops(this.id)' class='ng-binding'>" + Math.Round((iti.GrandTotal / (iti.AdultInfo.NoAdult + iti.ChildInfo.NoChild + iti.InfantInfo.NoInfant)), 2) + "</a></div>";
                    }
                    else
                    {
                        SearchResult.matrixFilter += " <div class='fares-table-ns ng-scope'><a id='" + StopairlineCode + "' onclick='AirlineFilterByPriceStopss(this.id)' class='ng-binding'>&nbsp; </a></div>";
                    }
                }

                SearchResult.matrixFilter += "</div></div>";
            }
        }
        private void bindStops(Itineraries itins)
        {


            string currencySymble = itins.Items[0].CurrencySymble;
            SearchResult.MatrixStops += "<div class='fares-table-al'><a>Airlines</a></div>";
            string str = string.Empty;
            foreach (KeyValuePair<int, double> stp in stops.OrderBy(x => x.Key))
            {
                str = (stp.Key == 0) ? "direct" : stp.Key + "stop";
                SearchResult.stopOversFilter += "<li><input type='checkbox' name='filterStops'  checked='true' onclick='filterStop(this.id)' class='filterCheckbox' id='" + str + "' value='" + stp.Key + "'>";
                SearchResult.stopOversFilter += (stp.Key == 0) ? "<span class='Up_filter'>&nbsp;Direct</span>" : "<span class='Up_filter'>&nbsp;" + stp.Key + " Stop</span>";
                SearchResult.stopOversFilter += "</li>";

                SearchResult.MatrixStops += (stp.Key == 0) ? "<div onclick='filterStop(" + str + ")' class='fares-table-1s ng-scope'><a>Direct</a></div>" : "<div onclick='filterStop(" + str + ")' class='fares-table-1s ng-scope'><a>" + stp.Key + " Stop</a></div>";
            }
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
                       "<h3>Thank you for choosing Findflightcost</h3>" +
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
                        i.ValCarrier.ToUpper() == valCarrier.ToUpper()
                        && i.IndexNumber == Convert.ToInt16(indx) && i.Provider == gds
                        select i).ToList();
            }
            else if (iten == null || iten.Count == 0)
            {
                iten = (from Itinerary i in items.Items
                        where
                        i.ValCarrier.ToUpper() == valCarrier.ToUpper() && i.IndexNumber == Convert.ToInt16(index)
                        select i).ToList();
            }
            if (iten == null || iten.Count == 0)
            {

                iten = (from Itinerary i in items.Items
                        where
                        i.ValCarrier.ToUpper() == valCarrier.ToUpper()
                        select i).ToList();
            }
            if (iten.Count > 0)
            {
                Response.Redirect("/passengerdetails?id=" + searchId + "&inx=" + iten[0].IndexNumber + "&sup=" + iten[0].Provider, false);
            }

        }

        private void bindMoreFares(Itineraries itins, string Guid, string Airv, string price)
        {

            string currencySymbole = itins.Items[0].CurrencySymble.ToString();
            List<Itinerary> distinctItins = itins.Items.FindAll(m => m.ValCarrier == Airv && m.GrandTotal == Convert.ToDouble(price)).ToList();

            decimal originalGrandTotal = (decimal)Math.Round((distinctItins[0].GrandTotal / (distinctItins[0].AdultInfo.NoAdult + distinctItins[0].ChildInfo.NoChild + distinctItins[0].InfantInfo.NoInfant)), 2);
            decimal tenPercentDiscount = originalGrandTotal - 10m;
            decimal popupPercentDiscount = originalGrandTotal - 20m;
            var totalCharge = tenPercentDiscount.ToString("0.00");
            var PupupFare = popupPercentDiscount.ToString("0.00");

            SearchResult.PhoneFares = "";
            SearchResult.popupFare = "";

            int ItinCount = 0;
            foreach (Itinerary itin in distinctItins)
            {

                int AlternateTiming = itins.Items.Count(c => (c.ValCarrier == itin.ValCarrier) && (c.GrandTotal == itin.GrandTotal));
                ItinCount++;
                SearchResult.fares += bindMoreFares(itin, AlternateTiming, ItinCount, Guid);
                FatestTimingPriceString += "," + Math.Round(itin.GrandTotal / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant), 2).ToString();

            }
            SearchResult.CheapestValue = Math.Round((distinctItins[0].GrandTotal / (itins.Items[0].AdultInfo.NoAdult + itins.Items[0].ChildInfo.NoChild + itins.Items[0].InfantInfo.NoInfant)), 2).ToString();
            SearchResult.MinValue = Math.Round(distinctItins[0].GrandTotal / (itins.Items[0].AdultInfo.NoAdult + itins.Items[0].ChildInfo.NoChild + itins.Items[0].InfantInfo.NoInfant)).ToString();
            SearchResult.MaxValue = Math.Round(distinctItins[distinctItins.Count - 1].GrandTotal / (itins.Items[0].AdultInfo.NoAdult + itins.Items[0].ChildInfo.NoChild + itins.Items[0].InfantInfo.NoInfant)).ToString();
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
        private string bindMoreFares(Itinerary itin, int AlternateTiming, int ItinCount, string Guid)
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
            { journeyType = "Round Trip"; }
            else
            {
                journeyTypeclass = "flightresultboxoneW";
                journeyType = "One way";
                faresOO = itin.CurrencySymble + "" + Math.Round(((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2).ToString() + "<small style='font-weight:normal; font-size:12px;font-weight:300;display: inline !important;'>/" + person + "</small><small style='font-weight:normal; font-size:12px;font-weight:600;display: block;'>" + itin.CurrencySymble + (Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) + " Total</small>";
            };
            string str = string.Empty; ;
            str = com.GetStopOvers(itin, "Outbound", ref stops, campaign);
            str = "clas" + str.Replace(" ", "");
            str = (str == "clas2stops") ? "clas2stop" : str;


            string style = !string.IsNullOrEmpty(soucre) ? "display: none;" : "";
            string triptype = sectRet != null ? "Round Trip" : "One Way";
            string BestFareType = (Math.Round((itin.GrandTotal / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2) + com.GetTotalJourneyTime(itin, "Outbound")).Replace(".", "").Replace("h ", "").Replace("m", "");
            string BestFareType2 = "cls" + (Math.Round((itin.GrandTotal / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2) + com.GetTotalJourneyTime(itin, "Outbound")).Replace(".", "").Replace("h ", "").Replace("m", "");

            string dataPricemin = (itin.Sectors[0].AirV + Math.Round(itin.GrandTotal / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant), 2)).Replace(".", "");
            string fare = @"<div " + Departurefrom + " " + Arivelto + " " + Departureto + " " + Arivelfrom + " data-price='" + Math.Round(itin.GrandTotal / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)) + "' class='flight-list-v2 mb-15 " + BestFareType2 + " " + BestFareType + " " + dataPricemin + " cls" + itin.Sectors[0].AirV + " " + str + "' id='scr" + itin.IndexNumber + "'>" +

                " <div class=\"flightresultmain\"><div class='row m-0'><div class=\"flightresultbox " + journeyTypeclass + "\">" + outboundSummary(itin) +
                   "<hr class='hr-border'>" +
                        "<div class='flightDetailsFlyOver'><div class='clearfix'>" +
                            "<div class='clear boderline'></div>" +
                        "</div>" +
                        inboundSummary(itin, AlternateTiming, ItinCount) + "<div class='clearfix col-md-12 col-xs-12 p-0'>" +
                        "</div>" +
                         "<div class='clearfix col-md-12 col-xs-12 p-0'>" +
                        "</div>" +
                        "<div class='flight-list-footer flightfooter_m footerdiv col-md-12  col-xs-12'>" +
                           "<div class='col-md-5 col-sm-4 col-xs-12'>" +
                           "<p class='openresultflightdt'><span id='accordion_" + itin.IndexNumber + "' onclick='HideFlightInfo(this.id)' class=''>" + flightdeatils + "<i class='icon-control fa fa-angle-down' aria-hidden='true'></i></span>" +
                           "</p>" +
                           "</div>" +


                        "</div>" +
                        "<div>" +
                        "<div class='' id='moreInfo_" + itin.IndexNumber + "' style='z-index:9999999;display:none;'>" +
                                "<div class='moreinfo'>" +
                                        "<div class='col-md-12'>" +
            "<div class='panel'>" +
                flightDetails(itin, "outbound");
            if (sectRet != null)
            {
                fare += flightDetails(itin, "inbound");
            }
            fare += "</div>" +

                                        "</div>" +
                                    "</div>" +
                                "</div>" +

                            " </div>" +
                   " </div></div>";
            return fare;
        }

        private string inboundSummary(Itinerary itin, int AlternateTiming, int ItinCount)
        {
            var tdirect = fof.Models.UTM.FCcontentEN.direct;
            var tstop = fof.Models.UTM.FCcontentEN.stop;
            var tstops = fof.Models.UTM.FCcontentEN.stops;
            var select = fof.Models.UTM.FCcontentEN.select;
            var person = fof.Models.UTM.FCcontentEN.person;
            var ceessprop = "";
            var viahala = "";
            var ExchangeCurrency = "";
            if (campaign.ToLower().Contains("ffc_vj"))
            {
                tdirect = fof.Models.UTM.FCcontentSPN.direct;
                tstop = fof.Models.UTM.FCcontentSPN.stop;
                tstops = fof.Models.UTM.FCcontentSPN.stops;
                select = fof.Models.UTM.FCcontentSPN.select;
                person = fof.Models.UTM.FCcontentSPN.person;
                ceessprop = "style='font-size:1.4rem'";
                viahala = "style='font-size: 10px;'";
                ExchangeCurrency = oSearchDetails.ExchangeCurrency;
            }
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
                    takeofffromdestination = takeofffromdestination + "," + sectIn1.Departure.Time;
                    returndestination = returndestination + "," + sectIn2.Arrival.Time;

                    fare = @" <div class='flightresuldep bottombordersep'>" +

                       " <div class='flightresultlogo'>" +
                    "<img src='../AirlinesLogo/" + sectIn1.AirV + ".png' alt='" + sectIn1.AirV + "' width='70px'>" +
                    "</div>" +

                       "<div class='flightresultgroup'>" +

                       "<div class='flghtresultdeptext'>" +
                         "<span class='dateet'> " + DateTimeOffset.Parse(sectIn1.Departure.DateTimeStamp).ToString("dd MMM yyyy") + "</span>" +
                    "<p class='flightcitytime'>" + sectIn1.Departure.Time + "" +
                    "</p>" +

                    " <p class='flightcityname'>" + sectIn1.Departure.AirportCode + " </p>" +
                       "</div>" +
                       "<div class='flightresultmidbord'>" +
                        "<span class='text-sm block text-gray-600 dark:text-neutral-100 truncate mb-1 timtotal'>" + itin.Sectors[itin.Sectors.Count - 1].ElapsedTime + "</span>" +
                        " <div class='flex flex-row'>" +
                           "<i class='fas fa-plane fapln'></i>" +
                        "<ul class='flights-itinerary-duration-graph max-w-[8rem] mx-auto'>";
                    foreach (Itinerary_Sector sect in sects)
                    {
                        if (sect.TransitTime != "" && sect.TransitTime != "00h:00m")
                        {
                            fare += "<li class='flights-itinerary-duration-scale has-tooltip'> <span class='tooltiptext'>" + (sect.TransitTime).Replace("Layover - ", "") + "</span></li>";
                        }
                    }

                    fare += "</ul></div> <span class='text-sm block mt-1 truncate text-gray-600 dark:text-neutral-100 stopuy'>" + com.GetStopOvers(itin, "inbound", ref stops, campaign) + "</span>" +
                      "</div>" +
                     "<div class='flghtresultdeptext'>" +
                      "<span class='dateet'> " + DateTimeOffset.Parse(sectIn2.Departure.DateTimeStamp).ToString("dd MMM yyyy") + "</span>" +
                       "<p class='flightcitytime'>" + sectIn2.Arrival.Time + "";

                    if (daysadd > 0)
                    {

                        if (daysadd == 1)
                        {
                            fare += "<sup class='font-normal text-gray-600 dark:text-neutral-100 text-xs ml-px' title='Flight lands the next day'>+" + daysadd + "</sup>";
                        }
                        else if (daysadd > 1)
                        {
                            fare += "<sup class='font-normal text-gray-600 dark:text-neutral-100 text-xs ml-px' title='Flight lands " + daysadd + " days later'>+" + daysadd + "</sup>";
                        }
                    }


                    fare += "</span></p>" +
                    " <p class='flightcityname'>" + sectIn2.Arrival.AirportCode + "</p>" +
                       "</div></div></div>";



                    fare += "</div></div> <div class=\"flightresiltprice\">" +
                        " <div class=\"resultpricetext\">" +

                        "<p class=\"resultprice\" " + ceessprop + "><span " + viahala + ">" + itin.CurrencySymble + "</span>" + Math.Round(((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2) + "<span style='display: inline !important;' class=\"perpersontext perpersonsection\">/" + person + "</span><small style='font-weight:normal; font-size:12px;font-weight:600;display: block;'><span " + viahala + ">" + itin.CurrencySymble + "</span>" + Math.Round((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)), 2) + " Total</small> </p>";
                    fare += "<p class='cabinceon'>" + itin.Sectors[0].CabinClass.Name + "</p>";

                    if (HttpContext.Request.Cookies["TD_SourceMedia"] != null)
                    {
                        HttpCookie nameCookie = Request.Cookies["TD_SourceMedia"];
                        var storecookie = nameCookie;
                        string mediaSource = storecookie.Values["TD_SourceMedia"].ToUpper();

                        if (mediaSource == "FFC_FC_IL_US" || mediaSource == "FFC_FC_IL_US" || mediaSource == "FFC_FC_IL_US")
                        {
                            if (ItinCount < 4)
                            {
                                fare += "<a href='tel:" + WebsiteStaticData.ContactNo1 + "' class='resultprivebtn'><i class='fa fa-phone'></i> Call now</a>";
                            }
                            else
                            {
                                fare += "<a href='/passengerDetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn' >" + select + "<i class='icon-control fa-solid fa-arrow-right' aria-hidden='true'></i></a>";
                            }
                        }
                        else
                        {
                            fare += "<a href='/passengerdetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn' >" + select + " <i class='icon-control fa-solid fa-arrow-right' aria-hidden='true'></i></a>";
                        }
                    }
                    else
                    {
                        fare += "<a href='/passengerdetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn' >" + select + "<i class='icon-control fa-solid fa-arrow-right' aria-hidden='true'></i></a>";

                    }
                    //fare += "<p class='cabinceon'>" + itin.Sectors[0].CabinClass.Name + "</p>";
                    fare += "</div>" +

                        "<div class='clearfix'></div>" +
                        "</div></div>";
                    return fare;
                }
                else
                {
                    fare += "</div></div> <div class=\"flightresiltprice\">" +
                    " <div class=\"resultpricetext\">" +

                         "<p class=\"resultprice resultpricesection\"" + ceessprop + "><span" + viahala + ">" + itin.CurrencySymble + "</span>" + Math.Round(((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)) / (itin.AdultInfo.NoAdult + itin.ChildInfo.NoChild + itin.InfantInfo.NoInfant)), 2) + "<span style='display: inline !important;' class=\"perpersontext perpersonsection\">/" + person + "</span><small style='font-weight:normal; font-size:12px;font-weight:600;display: block;'><span " + viahala + ">" + itin.CurrencySymble + "</span>" + Math.Round((Convert.ToDouble(itin.GrandTotal) * Convert.ToDouble(oSearchDetails.ExchangeCurrencyRate)), 2) + " Total</small> </p>";
                    fare += "<p class='cabinceon'>" + itin.Sectors[0].CabinClass.Name + "</p>";
                    //"<a href='/passengerDetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn resultprivesection' >Select <i class='icon-control fa fa-angle-right' aria-hidden='true'></i></a>" +

                    if (HttpContext.Request.Cookies["TD_SourceMedia"] != null)
                    {
                        HttpCookie nameCookie = Request.Cookies["TD_SourceMedia"];
                        var storecookie = nameCookie;
                        string mediaSource = storecookie.Values["TD_SourceMedia"].ToUpper();
                        if (mediaSource == "FFC_FC_IL_US" || mediaSource == "FFC_FC_IL_US" || mediaSource == "FFC_FC_IL_US")
                        {
                            //if (ItinCount < 4)
                            //{
                            fare += "<a href='tel:" + WebsiteStaticData.ContactNo1 + "' class='resultprivebtn'><i class='fa fa-phone'></i> Call now</a>";
                            //}
                            //else
                            //{
                            //    fare += "<a href='/passengerDetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn' >Select <i class='icon-control fa fa-angle-right' aria-hidden='true'></i></a>";
                            //}
                        }
                        else
                        {
                            fare += "<a href='/passengerdetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn' >" + select + " <i class='icon-control fa-solid fa-arrow-right' aria-hidden='true'></i></a>";
                        }
                    }
                    else
                    {
                        fare += "<a href='/passengerdetails?id=" + searchId + "&inx=" + itin.IndexNumber + "&sup=" + itin.Provider + "' class='resultprivebtn' >" + select + "<i class='icon-control fa-solid fa-arrow-right' aria-hidden='true'></i></a>";

                    }
                    ;
                    // fare += "<p class='cabinceon'>" + itin.Sectors[0].CabinClass.Name + "</p>";
                    fare += "</div>" +

                        "<div class='clearfix'></div>" +
                        "</div></div>";
                    return fare;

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

                #region Outbound Summary
                if (sectOut1 != null && sectOut2 != null)
                {
                    var daysadd = ((DateTimeOffset.Parse(sectOut2.Arrival.DateTimeStamp)).Day) - ((DateTimeOffset.Parse(sectOut1.Departure.DateTimeStamp)).Day);

                    takeoffromorigin = takeoffromorigin + "," + sectOut1.Departure.Time;
                    retuenorigin = retuenorigin + "," + sectOut2.Arrival.Time;
                    List<Itinerary_Sector> sects = null;
                    sects = com.GetSectores(itin, "outbound", ref stops);
                    fareo = @" <div class='flightresuldep'>" +

                        " <div class='flightresultlogo'>" +
                        "<img src='../AirlinesLogo/" + sectOut1.AirV + ".png' alt='" + sectOut1.AirV + "' width='70px'>" +
                        "</div>" +

                        "<div class='flightresultgroup'>" +

                        "<div class='flghtresultdeptext'>" +
                           "<span class='dateet'> " + DateTimeOffset.Parse(sectOut1.Departure.DateTimeStamp).ToString("dd MMM yyyy") + "</span>" +
                    "<p class='flightcitytime'><span>" + sectOut1.Departure.Time + "";


                    fareo += "</span></p>" +
                           " <p class='flightcityname'>" + sectOut1.Departure.AirportCode + "</p>" +
                           "</div>" +
                           "<div class='flightresultmidbord'>" +
                           "<span class='text-sm block text-gray-600 dark:text-neutral-100 truncate mb-1 timtotal'>" + itin.Sectors[0].ElapsedTime + "</span>" +
                           " <div class='flex flex-row'>" +
                           "<i class='fas fa-plane fapln'></i>" +
                           "<ul class='flights-itinerary-duration-graph max-w-[8rem] mx-auto'>";
                    foreach (Itinerary_Sector sect in sects)
                    {
                        if (sect.TransitTime != "" && sect.TransitTime != "00h:00m")
                        {
                            fareo += "<li class='flights-itinerary-duration-scale has-tooltip'> <span class='tooltiptext'>" + (sect.TransitTime).Replace("Layover - ", "") + "</span></li>";
                        }
                    }

                    fareo += "</ul></div> <span class='text-sm block mt-1 truncate text-gray-600 dark:text-neutral-100 stopuy'>" + com.GetStopOvers(itin, "outbound", ref stops, campaign) + "</span>" +
                      "</div>" +


                      "<div class='flghtresultdeptext'>" +
                        "<span class='dateet'> " + DateTimeOffset.Parse(sectOut2.Departure.DateTimeStamp).ToString("dd MMM yyyy") + "</span>" +
                          "<p class='flightcitytime'><span>" + sectOut2.Arrival.Time + "";
                    if (daysadd > 0)
                    {

                        if (daysadd == 1)
                        {
                            fareo += "<sup class='font-normal text-gray-600 dark:text-neutral-100 text-xs ml-px' title='Flight lands the next day'>+" + daysadd + "</sup>";
                        }
                        else if (daysadd > 1)
                        {
                            fareo += "<sup class='font-normal text-gray-600 dark:text-neutral-100 text-xs ml-px' title='Flight lands " + daysadd + " days later'>+" + daysadd + "</sup>";
                        }
                    }
                    fareo += "</span></p>" +
                        " <p class='flightcityname'>" + sectOut2.Arrival.AirportCode + " </p>" +
                      "</div></div></div>";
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
                    return fareo;
                }
                #endregion

                else
                { return ""; }
            }
            catch { return ""; }
        }
        private string flightDetails(Itinerary itin, string type)
        {
            var JOURNEYTIME = fof.Models.UTM.FCcontentEN.JOURNEYTIME;
            var Baggage = fof.Models.UTM.FCcontentEN.Baggage;
            var OperatedBy = fof.Models.UTM.FCcontentEN.OperatedBy;
            var Duration = fof.Models.UTM.FCcontentEN.Duration;
            var departure = fof.Models.UTM.PCcontentEN.departure;
            var Return = fof.Models.UTM.PCcontentEN.Return;

            if (campaign.ToLower().Contains("ffc_vj"))
            {
                JOURNEYTIME = fof.Models.UTM.FCcontentSPN.JOURNEYTIME;
                Baggage = fof.Models.UTM.FCcontentSPN.Baggage;
                OperatedBy = fof.Models.UTM.FCcontentSPN.OperatedBy;
                Duration = fof.Models.UTM.FCcontentSPN.Duration;
                departure = fof.Models.UTM.PCcontentSPN.departure;
                Return = fof.Models.UTM.PCcontentSPN.Return;

            }
            string SectorsDetails = string.Empty;
            List<Itinerary_Sector> sects = null;
            sects = com.GetSectores(itin, type, ref stops);
            string strDet = string.Empty;


            if (type == "outbound")
            {
                strDet = "<div class='row jtype_hd'>" +
                    "<div class='col-md-4 col-sm-4 col-xs-4 ' style='text-align: left;'> <span class='jtype'>&nbsp;" + departure + "</span> </div>" +
                        "<div class='col-md-8 col-sm-8 col-xs-8 flightTotDuration'> <i class='fa-solid fa-clock'></i> <span>" + JOURNEYTIME + " " + itin.Sectors[0].ElapsedTime + "</span> </div>" +
                      "</div>";
                int a = sects.Count;
            }
            else if (type == "inbound")
            {
                strDet = "<div class='row jtype_hd'>" +
                      "<div class='col-md-4 col-sm-4 col-xs-4' style='text-align: left;'> <span class='jtype'>&nbsp;" + Return + "</span> </div>" +
                      "<div class='col-md-8 col-sm-8 col-xs-8 flightTotDuration'><i class='fa-solid fa-clock'></i> <span>" + JOURNEYTIME + " " + itin.Sectors[itin.Sectors.Count - 1].ElapsedTime + "</span> </div>" +
                      "</div>";
            }
            int SecCount = 0;
            foreach (Itinerary_Sector sect in sects)
            {
                var layover = fof.Models.UTM.FCcontentEN.Layover;
                var cabinclass = sect.CabinClass.Name;
                if (campaign.ToLower().Contains("ffc_vj"))
                {
                    layover = fof.Models.UTM.FCcontentSPN.Layover;

                    if (sect.CabinClass.Name == "First Class")
                    {
                        cabinclass = "Primera clase";
                    }
                    else if (sect.CabinClass.Name == "Premium Economy")
                    {
                        cabinclass = "Premium económica";
                    }
                    else if (sect.CabinClass.Name == "Business")
                    {
                        cabinclass = "Negocios";
                    }
                    else
                    {
                        cabinclass = "Económica";
                    }

                }
                if (SecCount > 0)
                {
                    if (sect.TransitTime != "" && sects[SecCount - 1].TransitTime != "00h:00m")
                    {
                        SectorsDetails += "<div class='col-md-12 col-sm-12 col-xs-12 stopover no_padding_m'> <span class='jtype'>Layover - " + sects[SecCount - 1].TransitTime + "</span> </div>";
                    }
                }
                SecCount++;
                SectorsDetails += "<div class='flight-list-main'>" +
                    "<div class='col-md-2 col-sm-4 col-xs-4 text-center airline airlinemore rp_airlineDetails'> <img class='rp_flightimg' src='../AirlinesLogo/" + sect.AirV + ".png' alt='" + sect.AirV + "'>" +
                    "<h5 class='bold'>" + sect.AirV + sect.FltNum + "</h5>";

                if (!string.IsNullOrEmpty(sect.OptrCarrierDes))
                {
                    SectorsDetails += "<h5>" + OperatedBy + ": " + sect.OptrCarrierDes + "</h5>";
                }


                SectorsDetails +=
                        "</div>" +
                        "<div class='col-md-4 col-sm-4 col-xs-4 departure'>" +
                          "<h3 class='rp_destination_name'><i class='fa fa-plane mr-5'></i> " + sect.Departure.AirportCode + " " + sect.Departure.Time + "</h3>" +
                          "<h5>" + DateTimeOffset.Parse(sect.Departure.DateTimeStamp).ToString("ddd, dd MMM yyyy") + "</h5>" +
                          "<h5>" + sect.Departure.AirportName + ", " + sect.Departure.AirportCountryCode + "</h5>";
                if (!string.IsNullOrEmpty(sect.Departure.Terminal))
                {
                    SectorsDetails += "<span class='font11'>Terminal : " + sect.Departure.Terminal + "</span>";
                }
                SectorsDetails += "</div>" +
                        "<div class='col-md-2 col-sm-2 col-xs-4 stop-duration stopDur_m hideformobile'>" +
                          //"<div class='flight-direction'> </div>" +
                          //"<div class='stop'> </div>" +
                          "<div class='stopbox'>" +
                            "<h5 class='refund bgallwnc'>" + "<i class='fa-regular fa-clock'></i> " + sect.ActualTime + "</h5>" +
                            "<div class='baggage-divider'></div>" +
                            "<h5 class='cadinf'> " + cabinclass + " </h5></div>";
                if (sects[0].BaggageInfo != "0 Pcs")
                {

                    SectorsDetails += "<div class='box5'><p class='baggaes-text'><span class='icon'><i class='fa fa-briefcase'></i></span><span class='BaggageInfotext'>" + sects[0].BaggageInfo + "</span></p></div>";

                }
                SectorsDetails += "</div>" +

                        "<div class='col-md-4 col-sm-4 col-xs-4 destination'>" +
                          "<h3 class='rp_destination_name'><i class='fa fa-plane mr-5'></i> " + sect.Arrival.AirportCode + " " + sect.Arrival.Time + "</h3>" +
                          "<h5>" + DateTimeOffset.Parse(sect.Arrival.DateTimeStamp).ToString("ddd, dd MMM yyyy") + "</h5>" +
                          "<h5>" + sect.Arrival.AirportName + ", " + sect.Arrival.AirportCountryCode + "</h5>";
                if (!string.IsNullOrEmpty(sect.Arrival.Terminal))
                {
                    SectorsDetails += "<span class='font11'>Terminal : " + sect.Arrival.Terminal + "</span>";
                }
                SectorsDetails += "</div>" +
                        // "<div class='col-md-2 col-sm-12 col-xs-6 baggage_cls'><div class='box5'><h3 class='rp_destination_name'>" + Baggage + "</h3><p class='baggaes-text'><span class='icon'><i class='fa fa-briefcase'></i></span><span class='BaggageInfotext'>" + sects[0].BaggageInfo + "</span></p></div></div>" +
                        "<div class='clearfix'></div> " +
                      "</div>";
            }
            return strDet + SectorsDetails;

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
    }

}
