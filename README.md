# 🏃 Running Activity Logging System

A web-based application designed to help users **log, track, and analyze their running workouts**.
The system allows runners to record activities, monitor training progress, set weekly goals, and visualize activity patterns through a dashboard and heatmap.

---

## 📌 Project Overview

The **Running Activity Logging System** is built to simplify the process of managing running workouts.
Users can record details such as **distance, duration, pace, run type, and notes** for each activity.
The application provides a **dashboard with statistics, progress tracking, and activity visualization** to help runners understand their training patterns.

The project demonstrates a **full-stack web application using ASP.NET Core MVC and PostgreSQL**.

---

## ✨ Key Features

* 🔐 **User Authentication**

  * Secure registration and login system
  * Cookie-based authentication

* 🏃 **Activity Logging**

  * Add runs with distance, duration, run type, and notes
  * Automatic pace calculation

* 📊 **Dashboard Analytics**

  * Total runs
  * Total distance
  * Fastest pace
  * Longest run

* 📅 **Weekly Training Plan**

  * Create and manage a weekly running schedule
  * Optional notes for each training day

* 🎯 **Weekly Goal Tracking**

  * Set a weekly distance goal
  * Visual progress bar showing completion

* 🔥 **Running Streak**

  * Tracks consecutive days with running activity

* 🗺 **Activity Heatmap**

  * Visualizes running consistency over the past weeks
  * Race activities highlighted in red

* 🔎 **Activity History**

  * View all runs in a card-based layout
  * Filter by date and distance
  * Sort activities by distance or date

---

## 🛠 Technologies Used

**Backend**

* ASP.NET Core MVC
* C#

**Frontend**

* HTML
* CSS
* Bootstrap
* Razor Views

**Database**

* PostgreSQL
* Entity Framework Core

**Development Tools**

* Visual Studio
* pgAdmin
* Git & GitHub

---

## 📂 Project Structure

```
RunningTracker
│
├── Controllers       # Application controllers (logic)
├── Models            # Data models
├── Views             # Razor view pages
├── Data              # Database context
├── wwwroot           # Static files (CSS, JS, images)
│
├── appsettings.json  # Configuration file
├── Program.cs        # Application entry point
└── RunningTracker.sln
```

---

## ⚙️ Setup Instructions

Follow these steps to run the project on another computer.

### 1️⃣ Install Required Software

* .NET SDK
* PostgreSQL
* pgAdmin (optional but recommended)
* Visual Studio

---

### 2️⃣ Extract Project

Unzip the project folder.

Example structure:

```
RunningTracker
runningtracker.sql
```

---

### 3️⃣ Create Database

Open **pgAdmin** and create a new database:

```
RunningTrackerDB
```

---

### 4️⃣ Import Database

Open **Query Tool** and run the provided SQL file:

```
runningtracker.sql
```

This will create the tables and sample data.

---

### 5️⃣ Configure Database Connection

Open:

```
appsettings.json
```

Update the connection string if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=RunningTrackerDB;Username=postgres;Password=yourpassword"
}
```

---

### 6️⃣ Run the Project

Open the solution file:

```
RunningTracker.sln
```

Run the application using:

```
Ctrl + F5
```

or

```
dotnet run
```

The application will start in your browser.

---

## 📸 Application Screens

The system includes the following main pages:

* Login / Registration
* Dashboard with statistics
* Add Run page
* All Activities page
* Weekly Plan editor
* Weekly Goal tracking

---

## 🚀 Future Improvements

Possible enhancements for the system include:

* GPS route tracking
* Mobile application integration
* Advanced performance analytics
* Social features for sharing runs

---

## 👨‍💻 Author

**Rahil Maiyani**
Computer Engineering Student

---

## 📜 License

This project is created for **academic purposes and learning**.
