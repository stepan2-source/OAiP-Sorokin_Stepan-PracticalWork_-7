using Pract__7_LABORATORY;
using System;

class Program
{
    static void Main()
    {
        DynamicContainer<Sample> container = new DynamicContainer<Sample>();

        for (int i = 0; i < 1000; i++)
        {
            container.Add(new Sample(i + 1,"Кровь",DateTime.Now,"Обработан","Отрицательный"));
        }

        Console.WriteLine(container[0]);
        Console.WriteLine(container[500]);
        Console.WriteLine(container[999]);

        container.RemoveAt(10);
        container.Insert(10, new Sample(9999, "Моча", DateTime.Now, "Новый", "В ожидании"));
        //Проверяка, что Insert вставил новый Sample
        //Console.WriteLine(container[10]);

        try
        {
            Console.WriteLine(container[2000]); 
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Ошибка: индекс вне диапазона!");
        }
    }
}
