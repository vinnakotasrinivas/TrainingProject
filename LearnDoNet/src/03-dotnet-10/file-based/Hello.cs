#:property TargetFramework=net10.0
// File-based app: one C# file and no project file.
// From the repo root:  dotnet run src/03-dotnet-10/file-based/Hello.cs
Console.WriteLine($"File-based app on runtime {Environment.Version}");
Console.WriteLine("The first line forces net10.0. Without it, SDK 11 would target net11.0.");