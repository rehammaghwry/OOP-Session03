using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class Driver
    {


        private int _driverId;
        private string _fullName;
        private int _phoneNumber;
        public Driver(int driverId, int phoneNum, string fullName)
        {
            _driverId = driverId;
            _fullName = fullName;
            _phoneNumber = phoneNum;

        }
        public int PhoneNumber { get; set; }
        public int DriverId { get; set; }
        public string FullName { get; set; }
    }
}
