using System;

class NoBusException : Exception
{
    public NoBusException(string message) : base(message) { }
}

class Program
{
    static void Main()
    {
        Random r = new Random();
        int skipped = 0;
        try
        {
            while (true)
            {
                int bus = r.Next(1, 11);
                Console.WriteLine($"Маршрутка №{bus}");

                if (bus == 3 || bus == 7)
                {
                    Console.WriteLine("Студент поехал на занятие");
                    break;
                }
                skipped++;
                if (skipped > 5)
                    throw new NoBusException("Студент идёт домой");
                if (skipped > 3)
                    Console.WriteLine("Студент позвонил другу");    
            }
        }
        catch (NoBusException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception)
        {
            Console.WriteLine("Произошла ошибка");
        }
        finally
        {
            Console.WriteLine("Программа завершена");
        }
    }
}