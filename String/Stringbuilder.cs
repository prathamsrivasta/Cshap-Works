using System.Text;

class Stringbuilder
{
    static void Main()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Hello, ");
        sb.Append("World!");
        sb.Insert(7, "Beautiful ");
        Console.WriteLine(sb);
    }
}
