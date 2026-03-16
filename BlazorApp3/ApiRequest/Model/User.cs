namespace BlazorApp3.ApiRequest.Model;

public class UserDataShort
{
    public int id { get; set; }
    public string name { get; set; }
    
    public string email { get; set; }
    public string number { get; set; }
    public string role { get; set; }
    public string password { get; set; }
}
public class UserData
{
    public UserDataContainer data { get; set; }
}

public class UserDataContainer
{
    public List<UserDataShort> users { get; set; }
}

public class UserProfileResponse
{
    public UserDataShort user { get; set; }
}