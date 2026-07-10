using DataModel;
using fof.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;

namespace fof.Controllers
{
    public class FlightSearchController : Controller
    {
        // GET: FlightSearch
        searchengine Search = new searchengine();
        Guid searchID;
        string filePath = string.Empty;
        string filePathFlaxi = string.Empty, metasearchID = string.Empty;
        string from, to, departDate, returnDate, cabinClass, preferedAirline, company, campaign, campaignType, pwd, totalPrice, index, valCarrier = string.Empty;
        bool tripType, nonStop, isCalendar = false; int Adults, Childs, infants = 0;

        public ActionResult Index()
        {
            return View(Search);
        }

        [HttpPost]
        //// This Method is for general search from site//
        public ActionResult Index(searchengine Se)
        {
            SearchLowFares(HttpContext.CurrentHandler, Se);

            SecureQueryString qs = new SecureQueryString();
            var requestDir = Server.MapPath("~/App_Data/SearchRequest/");
            var resultDir = Server.MapPath("~/App_Data/Result/");
            var statusDir = Server.MapPath("~/App_Data/Status/");

            // Ensure directories exist
            if (!Directory.Exists(requestDir))
                Directory.CreateDirectory(requestDir);
            if (!Directory.Exists(resultDir))
                Directory.CreateDirectory(resultDir);
            if (!Directory.Exists(statusDir))
                Directory.CreateDirectory(statusDir);

            var filePath = Path.Combine(resultDir, searchID.ToString() + ".txt");
            var requestfilePath = Path.Combine(requestDir, searchID.ToString() + ".txt");

            string jsonRequest = Newtonsoft.Json.JsonConvert.SerializeObject(Se);
            System.IO.File.WriteAllText(requestfilePath, jsonRequest);

            // Create tracker file for status monitoring
            string trackerFile = Path.Combine(statusDir, searchID.ToString() + "_tracker.json");
            var tracker = new
            {
                SearchId = searchID.ToString(),
                StartTime = DateTime.Now.ToString("o"),
                Status = "PROCESSING",
                FilePath = filePath
            };
            string jsonTracker = Newtonsoft.Json.JsonConvert.SerializeObject(tracker);
            System.IO.File.WriteAllText(trackerFile, jsonTracker);

            // Create initial status file
            string statusFile = Path.Combine(statusDir, searchID.ToString() + "_status.txt");
            System.IO.File.WriteAllText(statusFile, "PROCESSING");

            // Start async search
            SearchAsynch osysnch = new SearchAsynch();
            IAsyncResult ar = osysnch.FlightSearchAsync(
                SearchDetails.Current(searchID.ToString()),
                filePath,
                searchID.ToString()
            );

            // Store in Cache (optional, can be removed if only using file-based)
            CacheHelper.SetSearchResult(searchID.ToString(), ar);

            Se.searchID = searchID.ToString();
            qs["redirectPage"] = "FlightResult";
            qs["searchID"] = searchID.ToString();

            SearchDetails oSearch = SearchDetails.Current(searchID.ToString());
            qs["origin"] = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
            qs["destination"] = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCityName;
            qs["originCode"] = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCode;
            qs["destinationCode"] = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCode;
            qs["DepartDate"] = oSearch.flightFareSearchRQ.Segments[0].Date;

            if (oSearch.flightFareSearchRQ.Segments.Count == 2)
            {
                qs["ReturnDate"] = oSearch.flightFareSearchRQ.Segments[1].Date;
                Se.TxtReturnDatee = oSearch.flightFareSearchRQ.Segments[1].Date;
            }
            else
            {
                qs["ReturnDate"] = "";
            }

            Se.TxtFlyingFrom = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
            Se.TxtGoingTo = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCityName;
            Se.originCode = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCode;
            Se.destinationCode = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCode;
            Se.TxtDepartureDatee= oSearch.flightFareSearchRQ.Segments[0].Date;
            return RedirectToAction("Index", "FlightResult", new { id = searchID.ToString() });
            //return View(Se);
        }

