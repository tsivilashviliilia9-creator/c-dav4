namespace c_dav4
{
    internal class Program
    {
        static void Main(string[] args)
        {



            #region dav1

            //            დავალება 1
            //გააკეთე კონსოლიდან შემოყვანილი რიცხვის გამრავლების ტაბულის ერთი ბლოკი. (ათის ნამრავლის
            //ჩათვლით)
            //შესაყვანი სატესტო მონაცემი: 13
            //მოსალოდნელი შედეგი:
            //13 * 1 = 13
            //13 * 2 = 26.........
            //13 * 10 = 130






            //Console.WriteLine("sheiyvane ricxvi");

            //string num = Console.ReadLine();

            //bool isNum = int.TryParse(num, out int number);

            //if (isNum == true) {
            //    for(int i = 1; i <=10; i++)
            //    {
            //        Console.WriteLine(number * i);

            //    }
            //        }
            //else
            //{
            //    Console.WriteLine("sheiyvane ricxvi");
            //}


            #endregion

            #region dav2

            //დაწერეთ პროგრამა რომელიც გამოიტანს კონსოლში ფიფქებით შედგენილ პირამიდის ფორმას.მაგალითად
            //ციფრი 4–ის შეყვანისას კონსოლში გამოვა შემდეგი სახის პირამიდა:

            //   *
            //  * *
            // * * *
            //* * * *


            //Console.WriteLine("sheiyvane ricxvi");

            //string num =Console.ReadLine();

            //bool isNum = int.TryParse(num, out int number);


            //if (isNum == true)
            //{
            //    for (int i = 1; i <= number; i++)
            //    {
            //        //ეს სფეისი
            //        for (int j = 1; j <= number - i; j++)
            //            Console.Write(" ");

            //        //ეს ვარსკვლავი
            //        for (int k = 1; k <= i; k++)
            //            Console.Write("* ");

            //        Console.WriteLine();
            //    }

            //}
            //else
            //{
            //    Console.WriteLine("ricxvi tqo!");
            //}


            #endregion

            #region dav3

            //დავალება 3
            //დაწერეთ პროგრამა რომელიც კონსოლიდან წაკითხულ რიცხვამდე დააჯამებს ყველა ლუწ რიცხვს და პასუხი გამოიტანეთ კონსოლში


            //Console.WriteLine("sheiyvane ricxvi");

            //string num1 = Console.ReadLine();
            //int a = 0;

            //bool isNum = int.TryParse(num1, out int number);


            //if (isNum == true)
            //{
            //    for (int i = 2; i <= number; i+= 2)
            //    {
            //        Console.WriteLine(a += i);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("sheiyvane ricxvi!!");
            //}



            #endregion

            #region dav4

            //დავალება 4
            //დაწერეთ პროგრამა რომელიც აირჩევს რენდომულ რიცხვს.
            //მომხმარებელმა შემოიყვანოს კონსოლიდან რიცხვი მანამ არ გამოიცნობს არჩეულ რენდომულ რიცხვს.

            Console.WriteLine("sheiyvane paroli");
            string pass = "123";
            string userpass = Console.ReadLine();


            while (userpass != pass)
            {
                Console.WriteLine("Try again");
                userpass = Console.ReadLine();
            }

            //პირდაპირ თქვენი გიტიდან მაქვს

            #endregion





        }
    }
}
