using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;
using System.Xml.Linq;
namespace ct.Models
{
    public class Caching : CacheManager
    {
        SqlConnection SqlConn = null;
        SqlCommand SqlCmd = null;
        private static DataSet DS = null;
        private static string Database = "IBE";
        private static string catchEntitName = "IBE2";
        private static string catchMeta = "IBE_M_US";

        public static void CatchStaticData(Caching_OF _cachingOf)
        {
            if (Airport_Dictionary.Current() == null || Airline_Dictionary.Current() == null ||
                HttpRuntime.Cache[Enum.GetName(typeof(Caching_OF), Caching_OF.RESTRICT_AIRLINES) + FlightFareSearchRQ.Current().CompanyID] == null ||
                HttpRuntime.Cache[FlightFareSearchRQ.Current().CompanyID + FlightFareSearchRQ.Current().HAP_Type] == null
                )
            {


                GetStaticData(FlightFareSearchRQ.Current().CompanyID);

                switch (_cachingOf)
                {
                    case Caching_OF.RESTRICT_AIRLINES:
                        Restricted_Airline_Caching(FlightFareSearchRQ.Current().CompanyID);
                        break;
                    case Caching_OF.AIRLINE_LIST:
                        Airline_Caching();
                        break;

                    case Caching_OF.AIRPORT_LIST:
                        Airport_Caching();
                        break;

                    case Caching_OF.COMPANY_CREDENTIAL_LIST:
                        Credential_Caching(FlightFareSearchRQ.Current().CompanyID);
                        break;

                    case Caching_OF.ALL_LIST:
                        All_Caching(FlightFareSearchRQ.Current().CompanyID);
                        break;

                }
                //cache data if anyone not cached.
                All_Caching(FlightFareSearchRQ.Current().CompanyID);
            }
        }

        public static List<Credential> Company_Credential(string Company_ID, string Product_ID, string Service_ID, string HAP, string WhiteLevel_ID, string HAPType)
        {
            List<Credential> Credentials = new List<Credential>();

            if (HttpContext.Current != null)
            {
                if (HttpRuntime.Cache.Get(Company_ID + HAPType) == null)
                {
                    Company_Credential_Caching(Company_ID, Product_ID, Service_ID, HAP, WhiteLevel_ID, HAPType);

                }

                Credentials = (List<Credential>)HttpRuntime.Cache.Get(Company_ID + HAPType);

            }
            return Credentials;

        }

