using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DataModel
{
    public class Company_Credential
    {

        private string _companyID = string.Empty;
        public string CompanyID
        {
            get { return _companyID; }
            set { _companyID = value; }

        }

        private string _hap = string.Empty;
        public string HAP
        {
            get { return _hap; }
            set { _hap = value; }

        }

        private string _hapType = string.Empty;
        public string HAP_Type
        {
            get { return _hapType; }
            set { _hapType = value; }
        }

        private string _hapPwd = string.Empty;
        public string HAP_Password
        {
            get { return _hapPwd; }
            set { _hapPwd = value; }

        }

        private string _agentID = "1";
        public string AgentID
        {
            get { return _agentID; }
            set { _agentID = value; }
        }

        private string _branchID = "1";
        public string BranchID
        {
            get { return _branchID; }
            set { _branchID = value; }
        }


        private string _customerType = string.Empty;
        public string CustomerType
        {
            get { return _customerType; }
            set { _customerType = value; }
        }

        public void Set_Company_Credential(string _companyCode, string _haptype)
        {
            _companyID = _companyCode.Trim(); _hapType = _haptype.Trim();
            if (String.IsNullOrEmpty(_companyID))
            {
                throw new ArgumentException("Invalid Company  : Company Not Registered.");
            }
            Caching.Company_Credential(_companyID, "", "", "", "", _hapType);
            List<Credential> Credentials = (List<Credential>)HttpRuntime.Cache.Get(_companyID + _hapType);

            _credential = Credentials;
            if (Credentials != null && Credentials.Count > 0)
            {
                _hap = Credentials[0].Hap;
                _hapType = Credentials[0].Hap_Type;
                _hapPwd = Credentials[0].Hap_Password;
            }
        }

        public void Set_Company_Credential(string __companyCode, string __hap, string __hapPwd, string __haptype)
        {
            _companyID = __companyCode.Trim();
            _hap = __hap.Trim();
            _hapType = __haptype.Trim();
            _hapPwd = __hapPwd.Trim();


            if (String.IsNullOrEmpty(_companyID))
            {
                throw new ArgumentException("Invalid Company  : Company Not Registered.");
            }
            Caching.Company_Credential(_companyID, "", "", "", "", _hapType);
        }
        private List<Credential> _credential = new List<Credential>();
        public List<Credential> Credentials
        {
            get { return _credential; }
            set { _credential = value; }

        }
    }
}
