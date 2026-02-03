using Appliances;
class Program
{
	public static void Main()
	{
		Appliance appliance1 = new WashingMachine();
		Appliance appliance2 = new Refrigerator();
		appliance1.TurnOn();
		appliance2.TurnOn();
		appliance1.TurnOff();
		appliance2.TurnOff();
	}
}