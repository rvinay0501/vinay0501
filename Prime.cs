using System;
class Prime
{
	static void Main()
	{
		int n,c=0,i;
		Console.WriteLine("enter a value");
		n=Convert.ToInt32(Console.ReadLine());
		for(i=2;i<n;i++)
		{
			if(n%i==0)
			{
				c++;
				break;
			}	
		}	
			if(c==0)
			Console.WriteLine("Prime");
			else
			Console.WriteLine("not prime");
		
	}
}