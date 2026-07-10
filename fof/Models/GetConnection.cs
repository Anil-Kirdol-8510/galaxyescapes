using System;
using System.Xml;

namespace DbConnection
{
    public class GetConnection
    {

        public string OpenConnection(string Dbname)
        {
            try
            {
                string ConnectionString=string.Empty;
                //XmlDocument xGetPath = new XmlDocument();

                //xGetPath.Load("C:\\RootConfigDial.xml");

                //foreach (System.Xml.XmlNode node in xGetPath.DocumentElement.SelectSingleNode("/Config/DBCon"))
                //{
                //    if (!string.IsNullOrEmpty(node.Attributes.Item(0).InnerText))
                //    {
                //        if (node.Attributes.Item(0).InnerText == Dbname.Trim())
                //        {
                //            ConnectionString = node.Attributes.Item(1).InnerText;

                //           break;

                //        }
                //    }
                //}
                switch (Dbname)
                {
                    case "IBE":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE"].ConnectionString;
                        break;
                    case "IBE2_AirfareCache":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE_Cache"].ConnectionString;
                        break;
                    case "IBE_M":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE_M"].ConnectionString;
                        break;
                    case "IBE_M_US":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE_M_US"].ConnectionString;
                        break;
                    case "IBE_Itin":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE_Itin"].ConnectionString;
                        break;
                    case "IBE2":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE"].ConnectionString;
                        break;
                    case "Caching":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Caching"].ConnectionString;
                        break;
                    case "ThirdPartySaver":
                        ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ThirdPartySaver"].ConnectionString;
                        break;
                }
                //if (Dbname== "IBE")
                //{
                //    ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE"].ConnectionString;
                //}
                //else if (Dbname == "IBE2_AirfareCache")
                //{
                //    ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE_Cache"].ConnectionString;
                //}
                //else if (Dbname == "IBE_M")
                //{
                //    ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["IBE_M"].ConnectionString;
                //}
                

                //
                return ConnectionString;
                
            }
            catch(Exception ex)
            {
               
                // LogWrite.WriteExceptionLog("DbConnection", "connection", ex);
                throw ex;
 
            }
        }
        

    }
}


