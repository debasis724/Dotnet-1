// See https://aka.ms/new-console-template for more information
using print;
using System.Reflection.Metadata;

Console.WriteLine("Hello, World!");
IPrintable doc = new document();
doc.print();
Console.WriteLine("Document format : " + doc.PrintFormat);
IPrintable img = new Image();
img.print();
Console.WriteLine("Document format : " + img.PrintFormat);

