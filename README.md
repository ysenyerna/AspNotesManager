## ASP Notes Manager
This is a note manager website that allows for creating, updating, and viewing simple notes.

### Project Overview
This project serves as a demonstration of various ASP.NET Core functions. It includes authentication and authorization, CRUD data operations, file uploads, 
custom configuration options using `appsettings.json`, automated logs written to files, and more. \
The website includes a dashboard page which displays
all notes (stored in a JSON file on the server). These notes can be viewed without signing in to an account, but to create or modify notes, signing in is 
required. Notes can also include small image files. The website also has configuration options to change the site name or disable images altogether which can be 
changed by modifying the `appsettings.json` file. Additionally, the website has automated logging which logs all site requests. These are recorded in files
and stored in the `logs` folder. 

### Credentials and Instructions
To run the project locally, open the project files and run the command `dotnet run`. This will host the project locally and allow you to open it in a browser.  
\
The following credentials can be used to sign in:   
Username: `admin`   
Password: `Password123`   

### Screenshots

#### The dashboard page displaying notes:    
<img width="810" height="609" alt="db-signed-out" src="https://github.com/user-attachments/assets/07e3c652-9c2c-4969-8f02-5c3ce73d48b4" />
\

#### The sign in page:    
<img width="810" height="609" alt="login-screen" src="https://github.com/user-attachments/assets/656eaef8-c230-4bec-8697-4915737526e1" />
\

#### The note creation page (only accessible if signed in):    
<img width="810" height="609" alt="create-note-screen" src="https://github.com/user-attachments/assets/5ab4bdf4-cceb-41a0-a183-6036ddea2c18" />
\

#### The dashboard page while signed in (provides additional options):     
<img width="810" height="609" alt="db-signed-in" src="https://github.com/user-attachments/assets/87a6f15b-4aca-4787-9260-375e4ca2d897" />

