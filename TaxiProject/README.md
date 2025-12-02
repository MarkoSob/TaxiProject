1. Number of rows in DB: 29840

2. For a large (e.g >10GB) CSV:

Instead of filling a DataTable and then calling SqlBulkCopy once, I’d stream the file in batches (for example 50–100k rows at a time), 
either implementing an IDataReader over the CSV or re-creating the DataTable per batch and calling SqlBulkCopy.WriteToServer for each batch, so RAM usage stays bounded.

I’d also delay index creation on the target table until after the bulk load.