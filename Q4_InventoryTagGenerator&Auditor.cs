using System.Security.Cryptography.X509Certificates;

class Q4
{
    public string ValidateInventory(string input)
    {
        if(String.IsNullOrWhiteSpace(input)) return "";
        String[] arr = input.Split(';');
        if(arr.Length < 3) return "";
        if(arr.Any(x => x.Split(',').Length != 4)) return "";

        String[] ProdName = arr.Select(x => x.Split(',')[0]).ToArray();
        String[] Categories = arr.Select(x => x.Split(',')[1]).ToArray();
        String[] Price = arr.Select(x => x.Split(',')[2]).ToArray();
        String[] Quantity = arr.Select(x => x.Split(',')[3]).ToArray();

        if(!ProdName.All(x => x.All(c => Char.IsLetter(c) || Char.IsWhiteSpace(c)) && x.Length <=20 && x.Length >=2)) return "";
        if(!Categories.All(x => x.All(Char.IsLetter) && x.Length >= 3 && x.Length <= 15)) return "";
        if(!Price.All(x => decimal.TryParse(x, out decimal p) && p > 0)) return "";
        if(!Quantity.All(x => int.TryParse(x, out int b) && b>0)) return "";

        return input;
    }

    public string AuditInventory(string input)
    {
        var res = ValidateInventory(input);
        if(res == "") return "";

        String[] arr = input.Split(';');

        String[] ProdName = arr.Select(x => x.Split(',')[0]).ToArray();
        String[] Categories = arr.Select(x => x.Split(',')[1]).ToArray();
        double[] Price = arr.Select(x => double.Parse(x.Split(',')[2])).ToArray();
        int[] Quantity = arr.Select(x => int.Parse(x.Split(',')[3])).ToArray();

        double[] Value = Price.Select((x,i) => x*Quantity[i]).ToArray();

        var Ids = GenerateTag(ProdName,1001);

        return String.Join("\n",Ids);
    }

    public string[] GenerateTag(String[] Prodname, int id)
    {
        String[] Ids = Prodname.Select((x,i) => x.Trim().Substring(0,3) + (id+i) + (((int)x[0]+(int)x[1]+(int)x[2])%100)).ToArray();
        return Ids;
    }

    static void Main(String[] args)
    {
        Q4 q = new Q4();
        System.Console.WriteLine("Enter String : ");
        string inp = Console.ReadLine().Trim();
        System.Console.WriteLine(q.AuditInventory(inp));
    }
}