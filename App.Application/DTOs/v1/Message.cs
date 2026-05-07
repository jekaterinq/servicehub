namespace App.Application.DTOs.v1;

public class Message
{
    public string? MessageStr { get; set; }
    public List<string>? Messages { get; set; }

    public Message() { }

    public Message(string message)
    {
        MessageStr = message;
    }

    public Message(List<string> messages)
    {
        Messages = messages;
    }
}