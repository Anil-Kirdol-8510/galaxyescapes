using DataModel;
using Elmah;
using fof.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Runtime.Remoting.Messaging;
using System.IO;

namespace fof.Controllers
{
    public class MetaSearchController : Controller
    {
        string searchID = string.Empty;
        string from, to, departDate, returnDate, cabinClass, preferedAirline, company, campaign, campaignType, pwd, valCarrier, metasearchID = string.Empty;
        bool tripType, nonStop, isCalendar = false; int Adults, Childs, infants = 0;
        // GET: MetaSearch
        public ActionResult Index()
        {
            string RequestQS = "?";
            try
            {
                //Init_SearchQuery();

                if (isCalendar)
                    RequestQS = RequestQS + "redirectPage=~/";

                else
                    RequestQS = RequestQS + "redirectPage=searchflight";


                RequestQS = RequestQS + "&searchID=" + searchID.ToString();
                RequestQS = RequestQS + "&origin=" + Request.Params["org"].ToString();
                RequestQS = RequestQS + "&destination=" + Request.Params["dest"].ToString();
                RequestQS = RequestQS + "&originCode=" + Request.Params["org"].ToString();
                RequestQS = RequestQS + "&destinationCode=" + Request.Params["dest"].ToString();
                RequestQS = RequestQS + "&DepartDate=" + Request.Params["departDate"].ToString();

                RequestQS = RequestQS + "&ReturnDate=" + Request.Params["returnDate"].ToString();
                RequestQS = RequestQS + "&FNonStop=" + Request.Params["DFlights"].ToString();
                RequestQS = RequestQS + "&classtype=" + Request.Params["classType"].ToString();
                RequestQS = RequestQS + "&hdnTripType=" + Request.Params["isReturn"].ToString();
                RequestQS = RequestQS + "&AdultPaxCount=" + Request.Params["adt"].ToString();
                RequestQS = RequestQS + "&ChildPaxCount=" + Request.Params["chd"].ToString();
                RequestQS = RequestQS + "&InfantLapPaxCount=" + Request.Params["inf"].ToString();
                RequestQS = RequestQS + "&isFlx=" + Request.Params["isFlx"].ToString();
                RequestQS = RequestQS + "&campaign=" + Request.Params["campaign"].ToString();
                RequestQS = RequestQS + "&airline=" + Request.Params["airline"].ToString();
                if (!string.IsNullOrEmpty(Request.Params["q"]))
                {
                    RequestQS = RequestQS + "&q=" + Request.Params["q"].ToString();
                }
                RequestQS = RequestQS + "&searchID=";
                //Init_SearchQuery();
                //Init_SearchQuery();
                //SearchLowFares(System.Web.HttpContext.Current);
                //var dir = Server.MapPath("~/App_Data/Result/");
                //var filePath = Path.Combine(Server.MapPath("~/App_Data/Result/"), System.IO.Path.GetFileName(metasearchID.ToString() + ".txt"));
                //SearchAsynch osysnch = new SearchAsynch();
                //IAsyncResult ar = osysnch.FlightSearchAsync(SearchDetails.Current(metasearchID.ToString()), filePath, metasearchID.ToString());
                //Session["fltResult"] = ar;

                //if (Convert.ToDateTime(departDate) <= DateTime.Now)
                //    Response.RedirectPermanent("~/", true);



                //int i = 0;

                //do
                //{
                //    var k = IsResultAvailable();
                //    if (k == "1")
                //    {
                //        i = 1;
                //    }

                //    if (i == 1 )
                //        break;

                //} while (i < 1);


                //if(i==1)
                //{
                //    return RedirectPermanent("~/FlightResult/" + metasearchID + "");

                //}
                //else
                //{
                //    Response.RedirectPermanent("~/", true);
                //}
                if (!string.IsNullOrEmpty(Request.QueryString["source"]))
                {
                    return RedirectPermanent("~/searchflight" + RequestQS.ToString() + "&source=DIR");
                }
                else
                {
                    return RedirectPermanent("~/searchflight" + RequestQS.ToString() + "&source=DIR");
                }



            }
            catch (ExpiredQueryStringException ex2)
            {
                //misce.SetError("", "Your query string has been expired!");
                //ErrorSignal.FromCurrentContext().Raise(ex2);
            }
            catch (InvalidQueryStringException ex1)
            {
                // misce.SetError("", "Your query string is invalid or corrupt!");
                //ErrorSignal.FromCurrentContext().Raise(ex1);
            }
            catch (Exception ex)
            {
                // misce.SetError("", query);
                //ErrorSignal.FromCurrentContext().Raise(ex);
            }
            return RedirectPermanent("~/searchflight" + RequestQS.ToString() + "&source=DIR");
        }

