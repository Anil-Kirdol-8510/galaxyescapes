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
    public class BlackListAirlines : ISerializable
    {
        private string _companycode = string.Empty;
        public string Company_ID
        {
            get { return _companycode; }
            set { _companycode = value; }
        }

        private string _hap = string.Empty;
        public string HAP
        {
            get { return _hap; }
            set { _hap = value; }
        }


        private string _airlinecode = string.Empty;
        public string AirlineCode
        {
            get { return _airlinecode; }
            set { _airlinecode = value; }
        }


        private GDS _gds;
        public GDS GDS
        {
            get { return _gds; }
            set { _gds = value; }
        }


        public BlackListAirlines() { }
        public BlackListAirlines(SerializationInfo info, StreamingContext context)
        {
            Company_ID = info.GetString("Company_ID");
            HAP = info.GetString("HAP");
            AirlineCode = info.GetString("AirlineCode");
            GDS = (GDS)info.GetValue("GDS", typeof(GDS));

        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Company_ID", Company_ID);
            info.AddValue("HAP", HAP);
            info.AddValue("AirlineCode", AirlineCode);
            info.AddValue("GDS", GDS);

        }
    }

    [Serializable]
    public class RestrictedAirlines : ISerializable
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

        private DateTime _validFrom;
        public DateTime validFrom
        {
            get { return _validFrom; }
            set { _validFrom = value; }
        }

        private DateTime _validTo;
        public DateTime validTo
        {
            get { return _validTo; }
            set { _validTo = value; }
        }

        public static List<RestrictedAirlines> Current(string Company_ID)
        {
            List<RestrictedAirlines> RestrictedAirlines = null;

            //if (HttpRuntime.Cache[Enum.GetName(typeof(Caching_OF), Caching_OF.RESTRICT_AIRLINES) + Company_ID] == null)
            //{
            //    Caching.CatchStaticData(Caching_OF.RESTRICT_AIRLINES);

            //}


            //RestrictedAirlines = (List<RestrictedAirlines>)HttpRuntime.Cache[Enum.GetName(typeof(Caching_OF), Caching_OF.RESTRICT_AIRLINES) + Company_ID];
            RestrictedAirlines = Caching.GetRestrictedAirlinesAll(Company_ID);
            // RestrictedAirlines = RestrictedAirlines.Where(x => x.Campaign_ID.ToLower() == Company_ID.ToLower()).ToList();


            return RestrictedAirlines;
        }


        public RestrictedAirlines() { }
        public RestrictedAirlines(SerializationInfo info, StreamingContext context)
        {
            Company_ID = info.GetString("Company_ID");
            Campaign_ID = info.GetString("Campaign_ID");
            AirlineCode = info.GetString("AirlineCode");
            Destination = info.GetString("Destination");
            Origin = info.GetString("Origin");

        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Company_ID", Company_ID);
            info.AddValue("Campaign_ID", Campaign_ID);
            info.AddValue("AirlineCode", AirlineCode);
            info.AddValue("Destination", Destination);
            info.AddValue("Origin", Origin);

        }
    }
}
