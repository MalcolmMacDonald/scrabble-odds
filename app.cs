using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

var dictionary = LoadDictionary();
Console.WriteLine($"{RerollOdds(3, Filter(3.Exactly(), x => x.Any(), [], dictionary)):P}");
return;


/*
var alphabet = Enumerable.Range('a', 26).Select(Convert.ToChar).ToArray();
var allPairs = alphabet
    .SelectMany(_ => alphabet, (first, second) => $"{(char)Math.Min(first, second)}{(char)Math.Max(first, second)}").Distinct();

var letterOdds = allPairs
    .Select(c => (c, RerollOdds(3, Filter(3.Exactly(), x => x.Count() > 0, c.ToCharArray(), dictionary))))
    .OrderByDescending(pair => pair.Item2)
    .Select(pair => (pair.c, $"{pair.Item2:P}"));

Console.WriteLine(letterOdds.ToCollectionString());
*/


static float RerollOdds(int lettersInRack, Func<string, bool> filter)
{
    const int checkCount = 100000;
    return Generate(RandomStrings(lettersInRack), checkCount).Count(filter) / (float)checkCount;
}

static Func<string, bool> Filter(Func<string, bool> wordLengthFilter, Func<IEnumerable<string>, bool> countFilter, char[] requiredLetters,
    HashSet<string> dictionary)
{
    return s =>
    {
        var validStrings = s.SubStrings()
            .Where(wordLengthFilter)
            .Where(requiredLetters.MustHave())
            .SelectMany(Permutations)
            .Distinct()
            .Where(dictionary.Contains);
        /*if (countFilter.Invoke(validStrings))
        {
            Console.WriteLine(validStrings.ToCollectionString());
            Console.WriteLine();
        }*/

        return countFilter.Invoke(validStrings);
    };
}


static IEnumerable<string> Generate(Func<int, string> generator, int count)
{
    for (var i = 0; i < count; i++)
    {
        yield return generator(i);
    }
}


[UnconditionalSuppressMessage("Trimming",
    "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code",
    Justification = "<Pending>")]
[UnconditionalSuppressMessage("Trimming",
    "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code",
    Justification = "<Pending>")]
[UnconditionalSuppressMessage("AOT",
    "IL3050:Calling members annotated with 'RequiresDynamicCodeAttribute' may break functionality when AOT compiling.", Justification = "<Pending>")]
static HashSet<string> LoadDictionary()
{
    var serializer = new XmlSerializer(typeof(HashSet<string>));
    using var fileStream = new FileStream("./Dictionary.xml", FileMode.Open);
    var dictionary = (HashSet<string>)serializer.Deserialize(fileStream)!;
    return dictionary;
}

static Func<int, string> RandomStrings(int length)
{
    return seed => new Random(seed).GetString([.. Enumerable.Range(0, 26).Select(i => Convert.ToChar(i + 97))], length);
}


static IEnumerable<string> Permutations(string input)
{
    var array = input.ToCharArray().OrderBy(c => c).ToArray();
    var spanInput = array.AsSpan();
    var result = new List<string> { new(spanInput) };
    while (NextPermutation(ref spanInput))
        result.Add(new string(spanInput));
    return result;
}

static void Reverse(ref Span<char> input, int start)
{
    var i = start;
    var j = input.Length - 1;
    while (i < j)
    {
        (input[i], input[j]) = (input[j], input[i]);
        i++;
        j--;
    }
}

static bool NextPermutation(ref Span<char> input)
{
    var i = input.Length - 2;
    while (i >= 0 && input[i] >= input[i + 1]) i--;
    if (i < 0)
    {
        return false;
    }

    var j = input.Length - 1;
    while (input[j] <= input[i]) j--;
    (input[i], input[j]) = (input[j], input[i]);
    Reverse(ref input, i + 1);
    return true;
}

internal static class StringExtensions
{
    public static Func<string, bool> MustHave(this char[] requiredLetters)
    {
        return s => requiredLetters.All(requiredLetter => requiredLetters.Count(requiredLetter) == s.Count(requiredLetter));
    }

    public static Func<string, bool> OrLonger(this int length)
    {
        return s => s.Length >= length;
    }

    public static Func<string, bool> OrShorter(this int length)
    {
        return s => s.Length <= length;
    }

    public static Func<string, bool> Exactly(this int length)
    {
        return s => s.Length == length;
    }

    public static Func<string, bool> And(this Func<string, bool> inputFunc, Func<string, bool> validator)
    {
        return s => inputFunc(s) && validator(s);
    }

    public static string ToCollectionString<T>(this IEnumerable<T> collection)
    {
        return string.Join("\n", collection);
    }

    public static IEnumerable<string> SubStrings(this string input)
    {
        return Enumerable.Range(0, input.Length)
            .SelectMany(i => Enumerable.Range(0, input.Length - i + 1), (i, j) => new { i, j })
            .Where(t => t.j >= 2)
            .Select(t => input.Substring(t.i, t.j))
            .Append(input);
    }
}