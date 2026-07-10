using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DataModel;

namespace fof.Models
{
    public class searchengine
    {
        public string TxtFlyingFrom { get; set; }
        public string TxtGoingTo { get; set; }
        public string TxtDepartureDatee { get; set; }
        public string TxtReturnDatee { get; set; }
        public bool FNonStop { get; set; }
        public string classtype { get; set; }
        public string hdnTripType { get; set; }
        public int AdultPaxCount { get; set; }
        public int ChildPaxCount { get; set; }
        public int InfantLapPaxCount { get; set; }
        public string searchID { get; set; }
        public string originCode { get; set; }
        public string destinationCode { get; set; }
        public string SearchResult { get; set; }
    }
    public class FlightSearchResult
    {
   
        public string currencySymbole {  get; set; }
        public string airlinesFilter { set; get; }
        public string BestFaresFilter { set; get; }
        public string matrixFilter { set; get; }
        public string MatrixHeaderColumns { set; get; }
        public string matrixRows { set; get; }
        public string MatrixStops { set; get; }
        public string stopOversFilter { set; get; }
        public string fares { set; get; }
        public string searchSummary { get; set; }
        public string MinValue { get; set; }
        public string MaxValue { get; set; }
        public string CheapestValue { get; set; }
        public string CheapestTiming { get; set; }
        public string FatestTimingString { get; set; }
        public string FatestTimingStringfilter { get; set; }
        public string FatestTiming { get; set; }
        public string FatestTimingPriceString { get; set; }
        public string FatestPrice { get; set; }
        public string DepartureFromMin { get; set; }
        public string DepartureFromMax { get; set; }
        public string AriivalToMin { get; set; }
        public string AriivalToMax { get; set; }
        public string DepartureToMin { get; set; }
        public string DepartureToMax { get; set; }
        public string AriivalFromMin { get; set; }
        public string AriivalFromMax { get; set; }
        public string DepartureCode { get; set; }
        public string DestinationCode { get; set; }
        public string TripTypeForFilter { get; set; }
        public string totalCharge { get; set; }
        public string PhoneFares { get; set; }
        public string popupFare { get; set; }
        public string HAP { get; set; }
        public SearchDetails modifysearchclass { get; set; }


        public modifysearchclass modifysearch { get; set; }

    }
    public class modifysearchclass
    {
        //modifysearch
        public string TxtFlyingFromm { get; set; }
        public string txtflyfrom { get; set; }
        public string searchID { get; set; }
        public string origin { get; set; }
        public string destination { get; set; }
        public string TxtGoingToo { get; set; }
        public string txtgoto { get; set; }
        public string TxtDepartureDatee { get; set; }
        public string txtfromdatechange { get; set; }
        public string topheaddate { get; set; }
        public string TxtReturnDatee { get; set; }
        public string txttodatechange { get; set; }
        public string hdnTripType { get; set; }
        public string hdnClassType { get; set; }
        public string ddlclasstype { get; set; }
        public string AdultPassenger { get; set; }
        public string AdultPassengerCount { get; set; }
        public string ChildPassenger { get; set; }
        public string ChildPassengerCount { get; set; }
        public string InfantPassenger { get; set; }
        public string InfantPassengerCount { get; set; }
        public string btnTravellers { get; set; }
        public string HAP { get; set; }
    }
    public class passengerSearchDetails
    {
        public string SearchAgain { get; set; }
        public string fares { get; set; }
        public string faresortDetails { get; set; }
        public string PricingSummary { get; set; }
        public string PricingSummary_2 { get; set; }
        public string PricingSummaryU { get; set; }
        public string PricingDetails { get; set; }
        public string totalCharge { get; set; }
        public string hdnResultId { get; set; }
        public string totalAmount { get; set; } 
        public string paxcount { get; set; }
        public string adultcount { get; set; }
        public string chindcount { get; set; }
        public string infantcount { get; set; }  
        public string ItineraryPricingDetails { get; set; }
        public string HAP { get; set; }
        public SearchDetails SearchDetails { get; set; }
    }

    public class Payments {
        public string fares { set; get; }
        public string InBoundTripSummary { set; get; }
        public string OutBoundTripSummary { set; get; }
        public string PricingSummary { set; get; }
        public string hdnResultId { set; get; }
        public string RefBooking { set; get; }
        public string Hap { set; get; }
        public SearchDetails SearchDetails { get; set; }
    }

    public class PassengerDetails
    {
        public string txtEmail { get; set; }
        public string txtVerifyEmail { get; set; }
        public string txtMainContactNumber { get; set; }
        public string txtMobileNumber { get; set; }
        public string txtCardholderName { get; set; }
        public string txtCardNo { get; set; }
        public string ddlExpMonth { get; set; }
        public string ddlexpYear { get; set; }
        public string txtcvc { get; set; }
        public string txtAdd1 { get; set; }
        public string txtAdd2 { get; set; }
        public string txtCity { get; set; }
        public string txtPostal { get; set; }
        public string ddlCountry { get; set; }
         
        public string ItineraryPricingDetails { get; set; }
        //public SearchDetails SearchDetails { get; set; }
    }
    public class subscribe_mail
    {
        public string emailadd { get; set; }
        public string currencySymbole { get; set; }
    }

    public class contactus
    {
        public string txtname { get; set; }
        public string txtemail { get; set; }
        public string txtsubject { get; set; }
        public string txtmessage { get; set; }

    }
    public class Enquiry
    {
        public string FName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string DepartureCity { get; set; }
        public string DestinationCity { get; set; }
        public string travelDate { get; set; }
        public string traveler { get; set; }
        public string subject { get; set; } 
    }
}
