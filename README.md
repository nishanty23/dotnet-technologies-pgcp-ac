# Microsoft .NET Technologies | PGCP-AC

<p align="center">
  <img src="https://img.shields.io/badge/C%23-13-512BD4?style=for-the-badge&logo=csharp&logoColor=white" alt="C# 13"/>
  <img src="https://img.shields.io/badge/.NET-9-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9"/>
  <img src="https://img.shields.io/badge/ASP.NET-Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core"/>
  <img src="https://img.shields.io/badge/React-JS-61DAFB?style=for-the-badge&logo=react&logoColor=black" alt="React"/>
  <img src="https://img.shields.io/badge/Status-Learning-2EA44F?style=for-the-badge" alt="Learning"/>
</p>

<p align="center">
  <strong>A structured collection of notes, practical implementations, lab exercises and projects covering Microsoft .NET Technologies.</strong>
</p>

<p align="center">
  PGCP-AC | August 2026 Batch | CDAC ACTS, Kharghar
</p>

---

## 📌 About This Repository

This repository documents my learning journey through **Microsoft .NET Technologies** as part of the Post Graduate Certificate Programme in Advanced Computing (PGCP-AC) at CDAC ACTS, Kharghar.

It contains hands-on implementations, classroom exercises, coding examples and projects covering C# programming, .NET fundamentals, Object-Oriented Programming, ASP.NET Core MVC, Web APIs, Entity Framework Core and React integration.

The primary objective is to understand the concepts thoroughly by implementing them, experimenting with code and maintaining a structured collection of practical examples.

**This repository will be continuously updated** as I progress through the course.

## 🎯 Course Overview

| Detail | Information |
|---|---|
| Institute | CDAC ACTS, Kharghar |
| Programme | PGCP-AC |
| Course | Microsoft .NET Technologies |
| Batch | August 2026 |
| Programming Language | C# 13 |
| Framework | .NET 9 |
| Total Duration | 120 Hours |
| Theory | 45 Hours |
| Laboratory | 45 Hours |
| Self Learning | 30 Hours |

## 🛠️ Technology Stack

| Category | Technologies |
|---|---|
| Programming Language | C# 13 |
| Development Platform | .NET 9 |
| Web Framework | ASP.NET Core MVC |
| API Development | ASP.NET Core Web API |
| Frontend | React |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET, Entity Framework Core |
| Querying | LINQ |
| Development Tools | Visual Studio, Visual Studio Code |
| Version Control | Git & GitHub |

## 📚 Course Syllabus & Learning Roadmap

The following roadmap covers the topics included in the course syllabus. Individual sections will be updated with practical implementations and exercises as they are completed.

### 01. .NET Framework Fundamentals

- Introduction to the .NET Framework
- Intermediate Language (IL)
- Assemblies and their structure
- EXE and DLL files
- Common Language Runtime (CLR)
  - JIT Compilation
  - Memory Management
  - Garbage Collection
  - AppDomain Management
  - CLS and CTS
  - Security
- .NET Framework vs .NET Core vs Mono vs Xamarin
- Managed and Unmanaged Code
- Introduction to Visual Studio
- Exploring assemblies using ILDASM

### 02. C# Programming Fundamentals

- C# Basics
- Project References and `using`
- Classes and Objects
- Data Types and CTS Equivalents
- Methods
  - Method Overloading
  - Optional and Named Parameters
  - Positional Parameters
  - `params` Keyword
  - Local Functions
- Properties
  - Getters and Setters
  - Readonly Properties
  - Property Accessors
- Constructors
- Object Initializers
- Destructors

**Lab:** Implementing classes with fields, properties, methods and constructors.

### 03. Inheritance, Interfaces & Static Members

- Inheritance and Access Specifiers
- Constructors in Inheritance Hierarchies
- Method Overloading and Hiding
- `new`, `override` and `sealed`
- Abstract Classes and Methods
- Sealed Classes
- Static Fields, Methods and Properties
- Static Constructors and Classes
- Static Local Functions
- Interfaces and Their Implementation
- Explicit Interface Implementation
- Interface Inheritance
- Default Interface Methods
- Operator Overloading
- `IDisposable` and `IComparable`

**Lab:** Implementing inheritance, interfaces and related OOP concepts.

### 04. Value Types, Reference Types & Arrays

- Value Types vs Reference Types
- Structures (`struct`)
- Enumerations (`enum`)
- `ref` and `out` Keywords
- Nullable Types
- Nullable Reference Types
- Null-Coalescing Operators (`??`, `??=`)
- Single-Dimensional Arrays
- Multidimensional Arrays
- Jagged Arrays
- Array Class Members
- Indices and Ranges
- Indexers

