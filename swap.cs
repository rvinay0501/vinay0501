using System;
class Swap
{
	static void Main()
	{
		int a=5,b=10;
		Console.WriteLine($"before swap:a={a},b={b}");
		a=b;
		b=a;
		Console.WriteLine($"after swap:a={a},b={b}");
	}
}