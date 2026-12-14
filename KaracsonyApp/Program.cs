using KaracsonyApp;
List<Ajandek> ajandekok = new List<Ajandek>();
foreach (var item in File.ReadAllLines("ajandekok.txt").Skip(1))
{
    string[] adatok = item.Split("|");
    ajandekok.Add(new Ajandek(adatok[0], adatok[1], adatok[2], adatok[3], Convert.ToInt32(adatok[4]), Convert.ToInt32(adatok[5]), Convert.ToBoolean(adatok[6])));
}
Console.WriteLine($"Beolvasott ajándékok száma: {ajandekok.Count} db");
Console.WriteLine();
Console.WriteLine("1. Szűrés és egyedi értékek:");
Console.WriteLine($"Becsomagolt, legfeljebb 1000 grammos ajándékok: {ajandekok.Count(a => a.Becsomagolva && a.SulyGramm <= 1000)} db");
Console.WriteLine($"Előforduló kategóriák: {string.Join(", ", ajandekok.Select(a => a.Kategoria).Distinct())}");
Console.WriteLine();
Console.WriteLine("2. Top 3 legértékesebb karácsonyi ajándék:");
foreach (var item in ajandekok.OrderByDescending(a => a.GyartasiKoltsegEuro).Take(3))
{
    Console.WriteLine(item);
}
Console.WriteLine();
Console.WriteLine("3. Aggregációs statisztikák:");
Console.WriteLine($"Ajándékok összsúlya: {ajandekok.Sum(a => a.SulyGramm)} g");
Console.WriteLine($"Átlagos gyártási költség: {ajandekok.Average(a => a.GyartasiKoltsegEuro):F1} EUR");
Console.WriteLine($"Legnagyobb súly: {ajandekok.Max(a => a.SulyGramm)} g");
Console.WriteLine($"Legkisebb súly: {ajandekok.Min(a => a.SulyGramm)} g");
Console.WriteLine();
Console.WriteLine("4. Elemkeresés és szélsőértékek:");
var legdragabb = ajandekok.MaxBy(a => a.GyartasiKoltsegEuro);
var legkonnyebb = ajandekok.MinBy(a => a.SulyGramm);
Console.WriteLine($"Legdrágabb ajándék: {legdragabb.Kod} - {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEuro} EUR)");
Console.WriteLine($"Legkönnyebb ajándék: {legkonnyebb.Kod} - {legkonnyebb.AjandekNev} ({legkonnyebb.SulyGramm} g)");
var fix = ajandekok.FirstOrDefault(a => a.Kod == "AJ-105");
Console.WriteLine($"AJ-105 kódú ajándék: {fix.AjandekNev} ({fix.Kategoria} - {fix.Muhely})");
var nemCsomagolt = ajandekok.FirstOrDefault(a => !a.Becsomagolva && a.Kategoria == "Elektronika");
Console.WriteLine($"Első becsomagolatlan elektronikai játék: {nemCsomagolt.Kod} - {nemCsomagolt.AjandekNev}");
Console.WriteLine();
Console.WriteLine("5. Logikai vizsgálatok:");
var van2000GrammFeletti = ajandekok.Any(a => a.SulyGramm > 2000);
if (van2000GrammFeletti)
{
    Console.WriteLine($"Van 2000 gramm feletti ajándék: Igen");
}

else
{
    Console.WriteLine("Van 2000 gramm feletti ajándék: Nem");
}
var mindenKoltsegLegalabb10 = ajandekok.All(a => a.GyartasiKoltsegEuro >= 10);
if (mindenKoltsegLegalabb10)
{
    Console.WriteLine("Minden ajándék költsége legalább 10 EUR: Igen");
}
else
{
    Console.WriteLine("Minden ajándék költsége legalább 10 EUR: Nem");
}
var szerepel = ajandekok.Any(a => a.Muhely == "Jegpalota-muhely");
if (szerepel)
{
    Console.WriteLine("Szerepel a Jegpalota-muhely: Szerepel");
}
else
{
    Console.WriteLine("Szerepel a Jegpalota-muhely: Nem szerepel");
}
Console.WriteLine();
Console.WriteLine("6. Műhelyenkénti összesítés:");
var muhelyek = ajandekok.GroupBy(a => a.Muhely);
foreach (var item in muhelyek)
{
    Console.WriteLine($"- {item.Key}: {item.Count()} db ajándék | Összköltség: {item.Sum(a => a.GyartasiKoltsegEuro)} EUR");
}
Console.WriteLine();
var kiir = ajandekok.Where(a => a.Becsomagolva).OrderBy(a => a.AjandekNev).Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEuro}");
File.WriteAllLines("szanra_kesz_ajandekok.txt", kiir);
Console.WriteLine("A szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");