using Domain.Drivin;

namespace Application.DTO;

public class CreateOrderDrivinDTO
{
    public ClientDTO cliente { get; set; }
}


// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
public class ClientDTO
{
    public string code { get; set; }
    public string address { get; set; }
    public string reference { get; set; }
    public string city { get; set; }
    public string country { get; set; }
    public decimal? lat { get; set; }
    public decimal? lng { get; set; }
    public string name { get; set; }
    public string client_name { get; set; }
    public string address_type { get; set; }
    public string contact_name { get; set; }
    public string contact_phone { get; set; }
    public string contact_email { get; set; }
    public int service_time { get; set; }
    public List<TimeWindowDTO> time_windows { get; set; }
    public List<OrderDTO> orders { get; set; }
}

public class TimeWindowDTO
{
    public string start { get; set; }
    public string end { get; set; }
}


public class OrderDTO
{
    public string code { get; set; }
    public string alt_code { get; set; }
    public decimal units_1 { get; set; }
    public decimal units_2 { get; set; }
    public decimal units_3 { get; set; }
    public string delivery_date { get; set; }
    public string custom_1 { get; set; }
    public string custom_2 { get; set; }
    public string custom_3 { get; set; }
    public string custom_4 { get; set; }
    public string custom_5 { get; set; }
    public string supplier_code { get; set; }
    public string supplier_name { get; set; }
    public List<ItemDrivinDTO> items { get; set; }
}
public class ItemDrivinDTO
{
    public string code { get; set; }
    public string description { get; set; }
    public decimal units { get; set; }
    public decimal units_1 { get; set; }
    public decimal units_2 { get; set; }
    public decimal units_3 { get; set; }
}