        public static List<TravelRulesUS_Dictionary> GetTravelRulesUS()
        {
            string sqlQuery = "SELECT  * FROM [TravelRulesUS] where [Status]='true'";
            string tableName = "TravelRulesUS";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<TravelRulesUS_Dictionary> route_list = (List<TravelRulesUS_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<TravelRulesUS_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<TravelRulesCA_Dictionary> GetTravelRulesCA()
        {
            string sqlQuery = "SELECT  * FROM [TravelRulesCA] where [Status]='true'";
            string tableName = "TravelRulesCA";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<TravelRulesCA_Dictionary> route_list = (List<TravelRulesCA_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<TravelRulesCA_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<TravelRules_Dictionary> GetTravelRulesUK()
        {
            string sqlQuery = "SELECT  * FROM [TravelRules] where [Status]='true'";
            string tableName = "TravelRules";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<TravelRules_Dictionary> route_list = (List<TravelRules_Dictionary>)obj;

            //if (route_list == null)
            //{
            DataTable dtTemp = null;
            DbConnection.GetConnection objCon = new DbConnection.GetConnection();
            string connString = objCon.OpenConnection(catchMeta);
            //string connString = catchMeta;

            using (SqlConnection cnMain = new SqlConnection(connString))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                {

                    dtTemp = new DataTable();
                    da.Fill(dtTemp);

                    if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                    {
                        route_list = (List<TravelRules_Dictionary>)GetCacheData(cacheItemName);
                    }
                }
            }
            //}


            return route_list;
        }
        public static List<TravelRulesGFSUK_Dictionary> GetTravelRulesGFS_UK()
        {
            string sqlQuery = "SELECT *  FROM [tbl_GFSuk]";
            string tableName = "tbl_GFSuk";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<TravelRulesGFSUK_Dictionary> route_list = (List<TravelRulesGFSUK_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<TravelRulesGFSUK_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<Countryroutelist_Dictionary> GetCountryroutelist()
        {
            string sqlQuery = "SELECT  [CID],[Company_IdC],[Camp_IDC],[Modify_ByC],[Modify_DateC],[Valid_fromC],[Valid_ToC],[Country_origin_list],[Country_destination_list] FROM [tbl_Countryroutelist]";
            string tableName = "tbl_Countryroutelist";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<Countryroutelist_Dictionary> route_list = (List<Countryroutelist_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<Countryroutelist_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<CountryroutelistUS_Dictionary> GetCountryroutelistUS()
        {
            string sqlQuery = "SELECT  [CID],[Company_IdC],[Camp_IDC],[Modify_ByC],[Modify_DateC],[Valid_fromC],[Valid_ToC],[Country_origin_list],[Country_destination_list] FROM [tbl_CountryroutelistUS]";
            string tableName = "tbl_CountryroutelistUS";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<CountryroutelistUS_Dictionary> route_list = (List<CountryroutelistUS_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<CountryroutelistUS_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<CountryroutelistCA_Dictionary> GetCountryroutelistCA()
        {
            string sqlQuery = "SELECT  [CID],[Company_IdC],[Camp_IDC],[Modify_ByC],[Modify_DateC],[Valid_fromC],[Valid_ToC],[Country_origin_list],[Country_destination_list] FROM [tbl_CountryroutelistCA]";
            string tableName = "tbl_CountryroutelistCA";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<CountryroutelistCA_Dictionary> route_list = (List<CountryroutelistCA_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<CountryroutelistCA_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        #region New Caching

        public static List<MetaMaster_Dictionary> GetMetaMasterControl()
        {
            string sqlQuery = "SELECT [id],[ActionType],[Status],[Value],[ModifiedBy],[ModifiedOn],[Applicablefor] FROM [MetaMasterControl]";
            string tableName = "MetaMasterControl";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<MetaMaster_Dictionary> Meta_Master = (List<MetaMaster_Dictionary>)obj;

            if (Meta_Master == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            Meta_Master = (List<MetaMaster_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return Meta_Master;
        }
        public static List<MetaMasterUS_Dictionary> GetMetaMasterUSControl()
        {
            string sqlQuery = "SELECT [id],[ActionType],[Status],[Value],[ModifiedBy],[ModifiedOn],[Applicablefor] FROM [MetaMasterControlUS]";
            string tableName = "MetaMasterControlUS";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<MetaMasterUS_Dictionary> Meta_Master = (List<MetaMasterUS_Dictionary>)obj;

            if (Meta_Master == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            Meta_Master = (List<MetaMasterUS_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return Meta_Master;
        }
        public static List<MetaMasterCA_Dictionary> GetMetaMasterCAControl()
        {
            string sqlQuery = "SELECT [id],[ActionType],[Status],[Value],[ModifiedBy],[ModifiedOn],[Applicablefor] FROM [MetaMasterControlCA]";
            string tableName = "MetaMasterControlCA";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<MetaMasterCA_Dictionary> Meta_Master = (List<MetaMasterCA_Dictionary>)obj;

            if (Meta_Master == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            Meta_Master = (List<MetaMasterCA_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return Meta_Master;
        }
        public static void InsertCacheReq(FlightFareSearchRQ _searchRQ)
        {
            SqlConnection SqlConn = null;
            SqlCommand SqlCmd = null;
            //return 1;
            try
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                SqlConn = new SqlConnection(objCon.OpenConnection("IBE2_AirfareCache"));
                SqlConn.Open();
                string Sql = "CachingManagement";
                SqlCmd = new SqlCommand(Sql, SqlConn);
                SqlCmd.Parameters.AddWithValue("@QueryNo", 3);
                foreach (Segment seg in _searchRQ.Segments)
                {
                    DateTime OutputDT = Convert.ToDateTime(seg.Date);
                    // DateTime.TryParseExact(seg.Date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out OutputDT);
                    SqlCmd.Parameters.AddWithValue("@Depart" + seg.ID, seg.Origin.AirportCode);
                    SqlCmd.Parameters.AddWithValue("@Return" + seg.ID, seg.Destination.AirportCode);
                    SqlCmd.Parameters.AddWithValue("@DepartDate" + seg.ID, OutputDT.ToString("yyyy-MM-dd"));
                }

                SqlCmd.Parameters.AddWithValue("@JourneyType", _searchRQ.JourneyType);
                SqlCmd.Parameters.AddWithValue("@NoAdult", _searchRQ.Adults);
                SqlCmd.Parameters.AddWithValue("@NoChild", _searchRQ.Children);
                SqlCmd.Parameters.AddWithValue("@NoInfant", _searchRQ.Infants);
                SqlCmd.Parameters.AddWithValue("@Class", _searchRQ.CabinClass);
                SqlCmd.Parameters.AddWithValue("@Direct", _searchRQ.DirectFlight);
                SqlCmd.Parameters.AddWithValue("@Currency", _searchRQ.RequestedCurrency);
                if (string.IsNullOrEmpty(_searchRQ.PreferedAirline))
                {
                    SqlCmd.Parameters.AddWithValue("@Airline", DBNull.Value);
                }
                else
                {
                    SqlCmd.Parameters.AddWithValue("@Airline", _searchRQ.PreferedAirline);
                }
                SqlCmd.Parameters.AddWithValue("@GDSCode", "");

                SqlCmd.Parameters.AddWithValue("@ResultXML", CompressData("Empty"));
                SqlCmd.Parameters.AddWithValue("@UID", _searchRQ.SearchID);
                SqlCmd.Parameters.AddWithValue("@CampaignId", _searchRQ.CompanyID);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                Convert.ToInt16(SqlCmd.ExecuteScalar());

            }
            catch (Exception Ex)
            {
                //objWriteLog.LogWrite("CacheControl_" + compId + "//CacheControl_" + sGuid, compId, "InsertCache************EXCEPTION************" + Ex.Message + Environment.NewLine + Ex.StackTrace);

            }
            finally
            {
                if (SqlConn != null)
                {
                    SqlConn.Dispose();
                }
                if (SqlCmd != null)
                {
                    SqlCmd.Dispose();
                }
                // objWriteLog.LogWrite("CacheControl_" + compId + "//CacheControl_" + sGuid, compId, "InsertCache************END************");
            }
        }
        static string GetConnectionString(string filePath, string connectionName) { try { XDocument doc = XDocument.Load(filePath); XElement connectionStrings = doc.Element("configuration")?.Element("connectionStrings"); if (connectionStrings != null) { XElement addElement = connectionStrings.Element("add"); if (addElement != null && addElement.Attribute("name")?.Value == connectionName) { return addElement.Attribute("connectionString")?.Value; } } } catch (Exception ex) { Console.WriteLine("An error occurred while reading the XML file: " + ex.Message); } return null; }
        private static byte[] CompressData(string dataval)
        {


            byte[] data = Encoding.ASCII.GetBytes(dataval);
            StringBuilder sB;
            using (MemoryStream memory = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(memory, CompressionMode.Compress, true))
                {
                    gzip.Write(data, 0, data.Length);
                }
                byte[] compress = memory.ToArray();
                sB = new StringBuilder(compress.Length);
                foreach (byte item in compress)
                {
                    sB.Append((char)item);
                }
                return compress;
            }
        }
        //public static List<PreferredTiming> GetCommonPrefrredtimimg(FlightFareSearchRQ _searchRQ, string Campaign_ID)
        //{
        //    List<PreferredTiming> _preferredtiming = GetPreferredTimingAll(_searchRQ.Credentials[0].Company_ID);

        //    return _preferredtiming;
        //}

        public static bool GetCommonAPiRules(ref List<string> RestrictedAirlineList, FlightFareSearchRQ _searchRQ, string Campaign_ID)
        {

            System.Threading.Tasks.Task taskinsert = System.Threading.Tasks.Task.Factory.StartNew(() => InsertCacheReq(_searchRQ), System.Threading.Tasks.TaskCreationOptions.LongRunning);
            System.Threading.Tasks.Task.WhenAll(taskinsert);

            List<MetaMaster_Dictionary> Master = Caching.GetMetaMasterControl();
            List<MetaMasterUS_Dictionary> MasterUS = Caching.GetMetaMasterUSControl();
            List<MetaMasterCA_Dictionary> MasterCA = Caching.GetMetaMasterCAControl();
            List<routelist_Dictionary> ValidRoutelist = Caching.Getroutelist();
            List<routelistUS_Dictionary> ValidRoutelistUS = Caching.GetroutelistUS();
            List<routelistCA_Dictionary> ValidRoutelistCA = Caching.GetroutelistCA();
            List<Countryroutelist_Dictionary> Countryroutelist = Caching.GetCountryroutelist();
            List<CountryroutelistUS_Dictionary> CountryroutelistUS = Caching.GetCountryroutelistUS();
            List<CountryroutelistCA_Dictionary> CountryroutelistCA = Caching.GetCountryroutelistCA();

            List<RestrictedAirlines> Restrictedlist = Caching.GetRestrictedAirlinesAll();


            bool result = true;
            if (_searchRQ.Credentials[0].Currency.ToUpper().Trim() == "GBP")
            {
                foreach (var itinmat in Master)
                {
                    if (itinmat.ActionType.ToLower().Trim() == "campaign" && itinmat.Applicablefor.ToLower().Trim() == Campaign_ID.ToLower().Trim())
                    {
                        if (!itinmat.Status)
                        {
                            return result = false;
                        }
                    }
                    if (itinmat.ActionType.ToLower().Trim() == "apipax" && itinmat.Status && itinmat.Applicablefor.ToLower().Trim() == Campaign_ID.ToLower().Trim())
                    {
                        if ((_searchRQ.Adults + _searchRQ.Children + _searchRQ.Infants) >= Convert.ToInt32(itinmat.Value))
                        {

                        }
                        else
                        {
                            return result = false;
                        }
                    }

                }
                foreach (var item in Countryroutelist)
                {
                    if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() == item.Company_IdC.ToLower().Trim() && _searchRQ.Credentials[0].Hap.ToLower().Trim() == item.Camp_IDC.ToLower().Trim())
                    {

                        if (
                            (item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCountryCode.ToLower().Trim()
                            || item.Country_origin_list.ToLower().Trim() == "ANY".ToLower().Trim()
                            || item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCode.ToLower().Trim()
                            || item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCityCode.ToLower().Trim())
                            && (item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCountryCode.ToLower().Trim()
                            || item.Country_destination_list.ToLower().Trim() == "ANY".ToLower().Trim()
                            || item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCode.ToLower().Trim()
                            || item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCityCode.ToLower().Trim())
                            )
                        {
                            return result = false;
                        }

                    }
                }
                if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() != _searchRQ.Credentials[0].Hap.ToLower().Trim())
                {

                    foreach (var item in ValidRoutelist)
                    {
                        var allorigins = item.Origin_list.ToLower().Trim().Split(',');
                        var alldestinations = item.Destination_list.ToLower().Trim().Split(',');
                        if (item.Camp_ID.ToLower().Trim() == _searchRQ.Credentials[0].Hap.ToLower().Trim())
                        {
                            if (
                               (Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCityCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCountryCode.ToString().ToLower().Trim()))
                              && (Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCityCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCountryCode.ToString().ToLower().Trim())
                               )
                               )
                            {
                                result = true;
                                break;
                            }
                            else
                            {
                                result = false;
                            }
                        }
                    }



                }
            }
            else if (_searchRQ.Credentials[0].Currency.ToUpper().Trim() == "USD")
            {
                foreach (var itinmat in MasterUS)
                {
                    if (itinmat.ActionType.ToLower().Trim() == "campaign" && itinmat.Applicablefor.ToLower() == Campaign_ID.ToLower().Trim())
                    {
                        if (!itinmat.Status)
                        {
                            return result = false;
                        }
                    }
                    if (itinmat.ActionType.ToLower().Trim() == "apipax" && itinmat.Status && itinmat.Applicablefor.ToLower().Trim() == Campaign_ID.ToLower().Trim())
                    {
                        if ((_searchRQ.Adults + _searchRQ.Children + _searchRQ.Infants) >= Convert.ToInt32(itinmat.Value))
                        {

                        }
                        else
                        {
                            return result = false;
                        }
                    }

                }
                if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() != _searchRQ.Credentials[0].Hap.ToLower().Trim())
                {
                    foreach (var item in CountryroutelistUS)
                    {
                        if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() == item.Company_IdC.ToLower().Trim() && _searchRQ.Credentials[0].Hap.ToLower().Trim() == item.Camp_IDC.ToLower().Trim())
                        {

                            if (
                                (item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCountryCode.ToLower()
                                || item.Country_origin_list.ToLower().Trim() == "ANY".ToLower().Trim()
                                || item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCode.ToLower().Trim()
                                || item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCityCode.ToLower().Trim())
                                && (item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCountryCode.ToLower().Trim()
                                || item.Country_destination_list.ToLower().Trim() == "ANY".ToLower().Trim()
                                || item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCode.ToLower().Trim()
                                || item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCityCode.ToLower().Trim())
                                && ((Convert.ToDateTime(item.Valid_fromC) <= Convert.ToDateTime(_searchRQ.Segments[0].Date)) && (Convert.ToDateTime(item.Valid_ToC) >= Convert.ToDateTime(_searchRQ.Segments[0].Date)))
                                )
                            {
                                return result = false;
                            }

                        }
                    }
                }
                if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() != _searchRQ.Credentials[0].Hap.ToLower().Trim())
                {

                    foreach (var item in ValidRoutelistUS)
                    {
                        var allorigins = item.Origin_list.ToLower().Trim().Split(',');
                        var alldestinations = item.Destination_list.ToLower().Trim().Split(',');
                        if (item.Camp_ID.ToLower().Trim() == _searchRQ.Credentials[0].Hap.ToLower().Trim())
                        {
                            if (
                               (Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCityCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCountryCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == "ANY".ToLower().Trim())
                              )
                              && (Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCityCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCountryCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == "ANY".ToString().ToLower().Trim())
                               )
                               )
                            {
                                result = true;
                                break;
                            }
                            else
                            {
                                result = false;
                            }
                        }
                    }



                }
            }
            else if (_searchRQ.Credentials[0].Currency.ToUpper().Trim() == "CAD")
            {
                foreach (var itinmat in MasterCA)
                {
                    if (itinmat.ActionType.ToLower().Trim() == "campaign" && itinmat.Applicablefor.ToLower().Trim() == Campaign_ID.ToLower().Trim())
                    {
                        if (!itinmat.Status)
                        {
                            return result = false;
                        }
                    }
                    if (itinmat.ActionType.ToLower().Trim() == "apipax" && itinmat.Status && itinmat.Applicablefor.ToLower().Trim() == Campaign_ID.ToLower().Trim())
                    {
                        if ((_searchRQ.Adults + _searchRQ.Children + _searchRQ.Infants) >= Convert.ToInt32(itinmat.Value))
                        {

                        }
                        else
                        {
                            return result = false;
                        }
                    }

                }
                foreach (var item in CountryroutelistCA)
                {
                    if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() == item.Company_IdC.ToLower().Trim() && _searchRQ.Credentials[0].Hap.ToLower().Trim() == item.Camp_IDC.ToLower().Trim())
                    {

                        if (
                            (item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCountryCode.ToLower().Trim()
                            || item.Country_origin_list.ToLower().Trim() == "ANY".ToLower().Trim()
                            || item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCode.ToLower().Trim()
                            || item.Country_origin_list.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCityCode.ToLower().Trim())
                            && (item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCountryCode.ToLower().Trim()
                            || item.Country_destination_list.ToLower().Trim() == "ANY".ToLower().Trim()
                            || item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCode.ToLower().Trim()
                            || item.Country_destination_list.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCityCode.ToLower().Trim())
                            )
                        {
                            return result = false;
                        }

                    }
                }

                if (_searchRQ.Credentials[0].Company_ID.ToLower().Trim() != _searchRQ.Credentials[0].Hap.ToLower().Trim())
                {

                    foreach (var item in ValidRoutelistCA)
                    {
                        var allorigins = item.Origin_list.ToLower().Trim().Split(',');
                        var alldestinations = item.Destination_list.ToLower().Trim().Split(',');
                        if (item.Camp_ID.ToLower().Trim() == _searchRQ.Credentials[0].Hap.ToLower().Trim())
                        {
                            if (
                               (Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCityCode.ToString().ToLower().Trim())
                              || Array.Exists(allorigins, e => e == _searchRQ.Segments[0].Origin.AirportCountryCode.ToString().ToLower().Trim()))
                              && (Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCityCode.ToString().ToLower().Trim())
                              || Array.Exists(alldestinations, e => e == _searchRQ.Segments[0].Destination.AirportCountryCode.ToString().ToLower().Trim())
                               )
                               )
                            {
                                result = true;
                                break;
                            }
                            else
                            {
                                result = false;
                            }
                        }
                    }



                }
            }



            //New Valid Route List
            //if (_searchRQ.Credentials[0].Company_ID.ToLower() != _searchRQ.Credentials[0].Hap.ToLower())
            //{
            //    var ValidRouteListResult = from p in ValidRoutelist
            //                               where (p.Origin_list == _searchRQ.Segments[0].Origin.AirportCode.ToString() || p.Origin_list == _searchRQ.Segments[0].Origin.AirportCityCode.ToString())
            //           & (p.Destination_list == _searchRQ.Segments[0].Destination.AirportCode.ToString() || p.Destination_list == _searchRQ.Segments[0].Destination.AirportCityCode.ToString())
            //                               select p;

            //    if (!(ValidRouteListResult.Count() > 0))
            //    {
            //        result = false;
            //    }
            //}
            //end

            //Kailash



            //end
            //Block Country

            foreach (var Itemarline in Restrictedlist)
            {
                if (
                    (
                       Itemarline.Origin.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCode.ToString().ToLower().Trim()
                    || Itemarline.Origin.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCityCode.ToString().ToLower().Trim()
                    || Itemarline.Origin.ToLower().Trim() == "ANY".ToLower().Trim()
                    || Itemarline.Origin.ToLower().Trim() == _searchRQ.Segments[0].Origin.AirportCountryCode.ToLower().Trim()
                    )
                     &&
                     (
                     Itemarline.Destination.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCityCode.ToString().ToLower().Trim()
                     || Itemarline.Destination.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCityCode.ToString().ToLower().Trim()
                     || Itemarline.Destination.ToLower().Trim() == "ANY".ToLower().Trim()
                      || Itemarline.Destination.ToLower().Trim() == _searchRQ.Segments[0].Destination.AirportCountryCode.ToLower().Trim()
                     )
                     &&
                     (Itemarline.Campaign_ID.ToLower().Trim() == _searchRQ.Credentials[0].Hap.ToLower().Trim())
                     &&
                     Itemarline.validFrom <= Convert.ToDateTime(_searchRQ.Segments[0].Date)
                     && Itemarline.validTo >= Convert.ToDateTime(_searchRQ.Segments[0].Date)
                     )
                {
                    RestrictedAirlineList.Add(Itemarline.AirlineCode);
                }
            }
            return result;
        }
        public static List<routelist_Dictionary> Getroutelist()
        {
            string sqlQuery = "SELECT [RID],[Company_Id],[Camp_ID],[Modify_By],[Modify_Date],[Origin_list],[Destination_list] FROM [tbl_routelist]";
            string tableName = "tbl_routelist";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<routelist_Dictionary> route_list = (List<routelist_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<routelist_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<routelistUS_Dictionary> GetroutelistUS()
        {
            string sqlQuery = "SELECT [RID],[Company_Id],[Camp_ID],[Modify_By],[Modify_Date],[Origin_list],[Destination_list] FROM [tbl_routelistUS]";
            string tableName = "tbl_routelistUS";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<routelistUS_Dictionary> route_list = (List<routelistUS_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<routelistUS_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }
        public static List<routelistCA_Dictionary> GetroutelistCA()
        {
            string sqlQuery = "SELECT [RID],[Company_Id],[Camp_ID],[Modify_By],[Modify_Date],[Origin_list],[Destination_list] FROM [tbl_routelistCA]";
            string tableName = "tbl_routelistCA";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<routelistCA_Dictionary> route_list = (List<routelistCA_Dictionary>)obj;

            if (route_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            route_list = (List<routelistCA_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return route_list;
        }



        public static Dictionary<string, Airline_Dictionary> GetAirlinesAll()
        {
            string sqlQuery = "SELECT [Airline_Code] AirlineCode,[Airline_Name] AirlineName,[Airline_Slogan],[Airline_Star_Rating] FROM [Airline_Detail]";
            string tableName = "Airline_Detail";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            Dictionary<string, Airline_Dictionary> _Airline = (Dictionary<string, Airline_Dictionary>)obj;

            if (_Airline == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection("IBE2");
                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            _Airline = (Dictionary<string, Airline_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return _Airline;
        }

        public static Dictionary<string, Airport_Dictionary> GetAirportsAll()
        {
            string sqlQuery = "select isnull(Airport_Code,'') as AirportCode, isnull(Airport_Name,'') as AirportName, isnull(City_Code, '') as CityCode,isnull(City_Name, '') as CityName,isnull(Country_Code, '') as CountryCode, isnull(Country_Name, '') as CountryName, isnull(INS_GEO_Code, '') AS GEO_Code from Airport_Details";
            string tableName = "Airport_Details";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            Dictionary<string, Airport_Dictionary> _Airport = (Dictionary<string, Airport_Dictionary>)obj;

            if (_Airport == null)
            {
                DataTable dtTemp = null;

                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection("IBE2");

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            _Airport = (Dictionary<string, Airport_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return _Airport;
        }


        public static List<Credential> GetCredentialsAll(string _companyCode)
        {
            string baseUrl = ConfigurationManager.AppSettings["GDS"];

            string apiUrl = baseUrl + "/getToken?UserName=" + ConfigurationManager.AppSettings["UserName"] + "&Password=" + ConfigurationManager.AppSettings["Password"];


            string jsonResponse = PostApiRequest(apiUrl);
            string tokenn = "";


            var jsonObject = JObject.Parse(jsonResponse);
            if (jsonObject.TryGetValue("Token", out JToken token))
            {
                tokenn = token.ToString();
            }
            else
            {
                throw new Exception("Token property not found in JSON response.");
            }

            string apiUrlpoint = baseUrl + "/APICredential";

            // JSON body
            string jsonBody = "{\"Company\":\"\",\"Campaign\":\"" + _companyCode + "\"}";

            // Call the API and get the result
            string result = GetApiRequest(apiUrlpoint, tokenn, jsonBody);
            string cacheItemName = "Campaign_Master";
            object obj = GetCacheData(cacheItemName);

            List<Credential> _Credentials = (List<Credential>)obj;

            DataTable dataTable = ConvertJsonToDataTable(result, "Campaign_Master");
            if (setCampaign_Master(cacheItemName, dataTable))
            {
                _Credentials = (List<Credential>)GetCacheData(cacheItemName);
            }
            return _Credentials;
        }
        static string GetApiRequest(string apiUrl, string bearerToken, string jsonBody)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                //HttpResponseMessage response = client.GetAsync(apiUrl, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    throw new Exception("Error: " + response.StatusCode);
                }
            }
        }
        static string PostApiRequest(string apiUrl)
        {

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = client.PostAsync(apiUrl, null).Result; // Passing null as there is no body content required for this request
                if (response.IsSuccessStatusCode)
                {
                    return response.Content.ReadAsStringAsync().Result;
                }
                else
                {
                    return "Error: " + response.StatusCode;
                }
            }

        }

        static DataTable ConvertJsonToDataTable(string jsonString, string arrayName)
        {
            DataTable dataTable = new DataTable();
            var json = JObject.Parse(jsonString);
            var jsonArray = json[arrayName] as JArray;

            if (jsonArray != null)
            {
                foreach (var item in jsonArray.Children<JObject>())
                {
                    DataRow row = dataTable.NewRow();
                    foreach (JProperty prop in item.Properties())
                    {
                        if (!dataTable.Columns.Contains(prop.Name))
                        {
                            dataTable.Columns.Add(new DataColumn(prop.Name));
                        }
                        row[prop.Name] = prop.Value;
                    }
                    dataTable.Rows.Add(row);
                }
            }

            return dataTable;
        }
        //public static List<Credential> GetCredentialsAll()
        //{
        //    string sqlQuery = "SELECT   Campaign_Master.Camp_ID AS Campaign_ID,CredentialMaster.CRD_MST_OnlyForPreferedAir as OnlyPreferedAir , Campaign_Master.COMP_DTL_Company_ID AS Company_ID, Campaign_Master.Camp_Name AS Company_Name,     Campaign_Master.Camp_Password AS Campaign_Password, CredentialMaster.CRD_MST_Campaign_Type AS Campaign_Type, CredentialMaster.CRD_MST_Product_Type AS Product_Type,    CredentialMaster.CRD_MST_Product_Code AS Product_Code, CredentialMaster.CRD_MST_User_ID AS User_ID, CredentialMaster.CRD_MST_Password AS Password,    CredentialMaster.CRD_MST_Psuedo_Code AS Psuedo_Code, CredentialMaster.CRD_MST_WSAP_OR_Session AS WSAP_OR_Session, CredentialMaster.CRD_MST_Ord_ID AS Ord_ID,       CredentialMaster.CRD_MST_Pass_Len AS Pass_Len, CredentialMaster.CRD_MST_ServiceURL AS ServiceURL, CredentialMaster.CRD_MST_NameSpace AS NameSpace,     CredentialMaster.CRD_MST_NoOfFares AS NoOfFares, CredentialMaster.CRD_MST_ModifiedBy AS ModifiedBy, CredentialMaster.CRD_MST_ModifiedDateTime AS ModifiedDateTime,      CredentialMaster.CRD_MST_Active AS Active, CredentialMaster.CRD_MST_LandingURL AS LandingURL, CredentialMaster.CRD_MST_Currency AS Currency, Camp_Min_Days AS Min_Days FROM            Campaign_Master INNER JOIN       CredentialMaster ON Campaign_Master.Camp_ID = CredentialMaster.CRD_MST_Campaign_ID AND Campaign_Master.COMP_DTL_Company_ID = CredentialMaster.COMP_DTL_Company_ID INNER JOIN       CompanyDetail ON Campaign_Master.COMP_DTL_Company_ID = CompanyDetail.COMP_DTL_Company_ID AND CredentialMaster.COMP_DTL_Company_ID = CompanyDetail.COMP_DTL_Company_ID         where Campaign_Master.Camp_isActive = 1  ORDER BY CRD_MST_Psuedo_Code DESC";
        //    string tableName = "Campaign_Master";


        //    string cacheItemName = sqlQuery;

        //    object obj = GetCacheData(cacheItemName);
        //    List<Credential> _Credentials = (List<Credential>)obj;

        //    if (_Credentials == null || _Credentials.Count == 0)
        //    {
        //        DataTable dtTemp = null;
        //        DbConnection.GetConnection objCon = new DbConnection.GetConnection();
        //        string connString = objCon.OpenConnection("IBE2");
        //        using (SqlConnection cnMain = new SqlConnection(connString))
        //        {
        //            using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
        //            {

        //                dtTemp = new DataTable();
        //                da.Fill(dtTemp);

        //                if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
        //                {
        //                    _Credentials = (List<Credential>)GetCacheData(cacheItemName);
        //                }
        //            }
        //        }
        //    }


        //    return _Credentials;
        //}

        public static List<RestrictedAirlines> GetRestrictedAirlinesAll()
        {
            string sqlQuery = "SELECT [AL_Destination] as Destination, [AL_Airline_Code] as Airline_Code ,[AL_Comp_Code] as Company_Code , [AL_RES_Type] AS RES_Type, AL_Compaign_Code AS Compaign_Code, Traveldatefrom, Traveldateto,Origin FROM [Restrict_Airlines]  ";
            string tableName = "Restrict_Airlines";


            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<RestrictedAirlines> _RestrictedAirlines = (List<RestrictedAirlines>)obj;

            if (_RestrictedAirlines == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection("IBE2");
                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            _RestrictedAirlines = (List<RestrictedAirlines>)GetCacheData(cacheItemName);
                        }
                    }
                }

            }


            return _RestrictedAirlines;
        }
        //public static List<PreferredAirlines> GetPreferredAirlinesAll(string companyCode)
        //{
        //    string sqlQuery = "SELECT [AL_Destination] as Destination,Origin, [AL_Airline_Code] as Airline_Code, Traveldatefrom,Traveldateto,[AL_Comp_Code] as Company_Code , [AL_RES_Type] AS RES_Type, AL_Compaign_Code AS Compaign_Code FROM [Preferred_Airlines]   where [AL_Compaign_Code] = '" + companyCode + "' order by [Preferred_Airlines].AL_Last_Modify asc";
        //    string tableName = "Preferred_Airlines";


        //    string cacheItemName = sqlQuery;

        //    object obj = GetCacheData(cacheItemName);
        //    List<PreferredAirlines> _PreferredAirlines = (List<PreferredAirlines>)obj;

        //    if (_PreferredAirlines == null || _PreferredAirlines.Count == 0)
        //    {
        //        DataTable dtTemp = null;
        //        DbConnection.GetConnection objCon = new DbConnection.GetConnection();
        //        string connString = objCon.OpenConnection("IBE2");
        //        using (SqlConnection cnMain = new SqlConnection(connString))
        //        {
        //            using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
        //            {

        //                dtTemp = new DataTable();
        //                da.Fill(dtTemp);

        //                if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
        //                {
        //                    _PreferredAirlines = (List<PreferredAirlines>)GetCacheData(cacheItemName);
        //                }
        //            }
        //        }

        //    }


        //    return _PreferredAirlines;
        //}
        public static List<AirlineReplace_Dictionary> GetAirlineReplace()
        {
            string sqlQuery = "SELECT  * FROM [tbl_ReplaceAirline] where [IsEnabled]='true'";
            string tableName = "AirlineReplace";

            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<AirlineReplace_Dictionary> AirlineReplace_list = (List<AirlineReplace_Dictionary>)obj;

            if (AirlineReplace_list == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection(catchMeta);
                //string connString = catchMeta;

                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            AirlineReplace_list = (List<AirlineReplace_Dictionary>)GetCacheData(cacheItemName);
                        }
                    }
                }
            }


            return AirlineReplace_list;
        }
        public static List<RestrictedAirlines> GetRestrictedAirlinesAll(string companyCode)
        {
            string sqlQuery = "SELECT [AL_Destination] as Destination,Origin, [AL_Airline_Code] as Airline_Code, Traveldatefrom,Traveldateto,[AL_Comp_Code] as Company_Code , [AL_RES_Type] AS RES_Type, AL_Compaign_Code AS Compaign_Code FROM [Restrict_Airlines]   where [AL_Comp_Code] = '" + companyCode + "' order by [Restrict_Airlines].AL_Last_Modify asc";
            string tableName = "Restrict_Airlines";


            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<RestrictedAirlines> _RestrictedAirlines = (List<RestrictedAirlines>)obj;

            if (_RestrictedAirlines == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection("IBE2");
                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            _RestrictedAirlines = (List<RestrictedAirlines>)GetCacheData(cacheItemName);
                        }
                    }
                }

            }


