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
    while ((!int.TryParse(input, out inputint)||inputint>partier.Count||inputint<=0)&&input!="q")
    {
        input = Console.ReadLine();
    }

    if (input!="q")
    {    
        if (!partivotes.TryAdd(partier[inputint-1], 1))
        {
            partivotes[partier[inputint-1]]+=1;
        }
    }
    else
    {
        voting=false;
    }

    Console.Clear();

    foreach(KeyValuePair<string, int> parti in partivotes)
    {
        Console.WriteLine($"Parti: {parti.Key}. Votes: {parti.Value}");
    }

}
if (partivotes.Count!=0)
{
    List<string> ToWrite = [];
    foreach(KeyValuePair<string, int> parti in partivotes)
    {
        ToWrite.Add($"Parti: {parti.Key}. Votes: {parti.Value}");
    }
    File.WriteAllLines("resultat.txt", ToWrite);
    
    
}
