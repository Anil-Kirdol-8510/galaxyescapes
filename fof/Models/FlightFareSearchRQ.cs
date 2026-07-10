using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Xml;

namespace ct.Models
{
    public class FlightFareSearchRQ : Company_Credential
    {

        public FlightFareSearchRQ() {
            _searchID = Guid.NewGuid().ToString();        
        }


        private string _searchID = string.Empty;
        public string SearchID
        {
            get { return _searchID; }

        }

        //private string _companyID = string.Empty;
        //public string CompanyID
        //{
        //    get { return _companyID; }
            
        //}

        //private string _hap = string.Empty;
        //public string HAP
        //{
        //    get { return _hap; }
           
        //}

        //private string _hapType = string.Empty;
        //public string HAP_Type
        //{
        //    get { return _hapType; }
            
        //}

        //private string _hapPwd = string.Empty;
        //public string HAP_Password
        //{
        //    get { return _hapPwd; }
            
        //}

        //private string _agentID = "1";
        //public string AgentID
        //{
        //    get { return _agentID; }
        //    set { _agentID = value; }
        //}

        //private string _branchID = "1";
        //public string BranchID
        //{
        //    get { return _branchID; }
        //    set { _branchID = value; }
        //}


        //private string _customerType = string.Empty;
        //public string CustomerType
        //{
        //    get { return _customerType; }
        //    set { _customerType = value; }
        //}


        private Trip_Type _tripType;
        public Trip_Type JourneyType
        {
            get { return _tripType; }
             set { _tripType = value; }
        }


        private Cabin_Class _cabinClass;
        public Cabin_Class CabinClass
        {
            get { return _cabinClass; }
            set { _cabinClass = value; }
        }

        private int _flexiSearch = 0;
        public int FlexiSearch
        {
            get { return _flexiSearch; }
            set { _flexiSearch = value; }
        }

        private bool _directFlight = false;
        public bool DirectFlight
        {
            get { return _directFlight; }
            set { _directFlight = value; }
        }

        private int _adults = 0;
        public int Adults
        {
            get { return _adults; }
            set { _adults = value; }
        }

        private int _children = 0;
        public int Children
        {
            get { return _children; }
            set { _children = value; }
        }

        private int _infants = 0;
        public int Infants
        {
            get { return _infants; }
            set { _infants = value; }
        }
        private int _infantsWithSeat = 0;
        public int InfantsWithSeat
        {
            get { return _infantsWithSeat; }
            set { _infantsWithSeat = value; }
        }

        private int _youths = 0;
        public int Youths
        {
            get { return _youths; }
            set { _youths = value; }
        }
        private bool _isDBconnection = false;
        public bool isDBconnection
        {
            get { return _isDBconnection; }
            set { _isDBconnection = value; }
        }
        private List<Segment> _segments = new List<Segment>();
         public List<Segment> Segments {
             get { return _segments; }
             
         }

         string _preferedAirline = "ALL";
         public string PreferedAirline
         {
             get { return _preferedAirline.ToUpper(); }
             set { _preferedAirline = value; }

         }

        public void AddSegment(Segment _segment)
         {
             
             _segments.Add(_segment);
         }

        public static FlightFareSearchRQ Current()
        {
            FlightFareSearchRQ _rq = null;
            //if (HttpContext.Current != null)
            //{
                if (HttpContext.Current.Session[HttpContext.Current.Session.SessionID] == null)
                {
                    _rq = new FlightFareSearchRQ();
                    HttpContext.Current.Session[HttpContext.Current.Session.SessionID] = _rq;

                }

                _rq = (FlightFareSearchRQ)HttpContext.Current.Session[HttpContext.Current.Session.SessionID];

            //}
            return _rq;
        }

        public static FlightFareSearchRQ Current(FlightFareSearchRQ _rq)
        {
           
            if (HttpContext.Current != null)
            {
               
               HttpContext.Current.Session[HttpContext.Current.Session.SessionID] = _rq;

            }
            _rq = (FlightFareSearchRQ)HttpContext.Current.Session[HttpContext.Current.Session.SessionID];

           
            return _rq;
        }


        public bool Init_SearchRQ(XmlDocument _rq)
        {
            try {


                HttpContext.Current.Session[HttpContext.Current.Session.SessionID] = this;
                return true;
            }
            catch { return false; }
        }

        public  bool Set_CabinClass(string _cabinClassCode)
        {
            _cabinClassCode = _cabinClassCode.Trim().ToUpper();
            bool setCabin = false;
            switch (_cabinClassCode)
            {
                case "Y":
                    _cabinClass = Cabin_Class.Economy;
                    setCabin = true;
                    break;
                case "W":
                    _cabinClass = Cabin_Class.PremiumEconomy;
                    setCabin = true;
                    break;

                case "C":
                case "B":
                    _cabinClass = Cabin_Class.Business;
                    setCabin = true;
                    break;               
                case "F":
                    _cabinClass = Cabin_Class.First;
                    setCabin = true;
                    break; 

            }
            return setCabin;

        }
        public  string Get_CabinClass(Cabin_Class _cabin)
        {
            string _cabinCode = string.Empty;
            switch (_cabin)
            {
                case Cabin_Class.Economy:
                    _cabinCode = "Y";                   
                    break;
                case Cabin_Class.PremiumEconomy:
                    _cabinCode = "W";                   
                    break;

                case Cabin_Class.Business:
                    _cabinCode = "C";
                    break;
                case Cabin_Class.First:
                    _cabinCode = "F";                   
                    break;

            }
            return _cabinCode;

        }

        private bool _isCacheRetrival = false;
       
        public bool IsCacheRetrival
        {
            get { return this._isCacheRetrival; }
            set { this._isCacheRetrival = value; }
        }

        private bool _isCompleteResponse = false;
        public bool IsCompleteResponse
        {
            get { return this._isCompleteResponse; }
            set { this._isCompleteResponse = value; }

        }

        string _requestedCurrency = "GBP";
        public string RequestedCurrency
        {
            get { return _requestedCurrency.ToUpper(); }
            set { _requestedCurrency = value; }

        }
        
    }

   public class Segment
    {
       public Segment()
       { }
       public Segment(int _segmentID, string _origin, string _destination, string _Date)
       {
           _id = Convert.ToString(_segmentID);
           SetOrigin(_origin);
           SetDestination(_destination);
           _date = _Date;
       }


        private string _id;
        public string ID
        {
            get { return _id; }
            set { _id = value; }
        }


        private Airport _origin = new Airport();
        public Airport Origin
        {
            get { return _origin; }           
        }
        public void SetOrigin(string originCode)
        {
            _origin.AirportCode = originCode;
        }


        private Airport _destination = new Airport();
        public Airport Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }
        public void SetDestination(string destinationCode)
        {
            _destination.AirportCode = destinationCode;
        }

        private string _date;
        public string Date
        {
            get { return _date; }
            set
            {
                if (string.IsNullOrEmpty(_date) || _date.Length < 10)
                {

                    throw new ArgumentException("Invalid Departure/Arrival Date : Departure/Arrival Date must be in 'dd/MM/yyyy' format");
                }
                _date = value;
            }
        }
    }



}
