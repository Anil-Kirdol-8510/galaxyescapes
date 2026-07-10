using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace fof.Models
{
    public class Booking
    {
        public string bookingdetails { get; set; }
        public string redirectID { get; set; }
        public string price { get; set; }
        public string currency { get; set; }
        public string HAP { get; set; }
        public string confirmation { get; set; }
        public string TRVBookingredirectID { get; set; }
    }
   
}