
namespace ct.Models
{
    public class CabinClass
    {

        private string _cabinClassCode;
        public string Code
        {
            get { return _cabinClassCode; }
            set { _cabinClassCode = value;
            _cabinClassName = GetCabinClassName(_cabinClassCode);
            }
        }


        private string _cabinClassName;
        public string Name
        {
            get { return _cabinClassName; }
            set { _cabinClassName = value;
            _cabinClassCode = GetCabinClassCode(_cabinClassName);
            
            }
        }


        public string GetCabinClassName(string CabinClassCode)
        {
            string cabinClassName = string.Empty;
            CabinClassCode = CabinClassCode.Trim().ToUpper();
            switch(CabinClassCode)
            {
                case "Y":
                    cabinClassName = "Economy";
                    break;
                case "C":
                    cabinClassName = "Business";
                    break;
                case "F":
                    cabinClassName = "First";
                    break;

                case "W":
                    cabinClassName = "Premium Economy";
                    break;
                default:
                    cabinClassName = "Economy";
                    break;
            }
            return cabinClassName;
        }
        public string GetCabinClassCode(string CabinClassName)
        {
            string cabinClassCode = string.Empty;
            CabinClassName = CabinClassName.Trim().ToLower();
            switch (CabinClassName)
            {
                case "economy":
                    cabinClassCode = "Y";
                    break;
                case "business":
                    cabinClassCode = "C";
                    break;
                case "first":
                    cabinClassCode = "F";
                    break;
                case "premiumfirst":
                    cabinClassCode = "F";
                    break;
                case "premium first":
                    cabinClassCode = "F";
                    break;

                case "premium economy":
                    cabinClassCode = "W";
                    break;
                case "premiumeconomy":
                    cabinClassCode = "W";
                    break;
                default:
                    cabinClassCode = "Y";
                    break;
            }
            return cabinClassCode;
        }
    }
}
