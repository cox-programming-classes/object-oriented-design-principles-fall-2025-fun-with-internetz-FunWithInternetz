
using System.Diagnostics;

Console.Write("Enter a website URL: ");
var url = Console.ReadLine();

if (string.IsNullOrWhiteSpace(url))
{
    Console.WriteLine("No URL entered. Exiting.");
    return;
}

// If the user forgot to add scheme, prepend https://
if (!url.StartsWith("http://") && !url.StartsWith("https://"))
{
    url = "https://" + url;
}

try
{
    using var client = new HttpClient();
    var content = await client.GetStringAsync(url);

    var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    var filePath = Path.Combine(documentsPath, "downloaded.html");

    await File.WriteAllTextAsync(filePath, content);
    Console.WriteLine($"Website content saved to: {filePath}");

    // Open the file in the default web browser
    Process.Start(new ProcessStartInfo
    {
        FileName = filePath,
        UseShellExecute = true
    });
}
catch (Exception ex)
{
    Console.WriteLine($"Error fetching the URL: {ex.Message}");
}