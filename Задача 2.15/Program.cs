
Console.Write("Введите длину внешнего радиуса: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину внутреннего радиуса: ");
double y = Convert.ToDouble(Console.ReadLine());

double a1;
a1 = 3.14 * (Math.Pow(x, 2) - Math.Pow(y, 2));

Console.WriteLine($"При длине внешнего радиуса равной {x} и длине внутреннего радиуса равной {y}, площадь кольца равна {a1}");