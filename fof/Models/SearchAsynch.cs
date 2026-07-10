using DataModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace fof.Models
{
    public class SearchAsynch
    {
        public string confirmationNumber = string.Empty;
        public string confirmationNumber1 = string.Empty;
        string filePath = string.Empty;
        string SearchGUID = string.Empty;
        string filePathFlaxi = string.Empty;


        #region Search
        public IAsyncResult FlightSearchAsync(SearchDetails someParameter, string path, string SearchId)
        {
            filePath = path; SearchGUID = SearchId;
            string statusDir = Path.GetDirectoryName(path) + "/Status";
            if (!Directory.Exists(statusDir))
            {
                Directory.CreateDirectory(statusDir);
            }

            // CREATE START TIME FILE
            string startTimeFile = Path.Combine(statusDir, SearchId + "_start.txt");
            File.WriteAllText(startTimeFile, DateTime.Now.ToString());

            // CREATE INITIAL STATUS FILE
            string statusFile = Path.Combine(statusDir, SearchId + "_status.txt");
            File.WriteAllText(statusFile, "PROCESSING");
            DoSomethingDelegate doSomethingDelegate = new DoSomethingDelegate(Search);
            IAsyncResult ar = doSomethingDelegate.BeginInvoke(someParameter, ref confirmationNumber, new AsyncCallback(FlightResultCallback), null);
            return ar;
        }
        private delegate void DoSomethingDelegate(SearchDetails someParameter, ref string confirmationNumber);
        private void FlightResultCallback(IAsyncResult ar)
        {
            AsyncResult aResult = (AsyncResult)ar;
            DoSomethingDelegate doSomethingDelegate = (DoSomethingDelegate)aResult.AsyncDelegate;
            doSomethingDelegate.EndInvoke(ref confirmationNumber, ar);
        }
        // SearchAsynch.cs - Add status file update

        private void Search(SearchDetails searchDeatails, ref string confirmationNumber)
        {
            try
            {
                FlightsBL OLowfareSearch = new FlightsBL();
                OLowfareSearch.CallLowFareSearch(searchDeatails, filePath, SearchGUID);

                // UPDATE STATUS TO COMPLETED
                string statusDir = Path.GetDirectoryName(filePath) + "/../Status";
                if (!Directory.Exists(statusDir))
                {
                    statusDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data/Status");
                    if (!Directory.Exists(statusDir))
                        Directory.CreateDirectory(statusDir);
                }

                string statusFile = Path.Combine(statusDir, SearchGUID + "_status.txt");
                System.IO.File.WriteAllText(statusFile, "COMPLETED");

                // Update tracker file
                string trackerFile = Path.Combine(statusDir, SearchGUID + "_tracker.json");
                if (System.IO.File.Exists(trackerFile))
                {
                    var tracker = new
                    {
                        SearchId = SearchGUID,
                        StartTime = DateTime.Now.ToString("o"),
                        Status = "COMPLETED",
                        FilePath = filePath
                    };
                    string jsonTracker = Newtonsoft.Json.JsonConvert.SerializeObject(tracker);
                    System.IO.File.WriteAllText(trackerFile, jsonTracker);
                }
            }
            catch (Exception ex)
            {
                // UPDATE STATUS TO ERROR
                string statusDir = Path.GetDirectoryName(filePath) + "/../Status";
                string statusFile = Path.Combine(statusDir, SearchGUID + "_status.txt");
                System.IO.File.WriteAllText(statusFile, "ERROR");
                throw;
            }
        }

        public static passengerSearchDetails SetPaxDetails(string Guid, passengerSearchDetails paxSearchResult)
        {
            SavepaxSearchResultFile(Guid, paxSearchResult);

            return paxSearchResult;
        }
        private static void SavepaxSearchResultFile(string uniCode, passengerSearchDetails paxSearchResult)
        {
            try
            {
                string filePath = GetpaxSearchResultFilePath(uniCode);
                string json = JsonConvert.SerializeObject(paxSearchResult, new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.None,
                    Formatting = Formatting.Indented,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
                System.IO.File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving search details: {ex.Message}");
            }
        }
        private static string GetpaxSearchResultFilePath(string uniCode)
        {
            string basePath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/paxSearchResult/");

            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }

            return Path.Combine(basePath, uniCode + ".txt");
        }
        public static passengerSearchDetails GetPaxDetails(string uniCode)
        {
            passengerSearchDetails resultObj = null;

            try
            {
                string filePath = GetpaxSearchResultFilePath(uniCode);

                if (System.IO.File.Exists(filePath))
                {
                    string json = System.IO.File.ReadAllText(filePath);

                    System.Web.Script.Serialization.JavaScriptSerializer js =
                        new System.Web.Script.Serialization.JavaScriptSerializer();

                    js.MaxJsonLength = Int32.MaxValue;

                    resultObj = js.Deserialize<passengerSearchDetails>(json);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.ToString());
            }

            return resultObj;
        }

        #endregion

    }
}
