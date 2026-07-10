using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DataModel
{
    [Serializable]
    public class SearchDetails
    {
        public SearchDetails()
        { }
        // GET from FILE - Simple deserialization
        public static SearchDetails Current(string uniCode)
        {
            SearchDetails searchDetails = null;

            try
            {
                string filePath = GetSearchDetailsFilePath(uniCode);

                if (System.IO.File.Exists(filePath))
                {
                    string result = System.IO.File.ReadAllText(filePath);
                    searchDetails = JsonConvert.DeserializeObject<SearchDetails>(result);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading search details: {ex.Message}");
            }

            return searchDetails;
        }

        // SAVE to FILE - Simple serialization (no $id, $ref, $type)
        public static SearchDetails SetCurrent(string uniCode, object state)
        {
            SearchDetails searchDetails = null;

            if (state is SearchDetails)
            {
                searchDetails = (SearchDetails)state;
            }
            else
            {
                searchDetails = new SearchDetails();
            }

            SaveToFile(uniCode, searchDetails);
            return searchDetails;
        }

        // SAVE to FILE - Overloaded method
        public static SearchDetails SetCurrent(string Guid, SearchDetails _SearchDetails)
        {
            SaveToFile(Guid, _SearchDetails);
            return _SearchDetails;
        }

        // Helper: Get file path
        private static string GetSearchDetailsFilePath(string uniCode)
        {
            string basePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetails/");

            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }

            return Path.Combine(basePath, uniCode + ".txt");
        }

        // Helper: Save to file - SIMPLE JSON (no extra properties)
        private static void SaveToFile(string uniCode, SearchDetails searchDetails)
        {
            try
            {
                string filePath = GetSearchDetailsFilePath(uniCode);

                // Create backup of existing file
                if (System.IO.File.Exists(filePath))
                {
                    string backupPath = filePath + ".backup";
                    try { System.IO.File.Copy(filePath, backupPath, true); } catch { }
                }

                // SIMPLE JSON - No $id, $ref, $type
                // Remove all special handlers that add extra properties
                string json = JsonConvert.SerializeObject(searchDetails, Formatting.Indented);
                System.IO.File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving search details: {ex.Message}");
            }
        }

        // SetCurrentSession - Uses simple JSON
        public static SearchDetails SetCurrentSession(string uniCode, SearchDetails _SearchDetails)
        {
            SaveToFile(uniCode, _SearchDetails);
            return _SearchDetails;
        }

        // Optional: Delete search details
        public static void Delete(string uniCode)
        {
            try
            {
                string filePath = GetSearchDetailsFilePath(uniCode);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch { }
        }

        // Optional: Check if exists
        public static bool Exists(string uniCode)
        {
            string filePath = GetSearchDetailsFilePath(uniCode);
            return System.IO.File.Exists(filePath);
        }

        // Optional: Cleanup old files
        public static void CleanupOldFiles(int hoursOld = 24)
        {
            try
            {
                string basePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/SearchDetails/");
                if (Directory.Exists(basePath))
                {
                    var oldFiles = Directory.GetFiles(basePath, "*.txt")
                        .Where(f => File.GetCreationTime(f) < DateTime.Now.AddHours(-hoursOld));

                    foreach (var file in oldFiles)
                    {
                        try { File.Delete(file); } catch { }
                    }
                }
            }
            catch { }
        }
        public FlightFareSearchRQ flightFareSearchRQ { get; set; }
        public void setSearchDetails(ref string _from, ref string _to, ref string _fromDate, ref string _toDate,
          Trip_Type TripType, ref string CabinClassCode, ref string prefAir, ref int _adults, ref int _childs,
          ref int _infants, ref int CalenderSearchDays, ref bool DirectFlight, ref string CompanyID, ref string CredentialID,
          ref string CredentialPwd, ref string CredentialType, ref string RedirectId)
        {
            FlightFareSearchRQ _searchRQ = new FlightFareSearchRQ();
            _searchRQ.Set_Company_Credential(CompanyID, CredentialID, CredentialPwd, CredentialType);
            _searchRQ.RedirectId = RedirectId;
            #region Outbound
            _searchRQ.Segments.Add(new Segment(1, _from, _to, _fromDate));

            _searchRQ.JourneyType = TripType;
            #endregion

            #region Inbound
            if (Trip_Type.Return_Trip == TripType)
            {
                _searchRQ.Segments.Add(new Segment(2, _to, _from, _toDate));
            }
            #endregion

            #region other parameters

            _searchRQ.Adults = _adults;
            _searchRQ.Children = _childs;
            _searchRQ.Infants = _infants;
            _searchRQ.Set_CabinClass(CabinClassCode);
            _searchRQ.DirectFlight = DirectFlight;
            _searchRQ.FlexiSearch = CalenderSearchDays;
            _searchRQ.Airline.AirlineCode = prefAir;

            #endregion


            flightFareSearchRQ = _searchRQ;
            _SearchProd.Add(new SearchProductDetails("00" + (_SearchProd.Count + 1), "ARF"));
        }
        List<SearchProductDetails> _SearchProd = new List<SearchProductDetails>();
        public List<SearchProductDetails> SearchProd
        {
            get { return this._SearchProd; }
            set { _SearchProd = value; }
        }
        public string BookingID { set; get; }
        public int DocketID { set; get; }
        public string EmailID { set; get; }
        public string MobileNo { set; get; }
        public string PhoneNo { set; get; }
        public string Address1 { set; get; }
        public string Address2 { set; get; }
        public string City { set; get; }
        public string PostalCode { set; get; }
        public string State { set; get; }
        public string Country { set; get; }
        public string NameOnCard { set; get; }
        public string CardNumber { set; get; }
        public string CardExpireMonth { set; get; }
        public string CardExpireYear { set; get; }
        public string CardCVV { set; get; }
        public string BookingStatus { set; get; }
        public string ExchangeCurrency { set; get; }
        public string ExchangeCurrencyRate { set; get; }
        public int IndexNo { set; get; }
        public string Provider { set; get; }
        public Itinerary _iten = new Itinerary();
        public Itinerary Itinerary
        {
            get { return this._iten; }
            set { _iten = value; }
        }
        List<Passenger> _pax = new List<Passenger>();
        public List<Passenger> Passenger
        {
            get { return this._pax; }
            set { _pax = value; }
        }
        public void AddPassenger()
        {
            _pax = new List<Passenger>();
            for (int i = 0; i < flightFareSearchRQ.Adults; i++)
            {
                _pax.Add(new Passenger(_pax.Count + 1, "Adult"));
            }
            for (int i = 0; i < flightFareSearchRQ.Children; i++)
            {
                _pax.Add(new Passenger(_pax.Count + 1, "Child"));
            }
            for (int i = 0; i < flightFareSearchRQ.Infants; i++)
            {
                _pax.Add(new Passenger(_pax.Count + 1, "Infant"));
            }
        }
    }
    public class SearchProductDetails
    {
        public SearchProductDetails()
        {

        }
        public SearchProductDetails(string _ProdID, string _ProdType)
        {
            this.ProdID = _ProdID;
            this.ProdType = _ProdType;
        }
        public string ProdID { set; get; }
        public string ProdType { set; get; }

    }
    public class PageTracker
    {
        #region constructor
        public bool PageTrack(HttpContext ctx, string _origin, string _destination, string _departDate, string _returnDate,
            string _campaign, string _remarks, string _redirectFrom, string _searchID, string _RuleId, string _MarkupInfoJson = "")
        {
            try
            {

                Tracker oTracker = new Tracker(ctx, _origin, _destination, _departDate, _returnDate, _campaign, _remarks, _redirectFrom, _searchID, _RuleId, _MarkupInfoJson);
                return TrackerDL.PageTracking(oTracker);
            }
            catch { return false; }
        }

        #endregion

    }
    public class Tracker
    {
        #region constructor
        public Tracker(HttpContext ctx, string _origin, string _destination, string _departDate, string _returnDate,
            string _sourceMedia, string _remarks, string _redirectFrom, string _searchID, string _RuleId, string _MarkupInfoJson)
        {
            try
            {

                sessionReferrer = (ctx.Request.UrlReferrer == null) ? string.Empty : ctx.Request.UrlReferrer.ToString();
                sessionURL = (ctx.Request.Url == null) ? string.Empty : ctx.Request.Url.ToString();
                originalReferrer = sessionReferrer;
                originalURL = sessionURL;
                userHostAddress = ctx.Request.UserHostAddress.ToString();
                userAgent = ctx.Request.UserAgent.ToString();
                browser = ctx.Request.Browser.Browser;
                crawler = ctx.Request.Browser.Crawler.ToString();
                sessionID = ctx.Session.SessionID;
                remarks = _remarks;
                origin = _origin;
                destination = _destination;
                departDate = _departDate;
                returnDate = _returnDate;
                source = _sourceMedia;
                redirectFrom = _redirectFrom;
                searchID = _searchID;
                ruleId = _RuleId;
                markupinfojson = _MarkupInfoJson;

                if (ipCity == null || ipCity.Length == 0)
                {
                    ipCity = string.Empty;
                }
                if (ipRegion == null || ipRegion.Length == 0)
                {
                    ipRegion = string.Empty;
                }
                if (ipCountry == null || ipCountry.Length == 0)
                {
                    ipCountry = string.Empty;
                }
            }
            catch { }
        }

        public Tracker()
        {
        }
        #endregion

        #region Private Variables
        private DateTime expires = DateTime.Now;

        private int visitCount = 0;
        string originalReferrer = string.Empty, originalURL = string.Empty, sessionURL = string.Empty;
        string userHostAddress = string.Empty, userAgent = string.Empty, sessionReferrer = string.Empty, markupinfojson = string.Empty;
        string browser = string.Empty, crawler = string.Empty;
        string ipCity = string.Empty, ipRegion = string.Empty, ipCountry = string.Empty; string source = string.Empty;
        string origin = string.Empty, destination = string.Empty, departDate = string.Empty, returnDate = string.Empty;
        string sessionID = string.Empty, remarks = string.Empty, redirectFrom = string.Empty;
        string searchID = string.Empty; string ruleId = string.Empty;
        #endregion

        #region Properties
        public int VisitCount
        {
            get
            {
                return visitCount;
            }
        }

        public string OriginalReferrer
        {
            get
            {
                return originalReferrer;
            }
        }

        public string OriginalURL
        {
            get
            {
                return originalURL;
            }
        }

        public string SessionReferrer
        {
            get
            {
                return sessionReferrer;
            }
        }

        public string SessionURL
        {
            get
            {
                return sessionURL;
            }
        }

        public string SessionUserHostAddress
        {
            get
            {
                return userHostAddress;
            }
        }

        public string SessionUserAgent
        {
            get
            {
                return userAgent;
            }
        }

        public string Browser
        {
            get
            {
                return browser;
            }
        }
        public string Crawler
        {
            get
            {
                return crawler;
            }
        }


        public string IPCity
        {
            get
            {
                return ipCity;
            }
        }
        public string IPRegion
        {
            get
            {
                return ipRegion;
            }
        }
        public string IPCountry
        {
            get
            {
                return ipCountry;
            }
        }


        public string Origin
        {
            get
            {
                return origin;
            }
        }
        public string SearchID
        {
            get
            {
                return searchID;
            }
        }


        public string Destination
        {
            get
            {
                return destination;
            }
        }
        public string DepartDate
        {
            get
            {
                return departDate;
            }
        }
        public string ReturnDate
        {
            get
            {
                return returnDate;
            }
        }
        public string RequestSource
        {
            get
            {
                return source;
            }
        }

        public string WebPage
        {
            get
            {
                try
                {
                    if (OriginalURL.Length > 0)
                    {
                        int lastSlace = OriginalURL.LastIndexOf(".uk/");
                        int firstQS = OriginalURL.IndexOf("?");
                        if (firstQS != -1)
                        {

                            string _page = OriginalURL.Substring((lastSlace + 4), (firstQS - (lastSlace + 4)));
                            if (_page.LastIndexOf("/") != -1)
                            {
                                return _page.Substring((_page.LastIndexOf("/") + 1));
                            }
                            else
                            {
                                return _page;
                            }
                        }
                        else
                        {
                            string _page = OriginalURL.Substring((lastSlace + 4));
                            if (_page.LastIndexOf("/") != -1)
                            {
                                //return _page.Substring((_page.LastIndexOf("/") + 1));
                                return string.Join("/", _page.Split('/').Reverse().Take(2).Reverse().Take(1));
                            }
                            else
                            {
                                return _page;
                            }


                        }
                    }
                    else
                    {
                        return "";
                    }
                }
                catch { return ""; }
            }
        }

        public string WebSite
        {
            get
            {
                try
                {
                    if (OriginalURL.Length > 0)
                    {
                        int firstSlace = OriginalURL.IndexOf(".uk/");
                        return OriginalURL.Substring(0, (firstSlace + 3));
                    }
                    else
                    {
                        return "";
                    }
                }
                catch { return ""; }
            }
        }

        public string SessionID
        {
            get
            {
                return sessionID;
            }
        }

        public string Remarks
        {
            get
            {
                return remarks;
            }
        }
        public string RedirectFrom
        {
            get
            {
                return redirectFrom;
            }
        }
        public string RuleIds
        {
            get
            {
                return ruleId;
            }
        }
        public string MarupInfo
        {
            get
            {
                return markupinfojson;
            }
        }

        #endregion
    }
    [Serializable]
    public class Departure : Airport
    {
        private string _terminal = string.Empty;


        public string Terminal
        {

            get { return _terminal; }
            set { _terminal = value; }
        }

        private string _date;
        public string Date
        {
            get { return _date; }
            set
            {
                _date = value;
                if (_date != "")
                {
                    try
                    {
                        _day = Convert.ToDateTime(_date).ToString("ddd");
                    }
                    catch (System.FormatException) { }
                    catch (Exception) { }
                }
            }
        }

        private string _time;
        public string Time
        {

            get { return _time; }
            set { _time = value; }
        }
        private string _day = string.Empty;
        public string Day
        {

            get { return _day; }
            set { _day = value; }
        }

        private string _dateTimeStamp;
        public string DateTimeStamp
        {

            get { return _dateTimeStamp; }
            set { _dateTimeStamp = value; }
        }
    }
    [Serializable]
    public class Arrival : Airport
    {
        private string _terminal = string.Empty;
        public string Terminal
        {
            get { return _terminal; }
            set { _terminal = value; }
        }

        private string _date;
        public string Date
        {
            get { return _date; }
            set
            {
                _date = value;
                if (_date != "")
                {
                    try
                    {
                        _day = Convert.ToDateTime(_date).ToString("ddd");
                    }
                    catch (System.FormatException) { }
                    catch (Exception) { }
                }
            }
        }

        private string _time;
        public string Time
        {
            get { return _time; }
            set { _time = value; }
        }

        private string _day = string.Empty;
        public string Day
        {

            get { return _day; }
            set { _day = value; }
        }
        private string _RuleId = string.Empty;
        public string RuleId
        {

            get { return _RuleId; }
            set { _RuleId = value; }
        }


        private string _dateTimeStamp;
        public string DateTimeStamp
        {
            get { return _dateTimeStamp; }
            set { _dateTimeStamp = value; }
        }
    }
    public class ReadWriteFile
    {
        public static bool SaveFile(string path, string Contents)
        {
            FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            try
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.WriteLine(Contents);
                    return true;
                }
            }
            catch { return false; }
            finally { fs.Close(); }
        }

        public static string ReadFile(string path, string Contents)
        {
            try
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    return sr.ReadToEnd();
                }
            }
            catch { return ""; }
        }
    }
}

