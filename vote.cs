using System;
class Vote
{
	static void Main()
	{
		Console.WriteLine("enter the age");
		int a=Convert.ToInt(Console.ReadLine());
		if(a>=18)
		Console.WriteLine("Eligable for voting");
		else
		Console.WriteLine("not eligable for voting");
	}
}