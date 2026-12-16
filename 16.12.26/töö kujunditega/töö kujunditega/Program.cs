namespace töö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");




            {
                // 1. PÜRAMIID
                static void Püramiid()
                {
                    Console.Write("Sisesta püramiidi kõrgus: ");
                    int h = int.Parse(Console.ReadLine());

                    // Püramiidi joonistamine
                    for (int i = 1; i <= h; i++)
                    {
                        Console.Write(new string(' ', h - i));
                        Console.WriteLine(new string('*', 2 * i - 1));
                    }

                    // 2D kolmnurga ümbermõõt
                    Console.Write("Sisesta külg a: ");
                    double a = double.Parse(Console.ReadLine());

                    Console.Write("Sisesta külg b: ");
                    double b = double.Parse(Console.ReadLine());

                    Console.Write("Sisesta külg c: ");
                    double c = double.Parse(Console.ReadLine());

                    double P = a + b + c;
                    Console.WriteLine("Püramiidi ümbermõõt P = " + P);

                    // 3D täispindala
                    Console.Write("Sisesta kõrgus h: ");
                    double kõrgus = double.Parse(Console.ReadLine());

                    double S = a * a + 2 * a * kõrgus;
                    Console.WriteLine("Püramiidi täispindala S = " + S);
                }


                static void Ristkülik()
                {
                    Console.Write("Sisesta ristküliku laius: ");
                    int a = int.Parse(Console.ReadLine());

                    Console.Write("Sisesta ristküliku kõrgus: ");
                    int b = int.Parse(Console.ReadLine());

                    // Ristküliku joonistamine
                    for (int i = 0; i < b; i++)
                    {
                        for (int j = 0; j < a; j++)
                        {
                            Console.Write("*");
                        }
                        Console.WriteLine();
                    }

                    double A = a * b;
                    double P = 2 * (a + b);

                    Console.WriteLine("Ristküliku pindala A = " + A);
                    Console.WriteLine("Ristküliku ümbermõõt P = " + P);
                }


                static void Ruut()
                {
                    Console.Write("Sisesta ruudu külje pikkus: ");
                    int a = int.Parse(Console.ReadLine());


                    for (int i = 0; i < a; i++)
                    {
                        for (int j = 0; j < a; j++)
                        {
                            Console.Write("*");
                        }
                        Console.WriteLine();
                    }

                    double A = a * a;
                    double P = 4 * a;

                    Console.WriteLine("Ruudu pindala A = " + A);
                    Console.WriteLine("Ruudu ümbermõõt P = " + P);
                }

                // 4. TRAPETS
                static void Trapets()
                {
                    Console.Write("Sisesta trapetsi alus a: ");
                    double a = double.Parse(Console.ReadLine());

                    Console.Write("Sisesta trapetsi alus b: ");
                    double b = double.Parse(Console.ReadLine());

                    Console.Write("Sisesta trapetsi kõrgus h: ");
                    double h = double.Parse(Console.ReadLine());

                    Console.Write("Sisesta külg c: ");
                    double c = double.Parse(Console.ReadLine());

                    Console.Write("Sisesta külg d: ");
                    double d = double.Parse(Console.ReadLine());

                    // Trapetsi pindala
                    double S = ((a + b) * h) / 2;

                    // Trapetsi ümbermõõt
                    double P = a + b + c + d;

                    Console.WriteLine("Trapetsi pindala S = " + S);
                    Console.WriteLine("Trapetsi ümbermõõt P = " + P);
                }

                // PEAMEETOD
                static void Main(string[] args)
                {
                    Console.WriteLine("VALI KUJUND:");
                    Console.WriteLine("1 - Püramiid");
                    Console.WriteLine("2 - Ristkülik");
                    Console.WriteLine("3 - Ruut");
                    Console.WriteLine("4 - Trapets");

                    Console.Write("Sisesta valik: ");
                    int valik = int.Parse(Console.ReadLine());

                    switch (valik)
                    {
                        case 1:
                            Püramiid();
                            break;

                        case 2:
                            Ristkülik();
                            break;

                        case 3:
                            Ruut();
                            break;

                        case 4:
                            Trapets();
                            break;

                        default:
                            Console.WriteLine("Vale valik!");
                            break;
                    }
                }
            }


        }
    }
