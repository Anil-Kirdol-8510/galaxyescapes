using System;
using System.Collections.Specialized;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace DataModel
{
    public class SecureQueryString : NameValueCollection
    {
        public SecureQueryString() : base() { }
        private const string timeStampKey = "__TimeStamp__";

        // The key used for generating the encrypted string
        private const string cryptoKey = "fltdialcomp";
        private DateTime _expireTime = DateTime.MaxValue;

        // The Initialization Vector for the DES encryption routine
        private readonly byte[] IV = new byte[8] { 240, 3, 45, 29, 0, 76, 173, 59 };
        public SecureQueryString(string encryptedString)
        {
            deserialize(decrypt(encryptedString));
        }
        private void deserialize(string decryptedQueryString)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-GB");
            string[] nameValuePairs = decryptedQueryString.Split('&');
            for (int i = 0; i < nameValuePairs.Length; i++)
            {
                string[] nameValue = nameValuePairs[i].Split('=');
                if (nameValue.Length == 2)
                {
                    base.Add(nameValue[0], nameValue[1]);
                }
            }
        }
        private string decrypt(string encryptedQueryString)
        {
            try
            {
                encryptedQueryString = HttpUtility.UrlDecode(encryptedQueryString);
                encryptedQueryString = encryptedQueryString.Replace(" ", "+");
                byte[] buffer = Convert.FromBase64String(encryptedQueryString);
                TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider MD5 = new MD5CryptoServiceProvider();
                des.Key = MD5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(cryptoKey));
                des.IV = IV;
                return Encoding.ASCII.GetString(
                    des.CreateDecryptor().TransformFinalBlock(
                        buffer,
                        0,
                        buffer.Length
                    )
                );
            }
            catch (CryptographicException)
            {
                throw new InvalidQueryStringException();
            }
            catch (FormatException)
            {
                throw new InvalidQueryStringException();
            }
        }





        public DateTime ExpireTime
        {
            get
            {
                return _expireTime;
            }
            set
            {
                _expireTime = value;
            }
        }
    }
    public class InvalidQueryStringException : System.Exception
    {
        public InvalidQueryStringException() : base() { }
    }
    public class ExpiredQueryStringException : System.Exception
    {
        public ExpiredQueryStringException() : base() { }
    }
}