**Lab:** Array operations and arrays of user-defined classes.

### 05. Generics & Collections

- Generic Classes
- Generic Methods
- Generic Constraints
- Generic and Non-Generic Collections
- `ICollection`, `IList` and `IDictionary`
- Collection Iteration using `foreach`
- Tuples for Returning Multiple Values

**Lab:** Implementing generic and non-generic collections.

### 06. Delegates & Lambda Expressions

- Delegates
- Calling Methods Using Delegates
- Multicast Delegates
- `Action`, `Func` and `Predicate`
- Anonymous Methods
- Lambda Expressions

**Lab:** Practical implementations of delegates and lambda expressions.

### 07. Exception Handling & Events

- Error and Exception Handling
- Checked and Unchecked Statements
- `try`, `catch` and `finally`
- User-Defined Exception Classes
- Declaring and Raising Events
- Event Handling

**Lab:** Exception handling and event-driven programming examples.

### 08. Language Integrated Query (LINQ)

- Anonymous Types
- Extension Methods
- Partial Classes
- Partial Methods
- LINQ to Objects
- Writing LINQ Queries
- Deferred Execution
- LINQ Query Methods
- Parallel LINQ (PLINQ)

**Lab:** Practical LINQ queries and operations.

### 09. Assemblies, Reflection & File I/O

- Creating Shared Assemblies
- Custom Attributes
- Exploring Assemblies Using Reflection
- Dynamically Loading Assemblies
- File I/O and Streams
- Working with Drives, Directories and Files
- Serialization and Deserialization
- Custom Serialization using `ISerializable`

### 10. Multithreading & Asynchronous Programming

- Threads and Threading
- `ThreadStart` and `ParameterizedThreadStart`
- ThreadPool
- Synchronization using `lock`, `Monitor` and `Interlocked`
- Tasks and Task Parallel Library (TPL)
- Tasks With and Without Return Values
- `async` and `await`
- `Task.Run` and `Task.Factory.StartNew`
- Task Cancellation
- Continuation Tasks
- Exception Handling in Tasks
- `Parallel.For`, `Parallel.ForEach` and `Parallel.Invoke`

**Lab:** Threading, task-based programming and asynchronous operations.

### 11. Data Management with ADO.NET

- Introduction to `Microsoft.Data.SqlClient`
- Database Connections
- Commands and DataReaders
- Transactions
- Asynchronous Command Execution
- Asynchronous Connections
- DataAdapter
- DataSet and DataTable

**Lab:** Database connectivity and data operations using ADO.NET.

### 12. ASP.NET Core MVC

- Introduction to ASP.NET Core MVC
- MVC Architecture
- Project Structure and Configuration Files
- Request Lifecycle
- Application Pipeline
- Conventional Routing
- Route Data
- Attribute Routing
- Controllers and Actions
- HTTP GET and POST
- Action Attributes
- Action Results and HTTP Status Codes
- Views and View Creation
- ViewStart and Layouts
- ViewBag
- Razor Syntax

**Lab:** Creating an ASP.NET Core MVC application.

### 13. Models & ViewModels

- Creating Models and ViewModels
- Strongly Typed Views
- Scaffolding Templates
- Data Annotations
- Client-Side and Server-Side Validation
- CRUD Operations
- Partial Views

**Lab:** Implementing models, validation and CRUD operations.

### 14. MVC State Management

- ViewBag and ViewData
- TempData
- Session Management
- Cookies
- Caching
- Session Configuration
- HttpContext

**Lab:** Implementing different state management techniques.

### 15. Entity Framework Core

- Introduction to Entity Framework
- Database First Approach
- Code First Approach
- Data Annotations
- Primary Keys and Foreign Keys
- Fluent API
- Database Migrations
- CRUD Operations
- Change Tracking

**Lab:** Database operations using Entity Framework Core.

### 16. MVC Security

- Windows Authentication
- Cookie Authentication
- JWT Authentication
- ASP.NET Core Identity
- OAuth
- Authorize and AllowAnonymous Attributes
- Role-Based Authorization
- Policy-Based Authorization
- Claims-Based Authorization
- AntiForgeryToken
- Cross-Site Scripting (XSS) Prevention
- Filters and Custom Action Filters

**Lab:** Implementing authentication and authorization mechanisms.

### 17. Web APIs

