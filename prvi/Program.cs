// komentari
/* decimal broj1, broj2;
Console.WriteLine("Unesite prvi broj:");
broj1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Unesite drugi broj:");
broj2 = Convert.ToInt32(Console.ReadLine());
decimal rezultat;
switch (Console.ReadLine())
{
    case "+":
        rezultat = broj1 + broj2;
        break;
    case "-":
        rezultat = broj1 - broj2;
        break;
    case "*":
        rezultat = broj1 * broj2;
        break;
    case "/":
        rezultat = broj1 / broj2;
        break;
    default:
        rezultat = 0;
        break;
}
Console.WriteLine(rezultat); */

/* decimal min = decimal.MinValue;
decimal max = decimal.MaxValue;
//Console.WriteLine("od " + decimal.MinValue.ToString()
//    + " do " + decimal.MaxValue.ToString());
Console.WriteLine($"od {min} do {max}");
char c = '0';
int i = c;
long l = i;
float f = l;
Console.WriteLine($"{c}, {i}, {l}, {f}");
double d = 3.21;
//float e = d; NE
//float e = (float)d; DA
float e = Convert.ToSingle(d);

int binarni = 0b111_1011;
Console.WriteLine(binarni);
Console.WriteLine(Convert.ToString(binarni,2)); */

// STRINGOVI

/* var n = Convert.ToInt32(Console.ReadLine());
for(int i = 0; i < n; i++)
{
    var s = Console.ReadLine();
    if(s != null)
    {
        s = s.Trim();
        if (provjeriPalindrom(s.ToUpper()))
            System.Console.WriteLine("Palindrom!");
        else
            Console.WriteLine(napraviPalindrom(s));
    }
}

bool provjeriPalindrom(string unos)
{
    var dulj = unos.Length;
    for(var i = 0; i < dulj; i++)
    {
        if (unos[i] != unos[dulj - i - 1])
            return false;
    }
    return true;
}

string napraviPalindrom(string unos)
{
    var dulj = unos.Length;
    for(int @for = dulj - 1; @for >= 0; @for--)
    {
        unos += unos[@for];
    }
    return unos;
} */

// REGULARNI IZRAZI

/* using System.Text.RegularExpressions;

string str = "Adresa a@pmf.hr i neki@gmail.com.";
Regex rg = new Regex(@"\w+@\w+.\w+");

MatchCollection adrese = rg.Matches(str);
for(int i = 0; i < adrese.Count; i++)
{
    Console.WriteLine(adrese[i]);
}
*/

// Vlastiti tipovi
//Banka.Racun r1;
/* using Banka;

internal class Program
{
    private static void Main(string[] args)
    {
        Racun r2 = new Racun();
        Racun r3 = new Racun(133.45M);
        Console.WriteLine(r2.Informacije());
        Console.WriteLine(r3.Informacije());
    }
}

namespace Banka
{
    public class Racun
    {
        static short brojac = 0;
        decimal stanje;
        DateTime otvaranje;
        int broj;

        public Racun(decimal iznos = 0M)
        {
            stanje = iznos;
            broj = brojac++;
            otvaranje = DateTime.Now;
        }

        public string Informacije()
        {
            return "Stanje racuna " + broj.ToString()
                + " otvorenog " + otvaranje.ToString("dd.MM.yyyy")
                + "\niznosi:\t" + stanje.ToString() + "EUR.\n";
        }
    }
} */

// STRUKTURE I KLASE
/* Tocka T1 = new Tocka();
Tocka T2 = T1;
T1.X = 5;
T1.Ispis();
T2.Ispis();

string str1 = "abc";
string str2 = str1;
// str1[2] = 'd'; NE
str1 = str1.ToUpper();

public class Tocka
{
    public int X, Y;
    public void Ispis()
    {
        Console.WriteLine("(" +  X + ", " + Y + ")");
    }
}*/

// POLJA
/* int a = 3, b = 4;
zamijeni(ref a, ref b);
Console.WriteLine($"a={a}, b={b}"); */
Console.Write("Unesite velicinu: ");
int velicina = Convert.ToInt32(Console.ReadLine());
int[] polje = new int[velicina];
for(int i = 0; i < polje.Length; i++)
    polje[i] = Convert.ToInt32(Console.ReadLine());
for(int i = 0;i < polje.Length-1;i++)
    for(int j = i + 1;  j < polje.Length; j++)
        if (polje[i] > polje[j])
            zamijeni(ref polje[i], ref polje[j]);
for(int i = 0; i < polje.Length; i++)
    Console.WriteLine(polje[i]);

void zamijeni(ref int x, ref int y)
{
    int temp = x;
    x = y; 
    y = temp;
}