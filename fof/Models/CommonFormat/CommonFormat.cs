using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ct.Models.CommonFormat
{

    [XmlRoot(Namespace = "",
     ElementName = "Itineraries",
     IsNullable = true)]
    public class Itineraries
    {
        [XmlElement("Itinerary")]
        public List<Itinerary> Items { get; set; }


    }

    [Serializable]
    public class Itinerary : ISerializable
    {
        private double _basefare = 0;
        public double BaseFare
        {
            get
            {
                return _basefare;
            }
            set
            {
                _basefare = value;
            }


        }
        private double _taxes = 0;

        public double Taxes
        {
            get
            {
                return _taxes;
            }
            set { _taxes = value; }

        }
        private double _totalPrice = 0;
        public double TotalPrice
        {
            get
            {

                return _totalPrice;
            }
            set { _totalPrice = value; }
        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private double _approximateBasePrice = 0;
        public double ApproximateBasePrice
        {
            get
            {
                return _approximateBasePrice;
            }
            set
            {
                _approximateBasePrice = value;
            }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private double _approximateTotalPrice = 0;
        public double ApproximateTotalPrice
        {
            get
            {

                return _approximateTotalPrice;
            }
            set
            {

                _approximateTotalPrice = value;
            }

        }
        private double _markUp = 0;
        public double MarkUp
        {
            get
            {
                double sum = 0;
                foreach (Passenger p in this.Passengers)
                {
                    sum += (p.NoOfPassenger * p.MarkUp);
                }
                return _markUp = sum;
            }
            set { }

        }
        private double _commission = 0;
        public double Commission
        {
            get
            {
                double sum = 0;
                foreach (Passenger p in this.Passengers)
                {
                    sum += (p.NoOfPassenger * p.Commission);
                }

                return _commission = sum;
            }
            set { }
        }
        private double _safi = 0;
        public double Safi
        {
            get
            {
                double sum = 0;
                foreach (Passenger p in this.Passengers)
                {
                    sum += (p.NoOfPassenger * p.Safi);
                }

                return _safi = sum;
            }
            set { }
        }
        private double _grandtotal = 0;
        public double GrandTotal
        {
            get
            {
                _grandtotal = Math.Round(this.BaseFare + this.Taxes + this.MarkUp + this.Commission + this.Safi, 2);
                return _grandtotal;
            }
            set { _grandtotal = value; }
        }
        private string _currency = string.Empty;
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        private string _approximateCurrency = string.Empty;
        public string ApproximateCurrency
        {
            get { return _approximateCurrency; }
            set { _approximateCurrency = value; }
        }

        private CurrencyExchange _currencyExchnage = new CurrencyExchange();
        public CurrencyExchange CurrencyExchange
        {
            get { return _currencyExchnage; }
            set { _currencyExchnage = value; }
        }

        private string _fareType = string.Empty;
        public string FareType
        {
            get { return _fareType; }
            set { _fareType = value; }
        }
        private int _indexNumber = 0;
        public int IndexNumber
        {
            get { return _indexNumber; }
            set { _indexNumber = value; }
        }
        private string _provider = string.Empty;
        public string Provider
        {
            get { return _provider; }
            set { _provider = value; }
        }
        private string _rulename = string.Empty;
        public string RuleName
        {
            get { return _rulename; }
            set { _rulename = value; }
        }
        private string _valCarrier = string.Empty;
        public string ValCarrier
        {
            get { return _valCarrier; }
            set { _valCarrier = value; }
        }
        private string _lastTicketingDate;
        public string LastTicketingDate
        {
            get { return _lastTicketingDate; }
            set { _lastTicketingDate = value; }
        }

        private string _pcc;
        public string PCC
        {
            get { return _pcc; }
            set { _pcc = value; }
        }
        private string _offerType = "BOOK";
        public string OfferType
        {
            get { return _offerType; }
            set { _offerType = value; }
        }


        private List<Passenger> _paxes = new List<Passenger>();
        public List<Passenger> Passengers
        {
            get { return _paxes; }
            set { _paxes = value; }
        }

        //private List<FareBasisCodes> _fareBasisCodes = new List<FareBasisCodes>();
        //public List<FareBasisCodes> FareBasisCodes
        //{
        //    get { return _fareBasisCodes; }
        //}
        private List<Sector> _sectors = new List<Sector>();
        public List<Sector> Sectors
        {
            get { return _sectors; }
            set { _sectors = value; }
        }

        private string _key = string.Empty;
        public string Key
        {
            get { return _key; }
            set { _key = value; }

        }

        private string _accCode = string.Empty;
        public string AccCode
        {
            get { return _accCode; }
            set { _accCode = value; }

        }

        private string _supCode = string.Empty;
        public string SupCode
        {
            get { return _supCode; }
            set { _supCode = value; }

        }

        private string _sessionId = string.Empty;
        public string SessionId
        {
            get { return _sessionId; }
            set { _sessionId = value; }

        }

        private string _securityToken = string.Empty;
        public string SecurityToken
        {
            get { return _securityToken; }
            set { _securityToken = value; }

        }

        private XmlNode _warnings;
        public XmlNode Warnings { get; set; }

        public Itinerary() { }

        public MarkupInfo MarkupInfo { get; set; } = new MarkupInfo();

        public Itinerary(SerializationInfo info, StreamingContext context)
        {

            ApproximateBasePrice = info.GetDouble("ApproximateBasePrice");

            ApproximateTotalPrice = info.GetDouble("ApproximateTotalPrice");
            ApproximateCurrency = info.GetString("ApproximateCurrency");


            IndexNumber = info.GetInt16("IndexNumber");

            Currency = info.GetString("Currency");

            FareType = info.GetString("FareType");
            Provider = info.GetString("Provider");
            ValCarrier = info.GetString("ValCarrier");
            RuleName = info.GetString("RuleName");

            LastTicketingDate = info.GetString("LastTicketingDate");
            PCC = info.GetString("PCC");



        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {

            info.AddValue("BaseFare", BaseFare);
            info.AddValue("Taxes", Taxes);

            info.AddValue("ApproximateBasePrice", ApproximateBasePrice);
            info.AddValue("ApproximateTotalPrice", ApproximateTotalPrice);

            info.AddValue("ApproximateCurrency", ApproximateCurrency);
            info.AddValue("IndexNumber", IndexNumber);

            info.AddValue("Currency", Currency);
            info.AddValue("FareType", FareType);

            info.AddValue("Provider", Provider);
            info.AddValue("ValCarrier", ValCarrier);
            info.AddValue("RuleName", RuleName);

            info.AddValue("LastTicketingDate", LastTicketingDate);
            info.AddValue("PCC", PCC);

        }
    }


    [Serializable]
    public class Marketing_Itinerary : ISerializable
    {

        private double _grandtotal = 0;
        public double GrandTotal
        {
            get
            {

                return _grandtotal;
            }
            set { _grandtotal = value; }
        }

        private string _currency = string.Empty;
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        public List<CardCharge> CardCharges { get; set; }

        private string _fareType = string.Empty;
        public string FareType
        {
            get { return _fareType; }
            set { _fareType = value; }
        }
        private int _indexNumber = 0;
        public int IndexNumber
        {
            get { return _indexNumber; }
            set { _indexNumber = value; }
        }
        private string _provider = string.Empty;
        public string Provider
        {
            get { return _provider; }
            set { _provider = value; }
        }
        private string _rulename = string.Empty;
        public string RuleName
        {
            get { return _rulename; }
            set { _rulename = value; }
        }
        private string _valCarrier = string.Empty;
        public string ValCarrier
        {
            get { return _valCarrier; }
            set { _valCarrier = value; }
        }


        private List<Sector> _sectors = new List<Sector>();
        public List<Sector> Sectors
        {
            get { return _sectors; }
            set { _sectors = value; }
        }

        private string _key = string.Empty;
        public string Key
        {
            get { return _key; }
            set { _key = value; }

        }

        private string _landingUrl = string.Empty;
        public string LandingURL
        {
            get { return _landingUrl; }
            set { _landingUrl = value; }

        }

        private XmlNode _warnings;
        public XmlNode Warnings { get; set; }

        public Marketing_Itinerary() { }

        public Marketing_Itinerary(SerializationInfo info, StreamingContext context)
        {


            IndexNumber = info.GetInt16("IndexNumber");

            Currency = info.GetString("Currency");

            FareType = info.GetString("FareType");
            Provider = info.GetString("Provider");
            ValCarrier = info.GetString("ValCarrier");
            RuleName = info.GetString("RuleName");


        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {

            info.AddValue("IndexNumber", IndexNumber);

            info.AddValue("Currency", Currency);
            info.AddValue("FareType", FareType);

            info.AddValue("Provider", Provider);
            info.AddValue("ValCarrier", ValCarrier);
            info.AddValue("RuleName", RuleName);



        }
    }

    [XmlRoot(Namespace = "",
     ElementName = "Itineraries",
     IsNullable = true)]
    public class Marketing_Itineraries
    {
        private List<Marketing_Itinerary> _marketing_Itinerary = new List<Marketing_Itinerary>();


        [XmlElement("Itinerary")]
        public List<Marketing_Itinerary> Items
        {
            get { return _marketing_Itinerary; }
            set { _marketing_Itinerary = value; }
        }


    }


    [Serializable]
    public class FareBasisCodes : ISerializable
    {
        private string _fareBasis = string.Empty;
        public string FareBasis
        {
            get { return _fareBasis; }
            set { _fareBasis = value; }
        }
        private string _airline = string.Empty;
        public string Airline
        {
            get { return _airline; }
            set { _airline = value; }
        }
        private string _paxType = string.Empty;
        public string PaxType
        {
            get { return _paxType; }
            set { _paxType = value; }
        }
        private string _origin = string.Empty;
        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        private string _destination = string.Empty;
        public string Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }
        private string _fareRst = string.Empty;
        public string FareRst
        {
            get { return _fareRst; }
            set { _fareRst = value; }
        }

        public FareBasisCodes() { }
        public FareBasisCodes(SerializationInfo info, StreamingContext context)
        {

            FareBasis = info.GetString("FareBasis");

            Airline = info.GetString("Airline");
            PaxType = info.GetString("PaxType");


            Origin = info.GetString("Origin");

            Destination = info.GetString("Destination");

            FareRst = info.GetString("FareRst");




        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("FareBasis", FareBasis);
            info.AddValue("Airline", Airline);

            info.AddValue("PaxType", PaxType);
            info.AddValue("Origin", Origin);

            info.AddValue("Destination", Destination);
            info.AddValue("FareRst", FareRst);

        }

    }

    [Serializable]
    public class Passenger : ISerializable
    {
        private string _paxType = string.Empty;
        public string PassengerType
        {
            get { return _paxType; }
            set { _paxType = value; }
        }
        private int _noPax = 0;
        public int NoOfPassenger
        {
            get { return _noPax; }
            set { _noPax = value; }
        }

        private double _baseFare = 0;
        public double BaseFare
        {
            get { return _baseFare; }
            set { _baseFare = value; }
        }

        private double _taxes = 0;
        public double Taxes
        {
            get { return _taxes; }
            set { _taxes = value; }
        }

        private double _markUp = 0;
        public double MarkUp
        {
            get { return _markUp; }
            set { _markUp = value; }
        }
        private double _commission = 0;
        public double Commission
        {
            get { return _commission; }
            set { _commission = value; }
        }
        private double _safi = 0;
        public double Safi
        {
            get { return _safi; }
            set { _safi = value; }
        }


        public Passenger() { }

        public Passenger(SerializationInfo info, StreamingContext context)
        {
            PassengerType = info.GetString("PassengerType");
            NoOfPassenger = info.GetInt16("NoOfPassenger");

            BaseFare = info.GetDouble("BaseFare");
            Taxes = info.GetDouble("Taxes");
            MarkUp = info.GetDouble("MarkUp");
            Commission = info.GetDouble("Commission");
            Safi = info.GetDouble("Safi");





        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("PassengerType", PassengerType);
            info.AddValue("NoOfPassenger", NoOfPassenger);

            info.AddValue("BaseFare", BaseFare);
            info.AddValue("Taxes", Taxes);
            info.AddValue("MarkUp", MarkUp);
            info.AddValue("Commission", Commission);
            info.AddValue("Safi", Safi);

        }
    }

    [Serializable]
    public class Sector : ISerializable
    {

        private bool _isConnect = false;
        [XmlAttribute]
        public bool IsConnect
        {
            get { return _isConnect; }
            set { _isConnect = value; }
        }
        private string _airV = string.Empty;
        public string AirV
        {
            get { return _airV; }

            set
            {
                _airV = value;
                _airV = _airV.Trim().ToUpper();


                if (!String.IsNullOrEmpty(_airV))
                {
                    System.Collections.Generic.Dictionary<string, Airline_Dictionary> oAirlines = Airline_Dictionary.Current();
                    if (oAirlines.ContainsKey(_airV))
                    {
                        _airlineName = ((Airline_Dictionary)oAirlines[_airV]).AirlineName;
                    }
                }
            }
        }
        private string _airlineName = string.Empty;
        public string AirlineName
        {
            get { return _airlineName; }
            set { }
        }

        private string _airlineLogoPath = string.Empty;
        public string AirlineLogoPath
        {
            get { return _airlineLogoPath; }
            set { _airlineLogoPath = value; }
        }
        private string _class = string.Empty;
        public string Class
        {
            get { return _class; }
            set { _class = value; }
        }
        private CabinClass _cabinClass = new CabinClass();
        public CabinClass CabinClass
        {
            get { return _cabinClass; }
            set { _cabinClass = value; }

        }
        private int _noSeats = 0;
        public int NoSeats
        {
            get
            {

                string[] classes = this.BookingCodeInfo.Split('|');
                if (classes != null)
                {
                    foreach (string s in classes)
                    {
                        if (s.Contains(this.Class))
                        {
                            if (s.Length > 1)
                            {
                                try { _noSeats = Convert.ToInt16(s.Substring(1, 1)); }
                                catch { }

                            }

                        }

                    }


                }

                return _noSeats;
            }
            set { _noSeats = value; }
        }
        private string _fltNum = string.Empty;
        public string FltNum
        {
            get { return _fltNum; }
            set { _fltNum = value; }
        }
        private Departure _secdeparture = new Departure();
        public Departure Departure
        {
            get { return _secdeparture; }
            set { _secdeparture = value; }

        }
        private Arrival _secarrival = new Arrival();
        public Arrival Arrival
        {
            get { return _secarrival; }
            set { _secarrival = value; }

        }
        private string _equipType = string.Empty;
        public string EquipType
        {
            get { return _equipType; }
            set { _equipType = value; }
        }
        private string _elapsedTime;
        public string ElapsedTime
        {
            get { return _elapsedTime; }
            set { _elapsedTime = value; }
        }
        private string _actualTime;
        public string ActualTime
        {
            get { return _actualTime; }
            set { _actualTime = value; }
        }
        private int _techStopOver = 0;
        public int TechStopOver
        {
            get { return _techStopOver; }
            set { _techStopOver = value; }
        }
        private string _status = string.Empty;
        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }
        private bool _isReturn = false;
        public bool IsReturn
        {
            get { return _isReturn; }
            set { _isReturn = value; }
        }
        private string _optrCarrier = string.Empty;
        public string OptrCarrier
        {
            get { return _optrCarrier; }
            set { _optrCarrier = value; }
        }
        private string _optrCarrierDes = string.Empty;
        public string OptrCarrierDes
        {
            get { return _optrCarrierDes; }
            set { _optrCarrierDes = value; }
        }
        private string _mrktCarrier = string.Empty;
        public string MrktCarrier
        {
            get { return _mrktCarrier; }
            set { _mrktCarrier = value; }
        }
        private string _mrktCarrierDes = string.Empty;
        public string MrktCarrierDes
        {
            get { return _mrktCarrierDes; }
            set { _mrktCarrierDes = value; }
        }
        private string _baggageInfo = string.Empty;
        public string BaggageInfo
        {
            get { return _baggageInfo; }
            set { _baggageInfo = value; }
        }
        private Baggage_Info _baggage_Info = new Baggage_Info();
        public Baggage_Info Baggage_Info
        {
            get
            {

                if (!string.IsNullOrEmpty(this._baggageInfo))
                {
                    string[] baggage = this._baggageInfo.Split(' ');

                    if (baggage[1] == "Kilograms")
                    {
                        _baggage_Info.Kgs = baggage[0];
                        if (_baggage_Info.Kgs == "0")
                        {
                            _baggage_Info.Description = "No check-in baggage included in the fare";
                        }
                        else
                        {
                            _baggage_Info.Description = _baggage_Info.Kgs + " Kgs check-in baggage included in the fare";
                        }

                    }
                    else if (baggage[1] == "Pcs")
                    {
                        _baggage_Info.Pieces = baggage[0];
                        if (_baggage_Info.Pieces == "0")
                        {
                            _baggage_Info.Description = "No check-in baggage included in the fare";
                        }
                        else
                        {
                            _baggage_Info.Description = _baggage_Info.Pieces + " Pieces check-in baggage included in the fare";
                        }
                    }
                }
                return _baggage_Info;
            }

            set { _baggage_Info = value; }

            //get { return _baggage_Info; }
            //set { _baggage_Info = value; }




        }

        private string _transitTime = string.Empty;
        public string TransitTime
        {
            get { return _transitTime; }
            set { _transitTime = value; }
        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _key = string.Empty;
        public string Key
        {
            get { return _key; }
            set { _key = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _distance = string.Empty;
        public string Distance
        {
            get { return _distance; }
            set { _distance = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _eTicket = string.Empty;
        public string ETicket
        {
            get { return _eTicket; }
            set { _eTicket = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _changeOfPlane = string.Empty;
        public string ChangeOfPlane
        {
            get { return _changeOfPlane; }
            set { _changeOfPlane = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _participantLevel = string.Empty;
        public string ParticipantLevel
        {
            get { return _participantLevel; }
            set { _participantLevel = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private bool _optionalServicesIndicator = false;
        public bool OptionalServicesIndicator
        {
            get { return _optionalServicesIndicator; }
            set { _optionalServicesIndicator = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _availabilitySource = string.Empty;
        public string AvailabilitySource
        {
            get { return _availabilitySource; }
            set { _availabilitySource = value; }

        }

        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _group = string.Empty;
        public string Group
        {
            get { return _group; }
            set { _group = value; }

        }


        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _linkAvailability = string.Empty;
        public string LinkAvailability
        {
            get { return _linkAvailability; }
            set { _linkAvailability = value; }

        }



        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _polledAvailabilityOption = string.Empty;
        public string PolledAvailabilityOption
        {
            get { return _polledAvailabilityOption; }
            set { _polledAvailabilityOption = value; }

        }


        /// <summary>
        /// This property specially used by UAPI
        /// </summary>
        private string _bookingCodeInfo = string.Empty;
        public string BookingCodeInfo
        {
            get { return _bookingCodeInfo; }
            set { _bookingCodeInfo = value; }

        }

        private string _fareBasisCode = string.Empty;
        public string FareBasisCode
        {
            get { return _fareBasisCode; }
            set { _fareBasisCode = value; }

        }



        public Sector() { }

        public Sector(SerializationInfo info, StreamingContext context)
        {

            AirV = info.GetString("AirV");
            AirlineLogoPath = info.GetString("AirlineLogoPath");
            Class = info.GetString("Class");
            NoSeats = info.GetInt16("NoSeats");
            FltNum = info.GetString("FltNum");
            EquipType = info.GetString("EquipType");
            ElapsedTime = info.GetString("ElapsedTime");
            ActualTime = info.GetString("ActualTime");
            TechStopOver = info.GetInt16("TechStopOver");
            Status = info.GetString("Status");
            IsReturn = info.GetBoolean("IsReturn");
            OptrCarrier = info.GetString("OptrCarrier");
            OptrCarrierDes = info.GetString("OptrCarrierDes");
            MrktCarrier = info.GetString("MrktCarrier");
            MrktCarrierDes = info.GetString("MrktCarrierDes");
            BaggageInfo = info.GetString("BaggageInfo");
            TransitTime = info.GetString("TransitTime");
            Key = info.GetString("Key");
            Distance = info.GetString("Distance");
            ETicket = info.GetString("ETicket");
            ChangeOfPlane = info.GetString("ChangeOfPlane");
            ParticipantLevel = info.GetString("ParticipantLevel");
            OptionalServicesIndicator = info.GetBoolean("OptionalServicesIndicator");
            AvailabilitySource = info.GetString("AvailabilitySource");
            Class = info.GetString("Key");
            Group = info.GetString("Group");
            LinkAvailability = info.GetString("LinkAvailability");
            PolledAvailabilityOption = info.GetString("PolledAvailabilityOption");
            BookingCodeInfo = info.GetString("BookingCodeInfo");
            FareBasisCode = info.GetString("FareBasisCode");

        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("AirV", AirV);
            info.AddValue("AirlineName", AirlineName);
            info.AddValue("AirlineLogoPath", AirlineLogoPath);
            info.AddValue("Class", Class);
            info.AddValue("NoSeats", NoSeats);
            info.AddValue("FltNum", FltNum);
            info.AddValue("EquipType", EquipType);
            info.AddValue("ElapsedTime", ElapsedTime);
            info.AddValue("ActualTime", ActualTime);
            info.AddValue("Status", Status);
            info.AddValue("TechStopOver", TechStopOver);
            info.AddValue("IsReturn", IsReturn);
            info.AddValue("OptrCarrier", OptrCarrier);
            info.AddValue("OptrCarrierDes", OptrCarrierDes);
            info.AddValue("MrktCarrier", MrktCarrier);
            info.AddValue("MrktCarrierDes", MrktCarrierDes);
            info.AddValue("BaggageInfo", BaggageInfo);
            info.AddValue("TransitTime", TransitTime);
            info.AddValue("Key", Key);
            info.AddValue("Distance", Distance);
            info.AddValue("ETicket", ETicket);
            info.AddValue("TechStopOver", TechStopOver);
            info.AddValue("ChangeOfPlane", ChangeOfPlane);
            info.AddValue("ParticipantLevel", ParticipantLevel);
            info.AddValue("OptionalServicesIndicator", OptionalServicesIndicator);
            info.AddValue("AvailabilitySource", AvailabilitySource);
            info.AddValue("Group", Group);

            info.AddValue("LinkAvailability", LinkAvailability);
            info.AddValue("PolledAvailabilityOption", PolledAvailabilityOption);
            info.AddValue("BookingCodeInfo", BookingCodeInfo);
            info.AddValue("FareBasisCode", FareBasisCode);


        }

    }


    [Serializable]
    public class CurrencyExchange : ISerializable
    {
        private string _baseCurrency = string.Empty;

        [XmlAttribute]
        public string BaseCurrency
        {
            get { return _baseCurrency; }
            set { _baseCurrency = value; }
        }

        private string _requestedCurrency = string.Empty;
        [XmlAttribute]
        public string RequestedCurrency
        {
            get { return _requestedCurrency; }
            set { _requestedCurrency = value; }
        }

        private Decimal _exchangeRate = 1;
        [XmlAttribute]
        public Decimal ExchangeRate
        {
            get { return _exchangeRate; }
            set { _exchangeRate = value; }
        }


        public CurrencyExchange() { }
        public CurrencyExchange(SerializationInfo info, StreamingContext context)
        {

            BaseCurrency = info.GetString("BaseCurrency");

            RequestedCurrency = info.GetString("RequestedCurrency");
            ExchangeRate = info.GetDecimal("ExchangeRate");




        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("BaseCurrency", BaseCurrency);
            info.AddValue("RequestedCurrency", RequestedCurrency);
            info.AddValue("ExchangeRate", ExchangeRate);


        }

    }

    [Serializable]
    public class PassengerDetail : ISerializable
    {
        private string _paxType = string.Empty;
        public string PassengerType
        {
            get { return _paxType; }
            set { _paxType = value; }
        }

        private string _paxTitle = string.Empty;
        public string Title
        {
            get { return _paxTitle; }
            set { _paxTitle = value; }
        }


        private string _paxFirstName = string.Empty;
        public string FirstName
        {
            get { return _paxFirstName; }
            set { _paxFirstName = value; }
        }

        private string _paxLastName = string.Empty;
        public string LastName
        {
            get { return _paxLastName; }
            set { _paxLastName = value; }
        }

        private string _paxDOB = string.Empty;
        public string DOB
        {
            get { return _paxDOB; }
            set { _paxDOB = value; }
        }




        public PassengerDetail() { }

        public PassengerDetail(SerializationInfo info, StreamingContext context)
        {
            PassengerType = info.GetString("Title");
            PassengerType = info.GetString("PassengerType");
            PassengerType = info.GetString("FirstName");
            PassengerType = info.GetString("LastName");
            PassengerType = info.GetString("DOB");


        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Title", Title);
            info.AddValue("PassengerType", PassengerType);
            info.AddValue("FirstName", FirstName);
            info.AddValue("LastName", LastName);
            info.AddValue("DOB", DOB);


        }
    }

    [Serializable]
    public class Baggage_Info : ISerializable
    {
        private string _kgs = null;
        //  [XmlElement("Kgs", IsNullable = false,Namespace = "")]
        public string Kgs
        {
            get { return _kgs; }
            set { _kgs = value; }
        }

        private string _pieces = null;
        // [XmlElement("Kgs", IsNullable = false, Namespace = "")]
        public string Pieces
        {
            get { return _pieces; }
            set { _pieces = value; }
        }

        private double _price = 0;

        public double Price
        {
            get
            {

                return this._price;
            }

            set { this._price = value; }

        }

        private string _description = string.Empty;

        public string Description
        {
            get
            {

                return this._description;
            }

            set { this._description = value; }

        }



        public Baggage_Info() { }
        public Baggage_Info(SerializationInfo info, StreamingContext context)
        {

            Pieces = info.GetString("Pieces");
            Kgs = info.GetString("Kgs");

            Price = info.GetDouble("Price");
            Kgs = info.GetString("Description");

        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Pieces", Pieces);
            info.AddValue("Kgs", Kgs);
            info.AddValue("Price", Price);
            info.AddValue("Description", Description);
        }
    }

    public class CardCharge
    {
        public string CardType { get; set; }
        public int ChargesInPercent { get; set; }
    }
    public class MarkupInfo
    {
        public AdultMarkupInfo AdultMarkupInfo { get; set; }
        public ChildMarkupInfo ChildMarkupInfo { get; set; }
        public InfantMarkupInfo InfantMarkupInfo { get; set; }
        public string Airline { get;set; }
        public string Class { get;set; }
        public string CabinClass { get;set; }
    }
    
    public class AdultMarkupInfo
    {
        public string CommisionType { get; set; }
        public string BaseFare { get; set; }
        public string Tax { get; set; }
        public string CommisionValue { get; set; }
        public string MarkupType { get; set; }
        public string MarkupValue { get; set; }
        public string RuleName { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string NoOfPassanger { get; set; }
        public string CalculatedMarkupValue { get; set; }
    }
    public class ChildMarkupInfo
    {
        public string CommisionType { get; set; }
        public string BaseFare { get; set; }
        public string Tax { get; set; }
        public string CommisionValue { get; set; }
        public string MarkupType { get; set; }
        public string MarkupValue { get; set; }
        public string RuleName { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string NoOfPassanger { get; set; }
        public string CalculatedMarkupValue { get; set; }
    }
    public class InfantMarkupInfo
    {
        public string CommisionType { get; set; }
        public string BaseFare { get; set; }
        public string Tax { get; set; }
        public string CommisionValue { get; set; }
        public string MarkupType { get; set; }
        public string MarkupValue { get; set; }
        public string RuleName { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string NoOfPassanger { get; set; }
        public string CalculatedMarkupValue { get; set; }
    }
}
