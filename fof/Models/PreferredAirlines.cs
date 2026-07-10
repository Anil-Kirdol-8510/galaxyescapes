using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ct.Models
{
    [Serializable]
    public class PreferredAirlines : ISerializable
    {
        private string _companycode = string.Empty;
        public string Company_ID
        {
            get { return _companycode; }
            set { _companycode = value; }
        }

        private string _destination = string.Empty;
        public string Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }
        private string _origin = string.Empty;
        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }

        private string _campaignCode = string.Empty;
        public string Campaign_ID
        {
            get { return _campaignCode; }
            set { _campaignCode = value; }
        }


        private string _airlinecode = string.Empty;
        public string AirlineCode
        {
            get { return _airlinecode; }
            set { _airlinecode = value; }
        }

        private DateTime _Traveldatefrom;
        public DateTime Traveldatefrom
        {
            get { return _Traveldatefrom; }
            set { _Traveldatefrom = value; }
        }

        private DateTime _Traveldateto;
        public DateTime Traveldateto
        {
            get { return _Traveldateto; }
            set { _Traveldateto = value; }
        }

        public static List<PreferredAirlines> Current(string Campaign_ID)
        {
            List<PreferredAirlines> PreferredAirlines = null;


            PreferredAirlines = Caching.GetPreferredAirlinesAll(Campaign_ID);


            return PreferredAirlines;
        }


        public PreferredAirlines() { }
        public PreferredAirlines(SerializationInfo info, StreamingContext context)
        {
            Company_ID = info.GetString("Company_ID");
            Campaign_ID = info.GetString("Campaign_ID");
            AirlineCode = info.GetString("AirlineCode");
            Destination = info.GetString("Destination");
            Origin = info.GetString("Origin");
            Traveldatefrom = info.GetDateTime("Traveldatefrom");
            Traveldateto = info.GetDateTime("Traveldateto");

        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Company_ID", Company_ID);
            info.AddValue("Campaign_ID", Campaign_ID);
            info.AddValue("AirlineCode", AirlineCode);
            info.AddValue("Destination", Destination);
            info.AddValue("Origin", Origin);
            info.AddValue("Traveldatefrom", Traveldatefrom);
            info.AddValue("Traveldateto", Traveldateto);

        }
    }
    [Serializable]
    public class PreferredTiming : ISerializable
    {
        private string _Start_From = string.Empty;
        public string Start_From
        {
            get { return _Start_From; }
            set { _Start_From = value; }
        } 
        private string _Start_To = string.Empty;
        public string Start_To
        {
            get { return _Start_To; }
            set { _Start_To = value; }
        } 
        private string _Company = string.Empty;
        public string Company
        {
            get { return _Company; }
            set { _Company = value; }
        }
        private string _Airline = string.Empty;
        public string Airline
        {
            get { return _Airline; }
            set { _Airline = value; }
        }
        private string _Campaing = string.Empty;
        public string Campaing
        {
            get { return _Campaing; }
            set { _Campaing = value; }
        }
        private DateTime _Modefiedate;
        public DateTime Modefiedate
        {
            get { return _Modefiedate; }
            set { _Modefiedate = value; }
        }
        public static List<PreferredTiming> Current(string Company)
        {
            List<PreferredTiming> preferredtiming = null;


            preferredtiming = Caching.GetPreferredTimingAll(Company);


            return preferredtiming;
        }
        public PreferredTiming() { }
        public PreferredTiming(SerializationInfo info, StreamingContext context)
        {
            Company = info.GetString("Company");
            Start_From = info.GetString("Start_From");
            Start_To = info.GetString("Start_To");
            Airline = info.GetString("Airline");
            Campaing = info.GetString("Campaing");
            Modefiedate = info.GetDateTime("Modefiedate");

        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Company", Company);
            info.AddValue("Start_From", Start_From);
            info.AddValue("Start_To", Start_To);
            info.AddValue("Airline", Airline);
            info.AddValue("Campaing", Campaing);
            info.AddValue("Modefiedate", Modefiedate);

        }

    }
}
