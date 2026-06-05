using System.Text.RegularExpressions;

class Q1A
{
    public string ProcessTicket(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        else if (input.Trim().Length < 10) return "";
        else if (!input.Any(char.IsLetter)) return "";
        string inp1 = input.Trim();
        string inp2 = Regex.Replace(inp1,@"\s+"," ").ToLower();  // replacing multiple spaces to one space
        string inp3 = Char.ToUpper(inp2[0]) + inp2.Substring(1); // uppercasing first character
        return GenerateReport(inp3);
    }

    public string GenerateReport(string text)
    {
        int UC = text.Count(Char.IsUpper);
        int LC = text.Count(Char.IsLower);
        int DG = text.Count(Char.IsDigit);
        int SC = text.Count(x => !Char.IsLetterOrDigit(x) && !Char.IsWhiteSpace(x));

        string text2 = text.Trim();
        List<string> rev = text2.Split(' ').Reverse().ToList();
        List<string> rev2 = rev.Select(x => new string(x.Reverse().ToArray())).ToList();  // reversing characters in word in list of words

        string[] text3 = text2.Split(' ').Where(x => x.All(char.IsLetter)).ToArray(); 
        int minLen = text3.Min(x => x.Length);
        string shortest = text3.Last(x => x.Length == minLen);   // taking min length last word

        string lower = text.ToLower();
        Char[] unique = lower.Trim().ToCharArray().Distinct().ToArray();
        Char[] repeted = unique.Where(x => lower.Count(x) > 1 && Char.IsLetter(x)).ToArray();
        string rep = repeted.Length == 0 ? "None" : String.Join(",",repeted.Select(x => Char.ToUpper(x)));

        string ek = ExtractKeywords(text);
        string cs = ComputeSignature(text);

        return @$"Formatted Text : {text}
                Transformed Text : {String.Join(" ",rev2)}
                Uppercase Letters: {UC}
                Lowercase Letters: {LC}
                Digits : {DG}
                Special Chars : {SC}
                Shortest Word : {shortest}
                Repeated Chars : {rep}
                Keywords : {ek}
                Ticket Signature : {cs}";

    }

    public string ExtractKeywords(string text)
    {
        String[] words = text.Split(" ")
                            .Where(word => word.All( c => Char.IsLetter(c)) && word.Length > 4)
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToArray();
        
        return words.Length > 0 ? String.Join(", ",words) : "None";
    }

    public string ComputeSignature(string text)
    {
        return (text.ToLower()
                    .Where(x => Char.IsLetter(x) && !"aeiou".Contains(x))
                    .Sum(x => (int)x)%512)
                    .ToString("D3");    // whenever we manipulate sum in linq need to use brackets 
    }

    static void Main(String[] args) 
    {
        System.Console.WriteLine("Enter a ticket description:");
        string input = Console.ReadLine();
        Q1A q = new Q1A();
        var res = q.ProcessTicket(input);
        if(res == "") System.Console.WriteLine("Invalid String");
        else {
            System.Console.WriteLine("Results : \n" +res);
        }
    }
}