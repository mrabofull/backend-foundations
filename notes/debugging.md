# Debugging

## Understanding a Stack Trace

A stack trace shows the sequence of method calls that led to an exception. It helps identify:

- Where the exception occurred.
- Which methods called the method that threw the exception.
- The file and line number associated with each call in your code.

### Example: FileNotFoundException

**Exception:**
`System.IO.FileNotFoundException`

**What happened:**

1. In `Program.cs`, line 10, a `TaskService` instance is created:

   ```csharp
   TaskService taskService = new TaskService();
   ```

2. The `TaskService` constructor is executed.

3. Inside the constructor, `LoadTasks()` is called.

4. Inside `LoadTasks()`, line 42, `File.ReadAllText(filePath)` attempts to read `Task.json`.

5. The file does not exist at the specified path, so .NET throws a `FileNotFoundException`.

**Understanding the stack trace:**

- `TaskService.LoadTasks()` - The method where the exception occurred.
- `TaskService..ctor()` - The constructor that called `LoadTasks()`.
- `Program.<Main>$(String[] args)` - The top-level program where the `TaskService` instance was created.

**What I learned:**

A stack trace helps trace an exception through the sequence of method calls. The first relevant application-level entry identifies where the exception occurred, while the following entries show how execution reached that point.
