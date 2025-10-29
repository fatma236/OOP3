using MakennOOP3.Models.SmartHome.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.SmartHome
{
    internal class Heater : ISmartDevice
    {
        private bool IsOn = false;

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("Heater turned ON");
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("Heater turned OFF");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Heater status: {(IsOn ? "ON" : "OFF")}");
        }
    }
}
