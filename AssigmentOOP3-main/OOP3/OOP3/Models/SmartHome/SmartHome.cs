using MakennOOP3.Models.SmartHome.Enums;
using MakennOOP3.Models.SmartHome.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.SmartHome
{
    internal class SmartHome
    {
        private Dictionary<deviceType, ISmartDevice> devices = new Dictionary<deviceType, ISmartDevice>();

        public SmartHome()
        {
            devices[deviceType.Light] = new Light();
            devices[deviceType.Fan] = new Fan();
            devices[deviceType.AC] = new AC();
            devices[deviceType.Heater] = new Heater();
        }

        // Indexer  عشان نوصل للاجهزه
        public ISmartDevice this[deviceType type]
        {
            get
            {
                return devices[type];
            }
        }
    }
}
