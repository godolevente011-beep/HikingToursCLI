const string FilePath = "..\\..\\..\\data\\tours.csv";
// 0. beolvasás
List<Tour> tours = [];
using StreamReader reader = new(FilePath);
_ = reader.ReadLine();
while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()!));
// 1.
Console.WriteLine($"1. feladat: Túrák száma: {tours.Count} db");
// 2.
int totalParticipants = tours.Sum(t => t.Participants);
Console.WriteLine($"2. feladat: Összes résztvevő: {totalParticipants} fő");
// 3.
var longest = tours.MaxBy(t => t.Distance);
Console.WriteLine($"3. feladat: A leghosszabb túra:\n\t{longest}");
// 4.
double averageDistance = tours.Average(t => t.Distance);
Console.WriteLine($"4. feladat: Az átlagos táv: {averageDistance:0.00} km");
// 5.
bool over30 = tours.Any(t => t.Participants > 30);
if (over30)
{
}
else
{
}
Console.WriteLine("5. feladat: Volt olyan túra, amelyen 30 főnél többen vettek részt.");
Console.WriteLine("5. feladat: Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
// 6.
    Console.WriteLine("6. feladat: A legfeljebb 10 km-es túrák:");
var shortTours = tours
.Where(t => t.Distance <= 10)
.OrderBy(t => t.Distance);
foreach (var tour in shortTours)
{
    Console.WriteLine($"\t{tour.Name}: {tour.Distance:0.0} km");
}
// 7.
Console.WriteLine("7. feladat: Hegységenként a túrák száma:");
var byMountain = tours
.GroupBy(t => t.Mountain)
.OrderByDescending(g => g.Count())
.ThenBy(g => g.Key);
foreach (var group in byMountain)
{

    Console.WriteLine($"\t{group.Key}: {group.Count()} db");
}
// 8.
Console.WriteLine("8. feladat: Hegységenként a résztvevők száma:");
var participantsByMountain = tours
.GroupBy(t => t.Mountain)
.OrderByDescending(g => g.Sum(t => t.Participants));
foreach (var group in participantsByMountain)
{

    Console.WriteLine($"\t{group.Key}: {group.Sum(t => t.Participants)} fő");
}
// 9.
Console.WriteLine("9. feladat: Túravezetőnként a leghosszabb túra:");
var byGuide = tours
.GroupBy(t => t.Guide)
.OrderBy(g => g.Key);
foreach (var group in byGuide)
{

    var top = group.MaxBy(t => t.Distance)!;
    Console.WriteLine($"\t{group.Key}: {top.Name} ({top.Distance:0.0} km)");
}
// Szorgalmi
var cserhat = tours.Where(t => t.Mountain == "Cserhát");
using StreamWriter writer = new("..\\..\\..\\data\\cserhat.txt");
foreach (var tour in cserhat)
{
    writer.WriteLine($"{tour.Date:yyyy.MM.dd.};{tour.Name};{tour.Distance:0.0} km");
}
Console.WriteLine($"Szorgalmi: {cserhat.Count()} túra adata a cserhat.txt fájlba írva.");