using MakennOOP3.Models.SmartHome.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.SmartHome
{
    internal class Light : ISmartDevice
    {
        private bool IsOn = false;

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("Light turned ON");
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("Light turned OFF");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Light status: {(IsOn ? "ON" : "OFF")}");
        }
    }
}
