using System;
class Arithmatic Operators
{
	static void Main()
	{
		int a,b;
		Console.WriteLine("enter a,b values");
		a=Convert.ToInt32(Console.ReadLine());
		b=Convert.ToInt32(Console.ReadLine());
		int sum = a+b;
		int sub = a-b;
		int mul = a*b;
		int div = a/b;
		int mod = a%b;
		
		Console.WriteLine("addition : "+sum);	
		Console.WriteLine("subtraction : "+sub);
	    Console.WriteLine("multiplication : "+mul);
        Console.WriteLine("division : "+div);
		Console.WriteLine("modulus : "+mod);

	}
}