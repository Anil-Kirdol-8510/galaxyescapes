using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace fof
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
               "Booking",
               "booking/{q}",
               new { Controller = "Booking", action = "Index", q = UrlParameter.Optional });

            routes.MapRoute(
               "Addservice",
               "addservice/{q}",
               new { Controller = "Addservice", action = "Index", q = UrlParameter.Optional });

            routes.MapRoute(
             "FlightResult",
             "flightresult/{id}",
             new { Controller = "FlightResult", action = "Index", id = UrlParameter.Optional });

            routes.MapRoute(
          "MoreFlight",
          "moreflights",
          new { Controller = "MoreResult", action = "Index", id = UrlParameter.Optional });

            routes.MapRoute(
             "MetaSearch",
             "metasearch",
             new { Controller = "MetaSearch", action = "Index", id = UrlParameter.Optional });

            routes.MapRoute(
             "MetaMaster",
             "metamaster",
             new { Controller = "FlightSearch", action = "flight", id = UrlParameter.Optional });

            routes.MapRoute(
             "FlightSearch",
             "flightsearch",
             new { Controller = "FlightSearch", action = "Index", id = UrlParameter.Optional });

            routes.MapRoute(
            "CallBackRequest",
            "CallBackRequest",
            new { Controller = "FlightResult", action = "CallBack", id = UrlParameter.Optional });

            routes.MapRoute(
             "SearchFlight",
             "searchflight",
             new { Controller = "FlightSearch", action = "search", id = UrlParameter.Optional });

            routes.MapRoute(
           "passengerDetails",
           "passengerdetails",
           new { Controller = "passengerDetails", action = "Index" });



            routes.MapRoute(
               "deals",
               "deals/{URL}",
               new { Controller = "CMS", action = "deals", URL = UrlParameter.Optional }
             );

            routes.MapRoute(
               "Sitemap",
               "sitemap",
               new { Controller = "SiteMap", action = "Index", URL = UrlParameter.Optional }
             );
            routes.MapRoute(
               "flights-to-usa",
               "flights-to-usa",
               new { Controller = "Home", action = "USA", URL = UrlParameter.Optional }
             );
            routes.MapRoute("flights-to-canada", "flights-to-canada",
            new { controller = "Home", action = "Canada" });

            routes.MapRoute("flights-to-australia", "flights-to-australia",
                new { controller = "Home", action = "Australia" });

            routes.MapRoute("flights-to-new-zealand", "flights-to-new-zealand",
                new { controller = "Home", action = "NewZealand" });

            routes.MapRoute("flights-to-middle-east", "flights-to-middle-east",
                new { controller = "Home", action = "MiddleEast" });

            routes.MapRoute("flights-to-africa", "flights-to-africa",
                new { controller = "Home", action = "Africa" });

            routes.MapRoute("flights-to-far-east", "flights-to-far-east",
                new { controller = "Home", action = "FarEast" });

            routes.MapRoute("flights-to-latin-america", "flights-to-latin-america",
                new { controller = "Home", action = "LatinAmerica" });

            routes.MapRoute("flights-to-caribbean", "flights-to-caribbean",
                new { controller = "Home", action = "Caribbean" });

            routes.MapRoute("flights-to-asia", "flights-to-asia",
                new { controller = "Home", action = "Asia" });

            routes.MapRoute("flights-to-mexico", "flights-to-mexico",
                new { controller = "Home", action = "Mexico" });

            routes.MapRoute("flights-to-europe", "flights-to-europe",
                new { controller = "Home", action = "Europe" });

            routes.MapRoute("bc-new-york", "business-class/new-york",
    new { controller = "Home", action = "NewYork" });

            routes.MapRoute("bc-bangkok", "business-class/bangkok",
                new { controller = "Home", action = "Bangkok" });

            routes.MapRoute("bc-san-francisco", "business-class/san-francisco",
                new { controller = "Home", action = "SanFrancisco" });

            routes.MapRoute("bc-los-angeles", "business-class/los-angeles",
                new { controller = "Home", action = "LosAngeles" });

            routes.MapRoute("bc-singapore", "business-class/singapore",
                new { controller = "Home", action = "Singapore" });

            routes.MapRoute("bc-chicago", "business-class/chicago",
                new { controller = "Home", action = "Chicago" });

            routes.MapRoute("bc-antigua", "business-class/antigua",
                new { controller = "Home", action = "Antigua" });

            routes.MapRoute("bc-orlando", "business-class/orlando",
                new { controller = "Home", action = "Orlando" });

            routes.MapRoute("bc-miami", "business-class/miami",
                new { controller = "Home", action = "Miami" });

            routes.MapRoute("bc-newark", "business-class/newark",
                new { controller = "Home", action = "Newark" });

            routes.MapRoute("bc-houston", "business-class/houston",
                new { controller = "Home", action = "Houston" });

            routes.MapRoute("bc-tampa", "business-class/tampa",
                new { controller = "Home", action = "Tampa" });

            routes.MapRoute("bc-montego-bay", "business-class/montego-bay",
                new { controller = "Home", action = "MontegoBay" });

            routes.MapRoute("bc-barbados", "business-class/barbados",
                new { controller = "Home", action = "Barbados" });

            routes.MapRoute("bc-kingston", "business-class/kingston",
                new { controller = "Home", action = "Kingston" });

            routes.MapRoute("bc-hong-kong", "business-class/hong-kong",
                new { controller = "Home", action = "HongKong" });


            routes.MapRoute("pe-new-york", "premium-economy/new-york",
    new { controller = "Home", action = "PENewYork" });

            routes.MapRoute("pe-bangkok", "premium-economy/bangkok",
                new { controller = "Home", action = "PEBangkok" });

            routes.MapRoute("pe-singapore", "premium-economy/singapore",
                new { controller = "Home", action = "PESingapore" });

            routes.MapRoute("pe-san-francisco", "premium-economy/san-francisco",
                new { controller = "Home", action = "PESanFrancisco" });

            routes.MapRoute("pe-los-angeles", "premium-economy/los-angeles",
                new { controller = "Home", action = "PELosAngeles" });

            routes.MapRoute("pe-chicago", "premium-economy/chicago",
                new { controller = "Home", action = "PEChicago" });

            routes.MapRoute("pe-antigua", "premium-economy/antigua",
                new { controller = "Home", action = "PEAntigua" });

            routes.MapRoute("pe-orlando", "premium-economy/orlando",
                new { controller = "Home", action = "PEOrlando" });

            routes.MapRoute("pe-miami", "premium-economy/miami",
                new { controller = "Home", action = "PEMiami" });

            routes.MapRoute("pe-newark", "premium-economy/newark",
                new { controller = "Home", action = "PENewark" });

            routes.MapRoute("pe-houston", "premium-economy/houston",
                new { controller = "Home", action = "PEHouston" });

            routes.MapRoute("pe-tampa", "premium-economy/tampa",
                new { controller = "Home", action = "PETampa" });

            routes.MapRoute("pe-montego-bay", "premium-economy/montego-bay",
                new { controller = "Home", action = "PEMontegoBay" });

            routes.MapRoute("pe-barbados", "premium-economy/barbados",
                new { controller = "Home", action = "PEBarbados" });

            routes.MapRoute("pe-kingston", "premium-economy/kingston",
                new { controller = "Home", action = "PEKingston" });

            routes.MapRoute("pe-hong-kong", "premium-economy/hong-kong",
                new { controller = "Home", action = "PEHongKong" });


            routes.MapRoute(
               "TravelGuidest",
               "travel-guides",
               new { Controller = "Home", action = "travelguide", URL = UrlParameter.Optional }
             );


            routes.MapRoute(
               "blog",
               "blog",
               new { Controller = "Home", action = "blog", URL = UrlParameter.Optional }
             );
            routes.MapRoute(
               "Enquiry",
               "flight-enquiry",
               new { Controller = "Home", action = "enquiry", URL = UrlParameter.Optional }
             );
            routes.MapRoute(
               "Hoteldetail",
               "hotel-detail",
               new { Controller = "Hotel", action = "hoteldetail", URL = UrlParameter.Optional }
             );
            routes.MapRoute(
               "Hotellist",
               "hotel-list",
               new { Controller = "Hotel", action = "hotellist", URL = UrlParameter.Optional }
             );

            routes.MapRoute(
               "About",
               "about",
               new { Controller = "Home", action = "About", URL = UrlParameter.Optional }
             );
            routes.MapRoute(
              "Contact",
              "contact",
              new { Controller = "Home", action = "Contact", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
              "Disclaimer",
              "disclaimer",
              new { Controller = "Home", action = "Disclaimer", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
              "verification",
              "verification",
              new { Controller = "Home", action = "verification", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
             "Privacy",
             "privacy",
             new { Controller = "Home", action = "Privacy", URL = UrlParameter.Optional }
           );

            routes.MapRoute(
             "Terms",
             "terms",
             new { Controller = "Home", action = "Terms", URL = UrlParameter.Optional }
           );

            routes.MapRoute(
              "Enquiry_now",
              "enquiry-now",
              new { Controller = "Home", action = "Enquiry_now", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
              "FAQ",
              "faq",
              new { Controller = "Home", action = "faq", URL = UrlParameter.Optional }
            );
            
            routes.MapRoute(
              "travel-documents",
              "travel-documents",
              new { Controller = "Home", action = "TravelDocument", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
              "AirportServices",
              "airportservices",
              new { Controller = "Home", action = "airportservices", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
              "CustomerRelation",
              "customerrelation",
              new { Controller = "Home", action = "customerrelation", URL = UrlParameter.Optional }
            );

            routes.MapRoute(
             "mytrip",
             "my-trip",
             new { Controller = "Home", action = "mytrip", URL = UrlParameter.Optional }
           );

            routes.MapRoute(
             "Fly_now_pay_later",
             "Fly-now-pay-later",
             new { Controller = "Home", action = "Fly_now_pay_later", URL = UrlParameter.Optional }
           );

            routes.MapRoute(
             "DubaiActivity",
             "dubai-activities",
             new { Controller = "Home", action = "DubaiActivity", URL = UrlParameter.Optional }
           );

            routes.MapRoute(
            "Destinations",
            "flights/{URL}",
            new { Controller = "CMS", action = "Destinations", URL = UrlParameter.Optional }
          );

            routes.MapRoute(
              "Airline",
              "airlines/{URL}",
              new { Controller = "CMS", action = "AirlinePages", URL = UrlParameter.Optional }
            );
            routes.MapRoute(
          "First",
          "first-class/{URL}",
          new { Controller = "CMS", action = "FirstClass", URL = UrlParameter.Optional }
        );
            routes.MapRoute(
            "Business",
            "business-class/{URL}",
            new { Controller = "CMS", action = "BusinessClass", URL = UrlParameter.Optional }
          );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );

        }
    }
}
