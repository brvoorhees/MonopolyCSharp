Using this C# console app you can effectively remove the money out of the game of Monopoly. 
Provide names, select if you want to play the Regular game starting at 1500. Alternatively, if you are playing with the Fast die you can start with 2500.

The game waits for someone needing to make a transaction.  Using the instructions you'll interact with the console for specific users spending money getting money, making purchases, charging rent, etc.  

The app keeps track of all the funds and allows you to speed up the game play.

Download and run the solution via Visual Studio.

1. Set up the number of players, give them names, and get playing.
2. Using the console you'll select a given user and select the action they are wanting to take.
3. Have fun and enjoy!

## Running tests

Run the xUnit test suite from the repository root with:

```shell
dotnet test
```

Add more tests to the `MonopolyCSharp.Tests` project and reference the application project for the code under test.
