using DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace fof.Models
{
    public class DefaultCredential
    {
        private Credential _defaultCredential;
        public DefaultCredential()
        {
            _defaultCredential = new Credential();
            _defaultCredential.Company_ID = "GFS";
            _defaultCredential.Hap = "FLG_US";
            _defaultCredential.Hap_Password = "tr@365";


            _defaultCredential.Hap_Type = "LIVE";

        }

        public Credential Default_Credential
        {
            get { return _defaultCredential; }
            set { _defaultCredential = value; }
        }
    }
}