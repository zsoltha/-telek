using System.Xml.Serialization;
using etelek;

const string path = "..\\..\\..\\etelek.csv";

List<Etel> etelek = [];

using StreamReader sr = new(path);
while (!sr.EndOfStream)
{
    etelek.Add(new(sr.ReadLine()));
}

Console.WriteLine($"1f: {etelek.Count}");

var vane = etelek.Any(e => e.Ido > 60);
Console.WriteLine($"2f: {(vane ? "van" : "nincs")}");

var kozepes = etelek.Where(e => e.Nehezseg == "közepes" && e.Ido <= 20).Count();
Console.WriteLine($"3f: {kozepes}");

var atlag = etelek.Average(e => e.Ido);
Console.WriteLine($"4f: {atlag.ToString("0.00")}");

var osszes = etelek.Where(e => e.Kategoria == "édesség").Sum(e => e.Ido);
Console.WriteLine($"5f: {osszes} perc");



Console.WriteLine("6f: ");
Console.Write("Írj be egy kategóriát: ");
string valasz = Console.ReadLine();

for (int i = 0; i < etelek.Count; i++)
{
    if (etelek[i].Kategoria == valasz.ToLower())
    {
        Console.WriteLine($"{etelek[i].ToString()}" + "\n");
    }
}
var kat = etelek.Any(e => e.Kategoria == valasz.ToLower());
Console.WriteLine($"{(kat ? "" : "Ember, most jövök a templomból!")}");












