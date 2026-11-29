using System.Text.Json;

namespace tests
{
    class Program
    {
        static void Main(string[] args)
        {
            uzd1();
            Console.Clear();
            uzd2();
            Console.Clear();
            uzd3();
        }
        static void uzd1()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "stasts.txt");
            string stats = Path.Combine(AppContext.BaseDirectory, "stats.txt");
            if (File.Exists(path))
            {
                string text = File.ReadAllText(path);
                string lowertext = text.ToLower();
                string[] words = lowertext.Split(" ");
                int totalcount = 0;
                string longest_word = "";
                Dictionary<string, int> worddcount = new Dictionary<string, int>();

                string answer = "";

                foreach (string word in words)
                {
                    string trimmedword = word.Trim(',', '.');
                    totalcount++;
                    if (trimmedword.Length > longest_word.Length)
                    {
                        longest_word = trimmedword;
                    }
                    if (worddcount.ContainsKey(trimmedword))
                    {
                        worddcount[trimmedword]++;
                    }
                    else
                    {
                        worddcount.Add(trimmedword, 1);
                    }
                }
                string vissvairak = "";
                int valuevairak = 0;
                foreach ((string key, int value) in worddcount)
                {
                    if (value > valuevairak)
                    {
                        vissvairak = key;
                        valuevairak = value;
                    }
                    answer += $"vārds {key} tikka pieminēts {value} reizes. \n";
                }
                answer += $"vārds {vissvairak} tikka pieminēts vissvairāk {valuevairak} reizes. \n";

                File.WriteAllText(stats, answer);
                File.AppendAllText(stats, $"tekstā bija {totalcount} vārdi" + Environment.NewLine);
                File.AppendAllText(stats, $"tekstā garākais vārds ir {longest_word}" + Environment.NewLine);
            }
        }
        static void uzd2()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "products.csv");
            string low_stocks = Path.Combine(AppContext.BaseDirectory, "low_stocks.csv");

            string[] lines = File.ReadAllLines(path);

            double totalValue = 0;
            double mostexpencive = 0;
            string mostexpenciveword = "";
            bool start = true;
            string[] output = { "Name,Price,Quantity" };
            File.WriteAllLines(low_stocks, output);
            foreach (string line in lines)
            {
                if (start == true)
                {
                    start = false;
                    continue;
                }
                string[] parts = line.Split(',');

                string product = parts[0];

                double Price = double.Parse(parts[1]);
                int Quantity = int.Parse(parts[2]);

                double value = Math.Round((double)Price * Quantity, 2);
                totalValue += value;

                if (Price > mostexpencive)
                {
                    mostexpencive = Price;
                    mostexpenciveword = product;
                }
                if (Quantity < 5)
                {
                    File.AppendAllText(low_stocks, $"{product},{Price},{Quantity}" + Environment.NewLine);
                }
                Console.WriteLine($"{product}, {value}");
            }

            Console.WriteLine(Math.Round((double)totalValue, 2));
            Console.WriteLine($"viss vairāk maksā {mostexpenciveword}");
            while (true)
            {
                start = true;
                Console.WriteLine("\nRaksti produktu lai pārbaudītu vai N ja vēlas beigt");
                string meklet = Console.ReadLine();
                if (meklet == "N")
                {
                    break;
                }
                bool atrasts = false;
                foreach (string line in lines)
                {
                    if (start == true)
                    {
                        start = false;
                        continue;
                    }
                    string[] parts = line.Split(',');

                    string product = parts[0];
                    double Price = double.Parse(parts[1]);
                    int Quantity = int.Parse(parts[2]);
                    

                    if (product.ToLower() == meklet.ToLower())
                    {
                        Console.WriteLine($"produkts {product} maksā {Price} un veikalā ir palikuši {Quantity}");
                        atrasts = true;
                    }
                }
                if (!atrasts)
                {
                    Console.WriteLine("produkts neatrasts");
                }
            }
        }
        static void uzd3()
        {
            string questionpath = Path.Combine(AppContext.BaseDirectory, "questions.json");
            string highScorePath = Path.Combine(AppContext.BaseDirectory, "highscore.txt");

            string loadedJson = File.ReadAllText(questionpath);

            List<Questions>? loaded = JsonSerializer.Deserialize<List<Questions>>(loadedJson);

            int quesitonammount = loaded.Count;
            int questioncount = loaded.Count;
            Random rand = new Random();
            int score = 0;
            int highscore = 0;
            if (File.Exists(highScorePath))
            {
                bool highscoresuccess = int.TryParse(File.ReadAllText(highScorePath), out highscore);
            }
            else
            {
                highscore = 0;
            }
            Console.WriteLine($"highscore = {highscore}");
            while (quesitonammount > 0)
            {

                int questionnr = rand.Next(0, quesitonammount);
                string question = loaded[questionnr].Text;
                Console.WriteLine(question);
                for(int i = 0; i < loaded[questionnr].Options.Count(); i++)
                {
                    Console.WriteLine($"{i+1}) {loaded[questionnr].Options[i]}");
                }
                bool success = int.TryParse(Console.ReadLine(), out int answer);

                if(((answer - 1) == loaded[questionnr].CorrectIndex))
                {
                    score++;
                    Console.WriteLine("Adbilde bija Pareiza");
                }
                else
                {
                    Console.WriteLine("atbilde bija Nepareiza");
                }
            
                loaded.RemoveAt(questionnr);
                quesitonammount = loaded.Count;
            }
            Console.WriteLine($"jūs atbildējāt {score} no {questioncount} pareizi");
            int newhighscore = score;
            if(newhighscore > highscore)
            {
                File.WriteAllText(highScorePath, Convert.ToString(newhighscore));
            }
            
        }
    }
}


class Questions
{
    public string Text { get; set; } = "";
    public string[]? Options { get; set; }
    public int CorrectIndex { get; set; }
}