- Localization in MVC
- Deploying ASP.NET MVC Applications
- Creating ASP.NET Core Web APIs
- Configuring CORS
- HTTP Verbs
- Consuming Web APIs
- Newtonsoft.Json
- Integrating Web APIs with React
- React and API CORS Configuration
- Processing API Requests and Database Operations

**Lab:** Building RESTful Web APIs and API consumers.

### 18. MVC Integration with React

- Introduction to MVC and React
- Project Setup
- Models and Controllers
- Integrating React with MVC Backend
- Views and Components
- Data Flow and State Management
- Authentication and Authorization
- Routing
- React Component Structure
- Integration Best Practices

**Lab:** Building a RESTful application using ASP.NET Core Web API with React as the frontend.

---

## 📂 Repository Structure

The repository will follow a topic-wise structure to keep the code organized and easy to navigate.

```text
dotnet-technologies-pgcp-ac/
│
├── 01-DotNet-Fundamentals/
│
├── 02-CSharp-Basics/
│
├── 03-Inheritance-Interfaces-Static/
│
├── 04-Value-Reference-Types-Arrays/
│
├── 05-Generics-Collections/
│
├── 06-Delegates-Lambdas/
│
├── 07-Exception-Handling-Events/
│
├── 08-LINQ/
│
├── 09-Assemblies-Reflection-FileIO/
│
├── 10-Multithreading-Async-Await/
│
├── 11-ADO-NET/
│
├── 12-ASP-NET-Core-MVC/
│
├── 13-Models-ViewModels/
│
├── 14-MVC-State-Management/
│
├── 15-Entity-Framework-Core/
│
├── 16-MVC-Security/
│
├── 17-Web-APIs/
│
├── 18-MVC-React-Integration/
│
├── Projects/
│
└── README.md
```

*The folder structure may evolve as the course progresses and practical implementations grow.*

## 🚀 Getting Started

### Prerequisites

Install the following tools before running the examples:

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Visual Studio](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) (for database-related exercises)

### Clone the Repository

```bash
git clone https://github.com/nishanty23/dotnet-technologies-pgcp-ac.git
```

### Navigate to the Project

```bash
cd dotnet-technologies-pgcp-ac
```

### Create a New Console Application

```bash
dotnet new console -n MyFirstApp
```

### Run the Application

```bash
cd MyFirstApp
dotnet run
```

### Check the Installed SDK

```bash
dotnet --version
```

## 📖 Learning Resources

### Books

1. **C# 13 and .NET 9 (2025 Edition)** – Jefferson S. Motta, BPB Publications.
2. **Programming ASP.NET Core (1st Edition)** – Dino Esposito, O'Reilly.

### Official Documentation

- [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [Microsoft Learn](https://learn.microsoft.com/en-us/training/dotnet/)

## 🎯 Learning Objectives

By the end of this course, I aim to:

- Develop a strong understanding of the .NET ecosystem and C# programming.
- Apply Object-Oriented Programming principles effectively.
- Understand asynchronous programming, multithreading and LINQ.
- Work with databases using ADO.NET and Entity Framework Core.
- Develop web applications using ASP.NET Core MVC.
- Build secure and scalable RESTful Web APIs.
- Integrate React applications with ASP.NET Core backends.
- Build practical full-stack applications using Microsoft technologies.

## 📈 Progress Tracking

This section will be updated as I complete different areas of the syllabus.

- [ ] .NET Fundamentals
- [ ] C# Programming Fundamentals
- [ ] Inheritance, Interfaces & Static Members
- [ ] Value Types, Reference Types & Arrays
- [ ] Generics & Collections
- [ ] Delegates & Lambda Expressions
- [ ] Exception Handling & Events
- [ ] LINQ
- [ ] Assemblies, Reflection & File I/O
- [ ] Multithreading & Asynchronous Programming
- [ ] ADO.NET
- [ ] ASP.NET Core MVC
- [ ] Models & ViewModels
- [ ] MVC State Management
- [ ] Entity Framework Core
- [ ] MVC Security
- [ ] Web APIs
- [ ] MVC and React Integration

## 💡 Repository Goals

This repository is intended to be a continuously growing collection of practical implementations rather than just theoretical notes.

Every topic will be approached with an emphasis on:

- Understanding the underlying concepts.
- Writing code from scratch.
- Performing practical exercises.
- Exploring real-world use cases.
- Maintaining clean and readable code.
- Building projects that combine multiple concepts.

---

<p align="center">
  <strong>Learn. Practice. Build. Improve.</strong>
  <br/>
  <sub>Documenting my journey through Microsoft .NET Technologies at CDAC ACTS, Pune.</sub>
</p>
