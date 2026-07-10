using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel
{
    public class Miscellaneous
    {
        public static void SetError(string ID, string Message)
        {
            Hashtable htblError = new Hashtable();
            htblError["ID"] = ID;
            htblError["Message"] = Message;

            SecureQueryString sqs = new SecureQueryString();
            sqs["appError"] = "true";
            sqs.ExpireTime = DateTime.Now.AddMinutes(120);

            // Session["_Error"] = htblError;
            //System.Web.HttpContext.Current.Response.Redirect("~/Error.aspx?q=" + sqs.ToString(), false);

            Message = System.Web.HttpUtility.UrlEncode(Message);
            System.Web.HttpContext.Current.Response.Redirect("~/Error.aspx?q=" + Message, false);
        }
        #region CampaignMaster

        public static DataTable GET_Campaign_Master(string CampID, string CompanyID)
        {
            GetSetDatabase objGetSetDatabase = new GetSetDatabase();
            return objGetSetDatabase.GET_Campaign_Master(CampID, CompanyID);
        }

        #endregion
    }
}
