using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Runtime.InteropServices;
using TaxiProject.Models;

public class CsvTripReader
{
    private readonly string _inputPath;
    private readonly string _duplicatesPath;

    public CsvTripReader(string inputPath, string duplicatesPath)
    {
        _inputPath = inputPath;
        _duplicatesPath = duplicatesPath;
    }

    public IEnumerable<TripRecord> ReadDistinctTrips()
    {
        var alreadySeenRecordKeys = new HashSet<string>();

        using var csvReader = GetCvsReader();
        csvReader.Read();
        csvReader.ReadHeader();

        using var duplicatesWriter = new StreamWriter(_duplicatesPath, false);
        using var duplicatesCsv = new CsvWriter(duplicatesWriter, CultureInfo.InvariantCulture);
        WriteHeadersToCvs(duplicatesCsv);

        string timezoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? "Eastern Standard Time"
            : "America/New_York";
        var estZone = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);

        while (csvReader.Read())
        {
            RawTripRow rawRow = ReadRawRow(csvReader);

            if (!HasRequiredFields(rawRow))
                continue;

            if (!TryCreateTripRecord(rawRow, estZone, out var record))
                continue;

            if (IsDuplicate(record, alreadySeenRecordKeys))
            {
                WriteDuplicateRow(duplicatesCsv, rawRow);
                continue;
            }

            yield return record;
        }
    }

    private static RawTripRow ReadRawRow(CsvReader csvReader)
    {
        return new RawTripRow
        {
            PickupTime = csvReader.GetField("tpep_pickup_datetime")?.Trim(),
            DropoffTime = csvReader.GetField("tpep_dropoff_datetime")?.Trim(),
            PassengerCount = csvReader.GetField("passenger_count")?.Trim(),
            Distance = csvReader.GetField("trip_distance")?.Trim(),
            Flag = csvReader.GetField("store_and_fwd_flag")?.Trim(),
            PULocation = csvReader.GetField("PULocationID")?.Trim(),
            DOLocation = csvReader.GetField("DOLocationID")?.Trim(),
            FareAmount = csvReader.GetField("fare_amount")?.Trim(),
            TipAmount = csvReader.GetField("tip_amount")?.Trim()
        };
    }

    private static bool HasRequiredFields(RawTripRow row)
    {
        return !string.IsNullOrWhiteSpace(row.PickupTime)
            && !string.IsNullOrWhiteSpace(row.DropoffTime)
            && !string.IsNullOrWhiteSpace(row.PassengerCount)
            && !string.IsNullOrWhiteSpace(row.Distance)
            && !string.IsNullOrWhiteSpace(row.PULocation)
            && !string.IsNullOrWhiteSpace(row.DOLocation)
            && !string.IsNullOrWhiteSpace(row.FareAmount)
            && !string.IsNullOrWhiteSpace(row.TipAmount);
    }

    private CsvReader GetCvsReader()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            BadDataFound = null
        };

        var streamReader = new StreamReader(_inputPath);
        var csvReader = new CsvReader(streamReader, config);

        return csvReader;
    }

    private void WriteHeadersToCvs(CsvWriter csvWriter)
    {
        csvWriter.WriteField("tpep_pickup_datetime");
        csvWriter.WriteField("tpep_dropoff_datetime");
        csvWriter.WriteField("passenger_count");
        csvWriter.WriteField("trip_distance");
        csvWriter.WriteField("store_and_fwd_flag");
        csvWriter.WriteField("PULocationID");
        csvWriter.WriteField("DOLocationID");
        csvWriter.WriteField("fare_amount");
        csvWriter.WriteField("tip_amount");
        csvWriter.NextRecord();
    }

    private DateTime GetUtcDateTime(string dateTimeString, TimeZoneInfo timeZoneInfo)
    {
        var localTime = DateTime.ParseExact(
            dateTimeString,
            "MM/dd/yyyy hh:mm:ss tt",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);

        return TimeZoneInfo.ConvertTimeToUtc(localTime, timeZoneInfo);
    }

    private bool IsDuplicate(TripRecord record, HashSet<string> alreadySeenKeys)
    {
        var key = record.DuplicateKey;
        return !alreadySeenKeys.Add(key);
    }

    private void WriteDuplicateRow(CsvWriter duplicatesCsv, RawTripRow row)
    {
        duplicatesCsv.WriteField(row.PickupTime);
        duplicatesCsv.WriteField(row.DropoffTime);
        duplicatesCsv.WriteField(row.PassengerCount);
        duplicatesCsv.WriteField(row.Distance);
        duplicatesCsv.WriteField(row.Flag);
        duplicatesCsv.WriteField(row.PULocation);
        duplicatesCsv.WriteField(row.DOLocation);
        duplicatesCsv.WriteField(row.FareAmount);
        duplicatesCsv.WriteField(row.TipAmount);
        duplicatesCsv.NextRecord();
    }

    private bool TryCreateTripRecord(RawTripRow row, TimeZoneInfo estZone, out TripRecord record)
    {
        record = null!;

        try
        {
            var pickupTimeUtc = GetUtcDateTime(row.PickupTime!, estZone);
            var dropoffTimeUtc = GetUtcDateTime(row.DropoffTime!, estZone);

            if (!byte.TryParse(row.PassengerCount, out var passengerCount)) return false;
            if (!decimal.TryParse(row.Distance, NumberStyles.Any, CultureInfo.InvariantCulture, out var tripDistance)) return false;
            if (!short.TryParse(row.PULocation, out var puLocation)) return false;
            if (!short.TryParse(row.DOLocation, out var doLocation)) return false;
            if (!decimal.TryParse(row.FareAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out var fareAmount)) return false;
            if (!decimal.TryParse(row.TipAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out var tipAmount)) return false;

            string normalizedFlag = row.Flag?.ToUpperInvariant() switch
            {
                "Y" => "Yes",
                "N" => "No",
                _ => "No"
            };

            if (tripDistance < 0 || fareAmount < 0 || tipAmount < 0) return false;
            if (passengerCount > 8) return false;

            record = new TripRecord
            {
                PickupDateTimeUtc = pickupTimeUtc,
                DropoffDateTimeUtc = dropoffTimeUtc,
                PassengerCount = passengerCount,
                TripDistance = tripDistance,
                StoreAndFwdFlag = normalizedFlag,
                PULocationID = puLocation,
                DOLocationID = doLocation,
                FareAmount = fareAmount,
                TipAmount = tipAmount
            };

            return true;
        }
        catch
        {
            return false;
        }
    }
}