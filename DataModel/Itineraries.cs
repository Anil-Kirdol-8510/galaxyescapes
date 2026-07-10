using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DataModel
{
    [XmlRoot("Itineraries")]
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
                _basefare = (this.AdultInfo.NoAdult * this.AdultInfo.AdtBFare) +
                    (this.ChildInfo.NoChild * this.ChildInfo.ChdBFare) +
                    (this.InfantInfo.NoInfant * this.InfantInfo.InfBFare);

                //set ApproximateBasePrice by default equally; it can change by its property if not equal.
                _approximateBasePrice = _basefare;

                return _basefare;
            }
            set { _basefare = value; }


        }
        private double _taxes = 0;

        public double Taxes
        {
            get
            {
                _taxes = (this.AdultInfo.NoAdult * this.AdultInfo.AdTax) +
                    (this.ChildInfo.NoChild * this.ChildInfo.CHTax) +
                    (this.InfantInfo.NoInfant * this.InfantInfo.InTax);
                return _taxes;
            }
            set { _taxes = value; }

        }
        private double _totalPrice = 0;
        public double TotalPrice
        {
            get
            {
                _totalPrice = this.BaseFare + this.Taxes;

                //set ApproximateTotalPrice by default equally; it can change by its property if not equal.
                _approximateTotalPrice = _totalPrice;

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

        private string _approximateCurrency = string.Empty;
        public string ApproximateCurrency
        {
            get { return _approximateCurrency; }
            set { _approximateCurrency = value; }
        }
        public string ApproximateCurrencySymble
        {
            get
            {


                return getCurrencySymble(_approximateCurrency);
            }
            set { _approximateCurrency = value; }

        }
        private string _RuleName = string.Empty;
        public string RuleName
        {
            get { return _RuleName; }
            set { _RuleName = value; }
        }

        private CurrencyExchange _currencyExchnage = new CurrencyExchange();
        public CurrencyExchange CurrencyExchange
        {
            get { return _currencyExchnage; }
            set { _currencyExchnage = value; }
        }


        private double _markUp = 0;
        public double MarkUp
        {
            get
            {
                _markUp = (this.AdultInfo.NoAdult * this.AdultInfo.MarkUp) +
                    (this.ChildInfo.NoChild * this.ChildInfo.MarkUp) +
                    (this.InfantInfo.NoInfant * this.InfantInfo.MarkUp);
                return _markUp;
            }
            set { }

        }
        private double _commission = 0;
        public double Commission
        {
            get
            {
                _commission = (this.AdultInfo.NoAdult * this.AdultInfo.Commission) +
                    (this.ChildInfo.NoChild * this.ChildInfo.Commission) +
                    (this.InfantInfo.NoInfant * this.InfantInfo.Commission);
                return _commission;
            }
            set { }
        }
        private double _safi = 0;
        public double Safi
        {
            get
            {
                _safi = (this.AdultInfo.NoAdult * this.AdultInfo.Safi) +
                    (this.ChildInfo.NoChild * this.ChildInfo.Safi) +
                    (this.InfantInfo.NoInfant * this.InfantInfo.Safi);
                return _safi;
            }
            set { }
        }
        private bool _brb;
        public bool BRB
        {

            get { return _brb; }
            set { _brb = value; }

        }
        private double _brbCharges;
        public double BRB_Charges
        {

            get { return _brbCharges; }
            set { _brbCharges = value; }

        }
        private double _grandtotal = 0;
        public double GrandTotal
        {
            get
            {
                _grandtotal = this.BaseFare + this.Taxes + this.MarkUp + this.Commission + this.Safi;
                return _grandtotal;
            }
            set { }
        }
        private string _currency = string.Empty;
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }
        public string CurrencySymble
        {
            get
            {
                return getCurrencySymble(_currency);
            }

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

        private AdultDetails _adult = new AdultDetails();
        public AdultDetails AdultInfo
        {
            get { return _adult; }
            set { _adult = value; }
        }
        private ChildDetails _child = new ChildDetails();
        public ChildDetails ChildInfo
        {
            get { return _child; }
            set { _child = value; }
        }
        private InfantDetails _infant = new InfantDetails();
        public InfantDetails InfantInfo
        {
            get { return _infant; }
            set { _infant = value; }
        }
        private List<FareBasisCodes> _fareBasisCodes = new List<FareBasisCodes>();
        public List<FareBasisCodes> FareBasisCodes
        {
            get { return _fareBasisCodes; }
        }
        private List<Itinerary_Sector> _sectors = new List<Itinerary_Sector>();
        public List<Itinerary_Sector> Sectors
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
        private MarkupInfo _MarkupInfo = new MarkupInfo();
        public MarkupInfo MarkupInfo
        {
            get { return _MarkupInfo; }
            set { _MarkupInfo = value; }
        }
        //public MarkupInfo _MarkupInfo { get; set; } = new MarkupInfo();
        //public MarkupInfo MarkupInfo
        //{
        //    get { return _MarkupInfo; }
        //    set { _MarkupInfo = value; }
        //}
        public Itinerary() { }

        public Itinerary(SerializationInfo info, StreamingContext context)
        {

            ApproximateBasePrice = info.GetDouble("ApproximateBasePrice");
            TotalPrice = info.GetDouble("TotalPrice");
            ApproximateTotalPrice = info.GetDouble("ApproximateTotalPrice");
            
            ApproximateCurrency = info.GetString("ApproximateCurrency");


            IndexNumber = info.GetInt16("IndexNumber");

            Currency = info.GetString("Currency");
            RuleName = info.GetString("RuleName");
            FareType = info.GetString("FareType");
            Provider = info.GetString("Provider");
            ValCarrier = info.GetString("ValCarrier");
            ApproximateCurrencySymble = info.GetString("ApproximateCurrencySymble");

            LastTicketingDate = info.GetString("LastTicketingDate");
            PCC = info.GetString("PCC");
            OfferType = info.GetString("OfferType");



        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {

            info.AddValue("BaseFare", BaseFare);
            info.AddValue("Taxes", Taxes);
            info.AddValue("TotalPrice", TotalPrice);
            info.AddValue("ApproximateBasePrice", ApproximateBasePrice);
            info.AddValue("ApproximateTotalPrice", ApproximateTotalPrice);
            

            info.AddValue("ApproximateCurrency", ApproximateCurrency);
            info.AddValue("ApproximateCurrencySymble", ApproximateCurrencySymble);
            info.AddValue("CurrencyExchange", CurrencyExchange);
            info.AddValue("MarkUp", MarkUp);
            info.AddValue("Commission", Commission);
            

            info.AddValue("Safi", Safi);
            info.AddValue("BRB", BRB);
            info.AddValue("BRB_Charges", BRB_Charges);
            info.AddValue("GrandTotal", GrandTotal);
            info.AddValue("Currency", Currency);
            info.AddValue("CurrencySymble", CurrencySymble);
            info.AddValue("FareType", FareType);
            info.AddValue("IndexNumber", IndexNumber);
            info.AddValue("Provider", Provider);
            info.AddValue("ValCarrier", ValCarrier);

            info.AddValue("LastTicketingDate", LastTicketingDate);
            info.AddValue("PCC", PCC);
            info.AddValue("OfferType", OfferType);
            info.AddValue("AdultInfo", AdultInfo);
            info.AddValue("ChildInfo", ChildInfo);
            info.AddValue("InfantInfo", InfantInfo);
            info.AddValue("FareBasisCodes", FareBasisCodes);
            info.AddValue("Sectors", Sectors);
            info.AddValue("Key", Key);
            info.AddValue("RuleName", RuleName);
            info.AddValue("MarkupInfo", MarkupInfo);

        }

        private string getCurrencySymble(string currencyCode)
        {
            string symble = string.Empty;
            switch (currencyCode.ToUpper())
            {
                case "GBP":
                    symble = "£";
                    break;
                case "USD":
                    symble = "$";
                    break;
                case "INR":
                    symble = "₹";
                    break;
                case "EUR":
                    symble = "€";
                    break;

                case "CAD":
                    symble = "C$";
                    break;
                case "ARS":
                    symble = "AR$";
                    break;
                case "MXN":
                    symble = "MX$";
                    break;

            }
            return symble;


        }

    }
    public class MarkupInfo
    {
        public AdultMarkupInfo AdultMarkupInfo { get; set; }
        public ChildMarkupInfo ChildMarkupInfo { get; set; }
        public InfantMarkupInfo InfantMarkupInfo { get; set; }
        public string Airline { get; set; }
        public string Class { get; set; }
        public string CabinClass { get; set; }
    }

    public class AdultMarkupInfo
    {
        public string CommisionType { get; set; }
        public string CommisionValue { get; set; }
        public string BaseFare { get; set; }
        public string Tax { get; set; }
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
        public string CommisionValue { get; set; }
        public string BaseFare { get; set; }
        public string Tax { get; set; }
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
        public string CommisionValue { get; set; }
        public string BaseFare { get; set; }
        public string Tax { get; set; }
        public string MarkupType { get; set; }
        public string MarkupValue { get; set; }
        public string RuleName { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string NoOfPassanger { get; set; }
        public string CalculatedMarkupValue { get; set; }
    }
    [Serializable]
    public class AdultDetails : ISerializable
    {
        private int _noAdult = 0;
        public int NoAdult
        {
            get { return _noAdult; }
            set { _noAdult = value; }
        }
        private double _adTax = 0;
        public double AdTax
        {
            get { return _adTax; }
            set { _adTax = value; }
        }
        private double _adtBFare = 0;
        public double AdtBFare
        {
            get { return _adtBFare; }
            set { _adtBFare = value; }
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

        public AdultDetails() { }

        public AdultDetails(SerializationInfo info, StreamingContext context)
        {

            NoAdult = info.GetInt16("NoAdult");

            AdtBFare = info.GetDouble("AdtBFare");
            AdTax = info.GetDouble("AdTax");


            MarkUp = info.GetDouble("MarkUp");

            Commission = info.GetDouble("Commission");

            Safi = info.GetDouble("Safi");




        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("NoAdult", NoAdult);
            info.AddValue("AdtBFare", AdtBFare);

            info.AddValue("AdTax", AdTax);
            info.AddValue("MarkUp", MarkUp);

            info.AddValue("Commission", Commission);
            info.AddValue("Safi", Safi);

        }
    }

    [Serializable]
    public class ChildDetails : ISerializable
    {
        private int _noChild = 0;
        public int NoChild
        {
            get { return _noChild; }
            set { _noChild = value; }
        }
        private double _chTax = 0;
        public double CHTax
        {
            get { return _chTax; }
            set { _chTax = value; }
        }
        private double _chdBFare = 0;
        public double ChdBFare
        {
            get { return _chdBFare; }
            set { _chdBFare = value; }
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

        public ChildDetails() { }

        public ChildDetails(SerializationInfo info, StreamingContext context)
        {

            NoChild = info.GetInt16("NoChild");

            ChdBFare = info.GetDouble("ChdBFare");
            CHTax = info.GetDouble("CHTax");


            MarkUp = info.GetDouble("MarkUp");

            Commission = info.GetDouble("Commission");

            Safi = info.GetDouble("Safi");




        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("NoChild", NoChild);
            info.AddValue("ChdBFare", ChdBFare);

            info.AddValue("CHTax", CHTax);
            info.AddValue("MarkUp", MarkUp);

            info.AddValue("Commission", Commission);
            info.AddValue("Safi", Safi);

        }
    }

    [Serializable]
    public class InfantDetails : ISerializable
    {
        private int _noInfant = 0;
        public int NoInfant
        {
            get { return _noInfant; }
            set { _noInfant = value; }
        }
        private double _inTax = 0;
        public double InTax
        {
            get { return _inTax; }
            set { _inTax = value; }
        }
        private double _infBFare = 0;
        public double InfBFare
        {
            get { return _infBFare; }
            set { _infBFare = value; }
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

        public InfantDetails() { }

        public InfantDetails(SerializationInfo info, StreamingContext context)
        {

            NoInfant = info.GetInt16("NoInfant");

            InfBFare = info.GetDouble("InfBFare");
            InTax = info.GetDouble("InTax");


            MarkUp = info.GetDouble("MarkUp");

            Commission = info.GetDouble("Commission");

            Safi = info.GetDouble("Safi");




        }
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("NoInfant", NoInfant);
            info.AddValue("InfBFare", InfBFare);

            info.AddValue("InTax", InTax);
            info.AddValue("MarkUp", MarkUp);

            info.AddValue("Commission", Commission);
            info.AddValue("Safi", Safi);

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
    public class Itinerary_Sector //: ISerializable
    {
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
            set { _airlineName = value; }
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
            get { return _noSeats; }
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

        public Itinerary_Sector() { }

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
    public class CabinClass
    {

        private string _cabinClassCode;
        public string Code
        {
            get { return _cabinClassCode; }
            set { _cabinClassCode = value; }
        }


        private string _cabinClassName;
        public string Name
        {
            get { return _cabinClassName; }
            set { _cabinClassName = value; }
        }



    }


}
