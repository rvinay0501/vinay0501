using System;
class Factorial
{
	static void Main()
	{ 
		int a,res=1,i;
		Console.WriteLine("enter value");
		a=Convert.ToInt32(Console.ReadLine());
		for(i=1;i<=a;i++)
		{
			res=res*i;
			
		}
		Console.WriteLine("factorial of " + a + " is " +res);
		
	}
}