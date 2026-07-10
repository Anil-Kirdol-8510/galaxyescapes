using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DataModel
{
    public class GetSetDatabase
    {
        public DataTable GET_Campaign_Master(string CampID, string CompanyID)
        {
            DataSet td = new DataSet();
            SqlParameter[] param = new SqlParameter[3];
            try
            {
                using (SqlConnection conection = DataConnection.GetConnection())
                {
                    if (!string.IsNullOrEmpty(CampID))
                    {
                        param[0] = new SqlParameter("@ParamCampID", SqlDbType.VarChar, 50);
                        param[0].Value = CampID;
                    }
                    if (!string.IsNullOrEmpty(CompanyID))
                    {
                        param[1] = new SqlParameter("@ParamCompanyID", SqlDbType.VarChar, 50);
                        param[1].Value = CompanyID;
                    }
                    param[2] = new SqlParameter("@Counter", SqlDbType.VarChar, 500);
                    param[2].Value = "Select";
                    if (string.IsNullOrEmpty(CampID) && string.IsNullOrEmpty(CompanyID))
                    {
                        return null;
                    }
                    else
                    {
                        td = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "GET_SET_Campaign_Master", param);
                        return td.Tables[0];
                    }
                }
            }
            catch
            {
                return null;
            }
            return td.Tables[0];


        }
        public DataTable GET_BlackListedIP(string SrNo, string IP, string WebsiteFor, string isAuthentication)
        {
            SqlParameter[] param = new SqlParameter[5];
            try
            {
                using (SqlConnection conection = DataConnection.GetConnection())
                {
                    if (!String.IsNullOrEmpty(SrNo))
                    {
                        param[0] = new SqlParameter("@ParamSrNo", SqlDbType.Int);
                        param[0].Value = Convert.ToInt32(SrNo);
                    }

                    if (!String.IsNullOrEmpty(IP))
                    {
                        param[1] = new SqlParameter("@ParamIP", SqlDbType.VarChar, 50);
                        param[1].Value = IP;
                    }

                    if (!String.IsNullOrEmpty(WebsiteFor))
                    {
                        param[2] = new SqlParameter("@ParamWebsiteFor", SqlDbType.VarChar, 50);
                        param[2].Value = WebsiteFor;
                    }
                    if (!String.IsNullOrEmpty(isAuthentication))
                    {
                        param[3] = new SqlParameter("@ParamAuthentication", SqlDbType.Bit);
                        param[3].Value = Convert.ToBoolean(isAuthentication);
                    }
                    param[4] = new SqlParameter("@Counter", SqlDbType.NVarChar, 500);
                    param[4].Value = "SELECT";

                    DataSet ds = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "GET_SET_BlackListedIP", param);
                    return ds.Tables[0];
                }
            }
            catch
            {
                return null;
            }
        }

        //Budget Report


        public string CheckBudget(string company, string campaign, string budget, string usedBudget, string cpc, string leftBudget, string action)
        {
            try
            {
                using (SqlConnection con = DataConnection.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_get_set_Budget", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add parameters with DBNull handling
                        cmd.Parameters.AddWithValue("@Company", (object)company ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Campaign", (object)campaign ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Budget", (object)budget ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CPC", (object)cpc ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Action", action);

                        // Add output parameter for status message
                        SqlParameter resultMessageParam = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 500)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(resultMessageParam);

                        con.Open();

                        if (action == "Select")
                        {
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                da.Fill(dt);
                                return Newtonsoft.Json.JsonConvert.SerializeObject(dt);
                            }
                        }
                        else if (action == "Report")
                        {
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                DataTable dt = new DataTable();
                                da.Fill(dt);
                                return Newtonsoft.Json.JsonConvert.SerializeObject(dt);
                            }
                        }
                        else if (action == "Stop")
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            string resultMessage = resultMessageParam.Value.ToString();
                            return string.IsNullOrEmpty(resultMessage)
                                ? (rowsAffected > 0 ? "Campaign stopped successfully" : "No campaign stopped")
                                : resultMessage;
                        }

                        else
                        {
                            int rowsAffected = cmd.ExecuteNonQuery();
                            string resultMessage = resultMessageParam.Value.ToString();
                            return string.IsNullOrEmpty(resultMessage)
                                ? (rowsAffected > 0 ? "Success" : "No Rows Affected")
                                : resultMessage;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                return string.Format("Error: {0}", ex.Message);
            }
        }
        //Budget Report
        //Faiz Card  Save in DB///
        #region SaveCardDetail

        public bool _SavePaymentDetail(string BookingID, string Cardno, string Cardholder, string cvc, string expiry, string fullAddress, string city,
           string State, string country, string postalcode, string trnsid, string total, string currency, int docketIds, string Mail)
        {
            try
            {
                int docketId = Convert.ToInt32(docketIds);
                string FirstName = Cardholder;
                string Lastname = Cardholder;
                string MailId = Mail;
                string Contactaddress = fullAddress + ", " + city + ", " + postalcode + ", " + State + ", " + country;

                using (SqlConnection connection = DataConnection.GetNewCrmConnection())
                using (SqlCommand cmd = new SqlCommand("USP_createDocketTransaction", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add all required parameters
                    cmd.Parameters.Add(new SqlParameter("@FirstName", FirstName));
                    cmd.Parameters.Add(new SqlParameter("@LastName", Lastname));
                    cmd.Parameters.Add(new SqlParameter("@ChargeMail", MailId));
                    cmd.Parameters.Add(new SqlParameter("@CardExpiry", expiry));
                    cmd.Parameters.Add(new SqlParameter("@CVV", cvc));
                    cmd.Parameters.Add(new SqlParameter("@Address", Contactaddress));
                    cmd.Parameters.Add(new SqlParameter("@Currency", currency));
                    cmd.Parameters.Add(new SqlParameter("@CardNumber", Cardno));
                    cmd.Parameters.Add(new SqlParameter("@Amount", total));
                    cmd.Parameters.Add(new SqlParameter("@DocketId", docketId));
                    cmd.Parameters.Add(new SqlParameter("@BookingID", BookingID));
                    cmd.Parameters.Add(new SqlParameter("@Status", 2));
                    //cmd.Parameters.Add(new SqlParameter("@TrnID", trnsid));

                    connection.Open();

                    // Use ExecuteScalar for single result
                    var result = cmd.ExecuteScalar()?.ToString();
                    return result == "Success";
                }
            }
            catch (Exception ex)
            {
                // Log the actual error
                System.Diagnostics.Debug.WriteLine($"Payment Save Error: {ex}");
                return false;
            }
        }
        public bool _SavePaymentDetailmaster(string BookingID, string Card, string paymentstatus, string Currency, string total, string fullAddress, string city, string State, string country, string postalcode, string trnsid)
        {
            try
            {
                //int docketId = Convert.ToInt32(HttpContext.Current.Session["DocketId"]);

                using (SqlConnection connection = DataConnection.GetNewCrmConnection())
                using (SqlCommand cmd = new SqlCommand("USP_UpdateContactDetail", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Required parameters
                    cmd.Parameters.AddWithValue("@Docketid", 2);
                    cmd.Parameters.AddWithValue("@City", city ?? "");
                    cmd.Parameters.AddWithValue("@State", State ?? "");
                    cmd.Parameters.AddWithValue("@country", country ?? "");
                    cmd.Parameters.AddWithValue("@Address", $"{fullAddress ?? ""}, {city}, {postalcode}, {country}");
                    cmd.Parameters.AddWithValue("@MSTDocketID", BookingID);

                    connection.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows && reader.Read())
                        {
                            return Convert.ToInt32(reader["status"]) == 1;
                        }
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save Payment Error: {ex}");
                return false;
            }
        }


        //public bool _SavePaymentDetail(string BookingID, string Cardno, string Cardholder, string cvc, string expiry, string fullAddress, string city, string country, string postalcode, string State, string trnsid)
        //{

        //    SqlParameter[] param = new SqlParameter[11];
        //    try
        //    {
        //        using (SqlConnection conection = DataConnection.GetConnection())
        //        {

        //            param[0] = new SqlParameter("@Bookingid", SqlDbType.VarChar, 50);
        //            param[0].Value = BookingID;


        //            param[1] = new SqlParameter("@Cardno", SqlDbType.VarChar, 100);
        //            param[1].Value = Cardno;


        //            param[2] = new SqlParameter("@Cardholder", SqlDbType.VarChar, 100);
        //            param[2].Value = Cardholder;



        //            param[3] = new SqlParameter("@CVC", SqlDbType.VarChar, 50);
        //            param[3].Value = cvc;


        //            param[4] = new SqlParameter("@ExpiryDate", SqlDbType.VarChar, 50);
        //            param[4].Value = expiry;


        //            //param[5] = new SqlParameter("@ParamBM_BookingStatus", SqlDbType.Int, 50);
        //            //param[5].Value = year;

        //            param[5] = new SqlParameter("@Fulladdress", SqlDbType.VarChar, 200);
        //            param[5].Value = fullAddress;


        //            param[6] = new SqlParameter("@city", SqlDbType.VarChar, 50);
        //            param[6].Value = city;


        //            param[7] = new SqlParameter("@country", SqlDbType.VarChar, 100);
        //            param[7].Value = country;

        //            param[8] = new SqlParameter("@State", SqlDbType.VarChar, 100);
        //            param[8].Value = State;


        //            param[9] = new SqlParameter("@postalcode", SqlDbType.VarChar, 100);
        //            param[9].Value = postalcode;
        //            param[10] = new SqlParameter("@TRNSID", SqlDbType.VarChar, 100);
        //            param[10].Value = trnsid;




        //            //param[9] = new SqlParameter("@ParamStatus", SqlDbType.Bit);
        //            //param[9].Direction = ParameterDirection.Output;

        //            //param[10] = new SqlParameter("@ParamErrorNO", SqlDbType.VarChar, 500);
        //            //param[10].Direction = ParameterDirection.Output;

        //            SqlHelper.ExecuteNonQuery(conection, CommandType.StoredProcedure, "sp_savepaymentdetails_web", param);
        //            return true;//Convert.ToBoolean(param[11].Value);
        //                        //return Convert.ToString( param[44].Value) + Convert.ToString( param[45].Value); 
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //        //return ex.Message;
        //    }
        //}

        //public bool _SavePaymentDetailmaster(string BookingID, string Card, string paymentstatus, string Currency, string total, string fullAddress, string city, string country, string postalcode, string trnsid)
        //{

        //    SqlParameter[] param = new SqlParameter[7];
        //    try
        //    {
        //        using (SqlConnection conection = DataConnection.GetConnection())
        //        {

        //            param[0] = new SqlParameter("@Bookingid", SqlDbType.VarChar, 50);
        //            param[0].Value = BookingID;


        //            param[1] = new SqlParameter("@Card", SqlDbType.VarChar, 100);
        //            param[1].Value = Card;


        //            param[2] = new SqlParameter("@paymentstatus", SqlDbType.VarChar, 100);
        //            param[2].Value = paymentstatus;



        //            param[3] = new SqlParameter("@Currency", SqlDbType.VarChar, 50);
        //            param[3].Value = Currency;


        //            param[4] = new SqlParameter("@total", SqlDbType.VarChar, 50);
        //            param[4].Value = total;


        //            //param[5] = new SqlParameter("@ParamBM_BookingStatus", SqlDbType.Int, 50);
        //            //param[5].Value = year;

        //            //param[5] = new SqlParameter("@Fulladdress", SqlDbType.VarChar, 200);
        //            //param[5].Value = "";


        //            //param[6] = new SqlParameter("@city", SqlDbType.VarChar, 50);
        //            //param[6].Value = "";


        //            //param[7] = new SqlParameter("@country", SqlDbType.VarChar, 100);
        //            //param[7].Value = "";


        //            //param[8] = new SqlParameter("@postalcode", SqlDbType.VarChar, 100);
        //            //param[8].Value = "";
        //            param[6] = new SqlParameter("@TRNSID", SqlDbType.VarChar, 100);
        //            param[6].Value = trnsid;




        //            //param[9] = new SqlParameter("@ParamStatus", SqlDbType.Bit);
        //            //param[9].Direction = ParameterDirection.Output;

        //            //param[10] = new SqlParameter("@ParamErrorNO", SqlDbType.VarChar, 500);
        //            //param[10].Direction = ParameterDirection.Output;

        //            SqlHelper.ExecuteNonQuery(conection, CommandType.StoredProcedure, "sp_savepaymentdetails_tranmastertable_web", param);
        //            return true;//Convert.ToBoolean(param[11].Value);
        //                        //return Convert.ToString( param[44].Value) + Convert.ToString( param[45].Value); 
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //        //return ex.Message;
        //    }
        //}



        #endregion
        //Faiz Save in DB///
        public static bool Sendcustomermail(string fromAddress, string toAddress, string Subject, string body, string cc, string bcc)
        {
            string Result = string.Empty;
            bool responce = false;
            var request = "{'fromAddress':'" + fromAddress + "'," +
               "'toAddress':'" + toAddress + "'," +
               "'Subject':'" + Subject + "'," +
               "'body':'" + body.Replace("'", "?").Replace(":", "~") + "'," +
               "'cc':'" + cc + "'," +
               "'bcc':'" + bcc + "'}";
            try

            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://Dataservice.findflightcost.com/");
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.ASCII.GetBytes("JCT:jct@tff_413")));
                    var content = new StringContent(request, Encoding.UTF8, "application/json");
                    var result = client.PostAsync("api/Sendcustomermail/", content).Result;
                    Result = result.Content.ReadAsStringAsync().Result;
                    responce = true;
                }
            }
            catch (Exception ex)
            {
                //Result = "false";
                responce = false;
            }

            return responce;
        }
        public DataSet GetStaticData(string Company_ID)
        {
            DataSet DS = null;

            using (SqlConnection SqlConn = DataConnection.GetConnection())
            {
                SqlConn.Open();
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

                        DS.Tables[1].TableName = "Credentials";
                        DS.Tables[2].TableName = "Airlines";
                        DS.Tables[3].TableName = "Airports";
                        SqlConn.Close();
                    }
                }
            }
            return DS;
        }

        public static string GenerateIDs(string prefix)
        {
            string dataTable = "";
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string apiUrl = $"http://Dataservice.galaxyflights.co.uk/api/GenerateIDs?prefix={prefix}";

                    // Make a GET request to the API
                    HttpResponseMessage response = client.GetAsync(apiUrl).Result;

                    // Check if the request was successful (status code 200)
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the response content as a string
                        string responseBody = response.Content.ReadAsStringAsync().Result;

                        // Assuming the responseBody is in JSON format and should be deserialized as a string
                        dataTable = JsonConvert.DeserializeObject<string>(responseBody);

                        return dataTable;
                    }
                    else
                    {
                        // Handle the case where the API request was not successful
                        Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    Console.WriteLine($"Exception: {ex.Message}");
                    return null;
                }
            }
        }

        //public static async Task<string> GenerateIDs(string Prefix)
        //{
        //    string dataTable = "";
        //    using (HttpClient client = new HttpClient())
        //    {
        //        try
        //        {
        //            string apiUrl = "http://Dataservice.galaxyflights.co.uk/api/GenerateIDs?prefix=" + Prefix;
        //            // Make a GET request to the API
        //            HttpResponseMessage response = await client.GetAsync(apiUrl); 
        //            //Check if the request was successful(status code 200)
        //            if (response.IsSuccessStatusCode)
        //            {
        //                // Read the response content as a string
        //                string responseBody = await response.Content.ReadAsStringAsync(); 
        //                // Now you can parse the responseBody to convert it into a DataTable
        //                // You might need to use a library like Newtonsoft.Json to deserialize JSON into DataTable 
        //                // For example (assuming responseBody is in JSON format):
        //                dataTable = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(responseBody);  
        //                return dataTable;
        //            }
        //            else
        //            {
        //                // Handle the case where the API request was not successful
        //                Console.WriteLine($"Error: {response.StatusCode} - {response.ReasonPhrase}");
        //                return null;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            // Handle exceptions
        //            Console.WriteLine($"Exception: {ex.Message}");
        //            return null;
        //        }
        //    }
        //}

        #region Old
        //public bool SaveBookingInDB(string Guid, bool brb, SearchDetails SearchDetails)
        //{
        //    try
        //    {
        //        //SearchDetails SearchDetails = SearchDetails.Current(Guid);
        //        SearchDetails.BookingID = GenerateIDs("GFS");
        //        SearchDetails.BookingStatus = "Incomplete";

        //        DataTable dtSect = GetSectors(ref SearchDetails);
        //        DataTable dtCharges = GetAmountCharges(ref SearchDetails, brb);
        //        DataTable dtPaxes = GetPassenger(ref SearchDetails);
        //        DataTable dtBRB = SaveBRB(ref SearchDetails, brb);
        //        string Rulename = "";
        //        if (SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo != null)
        //        {
        //            //RuleId = Convert.ToInt32(SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo.RuleName.Split('-').Last<string>());
        //            Rulename = SearchDetails.Itinerary.MarkupInfo.AdultMarkupInfo.RuleName;
        //        }
        //        int ctr = 0;
        //        foreach (SearchProductDetails spd in SearchDetails.SearchProd)
        //        {
        //            if (spd.ProdType == "ARF")
        //            {

        //                if (SET_FlightDetails(SearchDetails.BookingID, SearchDetails.BookingID, spd.ProdType,
        //                                            SearchDetails.ExchangeCurrency, (SearchDetails.flightFareSearchRQ.CompanyID == "") ? "FFC" : SearchDetails.flightFareSearchRQ.CompanyID, SearchDetails.BookingStatus,
        //                                            (ctr == 0 ? "true" : "false"), spd.ProdID, SearchDetails.Itinerary.Provider,
        //                                            SearchDetails.flightFareSearchRQ.AgentID, "DICT", DateTime.Now.ToString(), SearchDetails.BookingStatus, "",
        //                                            SearchDetails.Itinerary.TotalPrice.ToString(), "", SearchDetails.flightFareSearchRQ.HAP,
        //                                            spd.ProdType, "", "", SearchDetails.Itinerary.Provider, "",
        //                                            SearchDetails.flightFareSearchRQ.Segments.Count == 1 ? "OneWay" : "Return",
        //                                            SearchDetails.Itinerary.LastTicketingDate, SearchDetails.Itinerary.Sectors[0].Departure.AirportCode,
        //                                            SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode, "",
        //                                            SearchDetails.Itinerary.Sectors[0].CabinClass.Name, "", "1", SearchDetails.PhoneNo,
        //                                            SearchDetails.MobileNo, "", SearchDetails.EmailID, "", "", "", "", "", "Delivery", "", Rulename,
        //                                            dtSect, dtCharges, dtPaxes, dtBRB))
        //                {
        //                    ctr++;
        //                }


        //            }

        //        }
        //        if (ctr == SearchDetails.SearchProd.Count)
        //            return true;
        //        else
        //            return false;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        //public DataTable CreateSectorDataTable()
        //{
        //    DataTable dt = new DataTable();
        //    dt.TableName = "SectorTypes";
        //    dt.Columns.Add("BOK_MST_Booking_ID", typeof(String));
        //    dt.Columns.Add("BOK_DTL_Prod_Booking_ID", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Carier_Name", typeof(String));
        //    dt.Columns.Add("SEC_DTL_From_Destination", typeof(String));
        //    dt.Columns.Add("SEC_DTL_From_Date_Time", typeof(DateTime));
        //    dt.Columns.Add("SEC_DTL_To_Destination", typeof(String));
        //    dt.Columns.Add("SEC_DTL_To_Date_Time", typeof(DateTime));
        //    dt.Columns.Add("SEC_DTL_Flight_No", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Class", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Status", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Fare_Basis", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Not_Valid_Befor", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Not_Valid_After", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Baggage_Allownce", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Airport_Terminal_From", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Airport_Terminal_To", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Seg_ID", typeof(String));
        //    dt.Columns.Add("SEC_DTL_Seg_Remarks", typeof(String));
        //    dt.Columns.Add("SEC_DTL_TripID", typeof(String));
        //    dt.Columns.Add("SEC_DTL_ModifiedBy", typeof(String));
        //    dt.Columns.Add("SEC_DTL_ModifiedDate", typeof(DateTime));
        //    dt.Columns.Add("SEC_DTL_Cabin_Class", typeof(String));
        //    return dt;
        //}
        //public DataTable GetSectors(ref SearchDetails SearchDetails)
        //{
        //    DataTable dt = CreateSectorDataTable();
        //    string ProdID = (from SearchProductDetails s in SearchDetails.SearchProd
        //                     where s.ProdType == "ARF"
        //                     select s).ToList()[0].ProdID;
        //    int ctr = 1;
        //    DataRow dr = null;
        //    try
        //    {
        //        foreach (Itinerary_Sector Its in SearchDetails.Itinerary.Sectors)
        //        {
        //            dr = dt.NewRow();
        //            dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //            dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //            dr["SEC_DTL_Carier_Name"] = Its.AirV;
        //            dr["SEC_DTL_From_Destination"] = Its.Departure.AirportCode;
        //            DateTime Fromresult;
        //            if (string.IsNullOrEmpty(Its.Departure.DateTimeStamp))
        //            {
        //                Fromresult = new DateTime(1900, 1, 1);
        //            }
        //            else
        //            {
        //                DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(Its.Departure.DateTimeStamp);
        //                Fromresult = dateTimeOffset.DateTime;
        //            }
        //            dr["SEC_DTL_From_Date_Time"] = Fromresult;
        //            //cHANGE BY fAIZ...IF Any eRROR pLEASE cHECK HERE 
        //            //old Code dr["SEC_DTL_From_Date_Time"] = string.IsNullOrEmpty(Its.Departure.DateTimeStamp) ? Convert.ToDateTime("01-01-1900") : Convert.ToDateTime(DateTimeOffset.Parse(Its.Departure.DateTimeStamp).ToString("yyyy-MM-dd") + "T" + Its.Departure.Time + ":00.000");
        //            dr["SEC_DTL_To_Destination"] = Its.Arrival.AirportCode;
        //            DateTime ToRetrun;
        //            if (string.IsNullOrEmpty(Its.Arrival.DateTimeStamp))
        //            {
        //                ToRetrun = new DateTime(1900, 1, 1);
        //            }
        //            else
        //            {
        //                DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(Its.Arrival.DateTimeStamp);
        //                ToRetrun = dateTimeOffset.DateTime;
        //            }
        //            dr["SEC_DTL_To_Date_Time"] = ToRetrun;
        //            //Change by Faiz...Old dr["SEC_DTL_To_Date_Time"] = string.IsNullOrEmpty(Its.Arrival.DateTimeStamp) ? Convert.ToDateTime("01-01-1900") : Convert.ToDateTime(DateTimeOffset.Parse(Its.Arrival.DateTimeStamp).ToString("yyyy-MM-dd") + "T" + Its.Arrival.Time + ":00.000");
        //            //dr["SEC_DTL_To_Date_Time"] = string.IsNullOrEmpty(Its.Arrival.DateTimeStamp) ? Convert.ToDateTime("01-01-1900") : Convert.ToDateTime(Its.Arrival.DateTimeStamp);
        //            dr["SEC_DTL_Flight_No"] = Its.FltNum;
        //            dr["SEC_DTL_Class"] = Its.Class;
        //            dr["SEC_DTL_Status"] = Its.Status;
        //            dr["SEC_DTL_Fare_Basis"] = "";
        //            dr["SEC_DTL_Not_Valid_Befor"] = "";
        //            dr["SEC_DTL_Not_Valid_After"] = "";
        //            dr["SEC_DTL_Baggage_Allownce"] = Its.BaggageInfo;
        //            dr["SEC_DTL_Airport_Terminal_From"] = Its.Departure.Terminal;
        //            dr["SEC_DTL_Airport_Terminal_To"] = Its.Arrival.Terminal;
        //            dr["SEC_DTL_Seg_ID"] = (ctr++).ToString();
        //            dr["SEC_DTL_Seg_Remarks"] = "";
        //            dr["SEC_DTL_TripID"] = Its.IsReturn ? "1" : "0";
        //            dr["SEC_DTL_ModifiedBy"] = "";
        //            dr["SEC_DTL_ModifiedDate"] = DateTime.Now;
        //            dr["SEC_DTL_Cabin_Class"] = Its.CabinClass.Name;
        //            dt.Rows.Add(dr);
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return dt;
        //}
        //public DataTable CreateAmountChargesDataTable()
        //{
        //    DataTable dt = new DataTable();
        //    dt.TableName = "AmountChargesTypes";
        //    dt.Columns.Add("BOK_MST_Booking_ID", typeof(String));
        //    dt.Columns.Add("BOK_DTL_Prod_Booking_ID", typeof(String));
        //    dt.Columns.Add("AMT_CHG_MST_Charge_ID", typeof(String));
        //    dt.Columns.Add("AMT_CHG_DTL_Charges_For", typeof(String));
        //    dt.Columns.Add("AMT_CHG_DTL_Cost_Price", typeof(double));
        //    dt.Columns.Add("AMT_CHG_DTL_Sell_Price", typeof(double));
        //    dt.Columns.Add("AMT_CHG_DTL_Charges_Status", typeof(String));
        //    dt.Columns.Add("AMT_CHG_DTL_Supplier_ID", typeof(String));
        //    dt.Columns.Add("AMT_CHG_DTL_Charges_Remarks", typeof(String));
        //    dt.Columns.Add("AMT_CHG_DTL_Charges_Date", typeof(DateTime));
        //    dt.Columns.Add("AMT_CHG_DTL_ModifiedBy", typeof(String));
        //    dt.Columns.Add("AMT_CHG_DTL_ModifiedDate", typeof(DateTime));
        //    return dt;
        //}
        //public DataTable GetAmountCharges(ref SearchDetails SearchDetails, bool brb)
        //{



        //    DataTable dt = CreateAmountChargesDataTable();
        //    string ProdID = (from SearchProductDetails s in SearchDetails.SearchProd
        //                     where s.ProdType == "ARF"
        //                     select s).ToList()[0].ProdID;
        //    #region Add row For Adult
        //    DataRow dr = null;
        //    if (SearchDetails.Itinerary.AdultInfo.NoAdult > 0)
        //    {
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "FARE";
        //        dr["AMT_CHG_DTL_Charges_For"] = "ADT";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdtBFare) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "TAX";
        //        dr["AMT_CHG_DTL_Charges_For"] = "ADT";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.AdTax) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "Markup";
        //        dr["AMT_CHG_DTL_Charges_For"] = "ADT";
        //        dr["AMT_CHG_DTL_Cost_Price"] = 0;
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.MarkUp) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "Commission";
        //        dr["AMT_CHG_DTL_Charges_For"] = "ADT";
        //        dr["AMT_CHG_DTL_Cost_Price"] = 0;
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.Commission) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //    }
        //    #endregion
        //    #region Add row For Child
        //    if (SearchDetails.Itinerary.ChildInfo.NoChild > 0)
        //    {
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "FARE";
        //        dr["AMT_CHG_DTL_Charges_For"] = "CHD";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.ChdBFare) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.ChdBFare) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "TAX";
        //        dr["AMT_CHG_DTL_Charges_For"] = "CHD";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.CHTax) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate); 
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.CHTax) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate); 
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "Markup";
        //        dr["AMT_CHG_DTL_Charges_For"] = "CHD";
        //        dr["AMT_CHG_DTL_Cost_Price"] = 0;
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.MarkUp) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate); 
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "Commission";
        //        dr["AMT_CHG_DTL_Charges_For"] = "CHD";
        //        dr["AMT_CHG_DTL_Cost_Price"] = 0;
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.ChildInfo.Commission) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //    }
        //    #endregion
        //    #region Add row For Infant
        //    if (SearchDetails.Itinerary.InfantInfo.NoInfant > 0)
        //    {
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "FARE";
        //        dr["AMT_CHG_DTL_Charges_For"] = "INF";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InfBFare) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InfBFare) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "TAX";
        //        dr["AMT_CHG_DTL_Charges_For"] = "INF";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InTax) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.InTax) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "Markup";
        //        dr["AMT_CHG_DTL_Charges_For"] = "INF";
        //        dr["AMT_CHG_DTL_Cost_Price"] = 0;
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.MarkUp) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "Commission";
        //        dr["AMT_CHG_DTL_Charges_For"] = "INF";
        //        dr["AMT_CHG_DTL_Cost_Price"] = 0;
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.InfantInfo.Commission) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //    }
        //    #endregion
        //    #region Add row For Safi
        //    if (SearchDetails.Itinerary.Safi > 0)
        //    {
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "SAFI";
        //        dr["AMT_CHG_DTL_Charges_For"] = "ALL";
        //        dr["AMT_CHG_DTL_Cost_Price"] = Convert.ToDouble(SearchDetails.Itinerary.Safi) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Sell_Price"] = Convert.ToDouble(SearchDetails.Itinerary.Safi) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate);
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //    }
        //    #endregion
        //    #region Add row For BRB
        //    FlightsBL flightsBL = new FlightsBL();
        //    if (brb == true)
        //    {
        //        dr = dt.NewRow();
        //        dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //        dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
        //        dr["AMT_CHG_MST_Charge_ID"] = "BRB";
        //        dr["AMT_CHG_DTL_Charges_For"] = "BRB";
        //        dr["AMT_CHG_DTL_Cost_Price"] = (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.NoAdult) *Convert.ToDouble(SearchDetails.ExchangeCurrencyRate)) * 5;
        //        dr["AMT_CHG_DTL_Sell_Price"] = (Convert.ToDouble(SearchDetails.Itinerary.AdultInfo.NoAdult) * Convert.ToDouble(SearchDetails.ExchangeCurrencyRate)) * 5;
        //        dr["AMT_CHG_DTL_Charges_Status"] = "OK";
        //        dr["AMT_CHG_DTL_Supplier_ID"] = "";
        //        dr["AMT_CHG_DTL_Charges_Remarks"] = "";
        //        dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
        //        dr["AMT_CHG_DTL_ModifiedBy"] = "";
        //        dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
        //        dt.Rows.Add(dr);
        //    }
        //    #endregion
        //    return dt;
        //}
        //public DataTable GetPassenger(ref SearchDetails SearchDetails)
        //{
        //    DataTable dt = CreatePaxDataTable();
        //    DataRow dr = null;
        //    foreach (SearchProductDetails spd in SearchDetails.SearchProd)
        //    {
        //        int ctr = 1;
        //        foreach (Passenger Pax in SearchDetails.Passenger)
        //        {
        //            dr = dt.NewRow();
        //            dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
        //            dr["BOK_DTL_Prod_Booking_ID"] = spd.ProdID;
        //            dr["PAX_DTL_Pax_ID"] = (ctr++).ToString();
        //            dr["PAX_DTL_Title"] = Pax.Title;
        //            dr["PAX_DTL_Pax_First_Name"] = Pax.FirstName;
        //            dr["PAX_DTL_Pax_Middle_Name"] = "";
        //            dr["PAX_DTL_Pax_Last_Name"] = Pax.LastName;
        //            dr["PAX_DTL_Frequent_Flyer_No"] = "";
        //            dr["PAX_DTL_Passport_No"] = "";
        //            dr["PAX_DTL_Nationality"] = "";
        //            dr["PAX_DTL_Expiry_Date"] = Convert.ToDateTime("01-01-1900");
        //            dr["PAX_DTL_Place_of_Issue"] = "";
        //            dr["PAX_DTL_Place_of_Birth"] = "";
        //            dr["PAX_DTL_Pax_DOB"] = Pax.DOB;
        //            dr["PAX_DTL_Pax_Type"] = Pax.PaxType;
        //            dr["PAX_DTL_Pax_Sex"] = Pax.Gender;
        //            dr["PAX_DTL_ModifiedBy"] = "";
        //            dr["PAX_DTL_ModifiedDate"] = DateTime.Now;
        //            dt.Rows.Add(dr);
        //        }
        //    }
        //    return dt;
        //}
        //public DataTable CreatePaxDataTable()
        //{
        //    DataTable dt = new DataTable();
        //    dt.TableName = "PassengersTypes";
        //    dt.Columns.Add("BOK_MST_Booking_ID", typeof(String));
        //    dt.Columns.Add("BOK_DTL_Prod_Booking_ID", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Pax_ID", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Title", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Pax_First_Name", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Pax_Middle_Name", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Pax_Last_Name", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Frequent_Flyer_No", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Passport_No", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Nationality", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Expiry_Date", typeof(DateTime));
        //    dt.Columns.Add("PAX_DTL_Place_of_Issue", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Place_of_Birth", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Pax_DOB", typeof(DateTime));
        //    dt.Columns.Add("PAX_DTL_Pax_Type", typeof(String));
        //    dt.Columns.Add("PAX_DTL_Pax_Sex", typeof(String));
        //    dt.Columns.Add("PAX_DTL_ModifiedBy", typeof(String));
        //    dt.Columns.Add("PAX_DTL_ModifiedDate", typeof(DateTime));
        //    return dt;
        //}

        #endregion Old

        public bool SaveBookingInDB(string Guid, bool brb, SearchDetails SearchDetails)
        {
            try
            {
                //SearchDetails SearchDetails = SearchDetails.Current(Guid);
                SearchDetails.BookingID = GenerateIDs("GFS");
                SearchDetails.BookingStatus = "Incomplete";

                DataTable dtSect = GetSectors(ref SearchDetails);
                DataTable dtCharges = GetAmountCharges(ref SearchDetails, brb);
                DataTable dtPaxes = GetPassenger(ref SearchDetails);
                DataTable dtBRB = SaveBRB(ref SearchDetails, brb);

                int ctr = 0;
                foreach (SearchProductDetails spd in SearchDetails.SearchProd)
                {
                    if (spd.ProdType == "ARF")
                    {
                        var data = CreateDocket(
                           SearchDetails.Itinerary.Currency,
                           SearchDetails.flightFareSearchRQ.HAP ?? "GFS",
                           SearchDetails.flightFareSearchRQ.CompanyID ?? "GFS",
                           SearchDetails.BookingStatus,
                           spd.ProdID,
                           SearchDetails.Itinerary.Provider,
                           "SearchDetails.BookingRemarks",
                           spd.ProdType,
                           SearchDetails.flightFareSearchRQ.Segments.Count == 1 ? "OneWay" : "Return",
                           SearchDetails.Itinerary.LastTicketingDate,
                           SearchDetails.Itinerary.Sectors[0].Departure.AirportCode,
                           SearchDetails.flightFareSearchRQ.Segments[0].Destination.AirportCode,
                           SearchDetails.Itinerary.Sectors[0].CabinClass.Name,
                           SearchDetails.PhoneNo,
                           SearchDetails.MobileNo,
                           SearchDetails.EmailID,
                           SearchDetails.Country,
                           SearchDetails.City,
                           SearchDetails.Address1,
                           SearchDetails.BookingID,
                           dtSect,
                           dtCharges,
                           dtPaxes,
                           dtBRB,
                           SearchDetails,
                           SearchDetails.Itinerary.ValCarrier
                       );
                        if (data == true)
                        {
                            ctr++;
                        }
                    }

                }
                if (ctr == SearchDetails.SearchProd.Count)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        public bool SaveUpgradeFare(string FareType, string Fare,int DocketID)
        {
            try
            {
                using (SqlConnection connection = DataConnection.GetNewCrmConnection())
                using (SqlCommand cmd = new SqlCommand("USP_SaveUpgradeFare", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FareType", FareType);
                    cmd.Parameters.AddWithValue("@Fare", Fare);
                    cmd.Parameters.AddWithValue("@DocketID", DocketID);
                    connection.Open();

                    // ✅ Get results from stored procedure
                    DataTable dtResult = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dtResult);
                    }
                }
                    return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }
        public bool CreateDocket(
    string Currency,
    string CampaignId,
    string CompanyId,
    string BookingStatus,
    string ProdID,
    string Provider,
    string BookingRemarks,
    string ProductType,
    string JourneyType,
    string LastTicketingDate,
    string Origin,
    string Destination,
    string CabinClass,
    string PhoneNo,
    string MobileNo,
    string EmailAddress,
    string Country,
    string City,
    string Address,
    string bookingID,
    DataTable AirSectors,
    DataTable AmountCharges,
    DataTable Passengers,
    DataTable BRB, SearchDetails SearchDetails, string ValCarrier)
        {
            try
            {
                bool Triptype = AirSectors.AsEnumerable()
                    .Any(row => row.Field<string>("Trip") == "IB");


                using (SqlConnection connection = DataConnection.GetNewCrmConnection())
                using (SqlCommand cmd = new SqlCommand("USP_BulkInsertDocketDetails_Updated", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserId", 68);
                    cmd.Parameters.AddWithValue("@PNR", ProdID ?? "XX");
                    cmd.Parameters.AddWithValue("@Origin", Origin ?? "");
                    cmd.Parameters.AddWithValue("@StatusId", 1);
                    cmd.Parameters.AddWithValue("@Destination", Destination ?? "");
                    cmd.Parameters.AddWithValue("@CompanyId", CompanyId ?? "CFA");
                    cmd.Parameters.AddWithValue("@CampaignId", CampaignId ?? "CFA");
                    cmd.Parameters.AddWithValue("@CabinClass", CabinClass ?? "");
                    cmd.Parameters.AddWithValue("@Triptype", Triptype);
                    cmd.Parameters.AddWithValue("@Currency", Currency ?? "");
                    cmd.Parameters.AddWithValue("@TypeId", 1);
                    cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrEmpty(MobileNo) ? DBNull.Value : (object)MobileNo);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(PhoneNo) ? DBNull.Value : (object)PhoneNo);
                    cmd.Parameters.AddWithValue("@Email", EmailAddress ?? "");

                    // ✅ FIXED: Correct parameter mapping
                    cmd.Parameters.AddWithValue("@City", City ?? ""); // City should get City value
                    cmd.Parameters.AddWithValue("@Country", Country); // You need to convert country name to ID
                    cmd.Parameters.AddWithValue("@Address", Address ?? "");
                    cmd.Parameters.AddWithValue("@CurrentDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Remark", BookingRemarks ?? "");
                    cmd.Parameters.AddWithValue("@MSTDocketID", bookingID ?? GenerateIDs("CFA"));
                    cmd.Parameters.AddWithValue("@ValCarrier", ValCarrier);

                    SqlParameter pSectors = cmd.Parameters.AddWithValue("@ParamAirSectors", AirSectors);
                    pSectors.SqlDbType = SqlDbType.Structured;
                    pSectors.TypeName = "SectorTypesDEC";

                    SqlParameter pCharges = cmd.Parameters.AddWithValue("@ParamAmountCharges", AmountCharges);
                    pCharges.SqlDbType = SqlDbType.Structured;
                    pCharges.TypeName = "AmountChargesTypes";

                    SqlParameter pPassengers = cmd.Parameters.AddWithValue("@ParamPassengers", Passengers);
                    pPassengers.SqlDbType = SqlDbType.Structured;
                    pPassengers.TypeName = "PassengersTypes";

                    connection.Open();

                    // ✅ Get results from stored procedure
                    DataTable dtResult = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dtResult);
                    }

                    int docketId = 0;
                    string docketCode = string.Empty;
                    string empty = string.Empty;
                    if (dtResult.Rows.Count > 0)
                    {
                        var row = dtResult.Rows[0];
                        docketId = row["DocketId"] != DBNull.Value ? Convert.ToInt32(row["DocketId"]) : 0;
                        docketCode = row["DocketCode"] != DBNull.Value ? row["DocketCode"].ToString() : string.Empty;
                    }

                    // ✅ Only store in session if we got valid results
                    if (docketId > 0)
                    {
                        // Clear existing session
                        SearchDetails.DocketID = docketId;
                        return true;

                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the actual error for debugging
                System.Diagnostics.Debug.WriteLine($"CreateDocket Error: {ex.Message}");
                return false;
            }
        }
        public DataTable CreateSectorDataTable()
        {
            DataTable dt = new DataTable();
            dt.TableName = "SectorTypes";
            dt.Columns.Add("BOK_MST_Booking_ID", typeof(String));
            dt.Columns.Add("BOK_DTL_Prod_Booking_ID", typeof(String));
            dt.Columns.Add("SEC_DTL_Carier_Name", typeof(String));
            dt.Columns.Add("SEC_DTL_From_Destination", typeof(String));
            dt.Columns.Add("SEC_DTL_From_Date_Time", typeof(DateTime));
            dt.Columns.Add("SEC_DTL_To_Destination", typeof(String));
            dt.Columns.Add("SEC_DTL_To_Date_Time", typeof(DateTime));
            dt.Columns.Add("SEC_DTL_Flight_No", typeof(String));
            dt.Columns.Add("SEC_DTL_Class", typeof(String));
            dt.Columns.Add("SEC_DTL_Status", typeof(String));
            dt.Columns.Add("SEC_DTL_Fare_Basis", typeof(String));
            dt.Columns.Add("SEC_DTL_Not_Valid_Befor", typeof(String));
            dt.Columns.Add("SEC_DTL_Not_Valid_After", typeof(String));
            dt.Columns.Add("SEC_DTL_Baggage_Allownce", typeof(String));
            dt.Columns.Add("SEC_DTL_Airport_Terminal_From", typeof(String));
            dt.Columns.Add("SEC_DTL_Airport_Terminal_To", typeof(String));
            dt.Columns.Add("SEC_DTL_Seg_ID", typeof(String));
            dt.Columns.Add("SEC_DTL_Seg_Remarks", typeof(String));
            dt.Columns.Add("SEC_DTL_TripID", typeof(String));
            dt.Columns.Add("SEC_DTL_ModifiedBy", typeof(String));
            dt.Columns.Add("SEC_DTL_ModifiedDate", typeof(DateTime));
            dt.Columns.Add("SEC_DTL_Cabin_Class", typeof(String));
            return dt;
        }
        public DataTable CreateSectoreDT()
        {
            DataTable dt = new DataTable();
            dt.TableName = "SectorTypesDEC";
            dt.Columns.Add("Trip", typeof(string));
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("To", typeof(string));
            dt.Columns.Add("Airline", typeof(string));
            dt.Columns.Add("FlightNo", typeof(string));
            dt.Columns.Add("Class", typeof(string));
            dt.Columns.Add("FromDate", typeof(DateTime));
            dt.Columns.Add("FromTime", typeof(string));
            dt.Columns.Add("ToDate", typeof(DateTime));
            dt.Columns.Add("ToTime", typeof(string));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("CabinClass", typeof(string));
            dt.Columns.Add("Baggage", typeof(string));
            dt.Columns.Add("DocketId", typeof(int));
            return dt;
        }
        public DataTable GetSectors(ref SearchDetails SearchDetails)
        {
            //DataTable dt = CreateSectorDataTable();
            DataTable dt1 = CreateSectoreDT();
            string ProdID = (from SearchProductDetails s in SearchDetails.SearchProd
                             where s.ProdType == "ARF"
                             select s).ToList()[0].ProdID;
            int ctr = 1;
            DataRow dr = null;
            try
            {
                foreach (Itinerary_Sector Its in SearchDetails.Itinerary.Sectors)
                {
                    string returnType;
                    if (Its.IsReturn == true)
                    {
                        returnType = "IB";
                    }
                    else
                    {
                        returnType = "OB";
                    }
                    dr = dt1.NewRow();
                    dr["Trip"] = returnType;
                    dr["From"] = Its.Departure.AirportCode;
                    dr["To"] = Its.Arrival.AirportCode;
                    dr["Airline"] = Its.AirV;
                    dr["FlightNo"] = Its.FltNum;
                    dr["Class"] = Its.Class;
                    DateTime FromDate;
                    string FromTime;
                    if (string.IsNullOrEmpty(Its.Departure.DateTimeStamp))
                    {
                        FromDate = new DateTime(1900, 1, 1);
                        FromTime = "00:00";
                    }
                    else
                    {
                        DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(Its.Departure.DateTimeStamp);
                        FromDate = dateTimeOffset.DateTime;
                        FromTime = dateTimeOffset.ToString("HH:mm");
                    }

                    dr["FromDate"] = FromDate;
                    dr["FromTime"] = FromTime;
                    DateTime ToDate;
                    string ToTime;
                    if (string.IsNullOrEmpty(Its.Arrival.DateTimeStamp))
                    {
                        ToDate = new DateTime(1900, 1, 1);
                        ToTime = "00:00";
                    }
                    else
                    {
                        DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(Its.Arrival.DateTimeStamp);
                        ToDate = dateTimeOffset.DateTime;
                        ToTime = dateTimeOffset.ToString("HH:mm");
                    }
                    dr["ToDate"] = ToDate;
                    dr["ToTime"] = ToTime;
                    dr["Status"] = "Pending";
                    dr["CabinClass"] = Its.CabinClass.Name;
                    dr["Baggage"] = Its.BaggageInfo;

                    dt1.Rows.Add(dr);

                    //dr = dt.NewRow();
                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["SEC_DTL_Carier_Name"] = Its.AirV;
                    //dr["SEC_DTL_From_Destination"] = Its.Departure.AirportCode;

                    //DateTime Fromresult;
                    //if (string.IsNullOrEmpty(Its.Departure.DateTimeStamp))
                    //{
                    //    Fromresult = new DateTime(1900, 1, 1);
                    //}
                    //else
                    //{
                    //    DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(Its.Departure.DateTimeStamp);
                    //    Fromresult = dateTimeOffset.DateTime;
                    //}
                    //dr["SEC_DTL_From_Date_Time"] = Fromresult;
                    ////cHANGE BY fAIZ...IF Any eRROR pLEASE cHECK HERE 
                    ////old Code dr["SEC_DTL_From_Date_Time"] = string.IsNullOrEmpty(Its.Departure.DateTimeStamp) ? Convert.ToDateTime("01-01-1900") : Convert.ToDateTime(DateTimeOffset.Parse(Its.Departure.DateTimeStamp).ToString("yyyy-MM-dd") + "T" + Its.Departure.Time + ":00.000");
                    //dr["SEC_DTL_To_Destination"] = Its.Arrival.AirportCode;
                    //DateTime ToRetrun;
                    //if (string.IsNullOrEmpty(Its.Arrival.DateTimeStamp))
                    //{
                    //    ToRetrun = new DateTime(1900, 1, 1);
                    //}
                    //else
                    //{
                    //    DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(Its.Arrival.DateTimeStamp);
                    //    ToRetrun = dateTimeOffset.DateTime;
                    //}
                    //dr["SEC_DTL_To_Date_Time"] = ToRetrun;
                    ////Change by Faiz...Old dr["SEC_DTL_To_Date_Time"] = string.IsNullOrEmpty(Its.Arrival.DateTimeStamp) ? Convert.ToDateTime("01-01-1900") : Convert.ToDateTime(DateTimeOffset.Parse(Its.Arrival.DateTimeStamp).ToString("yyyy-MM-dd") + "T" + Its.Arrival.Time + ":00.000");
                    ////dr["SEC_DTL_To_Date_Time"] = string.IsNullOrEmpty(Its.Arrival.DateTimeStamp) ? Convert.ToDateTime("01-01-1900") : Convert.ToDateTime(Its.Arrival.DateTimeStamp);
                    //dr["SEC_DTL_Flight_No"] = Its.FltNum;
                    //dr["SEC_DTL_Class"] = Its.Class;
                    //dr["SEC_DTL_Status"] = Its.Status;
                    //dr["SEC_DTL_Fare_Basis"] = "";
                    //dr["SEC_DTL_Not_Valid_Befor"] = "";
                    //dr["SEC_DTL_Not_Valid_After"] = "";
                    //dr["SEC_DTL_Baggage_Allownce"] = Its.BaggageInfo;
                    //dr["SEC_DTL_Airport_Terminal_From"] = Its.Departure.Terminal;
                    //dr["SEC_DTL_Airport_Terminal_To"] = Its.Arrival.Terminal;
                    //dr["SEC_DTL_Seg_ID"] = (ctr++).ToString();
                    //dr["SEC_DTL_Seg_Remarks"] = "";
                    //dr["SEC_DTL_TripID"] = Its.IsReturn ? "1" : "0";
                    //dr["SEC_DTL_ModifiedBy"] = "";
                    //dr["SEC_DTL_ModifiedDate"] = DateTime.Now;
                    //dr["SEC_DTL_Cabin_Class"] = Its.CabinClass.Name;
                    //dt.Rows.Add(dr);
                }
            }
            catch (Exception ex)
            {

            }
            return dt1;
        }
        public DataTable CreateAmountDT()
        {

            DataTable dtCharges = new DataTable();
            dtCharges.TableName = "AmountChargesTypes";

            dtCharges.Columns.Add("ChargeType", typeof(string));
            dtCharges.Columns.Add("ChargeFor", typeof(string));
            dtCharges.Columns.Add("SellPrice", typeof(decimal));
            dtCharges.Columns.Add("CostPrice", typeof(decimal));
            dtCharges.Columns.Add("DocketId", typeof(int));

            return dtCharges;
        }
        public DataTable CreateAmountChargesDataTable()
        {
            DataTable dt = new DataTable();
            dt.TableName = "AmountChargesTypes";
            dt.Columns.Add("BOK_MST_Booking_ID", typeof(String));
            dt.Columns.Add("BOK_DTL_Prod_Booking_ID", typeof(String));
            dt.Columns.Add("AMT_CHG_MST_Charge_ID", typeof(String));
            dt.Columns.Add("AMT_CHG_DTL_Charges_For", typeof(String));
            dt.Columns.Add("AMT_CHG_DTL_Cost_Price", typeof(double));
            dt.Columns.Add("AMT_CHG_DTL_Sell_Price", typeof(double));
            dt.Columns.Add("AMT_CHG_DTL_Charges_Status", typeof(String));
            dt.Columns.Add("AMT_CHG_DTL_Supplier_ID", typeof(String));
            dt.Columns.Add("AMT_CHG_DTL_Charges_Remarks", typeof(String));
            dt.Columns.Add("AMT_CHG_DTL_Charges_Date", typeof(DateTime));
            dt.Columns.Add("AMT_CHG_DTL_ModifiedBy", typeof(String));
            dt.Columns.Add("AMT_CHG_DTL_ModifiedDate", typeof(DateTime));
            return dt;
        }
        public DataTable GetAmountCharges(ref SearchDetails SearchDetails, bool brb)
        {
            //DataTable dt = CreateAmountChargesDataTable();
            DataTable dt = CreateAmountDT();

            string ProdID = (from SearchProductDetails s in SearchDetails.SearchProd
                             where s.ProdType == "ARF"
                             select s).ToList()[0].ProdID;
            #region Add row For Adult
            DataRow dr = null;
            if (SearchDetails.Itinerary.AdultInfo.NoAdult > 0)
            {
                for (int i = 0; i < SearchDetails.Itinerary.AdultInfo.NoAdult; i++)
                {
                    dr = dt.NewRow();
                    dr["ChargeType"] = "FARE";
                    dr["ChargeFor"] = "ADT";
                    dr["SellPrice"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
                    dr["CostPrice"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
                    dr["DocketId"] = DBNull.Value;
                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "FARE";
                    //dr["AMT_CHG_DTL_Charges_For"] = "ADT";
                    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                    dr = dt.NewRow();

                    dr["ChargeType"] = "TAX";
                    dr["ChargeFor"] = "ADT";
                    dr["SellPrice"] = SearchDetails.Itinerary.AdultInfo.AdTax;
                    dr["CostPrice"] = SearchDetails.Itinerary.AdultInfo.AdTax;
                    dr["DocketId"] = DBNull.Value;
                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "TAX";
                    //dr["AMT_CHG_DTL_Charges_For"] = "ADT";
                    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.AdultInfo.AdTax;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.AdultInfo.AdTax;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                    dr = dt.NewRow();
                    dr["ChargeType"] = "Markup";
                    dr["ChargeFor"] = "ADT";
                    dr["SellPrice"] = SearchDetails.Itinerary.AdultInfo.MarkUp;
                    dr["CostPrice"] = 0;
                    dr["DocketId"] = DBNull.Value;
                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "Markup";
                    //dr["AMT_CHG_DTL_Charges_For"] = "ADT";
                    //dr["AMT_CHG_DTL_Cost_Price"] = 0;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.AdultInfo.MarkUp;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                    dr = dt.NewRow();
                    dr["ChargeType"] = "Commission";
                    dr["ChargeFor"] = "ADT";
                    dr["SellPrice"] = SearchDetails.Itinerary.AdultInfo.Commission;
                    dr["CostPrice"] = 0;
                    dr["DocketId"] = DBNull.Value;

                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "Commission";
                    //dr["AMT_CHG_DTL_Charges_For"] = "ADT";
                    //dr["AMT_CHG_DTL_Cost_Price"] = 0;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.AdultInfo.Commission;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                }
            }
            #endregion
            #region Add row For Child
            if (SearchDetails.Itinerary.ChildInfo.NoChild > 0)
            {
                for (int i = 0; i < SearchDetails.Itinerary.ChildInfo.NoChild; i++)
                {
                    dr = dt.NewRow();

                    dr["ChargeType"] = "FARE";
                    dr["ChargeFor"] = "CHD";
                    dr["SellPrice"] = SearchDetails.Itinerary.ChildInfo.ChdBFare;
                    dr["CostPrice"] = SearchDetails.Itinerary.ChildInfo.ChdBFare;
                    dr["DocketId"] = DBNull.Value;
                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "FARE";
                    //dr["AMT_CHG_DTL_Charges_For"] = "CHD";
                    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.ChildInfo.ChdBFare;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.ChildInfo.ChdBFare;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                    dr = dt.NewRow();

                    dr["ChargeType"] = "TAX";
                    dr["ChargeFor"] = "CHD";
                    dr["SellPrice"] = SearchDetails.Itinerary.ChildInfo.CHTax;
                    dr["CostPrice"] = SearchDetails.Itinerary.ChildInfo.CHTax;
                    dr["DocketId"] = DBNull.Value;

                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "TAX";
                    //dr["AMT_CHG_DTL_Charges_For"] = "CHD";
                    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.ChildInfo.CHTax;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.ChildInfo.CHTax;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                    dr = dt.NewRow();

                    dr["ChargeType"] = "Markup";
                    dr["ChargeFor"] = "CHD";
                    dr["SellPrice"] = SearchDetails.Itinerary.ChildInfo.MarkUp;
                    dr["CostPrice"] = 0;
                    dr["DocketId"] = DBNull.Value;

                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "Markup";
                    //dr["AMT_CHG_DTL_Charges_For"] = "CHD";
                    //dr["AMT_CHG_DTL_Cost_Price"] = 0;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.ChildInfo.MarkUp;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;

                    dt.Rows.Add(dr);
                    dr = dt.NewRow();
                    dr["ChargeType"] = "Commission";
                    dr["ChargeFor"] = "CHD";
                    dr["SellPrice"] = SearchDetails.Itinerary.ChildInfo.Commission;
                    dr["CostPrice"] = 0;
                    dr["DocketId"] = DBNull.Value;

                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "Commission";
                    //dr["AMT_CHG_DTL_Charges_For"] = "CHD";
                    //dr["AMT_CHG_DTL_Cost_Price"] = 0;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.ChildInfo.Commission;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
                    dt.Rows.Add(dr);
                }
            }
            #endregion
            #region Add row For Infant
            if (SearchDetails.Itinerary.InfantInfo.NoInfant > 0)
            {
                for (int i = 0; i < SearchDetails.Itinerary.InfantInfo.NoInfant; i++)
                {
                    dr = dt.NewRow();

                    dr["ChargeType"] = "FARE";
                    dr["ChargeFor"] = "INF";
                    dr["SellPrice"] = SearchDetails.Itinerary.InfantInfo.InfBFare;
                    dr["CostPrice"] = SearchDetails.Itinerary.InfantInfo.InfBFare;
                    dr["DocketId"] = DBNull.Value;


                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "FARE";
                    //dr["AMT_CHG_DTL_Charges_For"] = "INF";
                    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.InfantInfo.InfBFare;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.InfantInfo.InfBFare;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;


                    dt.Rows.Add(dr);
                    dr = dt.NewRow();


                    dr["ChargeType"] = "TAX";
                    dr["ChargeFor"] = "INF";
                    dr["SellPrice"] = SearchDetails.Itinerary.InfantInfo.InTax;
                    dr["CostPrice"] = SearchDetails.Itinerary.InfantInfo.InTax;
                    dr["DocketId"] = DBNull.Value;

                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "TAX";
                    //dr["AMT_CHG_DTL_Charges_For"] = "INF";
                    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.InfantInfo.InTax;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.InfantInfo.InTax;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;


                    dt.Rows.Add(dr);
                    dr = dt.NewRow();

                    dr["ChargeType"] = "Markup";
                    dr["ChargeFor"] = "INF";
                    dr["SellPrice"] = SearchDetails.Itinerary.InfantInfo.MarkUp;
                    dr["CostPrice"] = 0;
                    dr["DocketId"] = DBNull.Value;

                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "Markup";
                    //dr["AMT_CHG_DTL_Charges_For"] = "INF";
                    //dr["AMT_CHG_DTL_Cost_Price"] = 0;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.InfantInfo.MarkUp;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;

                    dt.Rows.Add(dr);
                    dr = dt.NewRow();

                    dr["ChargeType"] = "Commission";
                    dr["ChargeFor"] = "INF";
                    dr["SellPrice"] = SearchDetails.Itinerary.InfantInfo.Commission;
                    dr["CostPrice"] = 0;
                    dr["DocketId"] = DBNull.Value;



                    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
                    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
                    //dr["AMT_CHG_MST_Charge_ID"] = "Commission";
                    //dr["AMT_CHG_DTL_Charges_For"] = "INF";
                    //dr["AMT_CHG_DTL_Cost_Price"] = 0;
                    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.InfantInfo.Commission;
                    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
                    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
                    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
                    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
                    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
                    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;


                    dt.Rows.Add(dr);
                }
            }
            #endregion
            //#region Add row For Safi
            //if (SearchDetails.Itinerary.Safi > 0)
            //{
            //    dr = dt.NewRow();

            //    dr["ChargeType"] = "SAFI";
            //    dr["ChargeFor"] = "ALL";
            //    dr["SellPrice"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
            //    dr["CostPrice"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
            //    dr["DocketId"] = DBNull.Value;



            //    //dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
            //    //dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
            //    //dr["AMT_CHG_MST_Charge_ID"] = "SAFI";
            //    //dr["AMT_CHG_DTL_Charges_For"] = "ALL";
            //    //dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.Safi;
            //    //dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.Safi;
            //    //dr["AMT_CHG_DTL_Charges_Status"] = "OK";
            //    //dr["AMT_CHG_DTL_Supplier_ID"] = "";
            //    //dr["AMT_CHG_DTL_Charges_Remarks"] = "";
            //    //dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
            //    //dr["AMT_CHG_DTL_ModifiedBy"] = "";
            //    //dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;


            //    dt.Rows.Add(dr);
            //}
            //#endregion
            //#region Add row For BRB
            //FlightsBL flightsBL = new FlightsBL();
            //if (brb == true)
            //{
            //    dr = dt.NewRow();

            //    dr["ChargeType"] = "FARE";
            //    dr["ChargeFor"] = "BRB";
            //    dr["SellPrice"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
            //    dr["CostPrice"] = SearchDetails.Itinerary.AdultInfo.AdtBFare;
            //    dr["DocketId"] = DBNull.Value;



            //    dr["BOK_MST_Booking_ID"] = SearchDetails.BookingID;
            //    dr["BOK_DTL_Prod_Booking_ID"] = ProdID;
            //    dr["AMT_CHG_MST_Charge_ID"] = "BRB";
            //    dr["AMT_CHG_DTL_Charges_For"] = "BRB";
            //    dr["AMT_CHG_DTL_Cost_Price"] = SearchDetails.Itinerary.AdultInfo.NoAdult * 5;
            //    dr["AMT_CHG_DTL_Sell_Price"] = SearchDetails.Itinerary.AdultInfo.NoAdult * 5;
            //    dr["AMT_CHG_DTL_Charges_Status"] = "OK";
            //    dr["AMT_CHG_DTL_Supplier_ID"] = "";
            //    dr["AMT_CHG_DTL_Charges_Remarks"] = "";
            //    dr["AMT_CHG_DTL_Charges_Date"] = DateTime.Now;
            //    dr["AMT_CHG_DTL_ModifiedBy"] = "";
            //    dr["AMT_CHG_DTL_ModifiedDate"] = DateTime.Now;
            //    dt.Rows.Add(dr);
            //}
            //#endregion
            return dt;
        }
        public DataTable GetPassenger(ref SearchDetails SearchDetails)
        {
            DataTable dt = CreatePaxDataTable();
            DataRow dr = null;
            foreach (SearchProductDetails spd in SearchDetails.SearchProd)
            {
                int ctr = 1;
                foreach (Passenger Pax in SearchDetails.Passenger)
                {
                    dr = dt.NewRow();
                    dr["Type"] = Pax.PaxType;
                    dr["Title"] = Pax.Title;
                    dr["FirstName"] = Pax.FirstName;
                    dr["MiddleName"] = Pax.MiddleName;
                    dr["LastName"] = Pax.LastName;
                    dr["Gender"] = Pax.Gender;
                    dr["DOB"] = Pax.DOB.ToString("yyyy-MM-dd");
                    dr["DocketId"] = DBNull.Value;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        public DataTable CreatePaxDataTable()
        {
            DataTable dt = new DataTable();
            dt.TableName = "PassengersTypes";

            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("FirstName", typeof(string));
            dt.Columns.Add("MiddleName", typeof(string));
            dt.Columns.Add("LastName", typeof(string));
            dt.Columns.Add("DOB", typeof(string));
            dt.Columns.Add("Gender", typeof(string));
            dt.Columns.Add("DocketId", typeof(int));
            return dt;
        }
        public DataTable SaveBRB(ref SearchDetails SearchDetails, bool brb)
        {
            DataTable dt = CreateBRBTable();
            DataRow dr = dt.NewRow();

            dr["BOK_BRB_Booking_ID"] = SearchDetails.BookingID;
            dr["BOK_BRB_Unique_ID"] = Guid.NewGuid();
            dr["BOK_BRB_Amount"] = SearchDetails.Itinerary.AdultInfo.NoAdult * 5;
            if (brb == true)
            {
                dr["BOK_BRB_IsChoosen"] = "true";
            }
            else
            {
                dr["BOK_BRB_IsChoosen"] = "false";
            }
            dr["BOK_BRB_CreationDate"] = DateTime.Now;
            dt.Rows.Add(dr);
            return dt;
        }
        public DataTable CreateBRBTable()
        {
            DataTable dt = new DataTable
            {
                TableName = "BRBTypes"
            };
            dt.Columns.Add("BOK_BRB_Booking_ID", typeof(string));
            dt.Columns.Add("BOK_BRB_Unique_ID", typeof(string));
            dt.Columns.Add("BOK_BRB_Amount", typeof(string));
            dt.Columns.Add("BOK_BRB_IsChoosen", typeof(string));
            dt.Columns.Add("BOK_BRB_CreationDate", typeof(DateTime));
            return dt;
        }
        //Get RuleID 
        public DataTable GetRuleID(int Ruleid)
        {
            DataSet dt;
            SqlParameter[] param = new SqlParameter[2];
            using (SqlConnection conection = DataConnection.GetConnectionUS())
            {

                param[0] = new SqlParameter("@RuleID", SqlDbType.VarChar, 50);
                param[0].Value = Ruleid;

                param[1] = new SqlParameter("@Counter", SqlDbType.VarChar, 50);
                param[1].Value = "Select";


                dt = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "GET_SET_TravelRulesUSForSite", param);
                return dt.Tables[0];
            }
        }
        public DataTable BookingDeatil(string Bkid)
        {
            DataSet dt;
            SqlParameter[] param = new SqlParameter[1];
            using (SqlConnection conection = DataConnection.GetConnection())
            {

                param[0] = new SqlParameter("@BookingID", SqlDbType.VarChar, 50);
                param[0].Value = Bkid;

                //param[1] = new SqlParameter("@Counter", SqlDbType.VarChar, 50);
                //param[1].Value = "Select";


                dt = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "sp_FlightsDetail", param);
                return dt.Tables[0];
            }
        }

        public bool SET_FlightDetails(string BM_BookingID, string BM_InvoiceNo, string BM_BookingType, string BM_CurrencyType, string BM_BookingByCompany,
         string BM_BookingStatus, string BM_IsInsertBM, string BD_ProdID, string BD_Provider, string BD_BookingBy, string BD_BookingByType, string BD_BookingDateTime,
         string BD_BookingStatus, string BD_BookingRemarks, string BD_TotalAmount, string BD_PNRConfirmation, string BD_SourceMedia, string BD_ProductType,
         string BD_isLocked, string BD_ModifiedBy, string BD_Supplier, string BD_MailIssued, string SM_JourneyType, string SM_LastTktDate, string SM_Origin,
         string SM_Destination, string SM_ValidatingCarrier, string SM_CabinClass, string SM_ModifiedBy, string CD_PaxID, string CD_PhoneNo, string CD_MobileNo,
         string CD_FAX, string CD_EmailAddress, string CD_Country, string CD_State, string CD_City, string CD_Address, string CD_PostCode, string CD_AddressType,
         string CD_ModifiedBy, string Ruelname, System.Data.DataTable AirSectors, System.Data.DataTable AmountCharges, System.Data.DataTable Passengers, System.Data.DataTable BRB)
        {
            SqlParameter[] param = new SqlParameter[48];
            try
            {
                using (SqlConnection conection = DataConnection.GetConnection())
                {
                    if (!string.IsNullOrEmpty(BM_BookingID))
                    {
                        param[0] = new SqlParameter("@ParamBM_BookingID", SqlDbType.VarChar, 50);
                        param[0].Value = BM_BookingID;
                    }
                    if (!string.IsNullOrEmpty(BM_InvoiceNo))
                    {
                        param[1] = new SqlParameter("@ParamBM_InvoiceNo", SqlDbType.VarChar, 50);
                        param[1].Value = BM_InvoiceNo;
                    }
                    if (!string.IsNullOrEmpty(BM_BookingType))
                    {
                        param[2] = new SqlParameter("@ParamBM_BookingType", SqlDbType.VarChar, 50);
                        param[2].Value = BM_BookingType;
                    }
                    if (!string.IsNullOrEmpty(BM_CurrencyType))
                    {
                        param[3] = new SqlParameter("@ParamBM_CurrencyType", SqlDbType.VarChar, 50);
                        param[3].Value = BM_CurrencyType;
                    }
                    if (!string.IsNullOrEmpty(BM_BookingByCompany))
                    {
                        param[4] = new SqlParameter("@ParamBM_BookingByCompany", SqlDbType.VarChar, 50);
                        param[4].Value = BM_BookingByCompany;
                    }
                    if (!string.IsNullOrEmpty(BM_BookingStatus))
                    {
                        param[5] = new SqlParameter("@ParamBM_BookingStatus", SqlDbType.VarChar, 50);
                        param[5].Value = BM_BookingStatus;
                    }
                    param[6] = new SqlParameter("@ParamBM_IsInsertBM", SqlDbType.VarChar, 50);
                    param[6].Value = BM_IsInsertBM;
                    if (!string.IsNullOrEmpty(BD_ProdID))
                    {
                        param[7] = new SqlParameter("@ParamBD_ProdID", SqlDbType.VarChar, 50);
                        param[7].Value = BD_ProdID;
                    }
                    if (!string.IsNullOrEmpty(BD_Provider))
                    {
                        param[8] = new SqlParameter("@ParamBD_Provider", SqlDbType.VarChar, 50);
                        param[8].Value = BD_Provider;
                    }
                    if (!string.IsNullOrEmpty(BD_BookingBy))
                    {
                        param[9] = new SqlParameter("@ParamBD_BookingBy", SqlDbType.VarChar, 100);
                        param[9].Value = BD_BookingBy;
                    }
                    if (!string.IsNullOrEmpty(BD_BookingByType))
                    {
                        param[10] = new SqlParameter("@ParamBD_BookingByType", SqlDbType.VarChar, 100);
                        param[10].Value = BD_BookingByType;
                    }
                    if (!string.IsNullOrEmpty(BD_BookingDateTime))
                    {
                        param[11] = new SqlParameter("@ParamBD_BookingDateTime", SqlDbType.DateTime);
                        param[11].Value = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");
                        //param[11].Value = Convert.ToDateTime(BD_BookingDateTime);
                    }
                    if (!string.IsNullOrEmpty(BD_BookingStatus))
                    {
                        param[12] = new SqlParameter("@ParamBD_BookingStatus", SqlDbType.VarChar, 50);
                        param[12].Value = BD_BookingStatus;
                    }
                    if (!string.IsNullOrEmpty(BD_BookingRemarks))
                    {
                        param[13] = new SqlParameter("@ParamBD_BookingRemarks", SqlDbType.VarChar, 2000);
                        param[13].Value = BD_BookingRemarks;
                    }
                    if (!string.IsNullOrEmpty(BD_TotalAmount))
                    {
                        param[14] = new SqlParameter("@ParamBD_TotalAmount", SqlDbType.Money);
                        param[14].Value = Convert.ToDouble(BD_TotalAmount);
                    }
                    if (!string.IsNullOrEmpty(BD_PNRConfirmation))
                    {
                        param[15] = new SqlParameter("@ParamBD_PNRConfirmation", SqlDbType.VarChar, 50);
                        param[15].Value = BD_PNRConfirmation;
                    }
                    if (!string.IsNullOrEmpty(BD_SourceMedia))
                    {
                        param[16] = new SqlParameter("@ParamBD_SourceMedia", SqlDbType.VarChar, 50);
                        param[16].Value = BD_SourceMedia;
                    }
                    if (!string.IsNullOrEmpty(BD_ProductType))
                    {
                        param[17] = new SqlParameter("@ParamBD_ProductType", SqlDbType.VarChar, 50);
                        param[17].Value = BD_ProductType;
                    }
                    if (!string.IsNullOrEmpty(BD_isLocked))
                    {
                        param[18] = new SqlParameter("@ParamBD_isLocked", SqlDbType.Bit);
                        param[18].Value = Convert.ToBoolean(BD_isLocked);
                    }
                    if (!string.IsNullOrEmpty(BD_ModifiedBy))
                    {
                        param[19] = new SqlParameter("@ParamBD_ModifiedBy", SqlDbType.VarChar, 100);
                        param[19].Value = BD_ModifiedBy;
                    }
                    if (!string.IsNullOrEmpty(BD_Supplier))
                    {
                        param[20] = new SqlParameter("@ParamBD_Supplier", SqlDbType.VarChar, 100);
                        param[20].Value = BD_Supplier;
                    }
                    if (!string.IsNullOrEmpty(BD_MailIssued))
                    {
                        param[21] = new SqlParameter("@ParamBD_MailIssued", SqlDbType.Bit);
                        param[21].Value = Convert.ToBoolean(BD_MailIssued);
                    }

                    if (!string.IsNullOrEmpty(SM_JourneyType))
                    {
                        param[22] = new SqlParameter("@ParamSM_JourneyType", SqlDbType.VarChar, 50);
                        param[22].Value = SM_JourneyType;
                    }
                    if (!string.IsNullOrEmpty(SM_LastTktDate))
                    {
                        param[23] = new SqlParameter("@ParamSM_LastTktDate", SqlDbType.VarChar, 200);
                        param[23].Value = SM_LastTktDate;
                    }
                    if (!string.IsNullOrEmpty(SM_Origin))
                    {
                        param[24] = new SqlParameter("@ParamSM_Origin", SqlDbType.VarChar, 50);
                        param[24].Value = SM_Origin;
                    }
                    if (!string.IsNullOrEmpty(SM_Destination))
                    {
                        param[25] = new SqlParameter("@ParamSM_Destination", SqlDbType.VarChar, 50);
                        param[25].Value = SM_Destination;
                    }
                    if (!string.IsNullOrEmpty(SM_ValidatingCarrier))
                    {
                        param[26] = new SqlParameter("@ParamSM_ValidatingCarrier", SqlDbType.VarChar, 50);
                        param[26].Value = SM_ValidatingCarrier;
                    }
                    if (!string.IsNullOrEmpty(SM_CabinClass))
                    {
                        param[27] = new SqlParameter("@ParamSM_CabinClass", SqlDbType.VarChar, 50);
                        param[27].Value = SM_CabinClass;
                    }
                    if (!string.IsNullOrEmpty(SM_ModifiedBy))
                    {
                        param[28] = new SqlParameter("@ParamSM_ModifiedBy", SqlDbType.VarChar, 50);
                        param[28].Value = SM_ModifiedBy;
                    }

                    if (!string.IsNullOrEmpty(CD_PaxID))
                    {
                        param[29] = new SqlParameter("@ParamCD_PaxID", SqlDbType.VarChar, 50);
                        param[29].Value = CD_PaxID;
                    }
                    if (!string.IsNullOrEmpty(CD_PhoneNo))
                    {
                        param[30] = new SqlParameter("@ParamCD_PhoneNo", SqlDbType.VarChar, 100);
                        param[30].Value = CD_PhoneNo;
                    }
                    if (!string.IsNullOrEmpty(CD_MobileNo))
                    {
                        param[31] = new SqlParameter("@ParamCD_MobileNo", SqlDbType.VarChar, 100);
                        param[31].Value = CD_MobileNo;
                    }
                    if (!string.IsNullOrEmpty(CD_FAX))
                    {
                        param[32] = new SqlParameter("@ParamCD_FAX", SqlDbType.VarChar, 100);
                        param[32].Value = CD_FAX;
                    }
                    if (!string.IsNullOrEmpty(CD_EmailAddress))
                    {
                        param[33] = new SqlParameter("@ParamCD_EmailAddress", SqlDbType.VarChar, 500);
                        param[33].Value = CD_EmailAddress;
                    }
                    if (!string.IsNullOrEmpty(CD_Country))
                    {
                        param[34] = new SqlParameter("@ParamCD_Country", SqlDbType.VarChar, 200);
                        param[34].Value = CD_Country;
                    }
                    if (!string.IsNullOrEmpty(CD_State))
                    {
                        param[35] = new SqlParameter("@ParamCD_State", SqlDbType.VarChar, 100);
                        param[35].Value = CD_State;
                    }
                    if (!string.IsNullOrEmpty(CD_City))
                    {
                        param[36] = new SqlParameter("@ParamCD_City", SqlDbType.VarChar, 200);
                        param[36].Value = CD_City;
                    }
                    if (!string.IsNullOrEmpty(CD_Address))
                    {
                        param[37] = new SqlParameter("@ParamCD_Address", SqlDbType.VarChar, 2000);
                        param[37].Value = CD_Address;
                    }
                    if (!string.IsNullOrEmpty(CD_PostCode))
                    {
                        param[38] = new SqlParameter("@ParamCD_PostCode", SqlDbType.VarChar, 50);
                        param[38].Value = CD_PostCode;
                    }
                    if (!string.IsNullOrEmpty(CD_AddressType))
                    {
                        param[39] = new SqlParameter("@ParamCD_AddressType", SqlDbType.VarChar, 50);
                        param[39].Value = CD_AddressType;
                    }
                    if (!string.IsNullOrEmpty(CD_ModifiedBy))
                    {
                        param[40] = new SqlParameter("@ParamCD_ModifiedBy", SqlDbType.VarChar, 50);
                        param[40].Value = CD_ModifiedBy;
                    }
                    if (!string.IsNullOrEmpty(Ruelname))
                    {
                        param[41] = new SqlParameter("@RuleName", SqlDbType.VarChar, 50);
                        param[41].Value = Ruelname;
                    }
                    param[42] = new SqlParameter("@ParamPassengers", Passengers);
                    param[43] = new SqlParameter("@ParamAmountCharges", AmountCharges);
                    param[44] = new SqlParameter("@ParamAirSectors", AirSectors);
                    param[45] = new SqlParameter("@ParamBRB", BRB);

                    param[46] = new SqlParameter("@ParamStatus", SqlDbType.Bit);
                    param[46].Direction = ParameterDirection.Output;

                    param[47] = new SqlParameter("@ParamErrorNO", SqlDbType.VarChar, 500);
                    param[47].Direction = ParameterDirection.Output;

                    SqlHelper.ExecuteNonQuery(conection, CommandType.StoredProcedure, "SET_FlightDetailsWithBRB", param);
                    return Convert.ToBoolean(param[46].Value);
                    //return Convert.ToString( param[44].Value) + Convert.ToString( param[45].Value); 
                }
            }
            catch (Exception ex)
            {
                return false;
                //return ex.Message;
            }
        }




        //GetMytripDetails....................................................................
        #region Booking Details
        public DataTable GET_Passenger_Detail(string BookingID, string ProdID)
        {
            SqlParameter[] param = new SqlParameter[3];
            try
            {
                using (SqlConnection conection = DataConnection.GetConnection())
                {
                    if (!string.IsNullOrEmpty(BookingID))
                    {
                        param[0] = new SqlParameter("@ParamBookingID", SqlDbType.VarChar, 50);
                        param[0].Value = BookingID;
                    }
                    if (!string.IsNullOrEmpty(ProdID))
                    {
                        param[1] = new SqlParameter("@ParamProdID", SqlDbType.VarChar, 50);
                        param[1].Value = ProdID;
                    }
                    param[2] = new SqlParameter("@Counter", SqlDbType.VarChar, 500);
                    param[2].Value = "Select";

                    DataSet ds = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "sp_Gettrip", param);
                    return ds.Tables[0];
                }
            }
            catch
            {
                return null;
            }
        }
        public DataTable GET_Sectors_Master(string BookingID, string ProdID)
        {
            SqlParameter[] param = new SqlParameter[3];
            try
            {
                using (SqlConnection conection = DataConnection.GetConnection())
                {
                    if (!string.IsNullOrEmpty(BookingID))
                    {
                        param[0] = new SqlParameter("@ParamBookingID", SqlDbType.VarChar, 50);
                        param[0].Value = BookingID;
                    }
                    if (!string.IsNullOrEmpty(ProdID))
                    {
                        param[1] = new SqlParameter("@ParamProdID", SqlDbType.VarChar, 50);
                        param[1].Value = ProdID;
                    }
                    param[2] = new SqlParameter("@Counter", SqlDbType.VarChar, 500);
                    param[2].Value = "Select";

                    DataSet ds = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "Sp_getmaster", param);
                    return ds.Tables[0];
                }
            }
            catch
            {
                return null;
            }
        }


        public DataTable GET_Sector_Detail(string BookingID, string ProdID)
        {
            SqlParameter[] param = new SqlParameter[3];
            try
            {
                using (SqlConnection conection = DataConnection.GetConnection())
                {
                    if (!string.IsNullOrEmpty(BookingID))
                    {
                        param[0] = new SqlParameter("@ParamBookingID", SqlDbType.VarChar, 50);
                        param[0].Value = BookingID;
                    }
                    if (!string.IsNullOrEmpty(ProdID))
                    {
                        param[1] = new SqlParameter("@ParamProdID", SqlDbType.VarChar, 50);
                        param[1].Value = ProdID;
                    }
                    param[2] = new SqlParameter("@Counter", SqlDbType.VarChar, 500);
                    param[2].Value = "Select";

                    DataSet ds = SqlHelper.ExecuteDataset(conection, CommandType.StoredProcedure, "sp_Sector_detail", param);
                    return ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion


    }



    public class DataConnection
    {
        public static SqlConnection GetConnection()
        {
            SqlConnection Con = new SqlConnection();
            Con.ConnectionString = ConfigurationSettings.AppSettings["ConnectionString"].ToString();
            return Con;
        }
        public static SqlConnection GetNewCrmConnection()
        {
            SqlConnection Con = new SqlConnection();
            Con.ConnectionString = ConfigurationSettings.AppSettings["NewConnectionString"].ToString();
            return Con;
        }
        public static SqlConnection GetConnectionUS()
        {
            SqlConnection Con = new SqlConnection();
            Con.ConnectionString = ConfigurationSettings.AppSettings["ConnectionStringUS"].ToString();
            return Con;
        }
    }
    public class TrackerDL
    {

        public static bool PageTracking(Tracker oTracker)
        {
            try
            {
                // 🔥 AUTO CONTEXT
                var request = HttpContext.Current?.Request;

                // 🔥 AUTO DEVICE TYPE
                string deviceType = "Desktop";
                if (request != null && request.Browser.IsMobileDevice)
                    deviceType = "Mobile";

                SqlParameter[] param = new SqlParameter[18]; // ⬅️ one extra

                param[0] = new SqlParameter("@paramIP", SqlDbType.NVarChar, 50)
                { Value = oTracker.SessionUserHostAddress };

                param[1] = new SqlParameter("@paramReqSource", SqlDbType.NVarChar, 100)
                { Value = oTracker.RequestSource };

                param[2] = new SqlParameter("@paramPage", SqlDbType.NVarChar, 50)
                { Value = oTracker.WebPage };

                param[3] = new SqlParameter("@paramPageUrl", SqlDbType.NVarChar, 500)
                { Value = oTracker.OriginalURL };

                param[4] = new SqlParameter("@paramSite", SqlDbType.NVarChar, 100)
                { Value = oTracker.WebSite };

                param[5] = new SqlParameter("@paramOrigin", SqlDbType.NVarChar, 50)
                { Value = oTracker.Origin };

                param[6] = new SqlParameter("@paramDestination", SqlDbType.NVarChar, 50)
                { Value = oTracker.Destination };

                try
                {
                    param[7] = new SqlParameter("@paramDepartDate", SqlDbType.DateTime);
                    param[7].Value = oTracker.DepartDate;
                }
                catch { param[7].Value = Convert.ToDateTime("01/01/1900"); }

                if (!string.IsNullOrEmpty(oTracker.ReturnDate))
                {
                    try
                    {
                        param[8] = new SqlParameter("@paramReturnDate", SqlDbType.DateTime);
                        param[8].Value = oTracker.ReturnDate;
                    }
                    catch { param[8].Value = Convert.ToDateTime("01/01/1900"); }
                }

                param[9] = new SqlParameter("@paramIPCity", SqlDbType.NVarChar, 50)
                { Value = oTracker.IPCity };

                param[10] = new SqlParameter("@paramIPCountry", SqlDbType.NVarChar, 50)
                { Value = oTracker.IPCountry };

                param[11] = new SqlParameter("@paramBrowser", SqlDbType.NVarChar, 200)
                { Value = oTracker.Browser };

                param[12] = new SqlParameter("@paramSession", SqlDbType.NVarChar, 200)
                { Value = oTracker.SearchID };

                param[13] = new SqlParameter("@paramRemarks", SqlDbType.NVarChar, 200)
                { Value = oTracker.Remarks };

                param[14] = new SqlParameter("@paramRedirectFrom", SqlDbType.NVarChar, 100)
                { Value = oTracker.RedirectFrom };

                param[15] = new SqlParameter("@RuleID", SqlDbType.NVarChar, 100)
                { Value = oTracker.RuleIds };

                param[16] = new SqlParameter("@paramMarkupInfoJson", SqlDbType.NVarChar, 5000)
                { Value = oTracker.MarupInfo };

                // 🔥 NEW PARAM
                param[17] = new SqlParameter("@paramDeviceType", SqlDbType.NVarChar, 20)
                { Value = deviceType };

                using (SqlConnection conection = DataConnection.GetNewCrmConnection())
                {
                    int count = SqlHelper.ExecuteNonQuery(
                        conection,
                        CommandType.StoredProcedure,
                        "ST_PageTracker_Insert",
                        param
                    );

                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }


}
