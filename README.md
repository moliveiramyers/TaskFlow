# TaskFlow — Task Management App

## Project Overview

TaskFlow is a web application developed to help users organize their daily tasks, manage priorities, and track their progress.

The application provides a simple and user-friendly interface where users can create profiles, manage personal tasks, set deadlines, and monitor their productivity.

## Features

- **User Profiles:** Create and select a profile using a name and username.
- **Task Management:** Create, view, edit, and delete tasks.
- **Task Priorities:** Organize tasks by Low, Medium, and High priority.
- **Task Status:** Track tasks as To Do, In Progress, or Completed.
- **Due Dates:** Set deadlines for tasks and identify overdue tasks.
- **Task Filters:** Filter tasks by status and priority.
- **Dashboard:** View the total number of tasks and a summary of task statuses.
- **User-Specific Tasks:** Each profile has its own tasks.
- **Data Persistence:** Store user profiles and tasks in a SQLite database.
- **Session Persistence:** Remember the selected profile using browser local storage.
- **Responsive Design:** Adapt the interface for desktop and mobile screens.

## Technology Stack

- **C#** — Main programming language.
- **.NET 10** — Application framework.
- **Blazor** — Interactive web application development.
- **Entity Framework Core** — Database management and data access.
- **SQLite** — Database storage.
- **HTML and CSS** — Page structure and styling.
- **JavaScript** — Browser local storage functionality.
- **Git and GitHub** — Version control and project collaboration.

## Project Structure

The project follows a component-based structure:

- `Components/Pages/` — Application pages, including Home, Profiles, MyTasks, Dashboard, and CreateTask.
- `Components/Layout/` — Application layout and navigation components.
- `Data/` — Database context and user state management.
- `Models/` — User and task data models.
- `wwwroot/` — Static files, CSS, and JavaScript.
- `Migrations/` — Entity Framework Core database migrations.

## Getting Started

### Prerequisites

Before running the application, make sure you have:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio Code](https://code.visualstudio.com/) or Visual Studio
- Git (optional, for cloning the repository)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/moliveiramyers/TaskFlow.git
   ```

2. Navigate to the project folder:

   ```bash
   cd Task-Management-App/TaskFlow
   ```

3. Restore the project dependencies:

   ```bash
   dotnet restore
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open the local URL displayed in the terminal in your browser.

## How to Use

1. Open the application.
2. Select **Sign In**.
3. Create a profile or log in using an existing username.
4. Open **My Tasks** to view your tasks.
5. Select **Create Task** to add a new task.
6. Set the title, description, priority, status, and due date.
7. Edit or delete tasks when needed.
8. Open the **Dashboard** to view your task statistics.
9. Use the filters to organize tasks by priority and status.

## Database

TaskFlow uses SQLite to store user profiles and tasks.

Entity Framework Core manages the database operations and relationships between users and their tasks.

Each task is associated with a specific user profile, allowing different users to manage their own tasks separately.

## Team Member

- Marjorie Myers

## Project Status

The main application features have been implemented as part of the CSE325 course project.

The project includes user profiles, task management, filtering, dashboard statistics, database persistence, and responsive design.

## Future Improvements

Possible future improvements include:

- Secure user authentication with passwords.
- Task categories and advanced search.
- Improved user interface and accessibility.
- Additional productivity statistics.