        //private void Init_SearchQuery()
        //{
        //    DefaultCredential credeential = new DefaultCredential();
        //    string query = string.Empty;
        //    #region Set Searching parameters

        //    from = Request.QueryString["org"];

        //    to = Request.QueryString["dest"];

        //    departDate = Request.QueryString["departDate"];

        //    returnDate = Request.QueryString["returnDate"];

        //    Adults = Convert.ToInt32(Request.QueryString["adt"]);
        //    query += " adt " + Adults;
        //    Childs = Convert.ToInt32(Request.QueryString["chd"]);
        //    query += " chd " + Childs;
        //    infants = Convert.ToInt32(Request.QueryString["inf"]);
        //    query += " inf " + infants;
        //    isCalendar = Convert.ToBoolean(Request.QueryString["isFlx"]);

        //    tripType = Convert.ToBoolean(Request.QueryString["isReturn"]);

        //    //index = qs["index"].ToString();
        //    preferedAirline = Request.QueryString["airline"].ToString();
        //    valCarrier = "";
        //    query += " airline " + preferedAirline;
        //    cabinClass = Request.QueryString["classtype"].ToString();
        //    query += " cabinClass " + cabinClass;
        //    campaign = Request.QueryString["campaign"].ToString();
        //    company = credeential.Default_Credential.Hap;

        //    #region Set Company and Credintial password
        //    System.Data.DataTable dt = Miscellaneous.GET_Campaign_Master(campaign, company);
        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        campaign = dt.Rows[0]["CampID"].ToString();
        //        company = dt.Rows[0]["CompanyID"].ToString();
        //        pwd = dt.Rows[0]["CampPassword"].ToString();
        //        campaignType = "LIVE";
        //        sourceMedia(campaign);
        //    }
        //    else
        //    {


        //        campaign = credeential.Default_Credential.Company_ID;
        //        company = credeential.Default_Credential.Hap;
        //        pwd = credeential.Default_Credential.Hap_Password;
        //        campaignType = credeential.Default_Credential.Hap_Type;

        //    }
        //    #endregion
        //    query += " campaign " + campaign;
        //    //totalPrice = qs["totalFare"].ToString();
        //    //if (qs["UID"] != null)
        //    //{
        //    metasearchID = Guid.NewGuid().ToString();
        //    //}
        //    //PageTracker oTrack = new PageTracker();
        //    //oTrack.PageTrack(System.Web.HttpContext.Current, from, to, departDate, returnDate, campaign, query, campaign, metasearchID, "");
        //    #endregion

        //    HttpCookie nameCookie = new HttpCookie("TD_SourceMedia");
        //    nameCookie.Values["TD_SourceMedia"] = campaign.ToUpper();

        //    nameCookie.Expires = DateTime.Now.AddHours(6);

        //    Response.Cookies.Add(nameCookie);
        //}
        //public void SearchLowFares(object someParameter)
        //{
        //    Trip_Type TT = Trip_Type.Return_Trip;

        //    if (tripType)
        //    { TT = Trip_Type.Return_Trip; }
        //    else if (tripType == false)
        //    { TT = Trip_Type.OneWay_Trip; }

        //    FlightsBL OLowfareSearch = new FlightsBL();
        //    if (string.IsNullOrEmpty(metasearchID))
        //    {
        //        metasearchID = Guid.NewGuid().ToString();
        //    }
        //    OLowfareSearch.LowFareSearch(from, to, departDate, returnDate,
        //           TT, cabinClass, Adults, Childs,
        //           infants, nonStop, isCalendar ? 3 : 0, preferedAirline, company, campaign, pwd, campaignType, metasearchID, someParameter);

