using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakennOOP3.Models.SmartHome.Interfaces
{
    internal interface ISmartDevice
    {
        void TurnOn();
        void TurnOff();
        void ShowStatus();
    }
}
