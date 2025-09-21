using Makitii.Database.Migrations;
using DbUp;
using System.Reflection;

var connectionString = "Host=localhost;Database=makitii;Username=postgres;Password=postgres";

EnsureDatabase.For.PostgresqlDatabase(connectionString);

var schemaScripts = DeployChanges.To
    .PostgresqlDatabase(connectionString)
    .WithScriptsFromFileSystem("Schema")
    .LogToConsole()
    .Build();

var schemaResult = schemaScripts.PerformUpgrade();

if (!schemaResult.Successful)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Schema migration failed:");
    Console.WriteLine(schemaResult.Error);
    Console.ResetColor();
    return -1;
}

if (Path.Exists("Data"))
{
    var dataScripts = DeployChanges.To
    .PostgresqlDatabase(connectionString)
    .WithScriptsFromFileSystem("Data")
    .LogToConsole()
    .Build();

    var dataResult = dataScripts.PerformUpgrade();

    if (!dataResult.Successful)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Data migration failed:");
        Console.WriteLine(dataResult.Error);
        Console.ResetColor();
        return -1;
    }
}


Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Schema and Data migrations ran successfully!");
Console.ResetColor();
return 0;