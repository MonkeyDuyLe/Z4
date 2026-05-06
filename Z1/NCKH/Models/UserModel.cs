namespace NCKH.Models;

public class UserModel
{
    public string? id { get; set; }
    public string? username { get; set; }
    public string? fullName { get; set; }
    public string? role { get; set; } // Quyền: "Teacher", "TTTV", "DVQLTT"
    public string? email { get; set; }
    public string? token { get; set; }
}