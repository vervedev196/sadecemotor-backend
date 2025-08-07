namespace SadeceMotor.Shared.Resolvers;

public static class HumanReadableIdentity
{
    private static readonly object sync = new(); 
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private static decimal Pow(double a, double b)
    {
        return (decimal)Math.Floor(Math.Pow(a, b));
    }
    
    public static string Generate()
    {
        lock (sync)
        {
            var date = DateTime.Now.ToString("yyyyMMddhhmmssfffff");
            var value = ulong.Parse(date);
            var result = Encode(value);
            return result;
        }
    }

    public static ulong Decode(string value)
    {
        value = value.ReverseString();
        var len = value.Length - 1;
        ulong result = 0;

        for (var i = len; i >= 0; i--)
        {
            var bcp = (ulong)Pow(Alphabet.Length, len - i);
            result += (ulong)Alphabet.IndexOf(value[i]) * bcp;
        }
        
        return result;
    }

    private static string Encode(ulong value)
    {
        var result = string.Empty;

        for (var i = (value != 0 ? Math.Floor(Math.Log(value, Alphabet.Length)) : 0); i >= 0; i--)
        {
            var bcp = (ulong)Pow(Alphabet.Length, i);
            var character = ((ulong)Math.Floor(Convert.ToDouble((decimal)value / (decimal)bcp))) % (ulong)Alphabet.Length;
            result += Alphabet[(int)character];
            value -= character * bcp;
        }

        return result.ReverseString();
    }		

    private static string ReverseString(this string value)
    {
        var result = value.ToCharArray();
        Array.Reverse(value.ToCharArray());
        return new string(result);
    }
}