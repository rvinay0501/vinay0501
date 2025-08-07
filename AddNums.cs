using System;
class AddNums
{
static void Main()
{
int x,y,z;
Console.Write("enter x value:");
string s1= Console.ReadLine();
x=int.Parse(s1);
Console.Write("enter y value:");
string s2=Console.ReadLine();
y=int.Parse(s2);
z=x+y;
Console.WriteLine("sum of{0} & {1} is:{2}",x,y,z);
}
}