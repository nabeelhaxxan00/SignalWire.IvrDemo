namespace SignalWire.IvrDemo.Ivr;

public static class IvrXml
{
    public static string BuildResponse(string? digits, string scheme, string host)
    {
        var actionUrl = $"{scheme}://{host}/voice/ivr";
        string Xml(string body) => $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><Response>{body}</Response>";
        string Gather(string say) => $"<Gather timeout=\"5\" numDigits=\"1\" action=\"{actionUrl}\"><Say>{say}</Say></Gather>";

        return digits switch
        {
            "1" => Xml(Gather("Sales menu. Press 9 to return to the main menu.")),
            "2" => Xml(Gather("Support menu. Press 9 to return to the main menu.")),
            "3" => Xml(Gather("Our hours are 9 A M to 5 P M. Press 9 to return to the main menu.")),
            "9" => Xml(Gather("Welcome back. Press 1 for Sales, 2 for Support, 3 for Hours.")),
            _ => Xml(Gather("Welcome to Demo I V R. Press 1 for Sales, 2 for Support, 3 for Hours."))
        };
    }
}
