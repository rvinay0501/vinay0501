using System;
class WeekdaysUsingswitch
{
static void Main()
{
	Console.WriteLine("Enter a number between 1 to 7");
	//int x=Convert.ToInt32(Console.ReadLine());
	string x= Console.ReadLine();
	switch(x)
	{	
	case "1":
	Console.WriteLine("monday");break;
	case "2":
	Console.WriteLine("tuesday");break;
	case "3":
	Console.WriteLine("wednesday");break;
	case "4":
	Console.WriteLine("thursday");break;
	case "5":
	Console.WriteLine("friday");break;
	case "6":
	Console.WriteLine("saturday");break;
	case "7":
	Console.WriteLine("sunday");break;
	default:
	Console.WriteLine("enter 1 to 7");		
	break;	
	}
	
	
}
	
}