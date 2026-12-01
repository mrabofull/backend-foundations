json - Java/script object notation

used to transmit data objects
we can convert strings into object and vice versa which then we can send over the network or store locally

format:
{
"key": value
"name": "Sara",
"age": 18.
"salary": 8500.50,
"isActive": true,
"phoneNumber": null,
"skills": [
"C#",
"SQL",
"Java",
"Python"
]
}

{
key: value
name: "Sara",
age: 18
}

Serialization - C# object → JSON
Deserialization - JSON → C# object

System.Text.Json - built-in library for working with JSON in .NET
The class needed: JsonSerializer

// C# object to JSON string
class Person {
public string Name {get; set; }
public int Age { get; set; }
}

Person p = new Person(
Name = "Sara",
Age = 18,
);

string json = JsonSerializer.Serialize(person);
or
string json = JsonSerializer.Serialize<Person>(person);

Console.WriteLine(json); // {"Name":"Sara", "Age": 18}

We can format the json using WriteIndented.
var options = new JsonSerializerOptions
{
WriteIndented = true // adds indentation and line breaks
};

or
var options = new JsonSerializerOptions();
options.WriteIndented = true;
// options.PropertyNameCaseInsensitive = true; // lets say we get an external json and we have Price in the object in c# and in the json its price, in this case we use it.

string json = JsonSerializer.Serialize(person, options);
Console.WriteLine(json);
// {
// "Name": "Sara",
// "Age": 18
// }

we can do serialize to bytes if the performance matters, its faster, also it have less bytes in the entire size than readable json:
byte[] jsonString = JsonSerializer.SerializeToUtf8Bytes(person);

// JSON string to C# object

// 1. The """ syntax in C#
// Raw string literal
// Everything between the opening and closing """ is a string. Don't interpret quotation marks or escape characters normally.
string json = """
{
"Name": "Sara",
"Age": 18
}
""";

// 2. Verbatim string
string json = @"{
""Name"": ""Sara"",
""Age"": 18
}";

// 3. Regular stromg
string json = "{\n \"Id\": 1,\n \"Name\": \"Sara\"\n}";

This syntax doesn't work:
string json =
{
"Name": "Sara",
"Age": 18
};
// { } doesn't mean "multiline string" in C#.
// C# interprets braces as code blocks or object/collection initializers, depending on the context.

// The ? after User is related to Nullable Reference Types in C#
// User? user = JsonSerializer.Deserialize<User>(json);
// JsonSerializer.Deserialize<User>() can return null.
// The JSON value null means there is no object to deserialize, so the result is null.
// User user; // Should contain a User object (non-null)
// User? user; // Can contain a User object or null

// Why user?.Name instead of user.Name?
// This is called the null-conditional operator.
// Console.WriteLine(user?.Name);
// If user isn't null, access user.Name.
// If user is null, return null instead of throwing a NullReferenceException.

string json = """
{
"Name": "Sara",
"Age": 18
}
""";

Person? person = JsonSerializer.Deserialize<Person>(json);

Console.WriteLine(person?.Name);
Console.WriteLine(person?.Age);
// Sara
// 18

string jsonString = JsonSerializer.Serialize<Person>(person, options);
File.WriteAllText("person.json", jsonString); // it will be at \MyApp\bin\Debug\net10.0\person.json

var personJson = File.ReadAllText("person.json");
Person person = JsonSerializer.Deserialize<Person>(personJson);

Operation Method Description
Check existence File.Exists() Checks if a file exists
Create File.Create() Creates a new file
Read all content File.ReadAllText() Reads the entire file as a string
Write File.WriteAllText() Writes text (overwrites existing content)
Append File.AppendAllText() Adds text to the end
Delete File.Delete() Deletes a file
Copy File.Copy() Copies a file
Move / Rename File.Move() Moves or renames a file

built a path:
string projectDirectory = Directory.GetCurrentDirectory();
string dataDirectory = Path.Combine(projectDirectory, "Data");
Directory.CreateDirectory(dataDirectory);
string filePath = Path.Combine(dataDirectory, "person.json");
File.WriteAllText(filePath, jsonString);
