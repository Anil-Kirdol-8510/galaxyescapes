
namespace ct.Models
{
    public enum Trip_Type
    {
        OneWay_Trip = 0,
        Return_Trip = 1,
        Multi_trip = 2,
    }

   

    public enum Product_Type
    {
        ARF = 0,
        HTL = 1,
        INS = 2,
    }

    public enum Cabin_Class
    {
        Economy = 0,
        PremiumEconomy = 1,
        Business = 2,
        First = 3,
    }


    public enum Caching_OF
    {
        AIRPORT_LIST = 0,
        AIRLINE_LIST = 1,
        COMPANY_CREDENTIAL_LIST = 2,
        BLACKLIST_AIRLINES = 3,
        ALL_LIST = 4,
        RESTRICT_AIRLINES = 5,
    }


    public enum GDS
    {
        
        Worldspan = 1,            
        Galileo = 2,
        UAPI_Worldspan = 3,
        UAPI_Galileo = 4,
    }
}
