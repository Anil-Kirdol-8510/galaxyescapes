using System;

namespace ct.Models
{
    public class Departure : Airport
    {
        private string _terminal;
       
        
        public string Terminal
        {
            
            get { return _terminal; }
            set { _terminal = value; }
        }

        private string _date;
        public string Date
        {
            get { return _date; }
            set { _date = value; }
        }

        private string _time;
        public string Time
        {
            
            get { return _time; }
            set { _time = value; }
        }

        public string Day
        {
            get
            {
                if (_date != "")
                {
                    try
                    {
                        return Convert.ToDateTime(_date).ToString("ddd");
                    }
                    catch (System.FormatException) { }
                    catch (Exception) { }
                    return "";
                }
                else { return ""; }
            }

        }
        private string _dateTimeStamp;
        public string DateTimeStamp
        {

            get { return _dateTimeStamp; }
            set { _dateTimeStamp = value; }
        }
    }


    public class Arrival : Airport
    {
        private string _terminal;
        public string Terminal
        {
            get { return _terminal; }
            set { _terminal = value; }
        }

        private string _date;
        public string Date
        {
            get { return _date; }
            set { _date = value; }
        }

        private string _time;
        public string Time
        {
            get { return _time; }
            set { _time = value; }
        }

        public string Day
        {
            get
            {
                if (_date != "")
                {
                    return "";
                }
                else { return ""; }
            }

        }

        private string _dateTimeStamp;
        public string DateTimeStamp
        {

            get { return _dateTimeStamp; }
            set { _dateTimeStamp = value; }
        }
    }
}
