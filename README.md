# C# NuGet JSON

## Project Description

This project is a C# console application that demonstrates how to use NuGet, JSON, XML, deserialization, loops, and inheritance.

The project uses the Newtonsoft.Json NuGet package to read JSON data and convert it into C# objects.

## Version History

### Version 1: Created Console Project and Installed Newtonsoft.Json

I created a new C# console application and installed the Newtonsoft.Json NuGet package.

### Version 2: Added Manual JSON and XML Files

I created a manual JSON file called users.json and an XML file called users.xml. The XML file is used to demonstrate a simple XML reader.

### Version 3: Added JSON Deserialization and Loop

I added code to read users.json, deserialize the data into C# objects, add a new user, save the updated data into users_updated.json, and output all users using a foreach loop.

### Version 4: Added Inheritance and User Types

I created a base User class and two child classes: AdminUser and RegularUser. I also created user_types.json and deserialized the data based on user_type.

## Technologies Used

- C#
- .NET Console Application
- Newtonsoft.Json
- JSON
- XML
- GitHub

## How to Run

Open the project folder in terminal and run:

dotnet run

The program will display XML users, JSON users, and inherited user types in the console.