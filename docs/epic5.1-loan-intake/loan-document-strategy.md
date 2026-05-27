# Loan Document Strategy

## Legacy vs Modern
- **Legacy**: BLOBs stored in DB2. Causes severe DB bloat and slow backups.
- **Modern**: Files stored in Object Storage. DB2 only stores metadata.

## Abstraction
```csharp
public interface IDocumentStorage
{
    Task<string> UploadAsync(Stream content, string fileName, string contentType);
    Task<Stream> DownloadAsync(string fileId);
}
```

## Intake Process
1. User uploads a file on Step 3 of the intake form.
2. Frontend calls `/api/v1/documents/upload`.
3. Backend uploads to Object Storage, returns a `DocumentId`.
4. Frontend attaches `DocumentId` to the draft state.
5. Upon submission, the `LoanDocument` table is populated with the `DocumentId` and linked to the `LoanId`.