            return _RestrictedAirlines;
        }
        //public static List<PreferredTiming> GetPreferredTimingAll(string Campaing)
        //{
        //    string sqlQuery = "SELECT  [Start_To] ,[Start_From] ,[Company] ,[Campaing],[Airline] ,[Modefiedate] FROM tbl_preferredtiming where [IsActive]=1 and Campaing = '" + Campaing + "' order by Modefiedate asc";
        //    string tableName = "tbl_preferredtiming";


        //    string cacheItemName = sqlQuery;

        //    object obj = GetCacheData(cacheItemName);
        //    List<PreferredTiming> _preferredtiming = (List<PreferredTiming>)obj;

        //    if (_preferredtiming == null)
        //    {
        //        DataTable dtTemp = null;
        //        DbConnection.GetConnection objCon = new DbConnection.GetConnection();
        //        string connString = objCon.OpenConnection("IBE_M_US");
        //        using (SqlConnection cnMain = new SqlConnection(connString))
        //        {
        //            using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
        //            {

        //                dtTemp = new DataTable();
        //                da.Fill(dtTemp);

        //                if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
        //                {
        //                    _preferredtiming = (List<PreferredTiming>)GetCacheData(cacheItemName);
        //                }
        //            }
        //        }

        //    }


        //    return _preferredtiming;
        //}

