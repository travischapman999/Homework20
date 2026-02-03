using System;
using System.Collections.Generic;
using System.Text;

namespace Appliances
{
    public abstract class Appliance
    {
        public abstract void TurnOn();
        public abstract void TurnOff();
    }
    public class WashingMachine : Appliance
    {
        public override void TurnOn()
        {
            Console.WriteLine("Washing machine is now on.");
        }
        public override void TurnOff()
        {
            Console.WriteLine("Washing machine is now off.");
        }
    }
    public class Refrigerator : Appliance
    {
		public override void TurnOn()
		{
            Console.WriteLine("Refrigerator is now on.");
		}
		public override void TurnOff()
		{
            Console.WriteLine("Refrigerator is now off.");
		}
	}
}
