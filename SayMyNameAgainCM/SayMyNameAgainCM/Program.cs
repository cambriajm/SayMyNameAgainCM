namespace SayMyNameAgainCM
////Cambria Morgan
//RCET 2265
//Spring 2026
//Say My Name Again
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput = "";
            int result = 0;
            bool isValid = false;
            string message = "";


            {
                try
                {

                    Console.WriteLine("Hi, what's your name?");
                    isValid = false;
                    userInput = Console.ReadLine();


                }
                catch (Exception ex) { isValid = true; }
                ;
            }
            if (userInput == "Tim" || userInput == "tim")
            {
                Console.WriteLine("Hi Tim");
                Console.WriteLine("In the microwave");
                Console.Beep(200, 9000);
                Environment.Exit(0);
                isValid = true;
            }
            else if (userInput == "Cambria" || userInput == "Cam" || userInput == "cam" || userInput == "cambria")
            {
                isValid = true;
                Console.WriteLine($"{userInput}, do your homework or something");
            }
            else if (userInput == "Emily" || userInput == "emily" || userInput == "Joe" || userInput == "joe")
            {
                isValid = true;
                Console.WriteLine($"Hello, {userInput}!");
            }
            else if (userInput == "Ashton" || userInput == "ashton")
            {
                isValid = true;
                Console.WriteLine($"HI ASHTON!!! :D");
            }
            else if (userInput == "hunter" || userInput == "Hunter")
            {
                isValid = true;
                Console.WriteLine($"Hunty! Hi bestie!");
            }
            else if (userInput == "Abel" || userInput == "abel")
            {
                isValid = true;
                Console.WriteLine($"Hello there, Schmable.");
            }


            else
            {
                isValid = false;
                Console.WriteLine($"{userInput}, this is the generic greetings message. So, greetings, {userInput}");
            }








            //pause
            Console.ReadLine();

        }


    }
}


