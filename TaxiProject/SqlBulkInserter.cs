using Microsoft.Data.SqlClient;
using System.Data;
using TaxiProject.Models;

public class SqlBulkInserter
{
    private readonly string _connectionString;

    public SqlBulkInserter(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void BulkInsert(IEnumerable<TripRecord> records)
    {
        var table = CreateTripsDataTable();

        foreach (var record in records)
        {
            var row = table.NewRow();

            row["PickupDateTimeUtc"] = record.PickupDateTimeUtc;
            row["DropoffDateTimeUtc"] = record.DropoffDateTimeUtc;
            row["PassengerCount"] = record.PassengerCount;
            row["TripDistance"] = record.TripDistance;
            row["StoreAndFwdFlag"] = record.StoreAndFwdFlag;
            row["PULocationID"] = record.PULocationID;
            row["DOLocationID"] = record.DOLocationID;
            row["FareAmount"] = record.FareAmount;
            row["TipAmount"] = record.TipAmount;

            table.Rows.Add(row);
        }

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "dbo.Trips",
            BatchSize = 10_000,
            BulkCopyTimeout = 0 
        };

        bulkCopy.ColumnMappings.Add("PickupDateTimeUtc", "PickupDateTimeUtc");
        bulkCopy.ColumnMappings.Add("DropoffDateTimeUtc", "DropoffDateTimeUtc");
        bulkCopy.ColumnMappings.Add("PassengerCount", "PassengerCount");
        bulkCopy.ColumnMappings.Add("TripDistance", "TripDistance");
        bulkCopy.ColumnMappings.Add("StoreAndFwdFlag", "StoreAndFwdFlag");
        bulkCopy.ColumnMappings.Add("PULocationID", "PULocationID");
        bulkCopy.ColumnMappings.Add("DOLocationID", "DOLocationID");
        bulkCopy.ColumnMappings.Add("FareAmount", "FareAmount");
        bulkCopy.ColumnMappings.Add("TipAmount", "TipAmount");

        bulkCopy.WriteToServer(table);
    }

    private static DataTable CreateTripsDataTable()
    {
        var table = new DataTable();
        table.Columns.Add("PickupDateTimeUtc", typeof(DateTime));
        table.Columns.Add("DropoffDateTimeUtc", typeof(DateTime));
        table.Columns.Add("PassengerCount", typeof(byte));
        table.Columns.Add("TripDistance", typeof(decimal));
        table.Columns.Add("StoreAndFwdFlag", typeof(string));
        table.Columns.Add("PULocationID", typeof(short));
        table.Columns.Add("DOLocationID", typeof(short));
        table.Columns.Add("FareAmount", typeof(decimal));
        table.Columns.Add("TipAmount", typeof(decimal));
        return table;
    }
}
