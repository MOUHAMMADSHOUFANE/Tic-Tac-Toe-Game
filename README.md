Tic Tac Toe Game

A simple Tic Tac Toe game built with C# Windows Forms that allows two players to play against each other in a graphical user interface.

Features

Two-player gameplay

Interactive game board

Automatic winner detection

Draw detection

Winning combination highlighting

Game restart functionality

Visual indicators for current player and winner

Technologies Used

C#

.NET Framework

Windows Forms (WinForms)

Game Rules

Player 1 uses X.

Player 2 uses O.

Players take turns selecting cells.

The first player to complete a row, column, or diagonal wins.

If all cells are filled without a winner, the game ends in a draw.

Features Implemented

Winner Detection

The game automatically checks:

Horizontal lines

Vertical lines

Diagonal lines

When a winning combination is found:

The winning cells are highlighted in green.

The winner is displayed.

The game board is disabled.

Draw Detection

If all 9 cells are filled and no winner exists:

The game is declared a draw.

The board becomes disabled.

Restart Game

The Restart Game button:

Clears the board

Resets player turns

Removes winner information

Enables all game cells again

Project Structure

Form1.cs

Contains the main game logic:

MethodDescriptionUpdateOptions()Handles player movesCheckWinner()Checks all winning combinationsIsWinning()Verifies if three buttons contain the same symbolDisableButtons()Stops gameplay after game overReset()Resets the game statebtnRestartGame\_Click()Starts a new gameForm1\_Paint()Draws the Tic Tac Toe board 

Screenshots

You can add screenshots in a Screenshots folder and display them here:

!\[Game Screenshot](Screenshots/game.png) 

Learning Objectives

This project demonstrates:

Object-Oriented Programming (OOP)

Event-driven programming

Windows Forms development

Game state management

Graphics drawing using Paint events

Control manipulation and UI updates

Author

Developed as a C# WinForms practice project.

