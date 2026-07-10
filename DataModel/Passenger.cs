using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel
{
    public class Passenger
    {
        public Passenger()
        {

        }
        public Passenger(int _paxID, string _paxType)
        {
            this.PaxType = _paxType;
            this.PaxId = _paxID;
        }
        public Passenger(int _paxID, string _paxType, string _Title, string _FirstName, string _LastName, string _Gender, string _Seat, string _Meal, string _Hap, DateTime _DOB,string _MiddleName)
        {
            this.PaxType = _paxType;
            this.PaxId = _paxID;
            this.Title = _Title;
            this.FirstName = _FirstName;
            this.LastName = _LastName;
            this.LastName = _MiddleName;
            this.Gender = _Gender;
            this.Seat = _Seat;
            this.Meal = _Meal;
            this.DOB = _DOB;
            this.Hap = _Hap;
        }
        public string PaxType { set; get; }
        public int PaxId { set; get; }
        public string Title { set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string MiddleName { set; get; }
        public string Gender { set; get; }
        public string Seat { set; get; }
        public string Hap { set; get; }
        public string Meal { set; get; }
        public DateTime DOB { set; get; }
    }
}
