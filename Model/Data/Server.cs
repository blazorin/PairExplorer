namespace Model.Data;

public class Server
{
    public string ServerID { get; set; }
    public string Location { get; set; }

    public bool Online { get; set; }
    public bool NotifiedStatus { get; set; }
    public DateTime LastHeartbeat { get; set; }
}