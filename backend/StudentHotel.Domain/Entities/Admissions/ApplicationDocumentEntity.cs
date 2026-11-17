using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Admissions;

/// <summary>
/// A file attached to an application (transcript, income certificate ...).
/// The file is stored on disk; this row keeps its path and details.
/// Owner: Member 1 (Admissions). Added in story #23 (database only).
/// </summary>
public class ApplicationDocumentEntity : BaseEntity
{
    public int ApplicationId { get; set; }
    public ApplicationEntity Application { get; set; } = null!;

    public DocumentType DocumentType { get; set; }

    /// <summary>
    /// Original file name, as the student uploaded it.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Where the file is saved on the server.
    /// </summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>
    /// MIME type, e.g. "application/pdf".
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public DateTime UploadedAtUtc { get; set; }

    /// <summary>
    /// Set when staff checked the document.
    /// </summary>
    public bool IsVerified { get; set; }

    public static class Constraints
    {
        public const int FileNameMaxLength = 255;
        public const int StoragePathMaxLength = 500;
        public const int ContentTypeMaxLength = 100;
    }
}