        public void SearchLowFares(object someParameter, searchengine Se)
        {
            Trip_Type TT = Trip_Type.Return_Trip;

            if (Se.hdnTripType == "O")
            {
                TT = Trip_Type.OneWay_Trip;
                Se.TxtReturnDatee = "";
            }
            else if (Se.hdnTripType == "R")
            {
                TT = Trip_Type.Return_Trip;
            }

            DefaultCredential cred = new DefaultCredential();
            FlightsBL OLowfareSearch = new FlightsBL();

            if (Request.QueryString.Get("id") != null)
            {
                searchID = Guid.Parse(Request.QueryString["id"].ToString());
            }
            else
            {
                searchID = Guid.NewGuid();
            }

            var campaign = cred.Default_Credential.Hap;

            if (string.IsNullOrEmpty(campaign))
            {
                campaign = cred.Default_Credential.Hap;
                company = cred.Default_Credential.Company_ID;
            }
            if (string.IsNullOrEmpty(company))
            {
                company = cred.Default_Credential.Company_ID;
            }

            OLowfareSearch.LowFareSearch(
                Se.TxtFlyingFrom, Se.TxtGoingTo, Se.TxtDepartureDatee, Se.TxtReturnDatee,
                TT, Se.classtype, Convert.ToInt32(Se.AdultPaxCount), Convert.ToInt32(Se.ChildPaxCount),
                Convert.ToInt32(Se.InfantLapPaxCount), Se.FNonStop, false ? 3 : 0, "", company,
                campaign, cred.Default_Credential.Hap_Password, cred.Default_Credential.Hap_Type,
                searchID.ToString(), "", someParameter
            );
        }

