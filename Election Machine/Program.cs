List<string> partier = [];

StreamReader sr = new("partier.txt");
string line = sr.ReadLine();

bool voting = true;
Dictionary<string, int> partivotes = [];

while (voting)
{
    //Skriv ut partier
    while (line != null)
    {
        partier.Add(line);
        line = sr.ReadLine();
    }
    sr.Close();
    for (int i = 1; i < partier.Count+1; i++)
    {
        Console.WriteLine($"{i}. {partier[i-1]}");
    }
    Console.WriteLine("");

    //Ta en input för ett av partierna
    string input = Console.ReadLine();
    int inputint;
    int votecount = 1;

    while ((!int.TryParse(input, out inputint)||inputint>partier.Count||inputint<=0)&&input!="q")
    {
        //Skriv "X*Y" för att lägga Y röster på parti X
        if (input.Contains('*'))
        {
            if (int.TryParse(input.Split('*')[0], out inputint)&&int.TryParse(input.Split('*')[1], out votecount)&&votecount>0&&inputint>0&&inputint<=partier.Count)
            {
                break;
            }
        }
        input = Console.ReadLine();
    }

    //Avsluta om "q" skrivs
    if (input!="q")
    {    
        if (!partivotes.TryAdd(partier[inputint-1], votecount))
        {
            partivotes[partier[inputint-1]]+=votecount;
        }
    }
    else
    {
        voting=false;
    }

    Console.Clear();

}

//Spara resultatet i textfil
if (partivotes.Count!=0)
{
    List<string> ToWrite = [];
    foreach(KeyValuePair<string, int> parti in partivotes)
    {
        ToWrite.Add($"Parti: {parti.Key}. Votes: {parti.Value}");
        Console.WriteLine($"Parti: {parti.Key}. Votes: {parti.Value}");
    }
    File.WriteAllLines("resultat.txt", ToWrite);
    
    Console.ReadLine();
}
