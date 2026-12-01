# Console-ations 
## A Console-Based Donation Management System in C# 

**Console-ations** is a C# console application designed to help student organizations, school clubs, community volunteers, and small charity groups manage donation records more efficiently.

The system provides an organized way to record donations, manage donor information, automatically calculate total contributions, and monitor progress toward monetary and goods donation goals.

This project aims to promote transparency, accuracy, and accountability in donation management while applying fundamental C# programming concepts. 

## Objectives

- Develop a menu-driven donation management system.
- Organize and manage donor information and contributions.
- Automatically calculate total monetary contributions and accumulated quantities of donated goods.
- Provide convenient ways to search, view, update, and manage donation records.
- Monitor monetary and goods donation goals.
- Apply fundamental C# programming concepts in a practical application.

## Features

1. **Record a Donation** – Record donor information and monetary or goods contributions. Each donation is automatically assigned a unique identification number.
2. **View Donation History** – Browse active and deleted donation records separately.
3. **Update a Donation** – Modify existing donation details while retaining the original donation ID.
4. **Delete a Donation** – Move donation records to the deleted records list, preserving their information, deletion date, and reason.
5. **Search for a Donation** – Find records using a donor's name or donation ID.
6. **View Donation Summary** – Display calculated totals for monetary contributions and donated goods.
7. **Manage Donation Goals** – Set and update monetary and goods donation targets while monitoring collection progress.
8. **Input Validation** – Prevent invalid entries, including empty donor names, invalid donation types, and unacceptable amounts or quantities.
9. **Main Menu** – Navigate through the available features and exit the application.

## Donation Management

### Monetary Donations
- Record monetary contributions in Philippine pesos (PHP).
- Automatically calculate total monetary contributions.
- Set a monetary donation goal and monitor the remaining amount and progress percentage.

### Goods Donations
- Record donated items with their corresponding quantities and units.
- Supports three unit categories:
  - **Discrete Counts:** pcs, bottles, cans, boxes, packs, dozens, and sacks.
  - **Weight:** kg.
  - **Volume:** L.
- Track accumulated quantities and set individual donation goals for different items.

### Donation Records
- Every donation receives an automatically generated, sequential ID.
- Updating a record does not change its original ID.
- Deleted records remain accessible through the deleted donation history.
- Deleted donations are excluded from active donation totals.

## Technologies Used

- **Programming Language:** C#
- **Development Environment:** Visual Studio Code
- **Application Type:** Console Application
- **Framework:** .NET

## System Requirements

- Windows, macOS, or Linux
- .NET SDK
- A compatible C# development environment or compiler, such as:
  - Visual Studio Code with the .NET SDK
  - Visual Studio
  - Online C# compilers such as OnlineGDB
- Internet connection (for online development environments only)

## How to Run the Project

1. Clone or download this repository.
2. Open the project using a compatible C# development environment or online compiler.
3. If using a local .NET environment, open a terminal in the project directory.
4. Build and run the application using the .NET CLI or the environment's built-in execution tools.
5. Follow the instructions displayed in the console.

Alternatively, using the .NET CLI:
```bash
dotnet build
dotnet run
```

## Data Storage and Limitations

- Donation records and donation goals are stored temporarily in in-memory collections.
- All records and goals are available only while the application is running.
- Data is not permanently saved and will be lost when the application closes.
- Deleted donation records are retained separately during the current session but are also lost upon exiting.
- The system does not use a database or permanent storage.
- The application operates entirely through the console.
- The system does not include a graphical user interface, online payment processing, or a website.

## Developers

**BSCS 1B – College of Computer Studies**

- Mark Daniel M. Padilla – Project Leader
- Michael Justin M. Martinez – Member
- Noah O. Silang – Member

## Academic Project

This project is developed as part of the C# Console Application Final Project at **Laguna State Polytechnic University (LSPU) – San Pablo City Campus**, College of Computer Studies.

### Console-ations: Making Every Contribution Count, One Donation at a Time.