        // COMPLETE FIXED METHOD - Session-free status check
        public string IsResultAvailable(string flightGuid)
        {
            string response = "";
            try
            {
                Response.Clear();

                string resultFilePath = Server.MapPath($"~/App_Data/Result/{flightGuid}.txt");
                string statusDir = Server.MapPath("~/App_Data/Status/");
                string statusFile = Path.Combine(statusDir, flightGuid + "_status.txt");
                string trackerFile = Path.Combine(statusDir, flightGuid + "_tracker.json");

                // Check if result file exists and is complete
                if (System.IO.File.Exists(resultFilePath))
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(resultFilePath);

                        // Check if file has content
                        if (fileInfo.Length > 100) // Minimum valid size
                        {
                            // Check status file
                            if (System.IO.File.Exists(statusFile))
                            {
                                string status = System.IO.File.ReadAllText(statusFile);
                                if (status == "COMPLETED")
                                {
                                    response = "1"; // Complete
                                }
                                else
                                {
                                    response = "0"; // Still processing
                                }
                            }
                            else
                            {
                                // Status file missing but result exists - assume complete
                                response = "1";
                            }
                        }
                        else
                        {
                            response = "0"; // File exists but empty/incomplete
                        }
                    }
                    catch (IOException)
                    {
                        // File is locked - still being written
                        response = "0";
                    }
                }
                else
                {
                    // Result file doesn't exist yet - check tracker
                    if (System.IO.File.Exists(trackerFile))
                    {
                        try
                        {
                            string trackerJson = System.IO.File.ReadAllText(trackerFile);
                            dynamic tracker = Newtonsoft.Json.JsonConvert.DeserializeObject(trackerJson);
                            DateTime startTime = DateTime.Parse(tracker.StartTime.ToString());
                            TimeSpan elapsed = DateTime.Now - startTime;

                            if (elapsed.TotalMinutes < 5) // 5 minutes timeout
                            {
                                response = "0"; // Still processing
                            }
                            else
                            {
                                response = "2"; // Timeout
                                Miscellaneous.SetError("", "Search timeout, Please search again");
                                CleanupOldSearch(flightGuid);
                            }
                        }
                        catch
                        {
                            response = "2";
                            Miscellaneous.SetError("", "Error reading search status");
                        }
                    }
                    else
                    {
                        response = "2"; // No search found
                        Miscellaneous.SetError("", "Search not found, Please search again");
                    }
                }
            }
            catch (Exception ex)
            {
                response = "2";
                Miscellaneous.SetError("", "Search error, Please search again");
            }
            return response;
        }

        private void CleanupOldSearch(string flightGuid)
        {
            try
            {
                string resultFilePath = Server.MapPath($"~/App_Data/Result/{flightGuid}.txt");
                string statusDir = Server.MapPath("~/App_Data/Status/");
                string statusFile = Path.Combine(statusDir, flightGuid + "_status.txt");
                string trackerFile = Path.Combine(statusDir, flightGuid + "_tracker.json");

                if (System.IO.File.Exists(resultFilePath))
                    System.IO.File.Delete(resultFilePath);
                if (System.IO.File.Exists(statusFile))
                    System.IO.File.Delete(statusFile);
                if (System.IO.File.Exists(trackerFile))
                    System.IO.File.Delete(trackerFile);
            }
            catch { }
        }

        // Helper method to get search result directly from file
        public string GetSearchResult(string flightGuid)
        {
            string resultFilePath = Server.MapPath($"~/App_Data/Result/{flightGuid}.txt");
            if (System.IO.File.Exists(resultFilePath))
            {
                return System.IO.File.ReadAllText(resultFilePath);
            }
            return null;
        }

        #region This is only for search Using search Link
        public ActionResult search()
        {
            searchengine Se = new searchengine();
            if (Request.QueryString["redirectPage"] != null)
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
                Se.TxtFlyingFrom = Request.QueryString["origin"];
                Se.TxtGoingTo = Request.QueryString["destination"];
                DateTime depDate, retDate;

                if (!string.IsNullOrEmpty(Request.QueryString["DepartDate"]) &&
                    DateTime.TryParse(Request.QueryString["DepartDate"], out depDate))
                {
                    Se.TxtDepartureDatee = depDate.ToString("dd MMM yyyy");
                }

                if (!string.IsNullOrEmpty(Request.QueryString["ReturnDate"]) &&
                    DateTime.TryParse(Request.QueryString["ReturnDate"], out retDate))
                {
                    Se.TxtReturnDatee = retDate.ToString("dd MMM yyyy");
                }

                Se.FNonStop = Convert.ToBoolean(Request.QueryString["FNonStop"]);
                Se.classtype = Request.QueryString["classtype"];

                if (Request.QueryString["hdnTripType"].ToString().ToLower() == "false")
                {
                    Se.hdnTripType = "O";
                }
                else
                {
                    Se.hdnTripType = "R";
                }

                Init_SearchQuery();
                Se.AdultPaxCount = Convert.ToInt32(Request.QueryString["AdultPaxCount"]);
                Se.ChildPaxCount = Convert.ToInt32(Request.QueryString["ChildPaxCount"]);
                Se.InfantLapPaxCount = Convert.ToInt32(Request.QueryString["InfantLapPaxCount"]);
                Se.searchID = metasearchID;
                Se.originCode = Request.QueryString["originCode"];
                Se.destinationCode = Request.QueryString["destinationCode"];

                SearchLowFares(System.Web.HttpContext.Current);

                var resultDir = Server.MapPath("~/App_Data/Result/");
                var statusDir = Server.MapPath("~/App_Data/Status/");
                var filePath = Path.Combine(resultDir, metasearchID.ToString() + ".txt");

                // Create tracker and status files
                if (!Directory.Exists(statusDir))
                    Directory.CreateDirectory(statusDir);

                string trackerFile = Path.Combine(statusDir, metasearchID.ToString() + "_tracker.json");
                var tracker = new
                {
                    SearchId = metasearchID.ToString(),
                    StartTime = DateTime.Now.ToString("o"),
                    Status = "PROCESSING",
                    FilePath = filePath
                };
                string jsonTracker = Newtonsoft.Json.JsonConvert.SerializeObject(tracker);
                System.IO.File.WriteAllText(trackerFile, jsonTracker);

                string statusFile = Path.Combine(statusDir, metasearchID.ToString() + "_status.txt");
                System.IO.File.WriteAllText(statusFile, "PROCESSING");

                SearchAsynch osysnch = new SearchAsynch();
                IAsyncResult ar = osysnch.FlightSearchAsync(
                    SearchDetails.Current(metasearchID.ToString()),
                    filePath,
                    metasearchID.ToString()
                );

                CacheHelper.SetSearchResult(metasearchID.ToString(), ar);
                Se.searchID = metasearchID.ToString();

                SearchDetails oSearch = SearchDetails.Current(metasearchID.ToString());
                //Se.TxtFlyingFrom = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
                //Se.TxtGoingTo = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCityName;

                var requestDir = Server.MapPath("~/App_Data/SearchRequest/");
                if (!Directory.Exists(requestDir))
                    Directory.CreateDirectory(requestDir);
                var requestfilePath = Path.Combine(requestDir, metasearchID.ToString() + ".txt");

                string jsonRequest = Newtonsoft.Json.JsonConvert.SerializeObject(Se);
                System.IO.File.WriteAllText(requestfilePath, jsonRequest);

                Se.TxtFlyingFrom = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
                Se.TxtGoingTo = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCityName;
                Se.originCode = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCode;
                Se.destinationCode = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCode;
                Se.TxtDepartureDatee = oSearch.flightFareSearchRQ.Segments[0].Date;

                

            }
            return RedirectToAction("Index", "FlightResult", new { id = metasearchID.ToString() });
        }

        private void Init_SearchQuery()
        {
            DefaultCredential credeential = new DefaultCredential();
            string query = string.Empty;

            #region Set Searching parameters
            from = Request.QueryString["origin"];
            to = Request.QueryString["destination"];

            if (!string.IsNullOrEmpty(Request.QueryString["DepartDate"]) &&
               DateTime.TryParse(Request.QueryString["DepartDate"], out DateTime parsedDepartDate))
            {
                departDate = parsedDepartDate.ToString("dd MMM yyyy");
            }

            if (!string.IsNullOrEmpty(Request.QueryString["ReturnDate"]) &&
                DateTime.TryParse(Request.QueryString["ReturnDate"], out DateTime parsedReturnDate))
            {
                returnDate = parsedReturnDate.ToString("dd MMM yyyy");
            }

            Adults = Convert.ToInt32(Request.QueryString["AdultPaxCount"]);
            query += " adt " + Adults;
            Childs = Convert.ToInt32(Request.QueryString["ChildPaxCount"]);
            query += " chd " + Childs;
            infants = Convert.ToInt32(Request.QueryString["InfantLapPaxCount"]);
            query += " inf " + infants;
            isCalendar = Convert.ToBoolean(Request.QueryString["isFlx"]);
            tripType = Convert.ToBoolean(Request.QueryString["hdnTripType"]);
            preferedAirline = Request.QueryString["airline"].ToString();
            valCarrier = "";
            query += " airline " + preferedAirline;
            cabinClass = Request.QueryString["classtype"].ToString();
            query += " cabinClass " + cabinClass;
            campaign = Request.QueryString["campaign"].ToString();
            company = credeential.Default_Credential.Company_ID;

            #region Set Company and Credential password
            System.Data.DataTable dt = Miscellaneous.GET_Campaign_Master(campaign, company);
            if (dt != null && dt.Rows.Count > 0)
            {
                campaign = dt.Rows[0]["CampID"].ToString();
                company = dt.Rows[0]["CompanyID"].ToString();
                pwd = dt.Rows[0]["CampPassword"].ToString();
                campaignType = "LIVE";
                sourceMedia(campaign);
            }
            else
            {
                company= credeential.Default_Credential.Company_ID;
                campaign = credeential.Default_Credential.Hap;
                pwd = credeential.Default_Credential.Hap_Password;
                campaignType = credeential.Default_Credential.Hap_Type;
            }
            #endregion

            query += " campaign " + campaign;
            metasearchID = Guid.NewGuid().ToString();

            PageTracker oTrack = new PageTracker();
            oTrack.PageTrack(System.Web.HttpContext.Current, from, to, departDate, returnDate, campaign, query, campaign, metasearchID, "");
            #endregion

            HttpCookie nameCookie = new HttpCookie("SourceMedia");
            nameCookie.Values["SourceMedia"] = campaign.ToUpper();
            nameCookie.Expires = DateTime.Now.AddHours(6);
            Response.Cookies.Add(nameCookie);
        }
        #endregion

        #region This is only for meta marketing Master
        public ActionResult flight()
        {
            searchengine Se = new searchengine();
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            string _arriveDate = string.Empty;

            if (Request["q"] != null)
            {
                try
                {
                    SecureQueryString qs = new SecureQueryString(Request["q"]);
                    Init_SearchQuery(qs);
                    string returndate = "";
                    SearchLowFares(System.Web.HttpContext.Current);

                    string RequestQS = "?";
                    filePath = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Result/" + metasearchID.ToString() + ".txt");

                    var statusDir = Server.MapPath("~/App_Data/Status/");
                    if (!Directory.Exists(statusDir))
                        Directory.CreateDirectory(statusDir);

                    // Create tracker and status files
                    string trackerFile = Path.Combine(statusDir, metasearchID.ToString() + "_tracker.json");
                    var tracker = new
                    {
                        SearchId = metasearchID.ToString(),
                        StartTime = DateTime.Now.ToString("o"),
                        Status = "PROCESSING",
                        FilePath = filePath
                    };
                    string jsonTracker = Newtonsoft.Json.JsonConvert.SerializeObject(tracker);
                    System.IO.File.WriteAllText(trackerFile, jsonTracker);

                    string statusFile = Path.Combine(statusDir, metasearchID.ToString() + "_status.txt");
                    System.IO.File.WriteAllText(statusFile, "PROCESSING");

                    SearchAsynch osysnch = new SearchAsynch();
                    IAsyncResult ar = osysnch.FlightSearchAsync(
                        SearchDetails.Current(metasearchID.ToString()),
                        filePath,
                        metasearchID.ToString()
                    );

                    CacheHelper.SetSearchResult(metasearchID.ToString(), ar);

                    if (isCalendar)
                        RequestQS = RequestQS + "redirectPage=~/";
                    else
                        RequestQS = RequestQS + "redirectPage=FlightResult";

                    RequestQS = RequestQS + "&searchID=" + metasearchID.ToString();

                    SearchDetails oSearch = SearchDetails.Current(metasearchID.ToString());
                    Credential oCred = new Credential();
                    oCred.Company_ID = company;
                    oCred.Hap = campaign;
                    oCred.Hap_Password = pwd;
                    oCred.Hap_Type = campaignType;
                    oSearch.flightFareSearchRQ.Credentials.Add(oCred);

                    RequestQS = RequestQS + "&origin=" + oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
                    RequestQS = RequestQS + "&destination=" + oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCityName;
                    RequestQS = RequestQS + "&originCode=" + oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCode;
                    RequestQS = RequestQS + "&destinationCode=" + oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCode;
                    RequestQS = RequestQS + "&DepartDate=" + oSearch.flightFareSearchRQ.Segments[0].Date;

                    if (Convert.ToDateTime(departDate) <= DateTime.Now)
                    {
                        Response.RedirectPermanent("~/", true);
                    }

                    if (oSearch.flightFareSearchRQ.Segments.Count == 2)
                    {
                        RequestQS = RequestQS + "&ReturnDate=" + oSearch.flightFareSearchRQ.Segments[1].Date;
                    }
                    else
                    {
                        RequestQS = RequestQS + "&ReturnDate=";
                    }

                    RequestQS = RequestQS + "&medium=campaign";
                    RequestQS = RequestQS + "&price=" + totalPrice;
                    RequestQS = RequestQS + "&valcar=" + valCarrier;
                    RequestQS = RequestQS + "&index=" + qs["index"].ToString();
                    RequestQS = RequestQS + "&gds=" + qs["gds"].ToString();
                    RequestQS = RequestQS + "&O_fltNum=" + qs["O_fltNum"].ToString();
                    RequestQS = RequestQS + "&O_DepartAirportCode=" + qs["O_DepartAirportCode"].ToString();
                    RequestQS = RequestQS + "&O_ArrivalAirportCode=" + qs["O_ArrivalAirportCode"].ToString();
                    RequestQS = RequestQS + "&classtype=" + qs["classType"].ToString();
                    RequestQS = RequestQS + "&hdnTripType=" + qs["jType"].ToString();
                    RequestQS = RequestQS + "&AdultPaxCount=" + qs["adt"].ToString();
                    RequestQS = RequestQS + "&ChildPaxCount=" + qs["chd"].ToString();
                    RequestQS = RequestQS + "&InfantLapPaxCount=" + qs["inf"].ToString();
                    RequestQS = RequestQS + "&O_DepartTime=" + qs["O_DepartTime"].ToString();
                    RequestQS = RequestQS + "&O_ArrivalTime=" + qs["O_ArrivalTime"].ToString();

                    if (oSearch.flightFareSearchRQ.Segments.Count == 2)
                    {
                        RequestQS = RequestQS + "&R_fltNum=" + qs["R_fltNum"].ToString();
                        RequestQS = RequestQS + "&R_DepartAirportCode=" + qs["R_DepartAirportCode"].ToString();
                        RequestQS = RequestQS + "&R_ArrivalAirportCode=" + qs["R_ArrivalAirportCode"].ToString();
                        RequestQS = RequestQS + "&R_DepartTime=" + qs["R_DepartTime"].ToString();
                        RequestQS = RequestQS + "&R_ArrivalTime=" + qs["R_ArrivalTime"].ToString();
                        returndate = oSearch.flightFareSearchRQ.Segments[1].Date;
                    }

                    Se.TxtFlyingFrom = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCityName;
                    Se.TxtDepartureDatee = oSearch.flightFareSearchRQ.Segments[0].Date;
                    Se.TxtGoingTo = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCityName;
                    Se.TxtReturnDatee = returndate;
                    Se.SearchResult = "FlightResult" + RequestQS.ToString() + "&source=" + qs["Campaign"].ToString();
                    Se.originCode = oSearch.flightFareSearchRQ.Segments[0].Origin.AirportCode;
                    Se.destinationCode = oSearch.flightFareSearchRQ.Segments[0].Destination.AirportCode;
                    Se.searchID = metasearchID;

                    var requestDir = Server.MapPath("~/App_Data/SearchRequest/");
                    if (!Directory.Exists(requestDir))
                        Directory.CreateDirectory(requestDir);
                    var requestfilePath = Path.Combine(requestDir, metasearchID.ToString() + ".txt");

                    string jsonRequest = Newtonsoft.Json.JsonConvert.SerializeObject(Se);
                    System.IO.File.WriteAllText(requestfilePath, jsonRequest);
                }
                catch (ExpiredQueryStringException ex1)
                {
                    // Handle expired query
                }
                catch (InvalidQueryStringException ex2)
                {
                    // Handle invalid query
                }
                catch (Exception ex)
                {
                    // Handle exception
                }
            }
            else
            {
                return RedirectPermanent("~/");
            }
            return View(Se);
        }

        private void Init_SearchQuery(SecureQueryString qs)
        {
            DefaultCredential credeential = new DefaultCredential();
            string query = string.Empty;

            #region Set Searching parameters
            from = qs["org"].ToString();
            to = qs["dest"].ToString();
            departDate = qs["departDate"].ToString();
            returnDate = qs["returnDate"].ToString();
            Adults = Convert.ToInt32(qs["adt"]);
            query += " adt " + Adults;
            Childs = Convert.ToInt32(qs["chd"]);
            query += " chd " + Childs;
            infants = Convert.ToInt32(qs["inf"]);
            query += " inf " + infants;
            isCalendar = Convert.ToBoolean(qs["isFlx"]);
            tripType = Convert.ToBoolean(qs["jType"]);
            index = qs["index"].ToString();
            preferedAirline = qs["airline"].ToString();
            valCarrier = qs["ValCarrier"].ToString();
            query += " airline " + valCarrier;
            cabinClass = qs["classType"].ToString();
            query += " cabinClass " + cabinClass;
            campaign = qs["campaign"].ToString();
            company = credeential.Default_Credential.Hap;

            #region Set Company and Credential password
            System.Data.DataTable dt = Miscellaneous.GET_Campaign_Master(campaign, company);
            if (dt != null && dt.Rows.Count > 0)
            {
                campaign = dt.Rows[0]["CampID"].ToString();
                company = dt.Rows[0]["CompanyID"].ToString();
                pwd = dt.Rows[0]["CampPassword"].ToString();
                campaignType = "LIVE";
                sourceMedia(campaign);
            }
            else
            {
                campaign = credeential.Default_Credential.Company_ID;
                company = credeential.Default_Credential.Hap;
                pwd = credeential.Default_Credential.Hap_Password;
                campaignType = credeential.Default_Credential.Hap_Type;
            }
            #endregion

            query += " campaign " + campaign;
            totalPrice = qs["totalFare"].ToString();

            if (qs["UID"] != null)
            {
                metasearchID = Guid.NewGuid().ToString();
            }

            PageTracker oTrack = new PageTracker();
            oTrack.PageTrack(System.Web.HttpContext.Current, from, to, departDate, returnDate, campaign, query, campaign, metasearchID, "");
            #endregion

            HttpCookie nameCookie = new HttpCookie("SourceMedia");
            nameCookie.Values["SourceMedia"] = campaign.ToUpper();
            nameCookie.Expires = DateTime.Now.AddHours(6);
            Response.Cookies.Add(nameCookie);
        }

        private void sourceMedia(string medialsource)
        {
            try
            {
                // REMOVED SESSION - Using cookie only
                // Session["Campaign_Detail"] = medialsource.ToUpper(); // REMOVED

                HttpCookie nameCookie = new HttpCookie("SourceMedia");
                nameCookie.Values["SourceMedia"] = medialsource.ToUpper();
                nameCookie.Expires = DateTime.Now.AddHours(2);
                Response.Cookies.Add(nameCookie);
            }
            catch (Exception ex) { }
        }

        public void SearchLowFares(object someParameter)
        {
            Trip_Type TT = Trip_Type.Return_Trip;
            var RedirectId = "";

            if (tripType)
            {
                TT = Trip_Type.Return_Trip;
            }
            else if (tripType == false)
            {
                TT = Trip_Type.OneWay_Trip;
            }

            FlightsBL OLowfareSearch = new FlightsBL();

            if (string.IsNullOrEmpty(metasearchID))
            {
                metasearchID = Guid.NewGuid().ToString();
            }

            if (Request.QueryString["redirectID"] != null)
            {
                RedirectId = Request.QueryString["redirectID"];
            }

            OLowfareSearch.LowFareSearch(
                from, to, departDate, returnDate,
                TT, cabinClass, Adults, Childs,
                infants, nonStop, isCalendar ? 3 : 0, preferedAirline, company,
                campaign, pwd, campaignType, metasearchID, RedirectId, someParameter
            );
        }
        #endregion
    }
}