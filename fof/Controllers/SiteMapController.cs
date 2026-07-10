using fof.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace fof.Controllers
{
    public class SiteMapController : Controller
    {
        // GET: SiteMap
        public ActionResult Index()
        {
            BusinessFirstModel businessModel = new BusinessFirstModel();

            List<dataListAirlist> airlist = new List<dataListAirlist>();
            DataTable td = GEtSiteMapURLS();
            foreach (DataRow row in td.Rows)
            {
                dataListAirlist air = new dataListAirlist();
                air.PageName = row.ItemArray[0].ToString();
                air.PageUrl = row.ItemArray[1].ToString();
                air.pagetype = row.ItemArray[2].ToString();
                airlist.Add(air);
            }
            businessModel.Airlist = airlist;
            return View(businessModel);
        }
        public ActionResult SiteMap()
        {
            BusinessFirstModel businessModel = new BusinessFirstModel();

            List<dataListAirlist> airlist = new List<dataListAirlist>();
            DataTable td = GEtSiteMapURLS();
            foreach (DataRow row in td.Rows)
            {
                dataListAirlist air = new dataListAirlist();
                air.PageName = row.ItemArray[0].ToString();
                air.PageUrl = row.ItemArray[1].ToString().ToLower();
                air.pagetype = row.ItemArray[2].ToString().ToLower();
                airlist.Add(air);
            }
            businessModel.Airlist = airlist;
            return View(businessModel);
        }
        private DataTable GEtSiteMapURLS()
        {
            SqlParameter[] param = new SqlParameter[1];
            var Prefix = "Airline";
            string constr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(constr))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("Get_Set_Alldynamicpages", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    param[0] = new SqlParameter("@Prefix", SqlDbType.NVarChar, 100);
                    param[0].Value = Prefix;

                    command.Parameters.AddRange(param);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataSet dts = new DataSet();
                        adapter.Fill(dts);
                        DataTable dt = new DataTable();
                        dt.Merge(dts.Tables[0]);
                        dt.Merge(dts.Tables[1]);
                        dt.Merge(dts.Tables[2]);
                        return dt;
                    }
                }
            }

        }

    }
}