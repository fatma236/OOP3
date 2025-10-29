using MakennOOP3.Models.SmartHome.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.SmartHome
{
    internal class Fan : ISmartDevice
    {
        private bool IsOn = false;

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("Fan turned ON");
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("Fan turned OFF");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Fan status: {(IsOn ? "ON" : "OFF")}");
        }
    }
}
