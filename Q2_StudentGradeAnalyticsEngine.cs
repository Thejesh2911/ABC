class Q2
{
    public string ParseAndValidate(string input)
    {
        if (String.IsNullOrEmpty(input)) return "";
        string[] studEntry = input.Split(';').Select(e => e.Trim()).ToArray();
        if (studEntry.Length < 2) return "";

        bool isvalid = studEntry.All(x =>              
                    {
                        string[] parts = x.Split('|');
                        if (parts.Length != 4) return false;
                        if (!parts[0].All(char.IsLetter)) return false;
                        return parts.Skip(1).All(s =>
                            int.TryParse(s, out int num) && num >= 0 && num <= 100
                        );
                    }
                );

        if (!isvalid) return "";
        return String.Join(";",studEntry);
    }

    public string AnalyzeGrades(string input)
    {
        var inp1 = ParseAndValidate(input);
        if(String.IsNullOrEmpty(inp1)) return "";
        String[] Studparts = inp1.Split(';');
        String[] Names = Studparts.Select(x => x.Split('|').First()).ToArray();
        int[] Total = Studparts.Select(x => x.Split('|').Skip(1).Select(int.Parse).Sum()).ToArray();
        String[] Avg = Total.Select(x => (x/3.0).ToString("F2")).ToArray();
        Char[] Grades = Avg.Select(x =>
        {
            var ag = double.Parse(x);
            if(ag >= 90) return 'A';
            else if(ag >= 75) return 'B';
            else if(ag >= 60) return 'C';
            else if(ag >= 45) return 'D';
            else 
                return 'F';

        }).ToArray();

        String[] StudReport = new string[Names.Length];
        for (int i = 0; i < Names.Length; i++)
        {
            StudReport[i] = Names[i].PadRight(15) + " " + Total[i].ToString().PadRight(6) + " " + Avg[i].PadRight(6) + " " + Grades[i];
        }

        String HAvg = Avg.Select(double.Parse).Max().ToString("F2");
        String LAvg = Avg.Select(double.Parse).Min().ToString("F2");
        String CAvg = (Avg.Select(double.Parse).Sum()/Avg.Length).ToString("F2");
        int TopersCount = Avg.Count(x => double.Parse(x) > double.Parse(CAvg)); 

        var inp2 = RankStudents(Names,Total);
        var inp3 = EncodeResults(Names,Grades);

        return @$"
Grade Report
============
Student         Total  Avg    Grade
{String.Join("\n",StudReport)}

Class Statistics:
Highest Average : {HAvg}
Lowest Average : {LAvg}
Class Average : {CAvg}
Above Average : {TopersCount} student(s)

Rankings: 
{inp2}

Encoded Grades:
{inp3}
        ";
    }

    public string RankStudents(String[] Names, int[] Total)
    {
        var RankedArray = Names.Select((x,i) => new { Name = x, Marks = Total[i]})
                                .OrderByDescending(x => x.Marks)
                                .Select((x,i) => new { Rank = i+1, x.Name, x.Marks})
                                .ToArray();
        
        return string.Join("\n",RankedArray.Select(x => $"{x.Rank} {x.Name.PadRight(15)} {x.Marks}"));
    }
    
    public string EncodeResults(string[] Names, Char[] Grades)
    {
        var Encoded = Names.Select((x,i) => new { Name = x, Grade = (char)((int)Grades[i] - Grades.Length) }).ToArray();
        return String.Join("\n", Encoded.Select(x => $"{x.Name} : {x.Grade}"));
    }

    static void Main(String[] args)
    {
        System.Console.WriteLine("Enter data :");
        string data = Console.ReadLine();
        Q2 q = new Q2();
        var res = q.AnalyzeGrades(data);
        System.Console.WriteLine(res);
    }
}