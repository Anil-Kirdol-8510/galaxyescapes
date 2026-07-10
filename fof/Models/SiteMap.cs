using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace fof.Models
{
    public class SiteMap
    {
    }

    public class BusinessClassTemplateModel
    {
        public string Pagetype { get; set; }
        public string Pageurl { get; set; }
        public string Pagename { get; set; }
    }

    public class dataListAirlist
    {
        public string PageName { get; set; }
        public string PageUrl { get; set; }
        public string pagetype { get; set; }
    }
    public class dataList
    {
        public string pagename { get; set; }
        public string pageurl { get; set; }
        public string pagetype { get; set; }
    }
    public class BusinessFirstModel
    {
        public List<dataListAirlist> Airlist { get; set; } 
    }
}