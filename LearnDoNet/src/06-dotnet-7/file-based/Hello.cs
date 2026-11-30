#:property TargetFramework=net7.0
#:property PublishAot=false
// File-based app: one C# file and no project file.
// From the repo root:  dotnet run src/06-dotnet-7/file-based/Hello.cs
Console.WriteLine($"File-based app on runtime {Environment.Version}");
Console.WriteLine("The first lines force net7.0 and turn off native AOT. Without the framework line, SDK 11 would target net11.0.");
