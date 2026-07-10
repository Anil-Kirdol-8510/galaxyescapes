using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ct.Models
{



    [Serializable]
    public class MetaMaster_Dictionary : ISerializable
    {


        private int _id;
        public int id
        {
            get { return _id; }
            set { _id = value; }

        }


        private string _ActionType;
        public string ActionType
        {
            get { return _ActionType; }
            set { _ActionType = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private string _Value;
        public string Value
        {
            get { return _Value; }
            set { _Value = value; }
        }

        private string _ModifiedBy;
        public string ModifiedBy
        {
            get { return _ModifiedBy; }
            set { _ModifiedBy = value; }
        }
        private DateTime _ModifiedOn;
        public DateTime ModifiedOn
        {
            get { return _ModifiedOn; }
            set { _ModifiedOn = value; }
        }
        private string _Applicablefor;
        public string Applicablefor
        {
            get { return _Applicablefor; }
            set { _Applicablefor = value; }
        }
        public static System.Collections.Generic.List<MetaMaster_Dictionary> Current()
        {
            System.Collections.Generic.List<MetaMaster_Dictionary> Master = Caching.GetMetaMasterControl();

            return Master;
        }
        public MetaMaster_Dictionary() { }

        public MetaMaster_Dictionary(SerializationInfo info, StreamingContext context)
        {

            id = info.GetInt32("id");
            ActionType = info.GetString("ActionType");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("id", id);
            info.AddValue("ActionType", ActionType);
            info.AddValue("Status", Status);
            info.AddValue("Value", Value);
            info.AddValue("ModifiedBy", ModifiedBy);
            info.AddValue("ModifiedOn", ModifiedOn);
            info.AddValue("Applicablefor", Applicablefor);
        }
    }

    [Serializable]
    public class MetaMasterUS_Dictionary : ISerializable
    {


        private int _id;
        public int id
        {
            get { return _id; }
            set { _id = value; }

        }


        private string _ActionType;
        public string ActionType
        {
            get { return _ActionType; }
            set { _ActionType = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private string _Value;
        public string Value
        {
            get { return _Value; }
            set { _Value = value; }
        }

        private string _ModifiedBy;
        public string ModifiedBy
        {
            get { return _ModifiedBy; }
            set { _ModifiedBy = value; }
        }
        private DateTime _ModifiedOn;
        public DateTime ModifiedOn
        {
            get { return _ModifiedOn; }
            set { _ModifiedOn = value; }
        }
        private string _Applicablefor;
        public string Applicablefor
        {
            get { return _Applicablefor; }
            set { _Applicablefor = value; }
        }
        public static System.Collections.Generic.List<MetaMasterUS_Dictionary> Current()
        {
            System.Collections.Generic.List<MetaMasterUS_Dictionary> Master = Caching.GetMetaMasterUSControl();

            return Master;
        }
        public MetaMasterUS_Dictionary() { }

        public MetaMasterUS_Dictionary(SerializationInfo info, StreamingContext context)
        {

            id = info.GetInt32("id");
            ActionType = info.GetString("ActionType");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("id", id);
            info.AddValue("ActionType", ActionType);
            info.AddValue("Status", Status);
            info.AddValue("Value", Value);
            info.AddValue("ModifiedBy", ModifiedBy);
            info.AddValue("ModifiedOn", ModifiedOn);
            info.AddValue("Applicablefor", Applicablefor);
        }
    }

    [Serializable]
    public class MetaMasterCA_Dictionary : ISerializable
    {


        private int _id;
        public int id
        {
            get { return _id; }
            set { _id = value; }

        }


        private string _ActionType;
        public string ActionType
        {
            get { return _ActionType; }
            set { _ActionType = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private string _Value;
        public string Value
        {
            get { return _Value; }
            set { _Value = value; }
        }

        private string _ModifiedBy;
        public string ModifiedBy
        {
            get { return _ModifiedBy; }
            set { _ModifiedBy = value; }
        }
        private DateTime _ModifiedOn;
        public DateTime ModifiedOn
        {
            get { return _ModifiedOn; }
            set { _ModifiedOn = value; }
        }
        private string _Applicablefor;
        public string Applicablefor
        {
            get { return _Applicablefor; }
            set { _Applicablefor = value; }
        }
        public static System.Collections.Generic.List<MetaMasterCA_Dictionary> Current()
        {
            System.Collections.Generic.List<MetaMasterCA_Dictionary> Master = Caching.GetMetaMasterCAControl();

            return Master;
        }
        public MetaMasterCA_Dictionary() { }

        public MetaMasterCA_Dictionary(SerializationInfo info, StreamingContext context)
        {

            id = info.GetInt32("id");
            ActionType = info.GetString("ActionType");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("id", id);
            info.AddValue("ActionType", ActionType);
            info.AddValue("Status", Status);
            info.AddValue("Value", Value);
            info.AddValue("ModifiedBy", ModifiedBy);
            info.AddValue("ModifiedOn", ModifiedOn);
            info.AddValue("Applicablefor", Applicablefor);
        }
    }

    [Serializable]
    public class routelist_Dictionary : ISerializable
    {


        private int _RID;
        public int RID
        {
            get { return _RID; }
            set { _RID = value; }

        }


        private string _Company_Id;
        public string Company_Id
        {
            get { return _Company_Id; }
            set { _Company_Id = value; }
        }
        private string _Camp_ID;
        public string Camp_ID
        {
            get { return _Camp_ID; }
            set { _Camp_ID = value; }
        }



        private string _Origin_list;
        public string Origin_list
        {
            get { return _Origin_list; }
            set { _Origin_list = value; }
        }
        private string _Destination_list;
        public string Destination_list
        {
            get { return _Destination_list; }
            set { _Destination_list = value; }
        }


        public static System.Collections.Generic.List<routelist_Dictionary> Current()
        {
            System.Collections.Generic.List<routelist_Dictionary> Master = Caching.Getroutelist();

            return Master;
        }
        public routelist_Dictionary() { }

        public routelist_Dictionary(SerializationInfo info, StreamingContext context)
        {

            RID = info.GetInt32("RID");
            Company_Id = info.GetString("Company_Id");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("RID", RID);
            info.AddValue("Company_Id", Company_Id);
            info.AddValue("Camp_ID", Camp_ID);
            info.AddValue("Origin_list", Origin_list);
            info.AddValue("Destination_list", Destination_list);

        }
    }

    [Serializable]
    public class routelistUS_Dictionary : ISerializable
    {


        private int _RID;
        public int RID
        {
            get { return _RID; }
            set { _RID = value; }

        }


        private string _Company_Id;
        public string Company_Id
        {
            get { return _Company_Id; }
            set { _Company_Id = value; }
        }
        private string _Camp_ID;
        public string Camp_ID
        {
            get { return _Camp_ID; }
            set { _Camp_ID = value; }
        }



        private string _Origin_list;
        public string Origin_list
        {
            get { return _Origin_list; }
            set { _Origin_list = value; }
        }
        private string _Destination_list;
        public string Destination_list
        {
            get { return _Destination_list; }
            set { _Destination_list = value; }
        }


        public static System.Collections.Generic.List<routelistUS_Dictionary> Current()
        {
            System.Collections.Generic.List<routelistUS_Dictionary> Master = Caching.GetroutelistUS();

            return Master;
        }
        public routelistUS_Dictionary() { }

        public routelistUS_Dictionary(SerializationInfo info, StreamingContext context)
        {

            RID = info.GetInt32("RID");
            Company_Id = info.GetString("Company_Id");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("RID", RID);
            info.AddValue("Company_Id", Company_Id);
            info.AddValue("Camp_ID", Camp_ID);
            info.AddValue("Origin_list", Origin_list);
            info.AddValue("Destination_list", Destination_list);

        }
    }

    [Serializable]
    public class routelistCA_Dictionary : ISerializable
    {


        private int _RID;
        public int RID
        {
            get { return _RID; }
            set { _RID = value; }

        }


        private string _Company_Id;
        public string Company_Id
        {
            get { return _Company_Id; }
            set { _Company_Id = value; }
        }
        private string _Camp_ID;
        public string Camp_ID
        {
            get { return _Camp_ID; }
            set { _Camp_ID = value; }
        }



        private string _Origin_list;
        public string Origin_list
        {
            get { return _Origin_list; }
            set { _Origin_list = value; }
        }
        private string _Destination_list;
        public string Destination_list
        {
            get { return _Destination_list; }
            set { _Destination_list = value; }
        }


        public static System.Collections.Generic.List<routelistCA_Dictionary> Current()
        {
            System.Collections.Generic.List<routelistCA_Dictionary> Master = Caching.GetroutelistCA();

            return Master;
        }
        public routelistCA_Dictionary() { }

        public routelistCA_Dictionary(SerializationInfo info, StreamingContext context)
        {

            RID = info.GetInt32("RID");
            Company_Id = info.GetString("Company_Id");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("RID", RID);
            info.AddValue("Company_Id", Company_Id);
            info.AddValue("Camp_ID", Camp_ID);
            info.AddValue("Origin_list", Origin_list);
            info.AddValue("Destination_list", Destination_list);

        }
    }
    [Serializable]
    public class TravelRules_Dictionary : ISerializable
    {


        private int _Ruleid;
        public int Ruleid
        {
            get { return _Ruleid; }
            set { _Ruleid = value; }

        }


        private string _origin;
        public string origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        private string _destination;
        public string destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        private string _Airline;
        public string Airline
        {
            get { return _Airline; }
            set { _Airline = value; }
        }
        private string _CabinClass;
        public string CabinClass
        {
            get { return _CabinClass; }
            set { _CabinClass = value; }
        }
        private string _JourneyType;
        public string JourneyType
        {
            get { return _JourneyType; }
            set { _JourneyType = value; }
        }
        private string _Class;
        public string Class
        {
            get { return _Class; }
            set { _Class = value; }
        }
        private string _Supplier;
        public string Supplier
        {
            get { return _Supplier; }
            set { _Supplier = value; }
        }
        private string _PaxType;
        public string PaxType
        {
            get { return _PaxType; }
            set { _PaxType = value; }
        }
        private string _MarkType;
        public string MarkType
        {
            get { return _MarkType; }
            set { _MarkType = value; }
        }
        private string _MarkUp;
        public string MarkUp
        {
            get { return _MarkUp; }
            set { _MarkUp = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private DateTime _TravelDateFrom;
        public DateTime TravelDateFrom
        {
            get { return _TravelDateFrom; }
            set { _TravelDateFrom = value; }
        }

        private DateTime _TravelDateTo;
        public DateTime TravelDateTo
        {
            get { return _TravelDateTo; }
            set { _TravelDateTo = value; }
        }
        private DateTime _SaleDateFrom;
        public DateTime SaleDateFrom
        {
            get { return _SaleDateFrom; }
            set { _SaleDateFrom = value; }
        }

        private DateTime _SaleDateTo;
        public DateTime SaleDateTo
        {
            get { return _SaleDateTo; }
            set { _SaleDateTo = value; }
        }
        private DateTime _BlockODateFrom;
        public DateTime BlockODateFrom
        {
            get { return _BlockODateFrom; }
            set { _BlockODateFrom = value; }
        }
        private DateTime _BlockODateTo;
        public DateTime BlockODateTo
        {
            get { return _BlockODateTo; }
            set { _BlockODateTo = value; }
        }
        private DateTime _BlockIDateFrom;
        public DateTime BlockIDateFrom
        {
            get { return _BlockIDateFrom; }
            set { _BlockIDateFrom = value; }
        }
        private DateTime _BlockIDateTo;
        public DateTime BlockIDateTo
        {
            get { return _BlockIDateTo; }
            set { _BlockIDateTo = value; }
        }


        private string _Direct;
        public string Direct
        {
            get { return _Direct; }
            set { _Direct = value; }
        }
        private int _MinDays;
        public int MinDays
        {
            get { return _MinDays; }
            set { _MinDays = value; }
        }
        private int _MaxDays;
        public int MaxDays
        {
            get { return _MaxDays; }
            set { _MaxDays = value; }
        }
        private int _AdvanceDays;
        public int AdvanceDays
        {
            get { return _AdvanceDays; }
            set { _AdvanceDays = value; }
        }
        private bool _IsPay;
        public bool IsPay
        {
            get { return _IsPay; }
            set { _IsPay = value; }
        }
        private int _MarkApplicable2;
        public int MarkApplicable2
        {
            get { return _MarkApplicable2; }
            set { _MarkApplicable2 = value; }
        }
        private string _Company;
        public string Company
        {
            get { return _Company; }
            set { _Company = value; }
        }
        private string _RAirline;
        public string RAirline
        {
            get { return _RAirline; }
            set { _RAirline = value; }
        }
        private string _PAirline;
        public string PAirline
        {
            get { return _PAirline; }
            set { _PAirline = value; }
        }
        private string _PClass;
        public string PClass
        {
            get { return _PClass; }
            set { _PClass = value; }
        }
        private int _Stops;
        public int Stops
        {
            get { return _Stops; }
            set { _Stops = value; }
        }

        private string _TTime;
        public string TTime
        {
            get { return _TTime; }
            set { _TTime = value; }
        }
        private string _UpdateBy;
        public string UpdateBy
        {
            get { return _UpdateBy; }
            set { _UpdateBy = value; }
        }
        private string _RemarksMarkup;
        public string RemarksMarkup
        {
            get { return _RemarksMarkup; }
            set { _RemarksMarkup = value; }
        }

        private int _PaxCount;
        public int PaxCount
        {
            get { return _PaxCount; }
            set { _PaxCount = value; }
        }
        private string _CampId;
        public string CampId
        {
            get { return _CampId; }
            set { _CampId = value; }
        }
        private string _AddOnMarkUp;
        public string AddOnMarkUp
        {
            get { return _AddOnMarkUp; }
            set { _AddOnMarkUp = value; }
        }
        private string _RestrictedClass;
        public string RestrictedClass
        {
            get { return _RestrictedClass; }
            set { _RestrictedClass = value; }
        }
        private string _Minimum_amount;
        public string Minimum_amount
        {
            get { return _Minimum_amount; }
            set { _Minimum_amount = value; }
        }
        private string _ClassIB;
        public string ClassIB
        {
            get { return _ClassIB; }
            set { _ClassIB = value; }
        }
        private string _RuleName;
        public string RuleName
        {
            get { return _RuleName; }
            set { _RuleName = value; }
        }

        private string _ADT;
        public string ADT
        {
            get { return _ADT; }
            set { _ADT = value; }
        }
        private string _CHD;
        public string CHD
        {
            get { return _CHD; }
            set { _CHD = value; }
        }
        private string _INF;
        public string INF
        {
            get { return _INF; }
            set { _INF = value; }
        }
        private string _ALL_;
        public string ALL_
        {
            get { return _ALL_; }
            set { _ALL_ = value; }
        }
        private string _Apply_on;
        public string Apply_on
        {
            get { return _Apply_on; }
            set { _Apply_on = value; }
        }
        private string _Bags;
        public string Bags
        {
            get { return _Bags; }
            set { _Bags = value; }
        }
        private string _WSC;
        public string WSC
        {
            get { return _WSC; }
            set { _WSC = value; }
        }
        private string _BAG1;
        public string BAG1
        {
            get { return _BAG1; }
            set { _BAG1 = value; }
        }
        private string _BAG2;
        public string BAG2
        {
            get { return _BAG2; }
            set { _BAG2 = value; }
        }
        private string _ApplicableOn;
        public string ApplicableOn
        {
            get { return _ApplicableOn; }
            set { _ApplicableOn = value; }
        }
        public static System.Collections.Generic.List<TravelRules_Dictionary> CurrentUK()
        {
            System.Collections.Generic.List<TravelRules_Dictionary> Master = Caching.GetTravelRulesUK();

            return Master;
        }

        public TravelRules_Dictionary() { }

        public TravelRules_Dictionary(SerializationInfo info, StreamingContext context)
        {

            Ruleid = info.GetInt32("Ruleid");
            Status = info.GetBoolean("Status");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Ruleid", Ruleid);
            info.AddValue("origin", origin);
            info.AddValue("destination", destination);
            info.AddValue("Airline", Airline);
            info.AddValue("CabinClass", CabinClass);
            info.AddValue("JourneyType", JourneyType);
            info.AddValue("Class", Class);
            info.AddValue("Supplier", Supplier);
            info.AddValue("PaxType", PaxType);
            info.AddValue("MarkType", MarkType);
            info.AddValue("MarkUp", MarkUp);
            info.AddValue("Status", Status);
            info.AddValue("TravelDateFrom", TravelDateFrom);
            info.AddValue("TravelDateTo", TravelDateTo);
            info.AddValue("SaleDateFrom", SaleDateFrom);
            info.AddValue("SaleDateTo", SaleDateTo);
            info.AddValue("BlockODateFrom", BlockODateFrom);
            info.AddValue("BlockODateTo", BlockODateTo);
            info.AddValue("BlockIDateFrom", BlockIDateFrom);
            info.AddValue("BlockIDateTo", BlockIDateTo);
            info.AddValue("Direct", Direct);
            info.AddValue("MinDays", MinDays);
            info.AddValue("MaxDays", MaxDays);
            info.AddValue("AdvanceDays", AdvanceDays);
            info.AddValue("IsPay", IsPay);
            info.AddValue("MarkApplicable2", MarkApplicable2);
            info.AddValue("Company", Company);
            info.AddValue("RAirline", RAirline);
            info.AddValue("PAirline", PAirline);
            info.AddValue("PClass", PClass);
            info.AddValue("Stops", Stops);
            info.AddValue("TTime", TTime);
            info.AddValue("UpdateBy", UpdateBy);
            info.AddValue("RemarksMarkup", RemarksMarkup);
            info.AddValue("PaxCount", PaxCount);
            info.AddValue("CampId", CampId);
            info.AddValue("AddOnMarkUp", AddOnMarkUp);
            info.AddValue("RestrictedClass", RestrictedClass);
            info.AddValue("Minimum_amount", RestrictedClass);
            info.AddValue("ClassIB", ClassIB);
            info.AddValue("RuleName", RuleName);
            info.AddValue("ADT", ADT);
            info.AddValue("CHD", CHD);
            info.AddValue("INF", INF);
            info.AddValue("ALL_", ALL_);
            info.AddValue("Apply_on", Apply_on);
            info.AddValue("Bags", Bags);
            info.AddValue("WSC", WSC);
            info.AddValue("BAG1", BAG1);
            info.AddValue("BAG2", BAG2);
            info.AddValue("ApplicableOn", ApplicableOn);

        }
}

    [Serializable]
    public class TravelRulesUS_Dictionary : ISerializable
    {


        private int _Ruleid;
        public int Ruleid
        {
            get { return _Ruleid; }
            set { _Ruleid = value; }

        }


        private string _origin;
        public string origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        private string _destination;
        public string destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        private string _Airline;
        public string Airline
        {
            get { return _Airline; }
            set { _Airline = value; }
        }
        private string _CabinClass;
        public string CabinClass
        {
            get { return _CabinClass; }
            set { _CabinClass = value; }
        }
        private string _JourneyType;
        public string JourneyType
        {
            get { return _JourneyType; }
            set { _JourneyType = value; }
        }
        private string _Class;
        public string Class
        {
            get { return _Class; }
            set { _Class = value; }
        }
        private string _Supplier;
        public string Supplier
        {
            get { return _Supplier; }
            set { _Supplier = value; }
        }
        private string _PaxType;
        public string PaxType
        {
            get { return _PaxType; }
            set { _PaxType = value; }
        }
        private string _MarkType;
        public string MarkType
        {
            get { return _MarkType; }
            set { _MarkType = value; }
        }
        private string _MarkUp;
        public string MarkUp
        {
            get { return _MarkUp; }
            set { _MarkUp = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private DateTime _TravelDateFrom;
        public DateTime TravelDateFrom
        {
            get { return _TravelDateFrom; }
            set { _TravelDateFrom = value; }
        }

        private DateTime _TravelDateTo;
        public DateTime TravelDateTo
        {
            get { return _TravelDateTo; }
            set { _TravelDateTo = value; }
        }
        private DateTime _SaleDateFrom;
        public DateTime SaleDateFrom
        {
            get { return _SaleDateFrom; }
            set { _SaleDateFrom = value; }
        }

        private DateTime _SaleDateTo;
        public DateTime SaleDateTo
        {
            get { return _SaleDateTo; }
            set { _SaleDateTo = value; }
        }
        private DateTime _BlockODateFrom;
        public DateTime BlockODateFrom
        {
            get { return _BlockODateFrom; }
            set { _BlockODateFrom = value; }
        }
        private DateTime _BlockODateTo;
        public DateTime BlockODateTo
        {
            get { return _BlockODateTo; }
            set { _BlockODateTo = value; }
        }
        private DateTime _BlockIDateFrom;
        public DateTime BlockIDateFrom
        {
            get { return _BlockIDateFrom; }
            set { _BlockIDateFrom = value; }
        }
        private DateTime _BlockIDateTo;
        public DateTime BlockIDateTo
        {
            get { return _BlockIDateTo; }
            set { _BlockIDateTo = value; }
        }


        private string _Direct;
        public string Direct
        {
            get { return _Direct; }
            set { _Direct = value; }
        }
        private int _MinDays;
        public int MinDays
        {
            get { return _MinDays; }
            set { _MinDays = value; }
        }
        private int _MaxDays;
        public int MaxDays
        {
            get { return _MaxDays; }
            set { _MaxDays = value; }
        }
        private int _AdvanceDays;
        public int AdvanceDays
        {
            get { return _AdvanceDays; }
            set { _AdvanceDays = value; }
        }
        private bool _IsPay;
        public bool IsPay
        {
            get { return _IsPay; }
            set { _IsPay = value; }
        }
        private int _MarkApplicable2;
        public int MarkApplicable2
        {
            get { return _MarkApplicable2; }
            set { _MarkApplicable2 = value; }
        }
        private string _Company;
        public string Company
        {
            get { return _Company; }
            set { _Company = value; }
        }
        private string _RAirline;
        public string RAirline
        {
            get { return _RAirline; }
            set { _RAirline = value; }
        }
        private string _PAirline;
        public string PAirline
        {
            get { return _PAirline; }
            set { _PAirline = value; }
        }
        private string _PClass;
        public string PClass
        {
            get { return _PClass; }
            set { _PClass = value; }
        }
        private int _Stops;
        public int Stops
        {
            get { return _Stops; }
            set { _Stops = value; }
        }

        private string _TTime;
        public string TTime
        {
            get { return _TTime; }
            set { _TTime = value; }
        }
        private string _UpdateBy;
        public string UpdateBy
        {
            get { return _UpdateBy; }
            set { _UpdateBy = value; }
        }
        private string _RemarksMarkup;
        public string RemarksMarkup
        {
            get { return _RemarksMarkup; }
            set { _RemarksMarkup = value; }
        }

        private int _PaxCount;
        public int PaxCount
        {
            get { return _PaxCount; }
            set { _PaxCount = value; }
        }
        private string _CampId;
        public string CampId
        {
            get { return _CampId; }
            set { _CampId = value; }
        }
        private string _AddOnMarkUp;
        public string AddOnMarkUp
        {
            get { return _AddOnMarkUp; }
            set { _AddOnMarkUp = value; }
        }
        private string _RestrictedClass;
        public string RestrictedClass
        {
            get { return _RestrictedClass; }
            set { _RestrictedClass = value; }
        }
        private string _Minimum_amount;
        public string Minimum_amount
        {
            get { return _Minimum_amount; }
            set { _Minimum_amount = value; }
        }
        private string _ClassIB;
        public string ClassIB
        {
            get { return _ClassIB; }
            set { _ClassIB = value; }
        }
        private string _RuleName;
        public string RuleName
        {
            get { return _RuleName; }
            set { _RuleName = value; }
        }
        private string _ADT;
        public string ADT
        {
            get { return _ADT; }
            set { _ADT = value; }
        }
        private string _CHD;
        public string CHD
        {
            get { return _CHD; }
            set { _CHD = value; }
        }
        private string _INF;
        public string INF
        {
            get { return _INF; }
            set { _INF = value; }
        }
        private string _ALL_;
        public string ALL_
        {
            get { return _ALL_; }
            set { _ALL_ = value; }
        }
        private string _Apply_on;
        public string Apply_on
        {
            get { return _Apply_on; }
            set { _Apply_on = value; }
        }
        private string _Bags;
        public string Bags
        {
            get { return _Bags; }
            set { _Bags = value; }
        }
        private string _WSC;
        public string WSC
        {
            get { return _WSC; }
            set { _WSC = value; }
        }
        private string _BAG1;
        public string BAG1
        {
            get { return _BAG1; }
            set { _BAG1 = value; }
        }
        private string _BAG2;
        public string BAG2
        {
            get { return _BAG2; }
            set { _BAG2 = value; }
        }
        private string _ApplicableOn;
        public string ApplicableOn
        {
            get { return _ApplicableOn; }
            set { _ApplicableOn = value; }
        }

        public static System.Collections.Generic.List<TravelRulesUS_Dictionary> CurrentUS()
        {
            System.Collections.Generic.List<TravelRulesUS_Dictionary> Master = Caching.GetTravelRulesUS();

            return Master;
        }

        public TravelRulesUS_Dictionary() { }

        public TravelRulesUS_Dictionary(SerializationInfo info, StreamingContext context)
        {

            Ruleid = info.GetInt32("Ruleid");
            Status = info.GetBoolean("Status");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Ruleid", Ruleid);
            info.AddValue("origin", origin);
            info.AddValue("destination", destination);
            info.AddValue("Airline", Airline);
            info.AddValue("CabinClass", CabinClass);
            info.AddValue("JourneyType", JourneyType);
            info.AddValue("Class", Class);
            info.AddValue("Supplier", Supplier);
            info.AddValue("PaxType", PaxType);
            info.AddValue("MarkType", MarkType);
            info.AddValue("MarkUp", MarkUp);
            info.AddValue("Status", Status);
            info.AddValue("TravelDateFrom", TravelDateFrom);
            info.AddValue("TravelDateTo", TravelDateTo);
            info.AddValue("SaleDateFrom", SaleDateFrom);
            info.AddValue("SaleDateTo", SaleDateTo);
            info.AddValue("BlockODateFrom", BlockODateFrom);
            info.AddValue("BlockODateTo", BlockODateTo);
            info.AddValue("BlockIDateFrom", BlockIDateFrom);
            info.AddValue("BlockIDateTo", BlockIDateTo);
            info.AddValue("Direct", Direct);
            info.AddValue("MinDays", MinDays);
            info.AddValue("MaxDays", MaxDays);
            info.AddValue("AdvanceDays", AdvanceDays);
            info.AddValue("IsPay", IsPay);
            info.AddValue("MarkApplicable2", MarkApplicable2);
            info.AddValue("Company", Company);
            info.AddValue("RAirline", RAirline);
            info.AddValue("PAirline", PAirline);
            info.AddValue("PClass", PClass);
            info.AddValue("Stops", Stops);
            info.AddValue("TTime", TTime);
            info.AddValue("UpdateBy", UpdateBy);
            info.AddValue("RemarksMarkup", RemarksMarkup);
            info.AddValue("PaxCount", PaxCount);
            info.AddValue("CampId", CampId);
            info.AddValue("AddOnMarkUp", AddOnMarkUp);
            info.AddValue("RestrictedClass", RestrictedClass);
            info.AddValue("Minimum_amount", RestrictedClass);
            info.AddValue("ClassIB", ClassIB);
            info.AddValue("RuleName", RuleName);
            info.AddValue("ADT", ADT);
            info.AddValue("CHD", CHD);
            info.AddValue("INF", INF);
            info.AddValue("ALL_", ALL_);
            info.AddValue("Apply_on", Apply_on);
            info.AddValue("Bags", Bags);
            info.AddValue("WSC", WSC);
            info.AddValue("BAG1", BAG1);
            info.AddValue("BAG2", BAG2);
            info.AddValue("ApplicableOn", ApplicableOn);



        }
    }

    [Serializable]
    public class TravelRulesCA_Dictionary : ISerializable
    {


        private int _Ruleid;
        public int Ruleid
        {
            get { return _Ruleid; }
            set { _Ruleid = value; }

        }


        private string _origin;
        public string origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        private string _destination;
        public string destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        private string _Airline;
        public string Airline
        {
            get { return _Airline; }
            set { _Airline = value; }
        }
        private string _CabinClass;
        public string CabinClass
        {
            get { return _CabinClass; }
            set { _CabinClass = value; }
        }
        private string _JourneyType;
        public string JourneyType
        {
            get { return _JourneyType; }
            set { _JourneyType = value; }
        }
        private string _Class;
        public string Class
        {
            get { return _Class; }
            set { _Class = value; }
        }
        private string _Supplier;
        public string Supplier
        {
            get { return _Supplier; }
            set { _Supplier = value; }
        }
        private string _PaxType;
        public string PaxType
        {
            get { return _PaxType; }
            set { _PaxType = value; }
        }
        private string _MarkType;
        public string MarkType
        {
            get { return _MarkType; }
            set { _MarkType = value; }
        }
        private string _MarkUp;
        public string MarkUp
        {
            get { return _MarkUp; }
            set { _MarkUp = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private DateTime _TravelDateFrom;
        public DateTime TravelDateFrom
        {
            get { return _TravelDateFrom; }
            set { _TravelDateFrom = value; }
        }

        private DateTime _TravelDateTo;
        public DateTime TravelDateTo
        {
            get { return _TravelDateTo; }
            set { _TravelDateTo = value; }
        }
        private DateTime _SaleDateFrom;
        public DateTime SaleDateFrom
        {
            get { return _SaleDateFrom; }
            set { _SaleDateFrom = value; }
        }

        private DateTime _SaleDateTo;
        public DateTime SaleDateTo
        {
            get { return _SaleDateTo; }
            set { _SaleDateTo = value; }
        }
        private DateTime _BlockODateFrom;
        public DateTime BlockODateFrom
        {
            get { return _BlockODateFrom; }
            set { _BlockODateFrom = value; }
        }
        private DateTime _BlockODateTo;
        public DateTime BlockODateTo
        {
            get { return _BlockODateTo; }
            set { _BlockODateTo = value; }
        }
        private DateTime _BlockIDateFrom;
        public DateTime BlockIDateFrom
        {
            get { return _BlockIDateFrom; }
            set { _BlockIDateFrom = value; }
        }
        private DateTime _BlockIDateTo;
        public DateTime BlockIDateTo
        {
            get { return _BlockIDateTo; }
            set { _BlockIDateTo = value; }
        }


        private string _Direct;
        public string Direct
        {
            get { return _Direct; }
            set { _Direct = value; }
        }
        private int _MinDays;
        public int MinDays
        {
            get { return _MinDays; }
            set { _MinDays = value; }
        }
        private int _MaxDays;
        public int MaxDays
        {
            get { return _MaxDays; }
            set { _MaxDays = value; }
        }
        private int _AdvanceDays;
        public int AdvanceDays
        {
            get { return _AdvanceDays; }
            set { _AdvanceDays = value; }
        }
        private bool _IsPay;
        public bool IsPay
        {
            get { return _IsPay; }
            set { _IsPay = value; }
        }
        private int _MarkApplicable2;
        public int MarkApplicable2
        {
            get { return _MarkApplicable2; }
            set { _MarkApplicable2 = value; }
        }
        private string _Company;
        public string Company
        {
            get { return _Company; }
            set { _Company = value; }
        }
        private string _RAirline;
        public string RAirline
        {
            get { return _RAirline; }
            set { _RAirline = value; }
        }
        private string _PAirline;
        public string PAirline
        {
            get { return _PAirline; }
            set { _PAirline = value; }
        }
        private string _PClass;
        public string PClass
        {
            get { return _PClass; }
            set { _PClass = value; }
        }
        private int _Stops;
        public int Stops
        {
            get { return _Stops; }
            set { _Stops = value; }
        }

        private string _TTime;
        public string TTime
        {
            get { return _TTime; }
            set { _TTime = value; }
        }
        private string _UpdateBy;
        public string UpdateBy
        {
            get { return _UpdateBy; }
            set { _UpdateBy = value; }
        }
        private string _RemarksMarkup;
        public string RemarksMarkup
        {
            get { return _RemarksMarkup; }
            set { _RemarksMarkup = value; }
        }

        private int _PaxCount;
        public int PaxCount
        {
            get { return _PaxCount; }
            set { _PaxCount = value; }
        }
        private string _CampId;
        public string CampId
        {
            get { return _CampId; }
            set { _CampId = value; }
        }
        private string _AddOnMarkUp;
        public string AddOnMarkUp
        {
            get { return _AddOnMarkUp; }
            set { _AddOnMarkUp = value; }
        }
        private string _RestrictedClass;
        public string RestrictedClass
        {
            get { return _RestrictedClass; }
            set { _RestrictedClass = value; }
        }
        private string _Minimum_amount;
        public string Minimum_amount
        {
            get { return _Minimum_amount; }
            set { _Minimum_amount = value; }
        }
        private string _ClassIB;
        public string ClassIB
        {
            get { return _ClassIB; }
            set { _ClassIB = value; }
        }
        private string _RuleName;
        public string RuleName
        {
            get { return _RuleName; }
            set { _RuleName = value; }
        }
        private string _ADT;
        public string ADT
        {
            get { return _ADT; }
            set { _ADT = value; }
        }
        private string _CHD;
        public string CHD
        {
            get { return _CHD; }
            set { _CHD = value; }
        }
        private string _INF;
        public string INF
        {
            get { return _INF; }
            set { _INF = value; }
        }
        private string _ALL_;
        public string ALL_
        {
            get { return _ALL_; }
            set { _ALL_ = value; }
        }
        private string _Apply_on;
        public string Apply_on
        {
            get { return _Apply_on; }
            set { _Apply_on = value; }
        }
        private string _Bags;
        public string Bags
        {
            get { return _Bags; }
            set { _Bags = value; }
        }
        private string _WSC;
        public string WSC
        {
            get { return _WSC; }
            set { _WSC = value; }
        }
        private string _BAG1;
        public string BAG1
        {
            get { return _BAG1; }
            set { _BAG1 = value; }
        }
        private string _BAG2;
        public string BAG2
        {
            get { return _BAG2; }
            set { _BAG2 = value; }
        }
        private string _ApplicableOn;
        public string ApplicableOn
        {
            get { return _ApplicableOn; }
            set { _ApplicableOn = value; }
        }
        public static System.Collections.Generic.List<TravelRulesCA_Dictionary> CurrentCA()
        {
            System.Collections.Generic.List<TravelRulesCA_Dictionary> Master = Caching.GetTravelRulesCA();

            return Master;
        }

        public TravelRulesCA_Dictionary() { }

        public TravelRulesCA_Dictionary(SerializationInfo info, StreamingContext context)
        {

            Ruleid = info.GetInt32("Ruleid");
            Status = info.GetBoolean("Status");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Ruleid", Ruleid);
            info.AddValue("origin", origin);
            info.AddValue("destination", destination);
            info.AddValue("Airline", Airline);
            info.AddValue("CabinClass", CabinClass);
            info.AddValue("JourneyType", JourneyType);
            info.AddValue("Class", Class);
            info.AddValue("Supplier", Supplier);
            info.AddValue("PaxType", PaxType);
            info.AddValue("MarkType", MarkType);
            info.AddValue("MarkUp", MarkUp);
            info.AddValue("Status", Status);
            info.AddValue("TravelDateFrom", TravelDateFrom);
            info.AddValue("TravelDateTo", TravelDateTo);
            info.AddValue("SaleDateFrom", SaleDateFrom);
            info.AddValue("SaleDateTo", SaleDateTo);
            info.AddValue("BlockODateFrom", BlockODateFrom);
            info.AddValue("BlockODateTo", BlockODateTo);
            info.AddValue("BlockIDateFrom", BlockIDateFrom);
            info.AddValue("BlockIDateTo", BlockIDateTo);
            info.AddValue("Direct", Direct);
            info.AddValue("MinDays", MinDays);
            info.AddValue("MaxDays", MaxDays);
            info.AddValue("AdvanceDays", AdvanceDays);
            info.AddValue("IsPay", IsPay);
            info.AddValue("MarkApplicable2", MarkApplicable2);
            info.AddValue("Company", Company);
            info.AddValue("RAirline", RAirline);
            info.AddValue("PAirline", PAirline);
            info.AddValue("PClass", PClass);
            info.AddValue("Stops", Stops);
            info.AddValue("TTime", TTime);
            info.AddValue("UpdateBy", UpdateBy);
            info.AddValue("RemarksMarkup", RemarksMarkup);
            info.AddValue("PaxCount", PaxCount);
            info.AddValue("CampId", CampId);
            info.AddValue("AddOnMarkUp", AddOnMarkUp);
            info.AddValue("RestrictedClass", RestrictedClass);
            info.AddValue("Minimum_amount", RestrictedClass);
            info.AddValue("ClassIB", ClassIB);
            info.AddValue("RuleName", RuleName);
            info.AddValue("ADT", ADT);
            info.AddValue("CHD", CHD);
            info.AddValue("INF", INF);
            info.AddValue("ALL_", ALL_);
            info.AddValue("Apply_on", Apply_on);
            info.AddValue("Bags", Bags);
            info.AddValue("WSC", WSC);
            info.AddValue("BAG1", BAG1);
            info.AddValue("BAG2", BAG2);
            info.AddValue("ApplicableOn", ApplicableOn);
        }
    }

    [Serializable]
    public class TravelRulesGFSUK_Dictionary : ISerializable
    {


        private int _Gid;
        public int Gid
        {
            get { return _Gid; }
            set { _Gid = value; }

        }


        private string _Gorigin;
        public string Gorigin
        {
            get { return _Gorigin; }
            set { _Gorigin = value; }
        }
        private string _GDestination;
        public string GDestination
        {
            get { return _GDestination; }
            set { _GDestination = value; }
        }

        private string _GCompany;
        public string GCompany
        {
            get { return _GCompany; }
            set { _GCompany = value; }
        }
        private string _GCampaign;
        public string GCampaign
        {
            get { return _GCampaign; }
            set { _GCampaign = value; }
        }
        private string _GAirline;
        public string GAirline
        {
            get { return _GAirline; }
            set { _GAirline = value; }
        }
        private string _GAllMarkup;
        public string GAllMarkup
        {
            get { return _GAllMarkup; }
            set { _GAllMarkup = value; }
        }
        private string _GMarkupType;
        public string GMarkupType
        {
            get { return _GMarkupType; }
            set { _GMarkupType = value; }
        }
        private string _GMarkupApplyon;
        public string GMarkupApplyon
        {
            get { return _GMarkupApplyon; }
            set { _GMarkupApplyon = value; }
        }
        private string _GCabinclass;
        public string GCabinclass
        {
            get { return _GCabinclass; }
            set { _GCabinclass = value; }
        }
        private string _GJourneyType;
        public string GJourneyType
        {
            get { return _GJourneyType; }
            set { _GJourneyType = value; }
        }
        private string _GMin_Adultfare;
        public string GMin_Adultfare
        {
            get { return _GMin_Adultfare; }
            set { _GMin_Adultfare = value; }
        }
        private string _GValidfrom;
        public string GValidfrom
        {
            get { return _GValidfrom; }
            set { _GValidfrom = value; }
        }
        private string _GValidTo;
        public string GValidTo
        {
            get { return _GValidTo; }
            set { _GValidTo = value; }
        }

        //private bool _Status;
        //public bool Status
        //{
        //    get { return _Status; }
        //    set { _Status = value; }
        //}
        //private DateTime _TravelDateFrom;
        //public DateTime TravelDateFrom
        //{
        //    get { return _TravelDateFrom; }
        //    set { _TravelDateFrom = value; }
        //}

        //private DateTime _TravelDateTo;
        //public DateTime TravelDateTo
        //{
        //    get { return _TravelDateTo; }
        //    set { _TravelDateTo = value; }
        //}
        //private DateTime _SaleDateFrom;
        //public DateTime SaleDateFrom
        //{
        //    get { return _SaleDateFrom; }
        //    set { _SaleDateFrom = value; }
        //}

        //private DateTime _SaleDateTo;
        //public DateTime SaleDateTo
        //{
        //    get { return _SaleDateTo; }
        //    set { _SaleDateTo = value; }
        //}
        //private DateTime _BlockODateFrom;
        //public DateTime BlockODateFrom
        //{
        //    get { return _BlockODateFrom; }
        //    set { _BlockODateFrom = value; }
        //}
        //private DateTime _BlockODateTo;
        //public DateTime BlockODateTo
        //{
        //    get { return _BlockODateTo; }
        //    set { _BlockODateTo = value; }
        //}
        //private DateTime _BlockIDateFrom;
        //public DateTime BlockIDateFrom
        //{
        //    get { return _BlockIDateFrom; }
        //    set { _BlockIDateFrom = value; }
        //}
        //private DateTime _BlockIDateTo;
        //public DateTime BlockIDateTo
        //{
        //    get { return _BlockIDateTo; }
        //    set { _BlockIDateTo = value; }
        //}


        //private string _Direct;
        //public string Direct
        //{
        //    get { return _Direct; }
        //    set { _Direct = value; }
        //}
        //private int _MinDays;
        //public int MinDays
        //{
        //    get { return _MinDays; }
        //    set { _MinDays = value; }
        //}
        //private int _MaxDays;
        //public int MaxDays
        //{
        //    get { return _MaxDays; }
        //    set { _MaxDays = value; }
        //}
        //private int _AdvanceDays;
        //public int AdvanceDays
        //{
        //    get { return _AdvanceDays; }
        //    set { _AdvanceDays = value; }
        //}
        //private bool _IsPay;
        //public bool IsPay
        //{
        //    get { return _IsPay; }
        //    set { _IsPay = value; }
        //}
        //private int _MarkApplicable2;
        //public int MarkApplicable2
        //{
        //    get { return _MarkApplicable2; }
        //    set { _MarkApplicable2 = value; }
        //}
        //private string _Company;
        //public string Company
        //{
        //    get { return _Company; }
        //    set { _Company = value; }
        //}
        //private string _RAirline;
        //public string RAirline
        //{
        //    get { return _RAirline; }
        //    set { _RAirline = value; }
        //}
        //private string _PAirline;
        //public string PAirline
        //{
        //    get { return _PAirline; }
        //    set { _PAirline = value; }
        //}
        //private string _PClass;
        //public string PClass
        //{
        //    get { return _PClass; }
        //    set { _PClass = value; }
        //}
        //private int _Stops;
        //public int Stops
        //{
        //    get { return _Stops; }
        //    set { _Stops = value; }
        //}

        //private string _TTime;
        //public string TTime
        //{
        //    get { return _TTime; }
        //    set { _TTime = value; }
        //}
        //private string _UpdateBy;
        //public string UpdateBy
        //{
        //    get { return _UpdateBy; }
        //    set { _UpdateBy = value; }
        //}

        //private int _PaxCount;
        //public int PaxCount
        //{
        //    get { return _PaxCount; }
        //    set { _PaxCount = value; }
        //}
        //private string _CampId;
        //public string CampId
        //{
        //    get { return _CampId; }
        //    set { _CampId = value; }
        //}
        //private string _AddOnMarkUp;
        //public string AddOnMarkUp
        //{
        //    get { return _AddOnMarkUp; }
        //    set { _AddOnMarkUp = value; }
        //}
        //private string _RestrictedClass;
        //public string RestrictedClass
        //{
        //    get { return _RestrictedClass; }
        //    set { _RestrictedClass = value; }
        //}
        //private string _Minimum_amount;
        //public string Minimum_amount
        //{
        //    get { return _Minimum_amount; }
        //    set { _Minimum_amount = value; }
        //}
        //private string _ClassIB;
        //public string ClassIB
        //{
        //    get { return _ClassIB; }
        //    set { _ClassIB = value; }
        //}
        //private string _RuleName;
        //public string RuleName
        //{
        //    get { return _RuleName; }
        //    set { _RuleName = value; }
        //}

        //private string _ADT;
        //public string ADT
        //{
        //    get { return _ADT; }
        //    set { _ADT = value; }
        //}
        //private string _CHD;
        //public string CHD
        //{
        //    get { return _CHD; }
        //    set { _CHD = value; }
        //}
        //private string _INF;
        //public string INF
        //{
        //    get { return _INF; }
        //    set { _INF = value; }
        //}
        //private string _ALL_;
        //public string ALL_
        //{
        //    get { return _ALL_; }
        //    set { _ALL_ = value; }
        //}
        //private string _Apply_on;
        //public string Apply_on
        //{
        //    get { return _Apply_on; }
        //    set { _Apply_on = value; }
        //}
        //private string _Bags;
        //public string Bags
        //{
        //    get { return _Bags; }
        //    set { _Bags = value; }
        //}
        //private string _WSC;
        //public string WSC
        //{
        //    get { return _WSC; }
        //    set { _WSC = value; }
        //}
        //private string _BAG1;
        //public string BAG1
        //{
        //    get { return _BAG1; }
        //    set { _BAG1 = value; }
        //}
        //private string _BAG2;
        //public string BAG2
        //{
        //    get { return _BAG2; }
        //    set { _BAG2 = value; }
        //}
        //private string _ApplicableOn;
        //public string ApplicableOn
        //{
        //    get { return _ApplicableOn; }
        //    set { _ApplicableOn = value; }
        //}
        public static System.Collections.Generic.List<TravelRulesGFSUK_Dictionary> CurrentGFSUK()
        {
            System.Collections.Generic.List<TravelRulesGFSUK_Dictionary> Master = Caching.GetTravelRulesGFS_UK();

            return Master;
        }

        public TravelRulesGFSUK_Dictionary() { }

        public TravelRulesGFSUK_Dictionary(SerializationInfo info, StreamingContext context)
        {

            Gid = info.GetInt32("Gid");
            //Status = info.GetBoolean("Status");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("Gid", Gid);
            info.AddValue("Gorigin", Gorigin);
            info.AddValue("GDestination", GDestination);
            info.AddValue("GCompany", GCompany);
            info.AddValue("GCampaign", GCampaign);
            info.AddValue("GAirline", GAirline);
            info.AddValue("GAllMarkup", GAllMarkup);
            info.AddValue("GMarkupType", GMarkupType);
            info.AddValue("GMarkupApplyon", GMarkupApplyon);
            info.AddValue("GCabinclass", GCabinclass);
            info.AddValue("GJourneyType", GJourneyType);
            info.AddValue("GMin_Adultfare", GMin_Adultfare);
            info.AddValue("GValidfrom", GValidfrom);
            info.AddValue("GValidTo", GValidTo);
            //info.AddValue("SaleDateFrom", SaleDateFrom);
            //info.AddValue("SaleDateTo", SaleDateTo);
            //info.AddValue("BlockODateFrom", BlockODateFrom);
            //info.AddValue("BlockODateTo", BlockODateTo);
            //info.AddValue("BlockIDateFrom", BlockIDateFrom);
            //info.AddValue("BlockIDateTo", BlockIDateTo);
            //info.AddValue("Direct", Direct);
            //info.AddValue("MinDays", MinDays);
            //info.AddValue("MaxDays", MaxDays);
            //info.AddValue("AdvanceDays", AdvanceDays);
            //info.AddValue("IsPay", IsPay);
            //info.AddValue("MarkApplicable2", MarkApplicable2);
            //info.AddValue("Company", Company);
            //info.AddValue("RAirline", RAirline);
            //info.AddValue("PAirline", PAirline);
            //info.AddValue("PClass", PClass);
            //info.AddValue("Stops", Stops);
            //info.AddValue("TTime", TTime);
            //info.AddValue("UpdateBy", UpdateBy);
            //info.AddValue("PaxCount", PaxCount);
            //info.AddValue("CampId", CampId);
            //info.AddValue("AddOnMarkUp", AddOnMarkUp);
            //info.AddValue("RestrictedClass", RestrictedClass);
            //info.AddValue("Minimum_amount", RestrictedClass);
            //info.AddValue("ClassIB", ClassIB);
            //info.AddValue("RuleName", RuleName);
            //info.AddValue("ADT", ADT);
            //info.AddValue("CHD", CHD);
            //info.AddValue("INF", INF);
            //info.AddValue("ALL_", ALL_);
            //info.AddValue("Apply_on", Apply_on);
            //info.AddValue("Bags", Bags);
            //info.AddValue("WSC", WSC);
            //info.AddValue("BAG1", BAG1);
            //info.AddValue("BAG2", BAG2);
            //info.AddValue("ApplicableOn", ApplicableOn);

        }
    }
    [Serializable]
    public class Countryroutelist_Dictionary : ISerializable
    {


        private int _CID;
        public int CID
        {
            get { return _CID; }
            set { _CID = value; }

        }


        private string _Company_IdC;
        public string Company_IdC
        {
            get { return _Company_IdC; }
            set { _Company_IdC = value; }
        }
        private string _Camp_IDC;
        public string Camp_IDC
        {
            get { return _Camp_IDC; }
            set { _Camp_IDC = value; }
        }

        private string _Modify_ByC;
        public string Modify_ByC
        {
            get { return _Modify_ByC; }
            set { _Modify_ByC = value; }
        }

        private DateTime _Modify_DateC;
        public DateTime Modify_DateC
        {
            get { return _Modify_DateC; }
            set { _Modify_DateC = value; }
        }

        private DateTime _Valid_fromC;
        public DateTime Valid_fromC
        {
            get { return _Valid_fromC; }
            set { _Valid_fromC = value; }
        }
        private DateTime _Valid_ToC;
        public DateTime Valid_ToC
        {
            get { return _Valid_ToC; }
            set { _Valid_ToC = value; }
        }

        private string _Country_origin_list;
        public string Country_origin_list
        {
            get { return _Country_origin_list; }
            set { _Country_origin_list = value; }
        }

        private string _Country_destination_list;
        public string Country_destination_list
        {
            get { return _Country_destination_list; }
            set { _Country_destination_list = value; }
        }


        public static System.Collections.Generic.List<Countryroutelist_Dictionary> Current()
        {
            System.Collections.Generic.List<Countryroutelist_Dictionary> Master = Caching.GetCountryroutelist();

            return Master;
        }
        public Countryroutelist_Dictionary() { }

        public Countryroutelist_Dictionary(SerializationInfo info, StreamingContext context)
        {

            CID = info.GetInt32("CID");
            Company_IdC = info.GetString("Company_IdC");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("CID", CID);
            info.AddValue("Company_IdC", Company_IdC);
            info.AddValue("Camp_IDC", Camp_IDC);
            info.AddValue("Modify_ByC", Modify_ByC);
            info.AddValue("Modify_DateC", Modify_DateC);
            info.AddValue("Valid_fromC", Valid_fromC);
            info.AddValue("Valid_ToC", Valid_ToC);
            info.AddValue("Country_origin_list", Country_origin_list);
            info.AddValue("Country_destination_list", Country_destination_list);


        }
    }
    [Serializable]
    public class CountryroutelistUS_Dictionary : ISerializable
    {


        private int _CID;
        public int CID
        {
            get { return _CID; }
            set { _CID = value; }

        }


        private string _Company_IdC;
        public string Company_IdC
        {
            get { return _Company_IdC; }
            set { _Company_IdC = value; }
        }
        private string _Camp_IDC;
        public string Camp_IDC
        {
            get { return _Camp_IDC; }
            set { _Camp_IDC = value; }
        }

        private string _Modify_ByC;
        public string Modify_ByC
        {
            get { return _Modify_ByC; }
            set { _Modify_ByC = value; }
        }

        private DateTime _Modify_DateC;
        public DateTime Modify_DateC
        {
            get { return _Modify_DateC; }
            set { _Modify_DateC = value; }
        }

        private DateTime _Valid_fromC;
        public DateTime Valid_fromC
        {
            get { return _Valid_fromC; }
            set { _Valid_fromC = value; }
        }
        private DateTime _Valid_ToC;
        public DateTime Valid_ToC
        {
            get { return _Valid_ToC; }
            set { _Valid_ToC = value; }
        }

        private string _Country_origin_list;
        public string Country_origin_list
        {
            get { return _Country_origin_list; }
            set { _Country_origin_list = value; }
        }

        private string _Country_destination_list;
        public string Country_destination_list
        {
            get { return _Country_destination_list; }
            set { _Country_destination_list = value; }
        }


        public static System.Collections.Generic.List<CountryroutelistUS_Dictionary> Current()
        {
            System.Collections.Generic.List<CountryroutelistUS_Dictionary> Master = Caching.GetCountryroutelistUS();

            return Master;
        }
        public CountryroutelistUS_Dictionary() { }

        public CountryroutelistUS_Dictionary(SerializationInfo info, StreamingContext context)
        {

            CID = info.GetInt32("CID");
            Company_IdC = info.GetString("Company_IdC");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("CID", CID);
            info.AddValue("Company_IdC", Company_IdC);
            info.AddValue("Camp_IDC", Camp_IDC);
            info.AddValue("Modify_ByC", Modify_ByC);
            info.AddValue("Modify_DateC", Modify_DateC);
            info.AddValue("Valid_fromC", Valid_fromC);
            info.AddValue("Valid_ToC", Valid_ToC);
            info.AddValue("Country_origin_list", Country_origin_list);
            info.AddValue("Country_destination_list", Country_destination_list);


        }
    }
    [Serializable]
    public class CountryroutelistCA_Dictionary : ISerializable
    {


        private int _CID;
        public int CID
        {
            get { return _CID; }
            set { _CID = value; }

        }


        private string _Company_IdC;
        public string Company_IdC
        {
            get { return _Company_IdC; }
            set { _Company_IdC = value; }
        }
        private string _Camp_IDC;
        public string Camp_IDC
        {
            get { return _Camp_IDC; }
            set { _Camp_IDC = value; }
        }

        private string _Modify_ByC;
        public string Modify_ByC
        {
            get { return _Modify_ByC; }
            set { _Modify_ByC = value; }
        }

        private DateTime _Modify_DateC;
        public DateTime Modify_DateC
        {
            get { return _Modify_DateC; }
            set { _Modify_DateC = value; }
        }

        private DateTime _Valid_fromC;
        public DateTime Valid_fromC
        {
            get { return _Valid_fromC; }
            set { _Valid_fromC = value; }
        }
        private DateTime _Valid_ToC;
        public DateTime Valid_ToC
        {
            get { return _Valid_ToC; }
            set { _Valid_ToC = value; }
        }

        private string _Country_origin_list;
        public string Country_origin_list
        {
            get { return _Country_origin_list; }
            set { _Country_origin_list = value; }
        }

        private string _Country_destination_list;
        public string Country_destination_list
        {
            get { return _Country_destination_list; }
            set { _Country_destination_list = value; }
        }


        public static System.Collections.Generic.List<CountryroutelistCA_Dictionary> Current()
        {
            System.Collections.Generic.List<CountryroutelistCA_Dictionary> Master = Caching.GetCountryroutelistCA();

            return Master;
        }
        public CountryroutelistCA_Dictionary() { }

        public CountryroutelistCA_Dictionary(SerializationInfo info, StreamingContext context)
        {

            CID = info.GetInt32("CID");
            Company_IdC = info.GetString("Company_IdC");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("CID", CID);
            info.AddValue("Company_IdC", Company_IdC);
            info.AddValue("Camp_IDC", Camp_IDC);
            info.AddValue("Modify_ByC", Modify_ByC);
            info.AddValue("Modify_DateC", Modify_DateC);
            info.AddValue("Valid_fromC", Valid_fromC);
            info.AddValue("Valid_ToC", Valid_ToC);
            info.AddValue("Country_origin_list", Country_origin_list);
            info.AddValue("Country_destination_list", Country_destination_list);


        }
    }
    [Serializable]
    public class AirlineReplace_Dictionary : ISerializable
    {
        private string _origin;
        public string origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        private string _destination;
        public string destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        private string _Original_Airline;
        public string Original_Airline
        {
            get { return _Original_Airline; }
            set { _Original_Airline = value; }
        }

        private string _New_Airline;
        public string New_Airline
        {
            get { return _New_Airline; }
            set { _New_Airline = value; }
        }
        private string _Company;
        public string Company
        {
            get { return _Company; }
            set { _Company = value; }
        }

        private string _CampId;
        public string CampId
        {
            get { return _CampId; }
            set { _CampId = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private DateTime _TravelDateFrom;
        public DateTime TravelDateFrom
        {
            get { return _TravelDateFrom; }
            set { _TravelDateFrom = value; }
        }

        private DateTime _TravelDateTo;
        public DateTime TravelDateTo
        {
            get { return _TravelDateTo; }
            set { _TravelDateTo = value; }
        }

        public static System.Collections.Generic.List<AirlineReplace_Dictionary> CurrentAirlineReplace()
        {
            System.Collections.Generic.List<AirlineReplace_Dictionary> Master = Caching.GetAirlineReplace();

            return Master;
        }

        public AirlineReplace_Dictionary() { }

        public AirlineReplace_Dictionary(SerializationInfo info, StreamingContext context)
        {



            info.AddValue("origin", origin);
            info.AddValue("destination", destination);
            info.AddValue("Original_Airline", Original_Airline);
            info.AddValue("New_Airline", New_Airline);

            info.AddValue("Status", Status);
            info.AddValue("TravelDateFrom", TravelDateFrom);
            info.AddValue("TravelDateTo", TravelDateTo);

            info.AddValue("Company", Company);

            info.AddValue("CampId", CampId);

        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {

            info.AddValue("origin", origin);
            info.AddValue("destination", destination);
            info.AddValue("Original_Airline", Original_Airline);
            info.AddValue("New_Airline", New_Airline);

            info.AddValue("Status", Status);
            info.AddValue("TravelDateFrom", TravelDateFrom);
            info.AddValue("TravelDateTo", TravelDateTo);

            info.AddValue("Company", Company);

            info.AddValue("CampId", CampId);




        }
    }
}
