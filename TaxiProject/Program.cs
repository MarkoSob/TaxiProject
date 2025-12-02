if (args.Length < 2)
{
    Console.WriteLine("Wrong arguments, should be <csvPath> <connectionString>");
    return 1;
}

string csvPath = args[0];
string connectionString = args[1];

if (!File.Exists(csvPath))
{
    Console.WriteLine($"Input file not found: {csvPath}");
    return 1;
}

string duplicatesPath = Path.Combine(Path.GetDirectoryName(csvPath)!, "duplicates.csv");

try
{
    var reader = new CsvTripReader(csvPath, duplicatesPath);
    var records = reader.ReadDistinctTrips();

    var inserter = new SqlBulkInserter(connectionString);
    inserter.BulkInsert(records);

    Console.WriteLine("Program completed successfully.");
    Console.WriteLine($"Duplicates written to: {duplicatesPath}");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine("Program failed: " + ex.Message);
    return 2;
}

