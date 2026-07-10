using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ct.Models
{
   public class Company_Credential
    {

        private string _companyID = string.Empty;
        public string CompanyID
        {
            get { return _companyID; }

        }

        private string _hap = string.Empty;
        public string HAP
        {
            get { return _hap; }

        }

        private string _hapType = string.Empty;
        public string HAP_Type
        {
            get { return _hapType; }

        }

        private string _hapPwd = string.Empty;
        public string HAP_Password
        {
            get { return _hapPwd; }

        }


        private int _noOFDay = 3;
        public int AllowedAdvanceDays
        {

            get { return _noOFDay; }
            set { _noOFDay = value; }
        }


        public void Set_Company_Credential(string _companyCode, string _credentialType)
       {
           _companyID = _companyCode.Trim();
           _credentialType = _credentialType.Trim();

           if (String.IsNullOrEmpty(_companyID))
           {
               throw new ArgumentException("Invalid Company  : Company Not Registered.");
           }
            // Caching.Company_Credential(_companyID, "", "", "", "", _credentialType);
            // List<Credential> Credentials = null;

            List<Credential> Credentials = Caching.GetCredentialsAll(_companyCode);

            IEnumerable<Credential> cred = Credentials.Where(x => x.Hap.ToLower() == _companyCode.ToLower());
          //Credentials = (List<Credential>)HttpRuntime.Cache.Get(_companyID + _credentialType);
          //if (Credentials == null)
          //{

          //    Credentials = (List<Credential>)HttpRuntime.Cache.Get(_companyID );
          //}

           _credential = cred.ToList();
           //if (cred != null && cred.Count() > 0)
           //{
           //    _hap = cred[0].Hap;
           //    _hapType = cred[0].Hap_Type;
           //    _hapPwd = cred[0].Hap_Password;

           //}


       }

       public void Set_Company_Credential(string _companyCode, string _hapID, string _haptype)
       {
           _companyID = _companyCode.Trim(); _hapType = _haptype.Trim();
           if (String.IsNullOrEmpty(_companyID))
           {
               throw new ArgumentException("Invalid Company  : Company Not Registered.");
           }
           Caching.Company_Credential(_companyID, "", "", _hapID, "", _hapType);
           List<Credential> Credentials = (List<Credential>)HttpRuntime.Cache.Get(_companyID + _hapType);

           _credential = Credentials;
           if (Credentials != null && Credentials.Count > 0)
           {
               _hap = Credentials[0].Hap;
               _hapType = Credentials[0].Hap_Type;
               _hapPwd = Credentials[0].Hap_Password;
                _noOFDay = Credentials[0].AllowedAdvanceDays;
           }


       }

       private List<Credential> _credential = new List<Credential>();
       public List<Credential> Credentials
       {
           get { return _credential; }

       }


    }
}