        //}
        //public string IsResultAvailable()
        //{
        //    string response = "";
        //    try
        //    {
        //        Response.Clear();
        //        AsyncResult ar = (AsyncResult)Session["fltResult"];

        //        if (ar != null && ar.IsCompleted != null)
        //        {
        //            if (ar.IsCompleted)
        //            {
        //                response = "1";
        //                //return RedirectPermanent("~/searchflight" + RequestQS.ToString() + "&source=DIR");
        //                //return RedirectPermanent("~/FlightResult/@Model.searchID" + RequestQS.ToString() + "&source=DIR");
        //            }

        //            else
        //            {
        //                response = "0";
        //            }
        //            // Response.End();
        //        }
        //        else
        //        {
        //            Miscellaneous.SetError("", "Search Session has been expired, Please search again");
        //        }

        //    }
        //    catch (NullReferenceException ne)
        //    {
        //        response = "2";
        //        //ErrorSignal.FromCurrentContext().Raise(ne);

        //        Miscellaneous.SetError("", "Search Session has been expired, Please search again");

        //    }
        //    catch (Exception ex)
        //    {
        //        response = "2";
        //        // ErrorSignal.FromCurrentContext().Raise(ex);
        //        Miscellaneous.SetError("", "Search Session has been expired, Please search again");
        //    }
        //    return response;
        //}
        ////private void Init_SearchQuery()
        ////{
        ////    string query = string.Empty;
        ////    #region Set Searching parameters

        ////    from = Request.Params["org"].ToString();

        ////    to = Request.Params["dest"].ToString();

        ////    departDate = Request.Params["departDate"].ToString();

        ////    returnDate = Request.Params["returnDate"].ToString();

        ////    Adults = Convert.ToInt32(Request.Params["adt"]);
        ////    query += " adt " + Adults;
        ////    Childs = Convert.ToInt32(Request.Params["chd"]);
        ////    query += " chd " + Childs;
        ////    infants = Convert.ToInt32(Request.Params["inf"]);
        ////    query += " inf " + infants;
        ////    isCalendar = Convert.ToBoolean(Request.Params["isFlx"]);

        ////    if (Request.Params["JType"] != null)
        ////    {
        ////        if (Request.Params["JType"] == "2")
        ////            tripType = true;
        ////        else
        ////            tripType = false;
        ////    }

        ////    if (Request.Params["isReturn"] != null)
        ////    {
        ////        if (Request.Params["isReturn"] == "true")
        ////            tripType = true;
        ////        else
        ////            tripType = false;
        ////    }




        ////    preferedAirline = Request.Params["airline"].ToString();

        ////    query += " airline " + valCarrier;
        ////    cabinClass = Request.Params["classType"].ToString();
        ////    query += " cabinClass " + cabinClass;
        ////    campaign = Request.Params["campaign"].ToString();
        ////    company = Request.Params["company"].ToString();


        ////    #region Set Company and Credintial password
        ////    System.Data.DataTable dt = Miscellaneous.GET_Campaign_Master(campaign, company);
        ////    if (dt != null && dt.Rows.Count > 0)
        ////    {
        ////        campaign = dt.Rows[0]["CampID"].ToString();
        ////        company = dt.Rows[0]["CompanyID"].ToString();
        ////        pwd = dt.Rows[0]["CampPassword"].ToString();
        ////        campaignType = "LIVE";
        ////        sourceMedia(campaign);
        ////    }
        ////    else
        ////    {
        ////        DefaultCredential credeential = new DefaultCredential();
        ////        campaign = credeential.Default_Credential.Company_ID;
        ////        company = credeential.Default_Credential.Hap;
        ////        pwd = credeential.Default_Credential.Hap_Password;
        ////        campaignType = credeential.Default_Credential.Hap_Type;

        ////    }
        ////    #endregion
        ////    #endregion


        ////}
        //private void sourceMedia(string medialsource)
        //{
        //    try
        //    {

        //        HttpCookie nameCookie = new HttpCookie("TD_SourceMedia");
        //        nameCookie.Values["TD_SourceMedia"] = medialsource.ToUpper();

        //        nameCookie.Expires = DateTime.Now.AddHours(2);

        //        Response.Cookies.Add(nameCookie);
        //    }
        //    catch (Exception ex) { }
        //}


    }
}