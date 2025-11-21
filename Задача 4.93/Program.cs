
Console.Write("Введите k: ");
double k = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите d: ");
double d = Convert.ToDouble(Console.ReadLine());

double r;
r = k - 1;
double o;
o = r % 7;
double c22;
c22 = o + 1;

double i;
i = Math.Round(c22, 0);

double z;
z = k - 1 + d - 1;
double p = z % 7;
double q = p + 1;
double u;
u = Math.Round(q, 0);
/*double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

/*if (r < 3)
{
    Console.WriteLine($"Зелёный.");
}
else if (3 <= r & r < 4)
{
    Console.WriteLine($"Жёлтый.");
}
else
{
    Console.WriteLine($"Красный.");
}*/

Console.WriteLine($"k = {c22}.");
Console.WriteLine($"d = {u}.");