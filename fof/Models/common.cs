using DataModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace fof.Models
{
    public class common
    {
        //Dictionary<int, double> stops = new Dictionary<int, double>();
        SqlConnection con = new SqlConnection("Data Source=188.121.44.217;database=dbskywuser;uid=skywuser;pwd=zK4pu?43;");
        public SqlConnection Con { get => con; }

        public string GetStopOvers(Itinerary itin, string type, ref Dictionary<int, double> stops, string campaign)
        {
            List<Itinerary_Sector> sects = null;
            sects = GetSectores(itin, type, ref stops);
            string stop = string.Empty;
            if (campaign.ToLower().Contains("ffc_vj"))
            {
                if (sects != null)
                {
                    switch (sects.Count - 1)
                    {
                        case 0:
                            stop = "Directo";
                            break;
                        case 1:
                            stop = "1 Escala";
                            break;
                        case 2:
                            stop = "2 Escala";
                            break;
                        case 3:
                            stop = "3 Escala";
                            break;
                        case 4:
                            stop = "4 Escala";
                            break;

                        case 5:
                            stop = "5 Escala";
                            break;
                        case 6:
                            stop = "6 Escala";
                            break;


                    }

                }
            }
            else
            {

                if (sects != null)
                {
                    switch (sects.Count - 1)
                    {
                        case 0:
                            stop = "Direct";
                            break;
                        case 1:
                            stop = "1 Stop";
                            break;
                        case 2:
                            stop = "2 Stops";
                            break;
                        case 3:
                            stop = "3 Stops";
                            break;
                        case 4:
                            stop = "4 Stops";
                            break;

                        case 5:
                            stop = "5 Stops";
                            break;
                        case 6:
                            stop = "6 Stops";
                            break;


                    }

                }

            }
            return stop;
        }
        public string GetStopOvers(int stops, string campaign)
        {
            string stop = string.Empty;
            if (campaign.ToLower().Contains("ffc_vj"))
            {
                switch (stops)
                {
                    case 0:
                        stop = "Directo";
                        break;
                    case 1:
                        stop = "1 Escala";
                        break;
                    case 2:
                        stop = "2 Escala";
                        break;
                    case 3:
                        stop = "3 Escala";
                        break;
                    case 4:
                        stop = "4 Escala";
                        break;

                    case 5:
                        stop = "5 Escala";
                        break;
                    case 6:
                        stop = "6 Escala";
                        break;
                }
            }
            else
            {
                switch (stops)
                {
                    case 0:
                        stop = "non stop";
                        break;
                    case 1:
                        stop = "1 stop";
                        break;
                    case 2:
                        stop = "2 stops";
                        break;
                    case 3:
                        stop = "3 stops";
                        break;
                    case 4:
                        stop = "4 stops";
                        break;

                    case 5:
                        stop = "5 stops";
                        break;
                    case 6:
                        stop = "6 stops";
                        break;
                }
            }
            return stop;
        }
        public string GetArrivingDay(string dtArr, int Days)
        {
            string ArrDay = string.Empty;
            ArrDay = Convert.ToDateTime(dtArr).AddDays(Days).ToString("dd MMM yyyy");
            return ArrDay;
        }
        public List<Itinerary_Sector> GetSectores(Itinerary itin, string type, ref Dictionary<int, double> stops)
        {
            List<Itinerary_Sector> sects = null;
            type = type.ToLower();
            if (type == "outbound")
            {
                sects = itin.Sectors.FindAll(
                       delegate (Itinerary_Sector sect)
                       {

                           return sect.IsReturn != true;
                       }
                       );
                if (stops.ContainsKey(sects.Count - 1) == false)
                {
                    stops.Add(sects.Count - 1, itin.GrandTotal);
                }

            }
            else if (type == "inbound")
            {

                sects = itin.Sectors.FindAll(
                           delegate (Itinerary_Sector sect)
                           {

                               return sect.IsReturn == true;
                           }
                           );
            }
            return sects;
        }

        public string GetTotalJourneyTime(Itinerary itin, string type)
        {
            TimeSpan totalTime = new TimeSpan();
            Dictionary<int, double> stops = new Dictionary<int, double>();
            List<Itinerary_Sector> sects = null;
            sects = GetSectores(itin, type, ref stops);

            try
            {
                TimeSpan ts = new TimeSpan(int.Parse(sects[0].ActualTime.Split(':')[0]),    // hours
                       int.Parse(sects[0].ActualTime.Split(':')[1]),    // minutes
                       0);

                totalTime += ts;
            }
            catch { }
            return ((totalTime.Days * 24) + totalTime.Hours) + "h " + totalTime.Minutes + "m";

        }

        public List<Itinerary_Sector> getAllOUT_IN_Sectors(Itinerary itin, string sector_Type)
        {
            List<Itinerary_Sector> sects = new List<Itinerary_Sector>();
            sects = null;
            sector_Type = sector_Type.ToLower();
            if (sector_Type == "inbound")
            {
                sects = itin.Sectors.FindAll(
                 delegate (Itinerary_Sector sect)
                 {

                     return sect.Group == "1";
                 }
                 );

            }
            else if (sector_Type == "outbound")
            {
                sects = itin.Sectors.FindAll(
                    delegate (Itinerary_Sector sect)
                    {

                        return sect.Group == "0";
                    }
                    );
            }
            return sects;
        }
        public Itinerary_Sector getFirstOUT_IN_Sectors(Itinerary itin, string sector_Type)
        {
            sector_Type = sector_Type.ToLower();
            Itinerary_Sector sect1 = new Itinerary_Sector();
            sect1 = null;
            if (sector_Type == "inbound")
            {
                sect1 = itin.Sectors.Find(
                         delegate (Itinerary_Sector sect)
                         {

                             return sect.Group == "1";
                         }
                         );
            }
            else if (sector_Type == "outbound")
            {
                sect1 = itin.Sectors.Find(
                    delegate (Itinerary_Sector sect)
                    {

                        return sect.Group == "0";
                    }
                    );

            }
            return sect1;
        }

        public Itinerary_Sector getLastOUT_IN_Sectors(Itinerary itin, string sector_Type)
        {

            sector_Type = sector_Type.ToLower();
            Itinerary_Sector sect1 = new Itinerary_Sector();
            sect1 = null;
            if (sector_Type == "inbound")
            {
                sect1 = itin.Sectors.FindLast(
                  delegate (Itinerary_Sector sect)
                  {

                      return sect.Group == "1";
                  }
                  );
            }
            else if (sector_Type == "outbound")
            {
                sect1 = itin.Sectors.FindLast(
                    delegate (Itinerary_Sector sect)
                    {

                        return sect.Group == "0";
                    }
                    );
            }
            return sect1;

        }

        public bool ShowHiddenContent(string ip)
        {

            if (ip == "180.151.101.150" || ip == "203.92.41.202" || ip == "182.73.134.209")
                return true;
            else
                return false;

        }

        public string enquiryLink(Itinerary itin)
        {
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
            Itinerary_Sector sectIn2 = itin.Sectors.Find(
                delegate (Itinerary_Sector sect)
                {

                    return sect.IsReturn == true;
                }
                );


            SecureQueryString qs = new SecureQueryString();
            qs["isPrev"] = "YES";
            qs.ExpireTime = DateTime.Now.AddMinutes(120);
            qs["From"] = sectOut1.Departure.AirportCode;
            qs["DestfromName"] = sectOut1.Departure.AirportCityName;


            if (sectIn1 != null)
            {
                qs["To"] = sectIn1.Departure.AirportCode;
                qs["DesttoName"] = sectIn1.Departure.AirportCityName;
                qs["Travel_DateEnd"] = sectIn1.Departure.Date;
                qs["ITravel_DateStart"] = sectIn1.Departure.Date;
            }

            qs["Airline_Name"] = sectOut1.AirlineName;
            qs["Airline_Code"] = sectOut1.AirV;
            qs["ClassType"] = sectOut1.CabinClass.Name; ;
            qs["Total"] = itin.GrandTotal.ToString();
            qs["Travel_DateStart"] = sectOut1.Departure.Date;

            qs["OTravel_DateStart"] = sectOut1.Departure.Date;
            qs["OTravel_DateEnd"] = sectOut2.Arrival.Date;
            if (sectIn2 != null)
            {
                qs["ITravel_DateEnd"] = sectIn2.Arrival.Date;
            }

            qs["Offline"] = "true";
            string enqiryUrl = WebsiteStaticData.WebsiteUrl + "Flight-../enquiry.aspx?id=" + qs;
            return enqiryUrl;
        }

        public DataTable bindTopFlightOffer(string Country)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_Flight_Offers", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Destination", Country);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public DataTable dtFlightDetails(string DestName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_FlightFare_Flight_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DName", DestName);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public DataTable bindAirlinesList()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_FlightFare_Airline_List_TF", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable bindTopAirlinesOffer(string Airlines)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_FlightFare_Airline_Details_TF", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AirlineName", Airlines);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public string Get_Hotel_Star(int rate)
        {
            string StarRating = string.Empty;
            int i = 0;
            while (i < rate)
            {
                StarRating += @"<i class='fa fa-star'></i>";
                i++;
            }
            return StarRating;
        }

        public string GetHolidayType(string HolidayType)
        {
            string Holiday = string.Empty;
            switch (HolidayType)
            {
                case "all inclusive":
                    Holiday = "IH";
                    break;
                case "family":
                    Holiday = "FH";
                    break;
                case "honeymoon":
                    Holiday = "HH";
                    break;
                case "luxury":
                    Holiday = "LH";
                    break;
                case "beach":
                    Holiday = "BH";
                    break;
                case "group":
                    Holiday = "GH";
                    break;
                case "wedding":
                    Holiday = "WH";
                    break;
                case "worldwide tours":
                    Holiday = "WT";
                    break;
                case "multi center":
                    Holiday = "CH";
                    break;
            }
            return Holiday;
        }

        public DataTable FareOnFlightUI()
        {
            DataTable ds = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_Fare_On_Flight", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(ds);
            }
            catch (Exception ex) { }
            finally
            {
                con.Close();
            }
            return ds;
        }


        public DataTable bindTopFlightOffer()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_GET_HomeTopOfferTF", con);
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }

        public DataTable dtFlight()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("USP_FlightFare_Flight", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                con.Close();
            }
            return dt;
        }
    }
}