using System.Collections.Generic;

namespace DelegateTask
{
    class Program
    {
        #region task 1
        //    static void Main(string[] args)
        //    {
        //       Func<int, int> sum = x => x + 5 ;
        //       Func<int, int> subtract  = x => x - 5 ;
        //       Func<int, int> multiply = x => x * 5 ;
        //       Func<int, int> divide = x => x / 5 ;


        //      List<int> numbers = new List<int> {20};
        //        MathOperation(numbers[0], sum);
        //        MathOperation(numbers[0], subtract);
        //        MathOperation(numbers[0], multiply);
        //        MathOperation(numbers[0], divide);




        //    }

        //    static void MathOperation(int number, Func<int, int> operation)
        //    {
        //        int result = operation(number);
        //        Console.WriteLine("Result: " + result);
        //    }
        //}
        #endregion


        #region task 2
        //static void Main(string[] args)
        //{
        //    Action<string> salamAz = Azsalam;
        //    Action<string> enSalam = SalamEn;
        //    Action<string> trSalam = SalamTr;


        //    salamAz("PA301");
        //    enSalam("PA301");
        //    trSalam("PA301");

        //}
        //static void Azsalam(string message)
        //{
        //    Console.WriteLine($"Salam {message} !");
        //}
        //static void SalamEn(string message)
        //{
        //    Console.WriteLine("Hello " + message + " !");
        //}
        //static void SalamTr(string message)
        //{
        //    Console.WriteLine("Merhaba " + message + " !");
        //}
        #endregion


        #region task 3

        //static void Main(string[] args)
        //{

        //    Func<int, bool> isEven = IsEven;
        //    Func<int, bool> isPositive = IsPositive;


        //    for (int i = 1; i <= 10; i++)
        //    {
        //        Console.WriteLine(
        //            $"{i} -> Cüt: {isEven(i)}, Müsbet: {isPositive(i)}"
        //        );
        //    }


        //    static bool IsEven(int number)
        //    {
        //        return number % 2 == 0;
        //    }

        //    static bool IsPositive(int number)
        //    {
        //        return number > 0;
        //    }
        //}









        #endregion

        #region task 4
    //    static void Main(string[] args)
    //    {
    //        List<Telebe> telebeler = new List<Telebe>
    //    {
    //        new Telebe("Ibrahim", 85, 19),
    //        new Telebe("Akif", 72, 22),
    //        new Telebe("Murad", 65, 21),
    //        new Telebe("Anar", 90, 17),
    //        new Telebe("Sabir", 78, 17),
    //        new Telebe("Kamran", 60, 22),
    //        new Telebe("Amina", 88, 19)
    //    };
    //        Predicate<Telebe> qiymet70denYuxari = t => t.Qiymet > 70;
    //        Predicate<Telebe> yas20denKicik = t => t.Yas < 20;
    //        Predicate<Telebe> adiAileBaslayan = t => t.Ad.StartsWith("A");


    //        List<Telebe> filtered = FilterTelebeler(
    //            telebeler,
    //            qiymet70denYuxari,
    //            yas20denKicik,
    //            adiAileBaslayan
    //        );

    //        Func<Telebe, string> formatter =
    //            t => $"Ad: {t.Ad}, Qiymet: {t.Qiymet}, Yaş: {t.Yas}";

    //        Action<List<Telebe>> printTelebeler = list =>
    //        {
    //            foreach (var t in list)
    //                Console.WriteLine(formatter(t));
    //        };

    //        printTelebeler(filtered);

    //    }
        

    //    static List<Telebe> FilterTelebeler(
    //    List<Telebe> list,
    //    params Predicate<Telebe>[] filters)
    //    {
    //        List<Telebe> result = new List<Telebe>(list);

    //        foreach (var filter in filters)
    //            result = result.FindAll(filter);

    //        return result;

    //    }
    //}

}
#endregion 