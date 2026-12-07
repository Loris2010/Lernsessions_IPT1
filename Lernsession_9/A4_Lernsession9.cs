Console.Write("Einzelpreis eingeben: ");
double einzelpreis = Convert.ToDouble(Console.ReadLine());

int anzahlArtikel;

do
{
    Console.Write("Anzahl Artikel eingeben: ");
    anzahlArtikel = Convert.ToInt32(Console.ReadLine());

    if (anzahlArtikel < 1)
    {
        Console.WriteLine("Ungültige Anzahl Artikel!");
    }

} while (anzahlArtikel < 1);

int rabattProzent = 0;

if (anzahlArtikel == 1 || anzahlArtikel == 2)
{
    rabattProzent = 0;
}
else if (anzahlArtikel == 3 || anzahlArtikel == 4)
{
    rabattProzent = 10;
}
else
{
    rabattProzent = 20;
}

double grundpreis = einzelpreis * anzahlArtikel;

double rabattBetrag = grundpreis / 100 * rabattProzent;

double gesamtpreis = grundpreis - rabattBetrag;

Console.WriteLine("Grundpreis: " + grundpreis + " CHF");
Console.WriteLine("Rabatt: " + rabattProzent + "%");
Console.WriteLine("Gesamtpreis: " + gesamtpreis + " CHF");

Console.WriteLine("\nEtiketten:");

for (int i = 1; i <= anzahlArtikel; i++)
{
    Console.WriteLine("Etikett " + i);
}
