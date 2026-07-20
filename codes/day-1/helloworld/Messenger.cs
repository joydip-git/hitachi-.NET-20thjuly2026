namespace helloworld;

public interface Messenger
{
    string GetMessage();
}

public class WhatsAppMessager : Messenger
{
    public WhatsAppMessager()
    {
        //code
    }
    public string GetMessage()
    {
        return "message";
    }
}