using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace fof.Models
{
    public class MyPaxDetails
    {
        public List<paxDetails> paxDetailsl {get;set;}
        public List<SectorMaster> SectorMasterl { get;set;}
        public List<SectorDetails> SectorDetailsl { get;set;}
        public string sectorDetailsforpax { get; set; }
        public string AirlineName { get; set; }

        public string Status { get; set; }
    }

    public class paxDetails
    {
        public string SrNo { get; set; }
        public string BookingID { get; set; }
        public string ProdID { get; set; }
        public string PaxID { get; set; }
        public string Title { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string LName { get; set; }
        public string Tickets { get; set; }

        public string DOB { get; set; }
        public string PaxType { get; set; }
        public string PaxSex { get; set; }
        public string ModifiedBy { get; set; }
         
        public string ModifiedDate { get; set; }
    }
    public class SectorMaster
    {
        public string JType { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string ValCarrier { get; set; }
        public string CabinClass { get; set; }
    }  
    public class SectorDetails
    {
        public string SrNo { get; set; }
        public string BookingId { get; set; }
        public string Prodid { get; set; }
        public string CarierName { get; set; }
        public string AirlineName { get; set; }
        public string FromDest { get; set; }
        public string FromDestName { get; set; }
        public string FromCityName { get; set; }
        public string FromCountryName { get; set; }
        public string FromDateTime { get; set; }
        public string ToDest { get; set; }
        public string ToDestName { get; set; }
        public string ToCityName { get; set; }
        public string ToCountryName { get; set; }
        public string ToDateTime { get; set; }
        public string FlightNo { get; set; }
        public string FClass { get; set; }
        public string FStatus { get; set; }
        public string FareBasis { get; set; }
        public string NotValidBefore { get; set; }
        public string NotValidAfter { get; set; }
        public string BaggageAllownce { get; set; }
        public string TerminalFrom { get; set; }
        public string TermoinalTo { get; set; }
        public string SegID { get; set; }
        public string SegRemarks { get; set; }
        public string TripID { get; set; }
        public string ModifiedBy { get; set; }
        public string ModifiedDate { get; set; }
        public string CabinClass { get; set; }
        public string AirlineConfirmationCode { get; set; }
    }

}