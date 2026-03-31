// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
static List<int> KMPSearch(string text, string pattern)
{
    if (string.IsNullOrEmpty(pattern))
        return new List<int>();

    int[] pi = ComputePrefixFunction(pattern);
    int j = 0;
    var positions = new List<int>();

    for (int i = 0; i < text.Length; i++)
    {
        while (j > 0 && text[i] != pattern[j])
            j = pi[j - 1];

        if (text[i] == pattern[j])
            j++;

        if (j == pattern.Length)
        {
            positions.Add(i - pattern.Length + 1);
            j = pi[j - 1];
        }
    }

    return positions;
}
static int[] ComputePrefixFunction(string pattern)
{
    int m = pattern.Length;
    int[] pi = new int[m];

    for (int i = 1; i < m; i++)
    {
        int j = pi[i - 1];

        while (j > 0 && pattern[i] != pattern[j])
            j = pi[j - 1];

        if (pattern[i] == pattern[j])
            j++;

        pi[i] = j;
    }

    return pi;
}




List <int> pos = KMPSearch("1234123412344444", "123");
for (int i = 0; pos.Count > i; i++)
{
    Console.WriteLine(pos[i]);
}
