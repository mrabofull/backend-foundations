Unit testing means writing code that automatically checks whether your code behaves as expected.

xUnit is a testing framework for .NET that helps you write and execute those tests.

in the test class:
add methods that call the questions and call the methods inside of it using Assert and Fact:
[Fact]
public void FuncNameShouldReturnTrue()
{
Assert.True(className.MethodName(value));
}

[Theory]
[InlineData(1)]
[InlineData(3)]
[InlineData(5)]
public void FuncNameShouldReturnTrue(int number)
{
Assert.True(className.MethodName(number));
}

[Fact]
public void FuncNameDoesEqualGood()
{
Assert.Equal("Good", className.MethodName(number));
}

[Fact]
public void FuncNameDoesNotEqualGood()
{
Assert.NotEqual("Bad", className.MethodName(number));
}

[Theory]
[InlineData("Bad", 3)]
[InlineData("Good", 9)]
public void FuncNameDoesEqualRating(string rating, int number)
{
Assert.Equal(rating, className.MethodName(number));
}

In order to test it -> Test in Visual Studio -> Test Explorer
or
dotnet test

To debug a test:
If a test isn't working as expected we put a break pointon the method as example Assert.True(); and we search for the test with the function name inside of the Text Explorer, we right click at the function and choose Debug.

Examples:
public class CalculatorTests
{
[Fact]
public void Add_TwoNumbers_ReturnsSum()
{
// Arrange
var calculator = new Calculator();

        // Act
        int result = calculator.Add(2, 3);

        // Assert
        Assert.Equal(5, result);
    }

}

Arrange, Act, Assert (AAA)
This is one of the most important testing patterns.

Stage Meaning
Arrange Prepare everything needed
Act Execute the method you're testing
Assert Check whether the result is correct

Assertion What it checks
Assert.Equal(a, b) Values are equal
Assert.NotEqual(a, b) Values are different
Assert.True(condition) Condition is true
Assert.False(condition) Condition is false
Assert.Null(value) Value is null
Assert.NotNull(value) Value isn't null
Assert.Empty(collection) Collection is empty
Assert.Single(collection) Collection has exactly one item
Assert.Contains(item, collection) Collection contains an item

[Fact] is: use it when you want to run a test with one specific set of inputs
[Theory] is: use it when you want to run the same test with multiple inputs.
[InlineData(value)] is: used to provide the inputs to the test

Why does the test project need a project reference?
Because your test project needs access to classes inside TaskList.

xunit
We can make the project using Visual Studio Create project
or
dotnet new xunit -n TaskList.Tests

To add a reference to a project:
Dependencies -> Add Project Reference -> Choose the project (Projects → Solution), then Select Solution of the project you want -> then we make a class to write our tests
or
dotnet add TaskList.Tests reference TaskList

if you are working with an existing project and we want to add tests to it:
You should have one solution containing both projects
Structure example:
TaskList (Solution)
│
├── TaskList (Main Project)
│ ├── Program.cs
│ ├── TaskService.cs
│ └── TaskItem.cs
│
└── TaskList.Tests (xUnit Project)
├── TaskServiceTests.cs
└── TaskList.Tests.csproj

Open the project with the code -> right click the solution (not the project) (ends with sln or slnx) -> Select Add new Project -> search for xUnit Test Project -> Name it -> Create the project -> right click at the project that u just made -> Dependencies -> Add Project Reference -> Select the original project that you want to add tests to.

Solution: TaskList.sln or TaskList.slnx
Project: TaskList.csproj

A Solution is a container for projects. A Project is where your actual application code lives.

Solution = A workspace that organizes multiple projects.
Project = An individual application, library, or test project.

To run the tests: dotnet test
To see the results open Test -> Test Explorer in Visual Studio to see your tests and their results.

if you are working with files you can use seperate test files for each using this command in each test:
string testFilePath = Path.Combine(
Path.GetTempPath(),
$"{Guid.NewGuid()}.json"
);

// Path.GetTempPath() gives you the operating system's temporary directory.
// Guid.NewGuid() generates a practically unique identifier.
// .json gives the file a JSON extension.
