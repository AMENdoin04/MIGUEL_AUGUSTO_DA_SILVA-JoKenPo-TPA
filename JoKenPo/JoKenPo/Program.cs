
﻿using System;

namespace jokenpo
{
    class jokenpo
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int jkp, a, j1, j2;
            int ale = random.Next(1, 4);
            string n1, n2, n, mq;
            bool JoKenPo = true;
            Dictionary<string, int> Pontos = new Dictionary<string, int>();
            Pontos.Add("Maquina", 0);

            Console.WriteLine("Voce quer jogar contra Maquina ou contra Pessoa?");
            mq = Console.ReadLine();

            while (JoKenPo)
            {
                if (mq == "Maquina" || mq == "maquina" || mq == "m")
                {
                    Console.WriteLine("O jogador 1 tem o nome salvo? (S/N)");
                    if (Console.ReadLine() == "N" || Console.ReadLine() == "n") 
                    {
                        Console.WriteLine("qual o nome dele?");
                        n = Console.ReadLine();
                        Pontos.Add(n, 0);
                    }

                    else
                    {
                        Console.WriteLine("qual o nome dele?");
                        n = Console.ReadLine();
                    }

                    Console.WriteLine("escolha entre pedra papel e tesoura");
                    Console.WriteLine("1-pedra");
                    Console.WriteLine("2-papel");
                    Console.WriteLine("3-tesorura");
                    Console.WriteLine("digite o numero equivalente ao que quer jogar");
                    jkp = int.Parse(Console.ReadLine());

                    switch (jkp)
                    {
                        case 1:
                            Console.WriteLine("pedra");
                            break;
                        case 2:
                            Console.WriteLine("papel");
                            break;
                        case 3:
                            Console.WriteLine("tesoura");
                            break;
                    }
                    Console.WriteLine("seu adversario escolheu...");
                    switch (ale)
                    {
                        case 1:
                            Console.WriteLine("pedra");
                            break;
                        case 2:
                            Console.WriteLine("papel");
                            break;
                        case 3:
                            Console.WriteLine("tesoura");
                            break;
                    }
                    a = (jkp - ale + 3) % 3;

                    switch (a)
                    {
                        case 0:
                            Console.WriteLine("Empate!");
                            break;
                        case 1:
                            Console.WriteLine("Você venceu!");
                            Pontos[n] = Pontos[n] + 1;
                            break;
                        case 2:

                            Console.WriteLine("Computador venceu!");
                            Pontos["Maquina"] = Pontos["Maquina"] + 1;
                            break;
                    }
                    foreach (KeyValuePair<string, int> par in Pontos)
                    {
                        Console.WriteLine($"{par.Key}: {par.Value}");
                    }

                    Console.WriteLine("Voce deseja parar de jogar? (S/N)");
                    if (Console.ReadLine() == "S" || Console.ReadLine() == "s")
                    {
                        JoKenPo = false;
                    }
                    jkp = 0; ale = 0; a = 0;
                }
                else
                {
                    Console.WriteLine("O jogador 1 tem o nome salvo? (S/N)");
                    if (Console.ReadLine() == "N" || Console.ReadLine() == "n")
                    {
                        Console.WriteLine("qual o nome dele?");
                        n1 = Console.ReadLine();
                        Pontos.Add(n1, 0);
                    }

                    else
                    {
                        Console.WriteLine("qual o nome dele?");
                        n1 = Console.ReadLine();
                    }

                    Console.WriteLine("O jogador 2 tem o nome salvo? (S/N)");
                    if (Console.ReadLine() == "N" || Console.ReadLine() == "n")
                    {
                        Console.WriteLine("qual o nome dele?");
                        n2 = Console.ReadLine();
                        Pontos.Add(n2, 0);
                    }

                    else
                    {
                        Console.WriteLine("qual o nome dele?");
                        n2 = Console.ReadLine();
                    }

                    Console.WriteLine("escolha entre pedra papel e tesoura");
                    Console.WriteLine("1-pedra");
                    Console.WriteLine("2-papel");
                    Console.WriteLine("3-tesorura");
                    Console.WriteLine("digite o numero equivalente ao que quer jogar: (Jogador 1)");
                    j1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("digite o numero equivalente ao que quer jogar: (Jogador 2)");
                    j2 = int.Parse(Console.ReadLine());

                    if (j1 == j2)
                    {
                         Console.WriteLine("Empate!");
                    }
                    if (j1 == 1 && j2 == 2)
                    {
                         Console.WriteLine("{0} venceu!", n2);
                         Pontos[n2] = Pontos[n2] + 1;
                    }
                    if (j1 == 1 && j2 == 3)
                    {
                        Console.WriteLine("{0} venceu!", n1);
                        Pontos[n1] = Pontos[n1] + 1;
                    }
                    if (j1 == 2 && j2 == 1)
                    {
                        Console.WriteLine("{0} venceu!", n1);
                        Pontos[n1] = Pontos[n1] + 1;
                    }
                    if (j1 == 2 && j2 == 3)
                    {
                        Console.WriteLine("{0} venceu!", n2);
                        Pontos[n2] = Pontos[n2] + 1;
                    }
                    if (j1 == 3 && j2 == 1)
                    {
                        Console.WriteLine("{0} venceu!", n2);
                        Pontos[n2] = Pontos[n2] + 1;
                    }
                    if (j1 == 3 && j2 == 2)
                    {
                        Console.WriteLine("{0} venceu!", n1);
                        Pontos[n1] = Pontos[n1] + 1;
                    }

                    foreach (KeyValuePair<string, int> par in Pontos)
                    {
                        Console.WriteLine($"{par.Key}: {par.Value}");
                    }

                    Console.WriteLine("Voce deseja parar de jogar? (S/N)");
                    if (Console.ReadLine() == "S" || Console.ReadLine() == "s")
                    {
                        JoKenPo = false;
                    }
                }
            }
        }
    }
}