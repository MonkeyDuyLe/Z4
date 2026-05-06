namespace NCKH.Models;

public class ApplicationModel
{
    public string? id { get; set; }
    public string? name { get; set; }
    public string? description { get; set; }
    public string? status { get; set; } // Dùng để kiểm tra trạng thái "Draft"

    // 2 Object mới nhóm trưởng yêu cầu hiển thị lên
    public List<AttachmentDetail>? myApplications { get; set; }
    public List<AttachmentDetail>? preAttachments { get; set; }
}

public class AttachmentDetail
{
    public string? applicationId { get; set; }
    public string? fileId { get; set; }
    public FileInfoModel? file { get; set; }
}

public class FileInfoModel
{
    public string? id { get; set; }
    public string? name { get; set; }
    public string? path { get; set; }
    public string? contentType { get; set; }
    public long length { get; set; }
}