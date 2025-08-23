using System;
class CheckInput
{
	static void Main()
	{
		char [] arr = {'a','b','c'};
		String n = Console.ReadLine();
		char ch = Convert.ToChar(n);
		int flag = 0;
		for(int i=0;i<arr.Length;i++)
		{
			Console.Write(arr[i]+" ");
		}
		Console.WriteLine();
		for(int i=0;i<arr.Length;i++)
		{
			if(arr[i] == ch){
				flag = 1;
			}
		}
		if(flag == 1){
			Console.WriteLine("It is present in the array");
		}
		else{
			Console.WriteLine("It is not present in the array");
		}
		
	}
}