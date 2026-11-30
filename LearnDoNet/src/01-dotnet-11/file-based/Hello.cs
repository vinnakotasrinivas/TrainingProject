// File-based app: one C# file and no project file.
// From the repo root:  dotnet run src/01-dotnet-11/file-based/Hello.cs
Console.WriteLine($"File-based app on runtime {Environment.Version}");
Console.WriteLine("The SDK compiles this file and runs it. A real service still uses a .csproj.");
