using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace fof.Controllers
{
    public class HotelController : Controller
    {
        // GET: Hotel
        public ActionResult hotellist()
        {
            return View();
        }
        public ActionResult hoteldetail()
        {
            return View();
        }
    }
}