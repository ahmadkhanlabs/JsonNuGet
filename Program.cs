using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("===== TASK 1: XML Reader Example =====");
        ReadXmlFile();

        Console.WriteLine();
        Console.WriteLine("===== TASK 2 and 3: JSON Deserialization with Loop =====");
        AddNewEntryAndReadJson();

        Console.WriteLine();
        Console.WriteLine("===== TASK 4 and 5: Inheritance with user_types JSON =====");
        ReadUserTypesJson();
    }

    public static void ReadXmlFile()
    {
        string filePath = "users.xml";

        XDocument xmlDocument = XDocument.Load(filePath);

        foreach (XElement userElement in xmlDocument.Descendants("user"))
        {
            string id = userElement.Element("id")?.Value ?? "";
            string name = userElement.Element("name")?.Value ?? "";
            string age = userElement.Element("age")?.Value ?? "";
            string city = userElement.Element("city")?.Value ?? "";

            Console.WriteLine($"XML User -> ID: {id}, Name: {name}, Age: {age}, City: {city}");
        }
    }

    public static void AddNewEntryAndReadJson()
    {
        string filePath = "users.json";

        string jsonText = File.ReadAllText(filePath);

        UserData userData = JsonConvert.DeserializeObject<UserData>(jsonText) ?? new UserData();

        User newUser = new User
        {
            Id = 4,
            Name = "Anna Brown",
            Age = 26,
            City = "Stockholm"
        };

        userData.Users.Add(newUser);

        string updatedJson = JsonConvert.SerializeObject(userData, Formatting.Indented);
        File.WriteAllText("users_updated.json", updatedJson);

        Console.WriteLine("New user entry added and saved to users_updated.json");
        Console.WriteLine();

        foreach (User user in userData.Users)
        {
            Console.WriteLine(user.DisplayInfo());
        }
    }

    public static void ReadUserTypesJson()
    {
        string filePath = "user_types.json";

        string jsonText = File.ReadAllText(filePath);

        JObject jsonObject = JObject.Parse(jsonText);
        JArray usersArray = jsonObject["users"] as JArray ?? new JArray();

        List<User> users = new List<User>();

        foreach (JToken token in usersArray)
        {
            JObject userObject = (JObject)token;

            string userType = userObject["user_type"]?.ToString() ?? "Regular";

            if (userType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                AdminUser admin = userObject.ToObject<AdminUser>() ?? new AdminUser();
                users.Add(admin);
            }
            else
            {
                RegularUser regularUser = userObject.ToObject<RegularUser>() ?? new RegularUser();
                users.Add(regularUser);
            }
        }

        foreach (User user in users)
        {
            Console.WriteLine(user.DisplayInfo());
        }
    }
}

public class UserData
{
    public List<User> Users { get; set; } = new List<User>();
}

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public int Age { get; set; }

    public string City { get; set; } = "";

    [JsonProperty("user_type")]
    public string UserType { get; set; } = "Basic";

    public virtual string DisplayInfo()
    {
        return $"ID: {Id}, Name: {Name}, Age: {Age}, City: {City}, Type: {UserType}";
    }
}

public class AdminUser : User
{
    public string Department { get; set; } = "";

    public bool CanManageUsers { get; set; }

    public override string DisplayInfo()
    {
        return base.DisplayInfo() +
               $", Department: {Department}, Can Manage Users: {CanManageUsers}";
    }
}

public class RegularUser : User
{
    public string MembershipLevel { get; set; } = "";

    public override string DisplayInfo()
    {
        return base.DisplayInfo() +
               $", Membership Level: {MembershipLevel}";
    }
}