
        int u = 0;
        do
        {
    Console.WriteLine("\t\t\t\t\t\tWybierz:");
    Console.WriteLine("\t\t\t\t\tPapier\tKamień\tNożyce\tKoniec");
    Console.WriteLine("\t\t\t\t\t1\t2\t3\t4");
    Random r = new Random();
    int a = r.Next(1, 4);
                                    Console.WriteLine(a);
    if (int.TryParse(Console.ReadLine(), out int b))
            {
             if(b == 4)
        {
            Environment.Exit(0);
        }
             else
        {
            if (a == b)
            {
                Console.Clear();
                Console.WriteLine("Remis");
                
            }
            else
            {
                if (b == 1)
                {
                    if (a == 2)
                    {
                        Console.Clear();
                        Console.WriteLine("Wygrałeś");

                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Przegrałeś");

                    }
                }
                else
                {
                    if (b == 2)
                    {
                        if (a==1)
                        {
                            Console.Clear();
                            Console.WriteLine("Przegrałeś");
                        }
                        else
                            Console.Clear();
                            Console.WriteLine("Wygrałeś");
                    }
                else
                    {
                        if (b==3)
                        {
                            if(a==2)
                            {
                                Console.Clear();
                                Console.WriteLine("Przegrałeś");
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Wygrałeś");
                            }
                        }
                    }
                }
            }
        }
            }
        } while (u < 1);