        public static List<PreferredTiming> GetPreferredTimingAll(string Company)
        {
            string sqlQuery = "SELECT  [Start_To] ,[Start_From] ,[Company] ,[Campaing],[Airline] ,[Modefiedate] FROM tbl_preferredtiming where [IsActive]=1 and Company = '" + Company + "' order by Modefiedate asc";
            string tableName = "tbl_preferredtiming";


            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<PreferredTiming> _preferredtiming = (List<PreferredTiming>)obj;

            if (_preferredtiming == null)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection("IBE_M_US");
                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            _preferredtiming = (List<PreferredTiming>)GetCacheData(cacheItemName);
                        }
                    }
                }

            }


            return _preferredtiming;
        }
        public static List<PreferredAirlines> GetPreferredAirlinesAll(string campaign)
        {
            string sqlQuery = "SELECT [AL_Destination] as Destination,Origin, [AL_Airline_Code] as Airline_Code, Traveldatefrom,Traveldateto,[AL_Comp_Code] as Company_Code , [AL_RES_Type] AS RES_Type, AL_Compaign_Code AS Compaign_Code FROM [Preferred_Airlines]   where [AL_Compaign_Code] = '" + campaign + "' order by [Preferred_Airlines].AL_Last_Modify desc";
            string tableName = "Preferred_Airlines";


            string cacheItemName = sqlQuery;

            object obj = GetCacheData(cacheItemName);
            List<PreferredAirlines> _PreferredAirlines = (List<PreferredAirlines>)obj;

            if (_PreferredAirlines == null || _PreferredAirlines.Count() == 0)
            {
                DataTable dtTemp = null;
                DbConnection.GetConnection objCon = new DbConnection.GetConnection();
                string connString = objCon.OpenConnection("IBE2");
                using (SqlConnection cnMain = new SqlConnection(connString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlQuery, cnMain))
                    {

                        dtTemp = new DataTable();
                        da.Fill(dtTemp);

                        if (SetCacheData(cacheItemName, dtTemp, connString, tableName, catchEntitName))
                        {
                            _PreferredAirlines = (List<PreferredAirlines>)GetCacheData(cacheItemName);
                        }
                    }
                }

            }


            return _PreferredAirlines;
        }

        #endregion

        #region 
        private static void Airline_Caching()
        {
            Dictionary<string, Airline_Dictionary> Airlines = new Dictionary<string, Airline_Dictionary>();
            if (DS != null)
            {
                if (DS.Tables.Count > 0)
                {
                    if (DS.Tables["Airlines"] != null && DS.Tables["Airlines"].Rows.Count != 0)
                    {
                        foreach (DataRow dr in DS.Tables["Airlines"].Rows)
                        {
                            Airline_Dictionary airline = new Airline_Dictionary();

                            airline.AirlineName = Convert.ToString(dr["AirlineName"]).Trim();
                            airline.AirlineCode = Convert.ToString(dr["AirlineCode"]).ToUpper().Trim();

                            if (!Airlines.ContainsKey(airline.AirlineCode))
                            {
                                Airlines.Add(airline.AirlineCode, airline);
                            }
                        }

                        HttpRuntime.Cache.Insert(Enum.GetName(typeof(Caching_OF), Caching_OF.AIRLINE_LIST), Airlines, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new System.TimeSpan(0, 240, 0));

                    }
                }
            }
        }


        private static void Airport_Caching()
        {
            Dictionary<string, Airport_Dictionary> Airports = new Dictionary<string, Airport_Dictionary>();
            if (DS != null)
            {
                if (DS.Tables.Count > 0)
                {

                    if (DS.Tables["Airports"] != null && DS.Tables["Airports"].Rows.Count != 0)
                    {
                        foreach (DataRow dr in DS.Tables["Airports"].Rows)
                        {
                            Airport_Dictionary airport = new Airport_Dictionary();

                            airport.AirportCode = Convert.ToString(dr["AirportCode"]).ToUpper().Trim();
                            airport.AirportName = Convert.ToString(dr["AirportName"]).Trim();
                            airport.AirportCityCode = Convert.ToString(dr["CityCode"]).Trim();
                            airport.AirportCityName = Convert.ToString(dr["CityName"]).Trim();
                            airport.AirportCountryCode = Convert.ToString(dr["CountryCode"]).Trim();
                            airport.AirportCountryName = Convert.ToString(dr["CountryName"]).Trim();
                            airport.GeoLocation = Convert.ToString(dr["GEO_Code"]).Trim();

                            if (!Airports.ContainsKey(airport.AirportCode))
                            {
                                Airports.Add(airport.AirportCode, airport);
                            }
                        }
                        HttpRuntime.Cache.Insert(Enum.GetName(typeof(Caching_OF), Caching_OF.AIRPORT_LIST), Airports, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new System.TimeSpan(0, 240, 0));

                    }


                }
            }
        }

        private static void Credential_Caching(string Company_ID)
        {
            if (DS != null)
            {
                if (DS.Tables.Count > 0)
                {
                    if (DS.Tables["Credentials"] != null && DS.Tables["Credentials"].Rows.Count != 0)
                    {

                        if (DS.Tables["Credentials"].Rows.Count > 0)
                        {
                            List<Credential> Credentials = new List<Credential>();
                            foreach (DataRow dr in DS.Tables["Credentials"].Rows)
                            {

                                if (Convert.ToBoolean(dr["Active"]))
                                {
                                    Credential _credential = new Credential();
                                    _credential.Company_ID = Convert.ToString(dr["Company_ID"]);
                                    _credential.Company_Name = Convert.ToString(dr["Company_Name"]);
                                    _credential.Hap = Convert.ToString(dr["Campaign_ID"]);
                                    _credential.Hap_Password = Convert.ToString(dr["Campaign_Password"]);
                                    _credential.Hap_Type = Convert.ToString(dr["Campaign_Type"]);
                                    _credential.Product_Type = Convert.ToString(dr["Product_Type"]);
                                    _credential.Supplier_ID = Convert.ToString(dr["Product_Code"]);
                                    int noOffares = 0;
                                    if (!int.TryParse(Convert.ToString(dr["NoOfFares"]), out noOffares)) { _credential.No_Of_Fares = 100; }
                                    else { _credential.No_Of_Fares = noOffares; }

                                    _credential.isActive = Convert.ToBoolean(dr["Active"]);


                                    _credential.Supplier_User_ID = Convert.ToString(dr["User_ID"]);
                                    _credential.Supplier_Password = Convert.ToString(dr["Password"]);
                                    _credential.Supplier_Psuedo = Convert.ToString(dr["Psuedo_Code"]);
                                    _credential.Supplier_WSAP_Session = Convert.ToString(dr["WSAP_OR_Session"]);
                                    _credential.Supplier_Ord_ID = Convert.ToString(dr["Ord_ID"]);
                                    _credential.Supplier_Pass_Len = Convert.ToString(dr["Pass_Len"]);
                                    _credential.Currency = Convert.ToString(dr["Currency"]);


                                    //_credential.Email_ID = Convert.ToString(dr["WL_HAP_Email"]);
                                    _credential.Supplier_Endpoint = Convert.ToString(dr["ServiceURL"]);
                                    _credential.Supplier_Namespance = Convert.ToString(dr["NameSpace"]);
                                    //_credential.is_Cache = Convert.ToBoolean(dr["COMP_DTL_Is_Get_Cache"]);
                                    _credential.Website_Landing_URL = Convert.ToString(dr["LandingURL"]);


                                    if (!Credentials.Exists(x => x.Supplier_ID == _credential.Supplier_ID && x.Supplier_Psuedo == _credential.Supplier_Psuedo))
                                    {

                                        Credentials.Add(_credential);
                                    }
                                }
                            }
                            HttpRuntime.Cache.Insert(Company_ID + FlightFareSearchRQ.Current().HAP_Type, Credentials, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(0, 120, 0));
                        }
                    }
                    else
                    {

                        GetStaticData(Company_ID);
                    }

                }

            }
        }

        private static void Restricted_Airline_Caching(string Company_ID)
        {
            // List<BlackListAirlines> oBlackListAirlines = new List<BlackListAirlines>();

            List<RestrictedAirlines> oRestrictedAirlines = new List<RestrictedAirlines>();
            DataRow[] drs = null;
            if (DS != null)
            {
                if (DS.Tables.Count > 0)
                {
                    if (DS.Tables["RestrictedAirlines"] != null && DS.Tables["RestrictedAirlines"].Rows.Count != 0)
                    {
                        if (DS.Tables["RestrictedAirlines"].Rows.Count > 0)
                        {
                            //////check airlines for specific campaign
                            ////var strExpr = "Compaign_Code ='" + Company_ID + "'";
                            //// drs = DS.Tables[0].Select(strExpr);


                            //////check airliens for company of that campaign
                            //// if (drs == null || drs.Length == 0)
                            //// {
                            ////     strExpr = "Compaign_Code <>'" + Company_ID + "'";
                            ////     drs = DS.Tables[0].Select(strExpr);
                            //// }


                            foreach (DataRow dr in DS.Tables[0].Rows)
                            {
                                RestrictedAirlines _restrictedAirline = new RestrictedAirlines();
                                _restrictedAirline.Company_ID = Convert.ToString(dr["Company_Code"]);
                                _restrictedAirline.Campaign_ID = Convert.ToString(dr["Compaign_Code"]);


                                _restrictedAirline.AirlineCode = Convert.ToString(dr["Airline_Code"]);
                                _restrictedAirline.Destination = Convert.ToString(dr["Destination"]);


                                oRestrictedAirlines.Add(_restrictedAirline);
                            }

                            //HttpRuntime.Cache.Insert(Enum.GetName(typeof(Caching_OF), Caching_OF.RESTRICT_AIRLINES) + Company_ID, oRestrictedAirlines, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(0, 240, 0));
                        }
                    }
                    else
                    {

                        GetStaticData(Company_ID);
                    }
                    HttpRuntime.Cache.Insert(Enum.GetName(typeof(Caching_OF), Caching_OF.RESTRICT_AIRLINES) + Company_ID, oRestrictedAirlines, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(0, 240, 0));
                }
            }





        }

        private static void All_Caching(string Company_ID)
        {

            Airline_Caching();
            Airport_Caching();
            Credential_Caching(Company_ID);
            Restricted_Airline_Caching(Company_ID);
        }

        private static void GetStaticData(string Company_ID)
        {
            DbConnection.GetConnection objCon = new DbConnection.GetConnection();
            if (HttpContext.Current != null)
            {
                if (HttpRuntime.Cache.Get("StaticData" + Company_ID) == null)
                {
                    using (SqlConnection SqlConn = new SqlConnection(objCon.OpenConnection("IBE")))
                    {
                        //SqlConn.Open();
                        using (SqlCommand SqlCmd = new SqlCommand("GetAirp_AirV_Credential_Details", SqlConn))
                        {
                            using (SqlDataAdapter SqlDA = new SqlDataAdapter())
                            {

                                SqlCmd.CommandType = CommandType.StoredProcedure;
                                SqlCmd.Parameters.AddWithValue("@CompanyCode", Company_ID);
                                SqlCmd.Parameters.AddWithValue("@ProductType", "ARF");
                                SqlDA.SelectCommand = SqlCmd;
                                DS = new DataSet();
                                SqlDA.Fill(DS);
                                // CacheItemRemovedCallback onCatcheItemRemoved = new CacheItemRemovedCallback(CacheItemRemovedCallbackMethod); //test line
                                // onCatcheItemRemoved..Invoke(Company_ID, "", CacheItemRemovedReason.DependencyChanged);
                                SqlCacheDependency sqlDependency = new SqlCacheDependency(SqlCmd); //test line
                                DS.Tables[0].TableName = "RestrictedAirlines";
                                DS.Tables[1].TableName = "Credentials";
                                DS.Tables[2].TableName = "Airlines";
                                DS.Tables[3].TableName = "Airports";
                                //SqlConn.Close();

                                HttpRuntime.Cache.Insert("StaticData" + Company_ID, DS, sqlDependency); //test line

                            }
                        }
                    }
                }
                else
                {

                    DS = new DataSet();
                    DS = (DataSet)HttpRuntime.Cache["StaticData" + Company_ID];
                }
            }
        }


        public static void CacheItemRemovedCallbackMethod(string key, object value, CacheItemRemovedReason reason)
        {
            DbConnection.GetConnection objCon = new DbConnection.GetConnection();
            string companyID = key;//FlightFareSearchRQ.Current().CompanyID;

            using (SqlConnection SqlConn = new SqlConnection(objCon.OpenConnection("IBE")))
            {
                //SqlConn.Open();
                using (SqlCommand SqlCmd = new SqlCommand("GetAirp_AirV_Credential_Details", SqlConn))
                {
                    using (SqlDataAdapter SqlDA = new SqlDataAdapter())
                    {

                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        SqlCmd.Parameters.AddWithValue("@CompanyCode", companyID);
                        SqlCmd.Parameters.AddWithValue("@ProductType", "ARF");
                        SqlDA.SelectCommand = SqlCmd;
                        DS = new DataSet();
                        SqlDA.Fill(DS);
                        CacheItemRemovedCallback onCatcheItemRemoved = new CacheItemRemovedCallback(CacheItemRemovedCallbackMethod); //test line
                        onCatcheItemRemoved.Invoke(companyID, "", CacheItemRemovedReason.DependencyChanged);
                        SqlCacheDependency sqlDependency = new SqlCacheDependency(SqlCmd); //test line
                        DS.Tables[0].TableName = "RestrictedAirlines";
                        DS.Tables[1].TableName = "Credentials";
                        DS.Tables[2].TableName = "Airlines";
                        DS.Tables[3].TableName = "Airports";
                        // SqlConn.Close();

                        HttpRuntime.Cache.Insert("StaticData" + companyID, DS, sqlDependency, DateTime.Now.AddHours(24), System.Web.Caching.Cache.NoSlidingExpiration, CacheItemPriority.Default, onCatcheItemRemoved); //test line
                        All_Caching(companyID);
                    }
                }
            }
        }
        private static void Company_Credential_Caching(string Company_ID, string Product_ID, string Service_ID, string HAP, string WhiteLevel_ID, string HAPType)
        {
            GetStaticData(Company_ID);
            All_Caching(Company_ID);


        }

        #endregion
    }

    public class CacheManager
    {
        protected static object GetCacheData(string cacheItemName)
        {
            return HostingEnvironment.Cache.Get(cacheItemName);

        }
        protected static bool setCampaign_Master(string cacheItemName, DataTable dataSet)
        {

            object ds = Credential_Caching((DataTable)dataSet);
            HostingEnvironment.Cache.Insert(cacheItemName, ds);
            return true;

        }

        protected static bool SetCacheData(string cacheItemName, DataTable dataSet, string connString, string tableName, string cacheEntryname)
        {

            //SqlDependency.Start(connString);

            //SqlCacheDependencyAdmin.EnableNotifications(connString);
            //SqlCacheDependencyAdmin.EnableTableForNotifications(connString, tableName);

            //SqlCacheDependency dependency = new SqlCacheDependency(cacheEntryname, tableName);
            if (tableName == "Airline_Detail")
            {
                object ds = AirlineCaching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;
            }
            else if (tableName == "Airport_Details")
            {
                object ds = AirportCaching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;
            }
            else if (tableName == "Campaign_Master")
            {
                object ds = Credential_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;
            }
            else if (tableName == "Restrict_Airlines")
            {
                object ds = Restricted_Airline_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_preferredtiming")
            {
                object ds = Preferred_Timing_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "Preferred_Airlines")
            {
                object ds = Preferred_Airline_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "MetaMasterControl")
            {
                object ds = MetaMaster_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "MetaMasterControlUS")
            {
                object ds = MetaMasterUS_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "MetaMasterControlCA")
            {
                object ds = MetaMasterCA_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_routelist")
            {
                object ds = routelist_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_routelistUS")
            {
                object ds = routelistUS_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_routelistCA")
            {
                object ds = routelistCA_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_Countryroutelist")
            {
                object ds = Countryroutelist_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_CountryroutelistUS")
            {
                object ds = CountryroutelistUS_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "tbl_CountryroutelistCA")
            {
                object ds = CountryroutelistCA_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "TravelRules")
            {
                object ds = TravelRules_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "TravelRulesUS")
            {
                object ds = TravelRulesUS_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "AirlineReplace")
            {
                object ds = AirlineReplace_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else if (tableName == "TravelRulesCA")
            {
                object ds = TravelRulesCA_Caching((DataTable)dataSet);
                HostingEnvironment.Cache.Insert(cacheItemName, ds);
                return true;

            }
            else
            {
                HostingEnvironment.Cache.Insert(cacheItemName, dataSet);
                return true;
            }
            return false;

        }

        private static Dictionary<string, Airline_Dictionary> AirlineCaching(DataTable dataSet)
        {
            Dictionary<string, Airline_Dictionary> Airlines = new Dictionary<string, Airline_Dictionary>();
            if (dataSet != null)
            {

                foreach (DataRow dr in dataSet.Rows)
                {
                    Airline_Dictionary airline = new Airline_Dictionary();

                    airline.AirlineName = Convert.ToString(dr["AirlineName"]).Trim();
                    airline.AirlineCode = Convert.ToString(dr["AirlineCode"]).ToUpper().Trim();

                    if (!Airlines.ContainsKey(airline.AirlineCode))
                    {
                        Airlines.Add(airline.AirlineCode, airline);
                    }
                }


            }

            return Airlines;
        }
        private static Dictionary<string, Airport_Dictionary> AirportCaching(DataTable dataSet)
        {
            Dictionary<string, Airport_Dictionary> Airports = new Dictionary<string, Airport_Dictionary>();
            if (dataSet != null)
            {

                foreach (DataRow dr in dataSet.Rows)
                {
                    Airport_Dictionary airport = new Airport_Dictionary();

                    airport.AirportCode = Convert.ToString(dr["AirportCode"]).ToUpper().Trim();
                    airport.AirportName = Convert.ToString(dr["AirportName"]).Trim();
                    airport.AirportCityCode = Convert.ToString(dr["CityCode"]).Trim();
                    airport.AirportCityName = Convert.ToString(dr["CityName"]).Trim();
                    airport.AirportCountryCode = Convert.ToString(dr["CountryCode"]).Trim();
                    airport.AirportCountryName = Convert.ToString(dr["CountryName"]).Trim();


                    if (!Airports.ContainsKey(airport.AirportCode))
                    {
                        Airports.Add(airport.AirportCode, airport);
                    }

                }
            }
            return Airports;
        }
        private static List<PreferredAirlines> Preferred_Airline_Caching(DataTable dataSet)
        {

            List<PreferredAirlines> oPreferredAirlines = new List<PreferredAirlines>();
            if (dataSet != null)
            {


                foreach (DataRow dr in dataSet.Rows)
                {
                    PreferredAirlines _PreferredAirline = new PreferredAirlines();
                    _PreferredAirline.Company_ID = Convert.ToString(dr["Company_Code"]);
                    _PreferredAirline.Campaign_ID = Convert.ToString(dr["Compaign_Code"]);
                    _PreferredAirline.AirlineCode = Convert.ToString(dr["Airline_Code"]);
                    _PreferredAirline.Destination = Convert.ToString(dr["Destination"]);
                    _PreferredAirline.Traveldatefrom = Convert.ToDateTime(dr["Traveldatefrom"]);
                    _PreferredAirline.Traveldateto = Convert.ToDateTime(dr["Traveldateto"]);
                    _PreferredAirline.Origin = Convert.ToString(dr["Origin"]);
                    oPreferredAirlines.Add(_PreferredAirline);
                }

            }
            return oPreferredAirlines;




        }
        private static List<RestrictedAirlines> Restricted_Airline_Caching(DataTable dataSet)
        {

            List<RestrictedAirlines> oRestrictedAirlines = new List<RestrictedAirlines>();
            if (dataSet != null)
            {


                foreach (DataRow dr in dataSet.Rows)
                {
                    RestrictedAirlines _restrictedAirline = new RestrictedAirlines();
                    _restrictedAirline.Company_ID = Convert.ToString(dr["Company_Code"]);
                    _restrictedAirline.Campaign_ID = Convert.ToString(dr["Compaign_Code"]);
                    _restrictedAirline.AirlineCode = Convert.ToString(dr["Airline_Code"]);
                    _restrictedAirline.Destination = Convert.ToString(dr["Destination"]);
                    _restrictedAirline.validFrom = Convert.ToDateTime(dr["Traveldatefrom"]);
                    _restrictedAirline.validTo = Convert.ToDateTime(dr["Traveldateto"]);
                    _restrictedAirline.Origin = Convert.ToString(dr["Origin"]);
                    oRestrictedAirlines.Add(_restrictedAirline);
                }

            }
            return oRestrictedAirlines;




        }
        private static List<PreferredTiming> Preferred_Timing_Caching(DataTable dataSet)
        {

            List<PreferredTiming> oPreferredTiming = new List<PreferredTiming>();
            if (dataSet != null)
            {


                foreach (DataRow dr in dataSet.Rows)
                {
                    PreferredTiming _PreferredTiming = new PreferredTiming();
                    _PreferredTiming.Start_From = Convert.ToString(dr["Start_From"]);
                    _PreferredTiming.Start_To = Convert.ToString(dr["Start_To"]);
                    _PreferredTiming.Company = Convert.ToString(dr["Company"]);
                    _PreferredTiming.Airline = Convert.ToString(dr["Airline"]);
                    _PreferredTiming.Campaing = Convert.ToString(dr["Campaing"]);
                    _PreferredTiming.Modefiedate = Convert.ToDateTime(dr["Modefiedate"]);
                    oPreferredTiming.Add(_PreferredTiming);
                }

            }
            return oPreferredTiming;




        }
        private static List<MetaMaster_Dictionary> MetaMaster_Caching(DataTable dataSet)
        {
            List<MetaMaster_Dictionary> oMetaMaster = new List<MetaMaster_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    MetaMaster_Dictionary _MetaMaster = new MetaMaster_Dictionary();
                    _MetaMaster.id = Convert.ToInt32(dr["id"]);
                    _MetaMaster.ActionType = Convert.ToString(dr["ActionType"]);
                    _MetaMaster.Status = Convert.ToBoolean(dr["Status"]);
                    _MetaMaster.Value = Convert.ToString(dr["Value"]);
                    _MetaMaster.ModifiedBy = Convert.ToString(dr["ModifiedBy"]);
                    _MetaMaster.ModifiedOn = Convert.ToDateTime(dr["ModifiedOn"]);
                    _MetaMaster.Applicablefor = Convert.ToString(dr["Applicablefor"]);

                    oMetaMaster.Add(_MetaMaster);
                }
            }
            return oMetaMaster;
        }
        private static List<MetaMasterUS_Dictionary> MetaMasterUS_Caching(DataTable dataSet)
        {
            List<MetaMasterUS_Dictionary> oMetaMaster = new List<MetaMasterUS_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    MetaMasterUS_Dictionary _MetaMaster = new MetaMasterUS_Dictionary();
                    _MetaMaster.id = Convert.ToInt32(dr["id"]);
                    _MetaMaster.ActionType = Convert.ToString(dr["ActionType"]);
                    _MetaMaster.Status = Convert.ToBoolean(dr["Status"]);
                    _MetaMaster.Value = Convert.ToString(dr["Value"]);
                    _MetaMaster.ModifiedBy = Convert.ToString(dr["ModifiedBy"]);
                    _MetaMaster.ModifiedOn = Convert.ToDateTime(dr["ModifiedOn"]);
                    _MetaMaster.Applicablefor = Convert.ToString(dr["Applicablefor"]);

                    oMetaMaster.Add(_MetaMaster);
                }
            }
            return oMetaMaster;
        }
        private static List<MetaMasterCA_Dictionary> MetaMasterCA_Caching(DataTable dataSet)
        {
            List<MetaMasterCA_Dictionary> oMetaMaster = new List<MetaMasterCA_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    MetaMasterCA_Dictionary _MetaMaster = new MetaMasterCA_Dictionary();
                    _MetaMaster.id = Convert.ToInt32(dr["id"]);
                    _MetaMaster.ActionType = Convert.ToString(dr["ActionType"]);
                    _MetaMaster.Status = Convert.ToBoolean(dr["Status"]);
                    _MetaMaster.Value = Convert.ToString(dr["Value"]);
                    _MetaMaster.ModifiedBy = Convert.ToString(dr["ModifiedBy"]);
                    _MetaMaster.ModifiedOn = Convert.ToDateTime(dr["ModifiedOn"]);
                    _MetaMaster.Applicablefor = Convert.ToString(dr["Applicablefor"]);

                    oMetaMaster.Add(_MetaMaster);
                }
            }
            return oMetaMaster;
        }
        private static List<AirlineReplace_Dictionary> AirlineReplace_Caching(DataTable dataSet)
        {
            List<AirlineReplace_Dictionary> AirlineReplace = new List<AirlineReplace_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    AirlineReplace_Dictionary _AirlineReplace = new AirlineReplace_Dictionary();

                    _AirlineReplace.origin = Convert.ToString(dr["origin"]);
                    _AirlineReplace.destination = Convert.ToString(dr["destination"]);
                    _AirlineReplace.New_Airline = Convert.ToString(dr["New_Airline"]);
                    _AirlineReplace.Original_Airline = Convert.ToString(dr["Original_Airline"]);
                    _AirlineReplace.Status = Convert.ToBoolean(dr["IsEnabled"]);
                    _AirlineReplace.TravelDateFrom = Convert.ToDateTime(dr["TravelDateFrom"]);
                    _AirlineReplace.TravelDateTo = Convert.ToDateTime(dr["TravelDateTo"]);

                    _AirlineReplace.Company = Convert.ToString(dr["CompanyId"]);

                    _AirlineReplace.CampId = Convert.ToString(dr["Campaign"]);


                    AirlineReplace.Add(_AirlineReplace);
                }
            }
            return AirlineReplace;
        }
        private static List<routelist_Dictionary> routelist_Caching(DataTable dataSet)
        {
            List<routelist_Dictionary> oroutelist = new List<routelist_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    routelist_Dictionary _routelist = new routelist_Dictionary();
                    _routelist.RID = Convert.ToInt32(dr["RID"]);
                    _routelist.Company_Id = Convert.ToString(dr["Company_Id"]);
                    _routelist.Camp_ID = Convert.ToString(dr["Camp_ID"]);

                    _routelist.Origin_list = Convert.ToString(dr["Origin_list"]);
                    _routelist.Destination_list = Convert.ToString(dr["Destination_list"]);

                    oroutelist.Add(_routelist);
                }
            }
            return oroutelist;
        }
        private static List<routelistUS_Dictionary> routelistUS_Caching(DataTable dataSet)
        {
            List<routelistUS_Dictionary> oroutelist = new List<routelistUS_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    routelistUS_Dictionary _routelist = new routelistUS_Dictionary();
                    _routelist.RID = Convert.ToInt32(dr["RID"]);
                    _routelist.Company_Id = Convert.ToString(dr["Company_Id"]);
                    _routelist.Camp_ID = Convert.ToString(dr["Camp_ID"]);

                    _routelist.Origin_list = Convert.ToString(dr["Origin_list"]);
                    _routelist.Destination_list = Convert.ToString(dr["Destination_list"]);

                    oroutelist.Add(_routelist);
                }
            }
            return oroutelist;
        }
        private static List<routelistCA_Dictionary> routelistCA_Caching(DataTable dataSet)
        {
            List<routelistCA_Dictionary> oroutelist = new List<routelistCA_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    routelistCA_Dictionary _routelist = new routelistCA_Dictionary();
                    _routelist.RID = Convert.ToInt32(dr["RID"]);
                    _routelist.Company_Id = Convert.ToString(dr["Company_Id"]);
                    _routelist.Camp_ID = Convert.ToString(dr["Camp_ID"]);

                    _routelist.Origin_list = Convert.ToString(dr["Origin_list"]);
                    _routelist.Destination_list = Convert.ToString(dr["Destination_list"]);

                    oroutelist.Add(_routelist);
                }
            }
            return oroutelist;
        }
        private static List<Countryroutelist_Dictionary> Countryroutelist_Caching(DataTable dataSet)
        {
            List<Countryroutelist_Dictionary> oroutelist = new List<Countryroutelist_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    Countryroutelist_Dictionary _routelist = new Countryroutelist_Dictionary();
                    _routelist.CID = Convert.ToInt32(dr["CID"]);
                    _routelist.Company_IdC = Convert.ToString(dr["Company_IdC"]);
                    _routelist.Camp_IDC = Convert.ToString(dr["Camp_IDC"]);
                    _routelist.Modify_ByC = Convert.ToString(dr["Modify_ByC"]);
                    _routelist.Modify_DateC = Convert.ToDateTime(dr["Modify_DateC"]);
                    _routelist.Valid_fromC = Convert.ToDateTime(dr["Valid_fromC"]);
                    _routelist.Valid_ToC = Convert.ToDateTime(dr["Valid_ToC"]);
                    _routelist.Country_origin_list = Convert.ToString(dr["Country_origin_list"]);
                    _routelist.Country_destination_list = Convert.ToString(dr["Country_destination_list"]);

                    oroutelist.Add(_routelist);
                }
            }
            return oroutelist;
        }
        private static List<CountryroutelistUS_Dictionary> CountryroutelistUS_Caching(DataTable dataSet)
        {
            List<CountryroutelistUS_Dictionary> oroutelist = new List<CountryroutelistUS_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    CountryroutelistUS_Dictionary _routelist = new CountryroutelistUS_Dictionary();
                    _routelist.CID = Convert.ToInt32(dr["CID"]);
                    _routelist.Company_IdC = Convert.ToString(dr["Company_IdC"]);
                    _routelist.Camp_IDC = Convert.ToString(dr["Camp_IDC"]);
                    _routelist.Modify_ByC = Convert.ToString(dr["Modify_ByC"]);
                    _routelist.Modify_DateC = Convert.ToDateTime(dr["Modify_DateC"]);
                    _routelist.Valid_fromC = Convert.ToDateTime(dr["Valid_fromC"]);
                    _routelist.Valid_ToC = Convert.ToDateTime(dr["Valid_ToC"]);
                    _routelist.Country_origin_list = Convert.ToString(dr["Country_origin_list"]);
                    _routelist.Country_destination_list = Convert.ToString(dr["Country_destination_list"]);

                    oroutelist.Add(_routelist);
                }
            }
            return oroutelist;
        }
        private static List<CountryroutelistCA_Dictionary> CountryroutelistCA_Caching(DataTable dataSet)
        {
            List<CountryroutelistCA_Dictionary> oroutelist = new List<CountryroutelistCA_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    CountryroutelistCA_Dictionary _routelist = new CountryroutelistCA_Dictionary();
                    _routelist.CID = Convert.ToInt32(dr["CID"]);
                    _routelist.Company_IdC = Convert.ToString(dr["Company_IdC"]);
                    _routelist.Camp_IDC = Convert.ToString(dr["Camp_IDC"]);
                    _routelist.Modify_ByC = Convert.ToString(dr["Modify_ByC"]);
                    _routelist.Modify_DateC = Convert.ToDateTime(dr["Modify_DateC"]);
                    _routelist.Valid_fromC = Convert.ToDateTime(dr["Valid_fromC"]);
                    _routelist.Valid_ToC = Convert.ToDateTime(dr["Valid_ToC"]);
                    _routelist.Country_origin_list = Convert.ToString(dr["Country_origin_list"]);
                    _routelist.Country_destination_list = Convert.ToString(dr["Country_destination_list"]);

                    oroutelist.Add(_routelist);
                }
            }
            return oroutelist;
        }
        private static List<TravelRules_Dictionary> TravelRules_Caching(DataTable dataSet)
        {
            List<TravelRules_Dictionary> TravelRules = new List<TravelRules_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    TravelRules_Dictionary _TravelRules = new TravelRules_Dictionary();
                    _TravelRules.Ruleid = Convert.ToInt32(dr["Ruleid"]);
                    _TravelRules.origin = Convert.ToString(dr["origin"]);
                    _TravelRules.destination = Convert.ToString(dr["destination"]);
                    _TravelRules.Airline = Convert.ToString(dr["Airline"]);
                    _TravelRules.CabinClass = Convert.ToString(dr["CabinClass"]);
                    _TravelRules.JourneyType = Convert.ToString(dr["JourneyType"]);
                    _TravelRules.Class = Convert.ToString(dr["Class"]);

                    _TravelRules.PaxType = Convert.ToString(dr["PaxType"]);
                    _TravelRules.MarkType = Convert.ToString(dr["MarkType"]);
                    _TravelRules.MarkUp = Convert.ToString(dr["MarkUp"]);
                    _TravelRules.Status = Convert.ToBoolean(dr["Status"]);
                    _TravelRules.TravelDateFrom = Convert.ToDateTime(dr["TravelDateFrom"]);
                    _TravelRules.TravelDateTo = Convert.ToDateTime(dr["TravelDateTo"]);
                    _TravelRules.SaleDateFrom = Convert.ToDateTime(dr["SaleDateFrom"]);
                    _TravelRules.SaleDateTo = Convert.ToDateTime(dr["SaleDateTo"]);
                    _TravelRules.BlockODateFrom = Convert.ToDateTime(dr["BlockODateFrom"]);
                    _TravelRules.BlockODateTo = Convert.ToDateTime(dr["BlockODateTo"]);
                    _TravelRules.BlockIDateFrom = Convert.ToDateTime(dr["BlockIDateFrom"]);
                    _TravelRules.BlockIDateTo = Convert.ToDateTime(dr["BlockIDateTo"]);

                    _TravelRules.MinDays = Convert.ToInt32(dr["MinDays"]);
                    _TravelRules.MaxDays = Convert.ToInt32(dr["MaxDays"]);
                    _TravelRules.AdvanceDays = Convert.ToInt32(dr["AdvanceDays"]);
                    _TravelRules.IsPay = Convert.ToBoolean(dr["IsPay"]);
                    _TravelRules.MarkApplicable2 = Convert.ToInt32(dr["MarkApplicable2"]);
                    _TravelRules.Company = Convert.ToString(dr["Company"]);
                    _TravelRules.RAirline = Convert.ToString(dr["RAirline"]);
                    _TravelRules.PAirline = Convert.ToString(dr["PAirline"]);
                    _TravelRules.Stops = Convert.ToInt32(dr["Stops"]);
                    _TravelRules.TTime = Convert.ToString(dr["TTime"]);
                    _TravelRules.UpdateBy = Convert.ToString(dr["UpdateBy"]);
                    _TravelRules.RemarksMarkup = Convert.ToString(dr["RemarksMakrup"]);
                    _TravelRules.PaxCount = Convert.ToInt32(dr["PaxCount"]);
                    _TravelRules.CampId = Convert.ToString(dr["CampId"]);

                    _TravelRules.RestrictedClass = Convert.ToString(dr["RestrictedClass"]);
                    _TravelRules.Minimum_amount = Convert.ToString(dr["Minimum_amount"]);
                    _TravelRules.ClassIB = Convert.ToString(dr["ClassIB"]);
                    _TravelRules.RuleName = Convert.ToString(dr["RuleName"]);
                    _TravelRules.ADT = Convert.ToString(dr["ADT"]);
                    _TravelRules.CHD = Convert.ToString(dr["CHD"]);
                    _TravelRules.INF = Convert.ToString(dr["INF"]);
                    _TravelRules.ALL_ = Convert.ToString(dr["ALL_"]);
                    _TravelRules.Apply_on = Convert.ToString(dr["Apply_on"]);
                    _TravelRules.Bags = Convert.ToString(dr["Bags"]);
                    _TravelRules.WSC = Convert.ToString(dr["WSC"]);
                    _TravelRules.BAG1 = Convert.ToString(dr["BAG1"]);
                    _TravelRules.BAG2 = Convert.ToString(dr["BAG2"]);
                    _TravelRules.ApplicableOn = Convert.ToString(dr["ApplicableOn"]);

                    TravelRules.Add(_TravelRules);
                }
            }
            return TravelRules;
        }
        private static List<TravelRulesUS_Dictionary> TravelRulesUS_Caching(DataTable dataSet)
        {
            List<TravelRulesUS_Dictionary> TravelRules = new List<TravelRulesUS_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    TravelRulesUS_Dictionary _TravelRules = new TravelRulesUS_Dictionary();
                    _TravelRules.Ruleid = Convert.ToInt32(dr["Ruleid"]);
                    _TravelRules.origin = Convert.ToString(dr["origin"]);
                    _TravelRules.destination = Convert.ToString(dr["destination"]);
                    _TravelRules.Airline = Convert.ToString(dr["Airline"]);
                    _TravelRules.CabinClass = Convert.ToString(dr["CabinClass"]);
                    _TravelRules.JourneyType = Convert.ToString(dr["JourneyType"]);
                    _TravelRules.Class = Convert.ToString(dr["Class"]);

                    _TravelRules.PaxType = Convert.ToString(dr["PaxType"]);
                    _TravelRules.MarkType = Convert.ToString(dr["MarkType"]);
                    _TravelRules.MarkUp = Convert.ToString(dr["MarkUp"]);
                    _TravelRules.Status = Convert.ToBoolean(dr["Status"]);
                    _TravelRules.TravelDateFrom = Convert.ToDateTime(dr["TravelDateFrom"]);
                    _TravelRules.TravelDateTo = Convert.ToDateTime(dr["TravelDateTo"]);
                    _TravelRules.SaleDateFrom = Convert.ToDateTime(dr["SaleDateFrom"]);
                    _TravelRules.SaleDateTo = Convert.ToDateTime(dr["SaleDateTo"]);
                    _TravelRules.BlockODateFrom = Convert.ToDateTime(dr["BlockODateFrom"]);
                    _TravelRules.BlockODateTo = Convert.ToDateTime(dr["BlockODateTo"]);
                    _TravelRules.BlockIDateFrom = Convert.ToDateTime(dr["BlockIDateFrom"]);
                    _TravelRules.BlockIDateTo = Convert.ToDateTime(dr["BlockIDateTo"]);

                    _TravelRules.MinDays = Convert.ToInt32(dr["MinDays"]);
                    _TravelRules.MaxDays = Convert.ToInt32(dr["MaxDays"]);
                    _TravelRules.AdvanceDays = Convert.ToInt32(dr["AdvanceDays"]);
                    _TravelRules.IsPay = Convert.ToBoolean(dr["IsPay"]);
                    _TravelRules.MarkApplicable2 = Convert.ToInt32(dr["MarkApplicable2"]);
                    _TravelRules.Company = Convert.ToString(dr["Company"]);
                    _TravelRules.RAirline = Convert.ToString(dr["RAirline"]);
                    _TravelRules.PAirline = Convert.ToString(dr["PAirline"]);
                    _TravelRules.Stops = Convert.ToInt32(dr["Stops"]);
                    _TravelRules.TTime = Convert.ToString(dr["TTime"]);
                    _TravelRules.UpdateBy = Convert.ToString(dr["UpdateBy"]);
                    _TravelRules.RemarksMarkup = Convert.ToString(dr["RemarksMakrup"]);
                    _TravelRules.PaxCount = Convert.ToInt32(dr["PaxCount"]);
                    _TravelRules.CampId = Convert.ToString(dr["CampId"]);

                    _TravelRules.RestrictedClass = Convert.ToString(dr["RestrictedClass"]);
                    _TravelRules.Minimum_amount = Convert.ToString(dr["Minimum_amount"]);
                    _TravelRules.ClassIB = Convert.ToString(dr["ClassIB"]);
                    _TravelRules.RuleName = Convert.ToString(dr["RuleName"]);
                    _TravelRules.ADT = Convert.ToString(dr["ADT"]);
                    _TravelRules.CHD = Convert.ToString(dr["CHD"]);
                    _TravelRules.INF = Convert.ToString(dr["INF"]);
                    _TravelRules.ALL_ = Convert.ToString(dr["ALL_"]);
                    _TravelRules.Apply_on = Convert.ToString(dr["Apply_on"]);
                    _TravelRules.Bags = Convert.ToString(dr["Bags"]);
                    _TravelRules.WSC = Convert.ToString(dr["WSC"]);
                    _TravelRules.BAG1 = Convert.ToString(dr["BAG1"]);
                    _TravelRules.BAG2 = Convert.ToString(dr["BAG2"]);
                    _TravelRules.ApplicableOn = Convert.ToString(dr["ApplicableOn"]);

                    TravelRules.Add(_TravelRules);
                }
            }
            return TravelRules;
        }
        private static List<TravelRulesCA_Dictionary> TravelRulesCA_Caching(DataTable dataSet)
        {
            List<TravelRulesCA_Dictionary> TravelRules = new List<TravelRulesCA_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    TravelRulesCA_Dictionary _TravelRules = new TravelRulesCA_Dictionary();
                    _TravelRules.Ruleid = Convert.ToInt32(dr["Ruleid"]);
                    _TravelRules.origin = Convert.ToString(dr["origin"]);
                    _TravelRules.destination = Convert.ToString(dr["destination"]);
                    _TravelRules.Airline = Convert.ToString(dr["Airline"]);
                    _TravelRules.CabinClass = Convert.ToString(dr["CabinClass"]);
                    _TravelRules.JourneyType = Convert.ToString(dr["JourneyType"]);
                    _TravelRules.Class = Convert.ToString(dr["Class"]);

                    _TravelRules.PaxType = Convert.ToString(dr["PaxType"]);
                    _TravelRules.MarkType = Convert.ToString(dr["MarkType"]);
                    _TravelRules.MarkUp = Convert.ToString(dr["MarkUp"]);
                    _TravelRules.Status = Convert.ToBoolean(dr["Status"]);
                    _TravelRules.TravelDateFrom = Convert.ToDateTime(dr["TravelDateFrom"]);
                    _TravelRules.TravelDateTo = Convert.ToDateTime(dr["TravelDateTo"]);
                    _TravelRules.SaleDateFrom = Convert.ToDateTime(dr["SaleDateFrom"]);
                    _TravelRules.SaleDateTo = Convert.ToDateTime(dr["SaleDateTo"]);
                    _TravelRules.BlockODateFrom = Convert.ToDateTime(dr["BlockODateFrom"]);
                    _TravelRules.BlockODateTo = Convert.ToDateTime(dr["BlockODateTo"]);
                    _TravelRules.BlockIDateFrom = Convert.ToDateTime(dr["BlockIDateFrom"]);
                    _TravelRules.BlockIDateTo = Convert.ToDateTime(dr["BlockIDateTo"]);

                    _TravelRules.MinDays = Convert.ToInt32(dr["MinDays"]);
                    _TravelRules.MaxDays = Convert.ToInt32(dr["MaxDays"]);
                    _TravelRules.AdvanceDays = Convert.ToInt32(dr["AdvanceDays"]);
                    _TravelRules.IsPay = Convert.ToBoolean(dr["IsPay"]);
                    _TravelRules.MarkApplicable2 = Convert.ToInt32(dr["MarkApplicable2"]);
                    _TravelRules.Company = Convert.ToString(dr["Company"]);
                    _TravelRules.RAirline = Convert.ToString(dr["RAirline"]);
                    _TravelRules.PAirline = Convert.ToString(dr["PAirline"]);
                    _TravelRules.Stops = Convert.ToInt32(dr["Stops"]);
                    _TravelRules.TTime = Convert.ToString(dr["TTime"]);
                    _TravelRules.UpdateBy = Convert.ToString(dr["UpdateBy"]);
                    _TravelRules.RemarksMarkup = Convert.ToString(dr["RemarksMakrup"]);
                    _TravelRules.PaxCount = Convert.ToInt32(dr["PaxCount"]);
                    _TravelRules.CampId = Convert.ToString(dr["CampId"]);

                    _TravelRules.RestrictedClass = Convert.ToString(dr["RestrictedClass"]);
                    _TravelRules.Minimum_amount = Convert.ToString(dr["Minimum_amount"]);
                    _TravelRules.ClassIB = Convert.ToString(dr["ClassIB"]);
                    _TravelRules.RuleName = Convert.ToString(dr["RuleName"]);
                    _TravelRules.ADT = Convert.ToString(dr["ADT"]);
                    _TravelRules.CHD = Convert.ToString(dr["CHD"]);
                    _TravelRules.INF = Convert.ToString(dr["INF"]);
                    _TravelRules.ALL_ = Convert.ToString(dr["ALL_"]);
                    _TravelRules.Apply_on = Convert.ToString(dr["Apply_on"]);
                    _TravelRules.Bags = Convert.ToString(dr["Bags"]);
                    _TravelRules.WSC = Convert.ToString(dr["WSC"]);
                    _TravelRules.BAG1 = Convert.ToString(dr["BAG1"]);
                    _TravelRules.BAG2 = Convert.ToString(dr["BAG2"]);
                    _TravelRules.ApplicableOn = Convert.ToString(dr["ApplicableOn"]);

                    TravelRules.Add(_TravelRules);
                }
            }
            return TravelRules;
        }
        private static List<TravelRulesGFSUK_Dictionary> TravelRulesGFSUK_Caching(DataTable dataSet)
        {
            List<TravelRulesGFSUK_Dictionary> TravelRules = new List<TravelRulesGFSUK_Dictionary>();
            if (dataSet != null)
            {
                foreach (DataRow dr in dataSet.Rows)
                {
                    TravelRulesGFSUK_Dictionary _TravelRules = new TravelRulesGFSUK_Dictionary();
                    _TravelRules.Gid = Convert.ToInt32(dr["Gid"]);
                    _TravelRules.Gorigin = Convert.ToString(dr["Gorigin"]);
                    _TravelRules.GDestination = Convert.ToString(dr["GDestination"]);
                    _TravelRules.GCompany = Convert.ToString(dr["GCompany"]);
                    _TravelRules.GCampaign = Convert.ToString(dr["GCampaign"]);
                    _TravelRules.GAirline = Convert.ToString(dr["GAirline"]);
                    _TravelRules.GAllMarkup = Convert.ToString(dr["GAllMarkup"]);

                    _TravelRules.GMarkupType = Convert.ToString(dr["GMarkupType"]);
                    _TravelRules.GMarkupApplyon = Convert.ToString(dr["GMarkupApplyon"]);
                    _TravelRules.GCabinclass = Convert.ToString(dr["GCabinclass"]);
                    _TravelRules.GJourneyType = Convert.ToString(dr["GJourneyType"]);
                    _TravelRules.GMin_Adultfare = Convert.ToString(dr["GMin_Adultfare"]);
                    _TravelRules.GValidfrom = Convert.ToString(dr["GValidfrom"]);
                    _TravelRules.GValidTo = Convert.ToString(dr["GValidTo"]);
                    //_TravelRules.SaleDateTo = Convert.ToDateTime(dr["SaleDateTo"]);
                    //_TravelRules.BlockODateFrom = Convert.ToDateTime(dr["BlockODateFrom"]);
                    //_TravelRules.BlockODateTo = Convert.ToDateTime(dr["BlockODateTo"]);
                    //_TravelRules.BlockIDateFrom = Convert.ToDateTime(dr["BlockIDateFrom"]);
                    //_TravelRules.BlockIDateTo = Convert.ToDateTime(dr["BlockIDateTo"]);

                    //_TravelRules.MinDays = Convert.ToInt32(dr["MinDays"]);
                    //_TravelRules.MaxDays = Convert.ToInt32(dr["MaxDays"]);
                    //_TravelRules.AdvanceDays = Convert.ToInt32(dr["AdvanceDays"]);
                    //_TravelRules.IsPay = Convert.ToBoolean(dr["IsPay"]);
                    //_TravelRules.MarkApplicable2 = Convert.ToInt32(dr["MarkApplicable2"]);
                    //_TravelRules.Company = Convert.ToString(dr["Company"]);
                    //_TravelRules.RAirline = Convert.ToString(dr["RAirline"]);
                    //_TravelRules.PAirline = Convert.ToString(dr["PAirline"]);
                    //_TravelRules.Stops = Convert.ToInt32(dr["Stops"]);
                    //_TravelRules.TTime = Convert.ToString(dr["TTime"]);
                    //_TravelRules.UpdateBy = Convert.ToString(dr["UpdateBy"]);
                    //_TravelRules.PaxCount = Convert.ToInt32(dr["PaxCount"]);
                    //_TravelRules.CampId = Convert.ToString(dr["CampId"]);

                    //_TravelRules.RestrictedClass = Convert.ToString(dr["RestrictedClass"]);
                    //_TravelRules.Minimum_amount = Convert.ToString(dr["Minimum_amount"]);
                    //_TravelRules.ClassIB = Convert.ToString(dr["ClassIB"]);
                    //_TravelRules.RuleName = Convert.ToString(dr["RuleName"]);
                    //_TravelRules.ADT = Convert.ToString(dr["ADT"]);
                    //_TravelRules.CHD = Convert.ToString(dr["CHD"]);
                    //_TravelRules.INF = Convert.ToString(dr["INF"]);
                    //_TravelRules.ALL_ = Convert.ToString(dr["ALL_"]);
                    //_TravelRules.Apply_on = Convert.ToString(dr["Apply_on"]);
                    //_TravelRules.Bags = Convert.ToString(dr["Bags"]);
                    //_TravelRules.WSC = Convert.ToString(dr["WSC"]);
                    //_TravelRules.BAG1 = Convert.ToString(dr["BAG1"]);
                    //_TravelRules.BAG2 = Convert.ToString(dr["BAG2"]);
                    //_TravelRules.ApplicableOn = Convert.ToString(dr["ApplicableOn"]);

                    TravelRules.Add(_TravelRules);
                }
            }
            return TravelRules;
        }
        private static List<Credential> Credential_Caching(DataTable dataSet)
        {
            List<Credential> Credentials = new List<Credential>();
            if (dataSet != null)
            {


                foreach (DataRow dr in dataSet.Rows)
                {

                    if (Convert.ToBoolean(dr["Active"]))
                    {
                        Credential _credential = new Credential();
                        _credential.Company_ID = Convert.ToString(dr["Company_ID"]);
                        _credential.Company_Name = Convert.ToString(dr["Company_Name"]);
                        _credential.Hap = Convert.ToString(dr["Campaign_ID"]);
                        _credential.Hap_Password = Convert.ToString(dr["Campaign_Password"]);
                        _credential.Hap_Type = Convert.ToString(dr["Campaign_Type"]);
                        _credential.Product_Type = Convert.ToString(dr["Product_Type"]);
                        _credential.Supplier_ID = Convert.ToString(dr["Product_Code"]);
                        int noOffares = 0;
                        if (!int.TryParse(Convert.ToString(dr["NoOfFares"]), out noOffares))
                        { _credential.No_Of_Fares = 100; }
                        else { _credential.No_Of_Fares = noOffares; }

                        _credential.isActive = Convert.ToBoolean(dr["Active"]);
                        _credential.Supplier_User_ID = Convert.ToString(dr["User_ID"]);
                        _credential.Supplier_Password = Convert.ToString(dr["Password"]);
                        _credential.Supplier_Psuedo = Convert.ToString(dr["Psuedo_Code"]);
                        _credential.Supplier_WSAP_Session = Convert.ToString(dr["WSAP_OR_Session"]);
                        _credential.Supplier_Ord_ID = Convert.ToString(dr["Ord_ID"]);
                        _credential.Supplier_Pass_Len = Convert.ToString(dr["Pass_Len"]);
                        _credential.Currency = Convert.ToString(dr["Currency"]);
                        _credential.Supplier_Endpoint = Convert.ToString(dr["ServiceURL"]);
                        _credential.Supplier_Namespance = Convert.ToString(dr["NameSpace"]);
                        _credential.Website_Landing_URL = Convert.ToString(dr["LandingURL"]);
                        _credential.OnlyPreferedAir = Convert.ToBoolean(dr["OnlyPreferedAir"]);
                        _credential.IsGDSHit = Convert.ToBoolean(dr["IsGDSHit"]);
                        //_credential.SessionKey = Convert.ToString(dr["SessionKey"]);
                        //if (_credential.Supplier_Psuedo == "3QP")//|| _credential.Supplier_Psuedo == "BQM"
                        //{
                        //    // _credential.AccountCode = "GZTL";
                        //    _credential.AccountCode = "MT";
                        //    //_credential.AccountCode = "HT";
                        //    // _credential.AccountCode = "BENZ";
                        //    _credential.OnlyPreferedAir = true;
                        //}
                        //if (_credential.Supplier_Psuedo == "BQM")//|| _credential.Supplier_Psuedo == "BQM"
                        //{
                        //    _credential.AccountCode = "BENZ";
                        //    _credential.OnlyPreferedAir = true;
                        //    // _credential.AccountCode = "MT";
                        //}

                        //// if ( _credential.Supplier_Psuedo != "U12")//
                        //if (_credential.Supplier_Psuedo == "TDM")
                        //{
                        //    _credential.OnlyPreferedAir = true;
                        //}
                        //if (_credential.Supplier_Psuedo == "DHC")
                        //{
                        //    _credential.OnlyPreferedAir = true;
                        //}

                        int mindays = 0;
                        if (!int.TryParse(Convert.ToString(dr["Min_Days"]), out mindays)) { _credential.AllowedAdvanceDays = 3; }
                        else { _credential.AllowedAdvanceDays = mindays; }



                        //if (!Credentials.Exists(x => x.Supplier_ID == _credential.Supplier_ID && x.Supplier_Psuedo == _credential.Supplier_Psuedo))
                        //{

                        Credentials.Add(_credential);
                        // }
                    }
                }

            }
            return Credentials;
        }
    }


}
