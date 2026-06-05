using System.Net.Security;

class Q3
{
    public string DecodeMessage(string cipher)
    {
        if (string.IsNullOrEmpty(cipher)) return "";
        if (cipher.Length < 6) return "";
        if (cipher.All(x => x == ' ')) return "";

        int half = cipher.Length % 2 != 0 ? (cipher.Length / 2) + 1 : cipher.Length / 2;
        string evenhalf = cipher.Substring(0, half);
        string oddhalf = cipher.Substring(half);

        string Orginal = "";
        for (int i = 0; i < oddhalf.Length; i++)
        {
            Orginal += evenhalf[i];
            Orginal += oddhalf[i];
        }
        if (evenhalf.Length > oddhalf.Length)
        {
            Orginal += evenhalf[evenhalf.Length - 1];
        }


        int shift = cipher.Length % 7;
        string decoded = new string(Orginal.Select(x => (char)((int)x - shift)).ToArray());

        return Orginal;
    }

    public string ProcessDecoded(string cipher)
    {
        var res = DecodeMessage(cipher);
        if (res == "") return "";
        var res2 = FindPatterns(res);
        var res3 = GenerateCipherKey(res);
        var res4 = ScoreMessage(res);

        return @$"
Intelligence Report
===================
Cipher Input : {cipher}
Decoded Message : {res}
Message Length : {res.Length}
Word Count : {res.Split(' ').Length}
Repeated Words : {res2}
Cipher Key : {res3}
Message Score : {res4}
        ";
    }

    public string FindPatterns(string text)
    {
        var result = text.ToLower().Split(' ').GroupBy(x => x)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .OrderBy(x => x);
        
        return result.Any() ? String.Join(",", result) : "None";
    }

    public string GenerateCipherKey(string text)
    {
        var res = text.ToLower()
                .Where(x => char.IsLetter(x) && !"aeiou".Contains(x))
                .Distinct()
                .Select((x, i) => i % 2 == 0 ? char.ToUpper(x) : x)
                .ToArray();
        
        return new string(res);
    }

    public string ScoreMessage(string text)
    {
        char[] arr = text.ToCharArray();
        int count = 0;
        foreach (var c in arr)
        {
            if("aeiouAEIOU".Contains(c)) count += 2;
            else if(Char.IsLetter(c) && !"aeiou".Contains(c)) count++;
            else if(Char.IsDigit(c)) count--;
            else if(Char.IsWhiteSpace(c)) count += 0;
            else count -= 3;
        }
        return $"{count}";
    }


    static void Main(string[] args)
    {
        Q3 q = new Q3();
        Console.WriteLine("Enter cipper text : ");
        string text = Console.ReadLine();
        var res = q.ProcessDecoded(text);
        System.Console.WriteLine(res);

    }
}


    // counting occurences 

    // var res = text.Split(' ').GroupBy(x => x)
    // foreach (var g in res)
    // {
    //      Console.WriteLine(g.Key + " -> " + g.Count());
    // }