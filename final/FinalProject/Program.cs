using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {

        string stringChoice = "";
        int choice = 0;
        bool runProgram = true;

        Review newReview = null;
        FileManage fileManage = new FileManage();

        while (runProgram == true)
        {
            choice = 0;
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("1. New Review");
            Console.WriteLine("2. Load and Display Review");
            Console.WriteLine("3. Quit");
            stringChoice = Console.ReadLine();


            if (int.TryParse(stringChoice, out int number))
            {
                choice = number;
            }


            if (choice == 1)
            {
                choice = 0;
                Console.Clear();
                Console.WriteLine("1. Movie Review");
                Console.WriteLine("2. Videogame Review");
                Console.WriteLine("3. Song Review");
                Console.WriteLine("4. Art Review");
                Console.WriteLine("5. Book Review");

                stringChoice = Console.ReadLine();
                if (int.TryParse(stringChoice, out int num))
                {
                    choice = num;
                }

                if (choice == 1)
                {
                    newReview = new MovieReview();
                    newReview.StartReview();
                    newReview.DisplayFinishedReview();
                }
                else if (choice == 2)
                {
                    newReview = new VideogameReview();
                    newReview.StartReview();
                    newReview.DisplayFinishedReview();
                }
                else if (choice == 3)
                {
                    newReview = new SongReview();
                    newReview.StartReview();
                    newReview.DisplayFinishedReview();
                }
                else if (choice == 4)
                {
                    newReview = new ArtReview();
                    newReview.StartReview();
                    newReview.DisplayFinishedReview();
                }
                else if (choice == 5)
                {
                    newReview = new BookReview();
                    newReview.StartReview();
                    newReview.DisplayFinishedReview();
                }
                else
                {
                    Console.WriteLine("That wasn't one of the options");
                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                    continue;
                }


                Console.WriteLine();
                Console.WriteLine("Press enter to continue: ");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("Do you want to save your review to a file? (yes) or (no) ");


                bool loop = true;


                while (loop == true)
                {
                    stringChoice = Console.ReadLine();
                    if (stringChoice.ToLower() == "yes")
                    {
                        Console.Clear();
                        Console.WriteLine("WARNING: When you save, it will completely override whatever file you write to.");
                        Console.WriteLine("What file do you want to write to? It must be a .txt file. Only one review per file");
                        string file = Console.ReadLine();
                        fileManage.save(file, newReview.GetReviewType(), newReview.GetMediaName(), newReview.GetDescription(), newReview.GetRecommendation(), newReview.GetRating(), newReview.GetQAList());
                        
                        loop = false;
                    }
                    else if (stringChoice.ToLower() == "no")
                    {
                        loop = false;
                    }
                    else
                    {
                        Console.WriteLine("Whoops, what you typed in was not a (yes) or a (no)!");
                    }
                }


                continue;
            }



            if (choice == 2)
            {

                Console.Clear();
                Console.WriteLine("What file do you want to load from?");
                string file = Console.ReadLine();
                List<List<string>> nestedList = fileManage.load(file);


                if (nestedList == null)
                {
                    Console.WriteLine("Press enter to continue: ");
                    Console.ReadLine();
                    continue;
                }
                

                List<string> line1 = nestedList[0];
                string mediaType = line1[0];
                

                if (mediaType == "Movie")
                {
                    newReview = new MovieReview(false);
                    newReview.SetMediaName(line1[1]);
                    newReview.SetDescription(line1[2]);
                    newReview.SetRecommendation(line1[3]);
                    newReview.SetRating(line1[4]);
                }
                if (mediaType == "Videogame")
                {
                    newReview = new VideogameReview(false);
                    newReview.SetMediaName(line1[1]);
                    newReview.SetDescription(line1[2]);
                    newReview.SetRecommendation(line1[3]);
                    newReview.SetRating(line1[4]);
                }
                if (mediaType == "Song")
                {
                    newReview = new SongReview(false);
                    newReview.SetMediaName(line1[1]);
                    newReview.SetDescription(line1[2]);
                    newReview.SetRecommendation(line1[3]);
                    newReview.SetRating(line1[4]);
                }
                if (mediaType == "Art")
                {
                    newReview = new SongReview(false);
                    newReview.SetMediaName(line1[1]);
                    newReview.SetDescription(line1[2]);
                    newReview.SetRecommendation(line1[3]);
                    newReview.SetRating(line1[4]);
                }
                if (mediaType == "Book")
                {
                    newReview = new SongReview(false);
                    newReview.SetMediaName(line1[1]);
                    newReview.SetDescription(line1[2]);
                    newReview.SetRecommendation(line1[3]);
                    newReview.SetRating(line1[4]);
                }

                for (int i=1; i < nestedList.Count; i++)
                {
                    QuestionAnswerData QAD = new QuestionAnswerData();
                    QAD.SetQuestion(nestedList[i][0]);
                    QAD.SetAnswer(nestedList[i][1]);
                    newReview.AddToQAList(QAD);
                }


                newReview.DisplayFinishedReview();


                Console.WriteLine();
                Console.WriteLine("Press enter to continue: ");
                Console.ReadLine();
                continue;
            }



            if (choice == 3)
            {
                runProgram = false;
            }
        }
    }
}