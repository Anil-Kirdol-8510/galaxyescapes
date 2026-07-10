using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace fof.Models
{
    public class CMS
    {
    }

    public class Airline
    { 
        public string PageType { get; set; }
        public string PageName { get; set; }

        public string airlineCode { get; set; }

        public string AirlineBannerImg { get; set; }

        public string PageUrl { get; set; }

        public string MetaUrl { get; set; }

        public string PageTitle { get; set; }

        public string BannerHeding { get; set; }

        public string bannerSubheading { get; set; }

        public string DealsHeading { get; set; }

        public string DealsContent { get; set; }

        public string Faq { get; set; }

        public string content { get; set; }

        public DateTime createdate { get; set; }
        public string createdby { get; set; }

        public bool isActive { get; set; }
        public string CompanyId { get; set; }

        public DateTime updatedate { get; set; }

    }

    public class BusinessClassPage
    {
        public string pagename { get; set; }
        public string pagetype { get; set; }

        public string bannerImage { get; set; }

        public string bannerheading { get; set; }

        public string bannersubheading { get; set; }

        public string topcontentheading { get; set; }

        public string topcontent { get; set; }

        public string maincontent { get; set; }

        public string businesscontent { get; set; }

        public string faq { get; set; }

        public string pageurl { get; set; }

        public string metatitle { get; set; }

        public string metadescription { get; set; }

        public bool isActive { get; set; }
        public DateTime createddate { get; set; }

        public DateTime updatedate { get; set; }
        public string createdby { get; set; }

        public string CompanyId { get; set; }
    }

    public class DealsPage
    {
        public string Pagetype { get; set; }
        public string PageName { get; set; }
        public string PageUrl { get; set; }

        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        public string BannerImage { get; set; }

        public string BannerHeading { get; set; }

        public string BannerSubheading { get; set; }

        public string MainContent { get; set; }

        public string Faq { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public string CreatedBy { get; set; }
        public string CompanyId { get; set; }
    }

    public class FirstClassPage
    {
        public string pagename { get; set; }
        public string pagetype { get; set; }

        public string bannerImage { get; set; }

        public string bannerheading { get; set; }

        public string bannersubheading { get; set; }

        public string topcontentheading { get; set; }

        public string topcontent { get; set; }

        public string maincontent { get; set; }

        public string businesscontent { get; set; }

        public string faq { get; set; }

        public string pageurl { get; set; }

        public string metatitle { get; set; }

        public string metadescription { get; set; }

        public bool isActive { get; set; }
        public DateTime createddate { get; set; }

        public DateTime updatedate { get; set; }
        public string createdby { get; set; }

        public string CompanyId { get; set; }
    }

    public class Destinations
    {
        public string PageName { get; set; }
        public string Pagetype { get; set; }
        public string PageUrl { get; set; }

        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        public string BannerImage { get; set; }

        public string BannerHeading { get; set; }

        public string BannerSubheading { get; set; }

        public string MainContent { get; set; }

        public string Faq { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public string CreatedBy { get; set; }
        public string CompanyId { get; set; }
    }
}