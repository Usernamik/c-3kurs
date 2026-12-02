namespace Infrastructure.Options;

public class EmailSettings
{
    public bool Enabled { get; init; }
    public string FromAddress { get; init; } = "no-reply@realestate.local";
    public string ToAddress { get; init; } = "manager@realestate.local";
    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 25;
    public bool UseSsl { get; init; }
    public string? UserName { get; init; }
    public string? Password { get; init; }
}
