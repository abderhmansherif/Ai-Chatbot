using System.Net.Http;
using System.Net.Http.Json;

using (HttpClient client = new())
{
    client.BaseAddress = new("http://localhost:5295");

    while (true)
    {
        Console.Write("Question: ");

        var q = Console.ReadLine();

        await foreach (var word in client.GetFromJsonAsAsyncEnumerable<string>(
            $"/chat?question={q}"))
        {
            Console.Write(word);
        }

        Console.WriteLine();
    }

   
}

