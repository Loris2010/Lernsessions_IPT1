
Console.Write("Einzelpreis eingeben: ");
double einzelpreis = Convert.ToDouble(Console.ReadLine());

Console.Write("Anzahl Artikel eingeben: ");
int anzahlArtikel = Convert.ToInt32(Console.ReadLine());

double gesamtpreis = einzelpreis * anzahlArtikel;

Console.WriteLine("Gesamtpreis: " + gesamtpreis + " CHF");