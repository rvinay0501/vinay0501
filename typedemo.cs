using System;
class TypesDemo
{
static void Main()
{
var i=100;
Console.WriteLine(i.GetType());
var f=3.14f;
Console.WriteLine(f.GetType());
var d=3.14;
Console.WriteLine(d.GetType());
var de=3.14m;
Console.WriteLine(de.GetType());
}
}