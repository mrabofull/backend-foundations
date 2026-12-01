Unhandled exception - uncontrolled exception which crashes the app.
To handle it we put it inside a try catch. we catch the exception and we do something controlled.

Exception type, as an example System.FormatException

then comes the message (ex.Message)

then the stack trace, it tells us how this was called. it allows us to track where exactly the exception happend and what it was trying to do, what it called, and what it called in order to finally see where the exception happend.

try catch example and explination about what is try catch

an example with int.Prase and with ex.Message and throw at the end;

the goal isn't just to stop exceptions.
global exception handler can be good if you do it right. but if you don't its just stopping you from seeing actual exceptions.

throw - keep going, even though I caught this exception pretend I didn't and keep passing that up the chain. (helpful if you want to process the exception later (example))

to know what called what in the stack trace we start reading from the bottom.

throw ex - something bad?

we don't give information from the stack trace to the users. this makes them see and understand how the application works and this gives them more information about how to exploit the application.

the exceptions info is a good information when debugging so we can put the exceptions info in the logs because the logs should be secured.

in the catch -> log.LogError(ex, "message")

we can throw new exceptions -> throw new Exception("hi"); -> System.Exception

exception type example: FormatException

finally section always run even if we have an exception or not, finally block executes before the method returns anything.

we can use finally to free up resources like closing the database connection, opened text file.

you can create a new exception as example when you have code in your library and you think that a message that gives back isn't very clear so you want to do something better with a more clear message for the user. because we can't control the user interface.

throw new FormatException("You entered a valid input, the input should be a number.", ex);
