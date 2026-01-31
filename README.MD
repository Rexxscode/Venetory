# 🏪 Venetory - Inventory Management System

![Version](https://img.shields.io/badge/version-1.0.0-blue.svg)
![License](https://img.shields.io/badge/license-MIT-green.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)
![React](https://img.shields.io/badge/React-18-blue.svg)

A modern, simple, and elegant inventory management system built with ASP.NET Core Web API and React with TypeScript. Perfect for portfolio projects and learning full-stack development.

## ✨ Features

- 🔐 **Session-based Authentication** - Secure login without JWT tokens
- 📊 **Dashboard** - Real-time inventory statistics with beautiful cards
- 📦 **Product Management** - Full CRUD operations for products
- 🔍 **Search & Filter** - Quick product search functionality
- 📱 **Responsive Design** - Works perfectly on mobile, tablet, and desktop
- 🎨 **Modern UI** - Beautiful sidebar layout with Tailwind CSS + Material UI
- 📈 **Stock Status** - Visual indicators for stock levels (High/Medium/Low/Out of Stock)

## 🛠️ Tech Stack

### Backend
- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: Session-based (no JWT)
- **Caching**: In-Memory Cache

### Frontend
- **Framework**: React 18 with TypeScript
- **Styling**: Tailwind CSS + Material UI (MUI)
- **Routing**: React Router DOM
- **HTTP Client**: Axios
- **Build Tool**: Create React App

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server) (Express or LocalDB)
- [SQL Server Management Studio (SSMS)](https://docs.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms) (optional)

### Installation

#### 1. Clone the repository

```bash
git clone https://github.com/Rexxscode/venetory.git
cd venetory

cd backend/Venetory.API

# Install dependencies
dotnet restore

# Create and update database
dotnet ef database update

# Run the backend
dotnet run

cd frontend/venetory-frontend

# Install dependencies
npm install

# Run the frontend
npm start

Frontend will run on http://localhost:4000