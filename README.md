# HelpDeskPro
HelpDeskPro is a ticket management application designed to streamline customer support. Customers can submit support tickets, while support staff can manage, track, and resolve issues while keeping customers informed of progress.

## Technologies Used
- C#
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- .NET 10
- Git and GitHub

## Features
- Create, view, edit, and delete support tickets
- Ticket input validation
- Ticket categorization and priority levels
- Ticket status tracking
- Technician assignment
- SQLite database integration
- ASP.NET Core Identity integration
- Role-based access infrastructure

## Screenshots

### Ticket List
![HelpDeskPro Ticket List](screenshots/ticket-list.png.png)

### Create Ticket
![Create Support Ticket](screenshots/create-ticket.png.png)

### Ticket Details
![Ticket Details](screenshots/ticket-details.png.png)

### Edit Ticket
![Edit Support Ticket](screenshots/edit-ticket.png.png)

### Delete Ticket
![Delete Ticket](screenshots/delete-ticket.png.png)


## Development Status
HelpDeskPro is an active portfolio project under development. Core ticket management functionality is implemented, and user authentication infrastructure is being expanded.

### Planned Improvements
- Role-based authorization and permissions
- Customer registration and account management
- Employee account creation by administrators
- User-specific ticket history
- Technician and administrator dashboards
- UI improvements and responsive design
- Additional testing and documentation

## Running the Project Locally

1. Clone the repository.
2. Open the project folder in Visual Studio Code.
3. Ensure the .NET 10 SDK is installed.
4. Run the following command to restore dependencies:

   `dotnet restore`

5. Start the application:

   `dotnet run`

6. Open the local URL shown in the terminal to access HelpDeskPro.
7. Navigate to `/Tickets` in your browser to access the ticket management section.

**Note:** The home page is currently a placeholder. The ticket management interface is accessible at `/Tickets`.