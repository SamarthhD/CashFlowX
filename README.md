# Personal Finance Dashboard

A full-stack web application for managing personal finances with real-time analytics, budget tracking, and transaction management.

![Dashboard](screenshots/dashboard.png)

## 🚀 Features

- **User Authentication**: Secure registration and login with JWT token-based authentication
- **Dashboard Analytics**: 
  - Monthly income/expense summary cards
  - Interactive pie charts for expense breakdown by category
  - 6-month trend analysis with line graphs
  - Recent transactions overview
- **Transaction Management**: 
  - Create, read, update, and delete transactions
  - Filter transactions by date range and category
  - Categorize as income or expense
- **Budget Tracking**: 
  - Set monthly spending limits per category
  - Real-time progress tracking with visual indicators
  - Color-coded alerts (green/yellow/red) based on spending
  - Automatic calculation of spent vs remaining amounts
- **Category Management**: 
  - 8 default categories auto-created on registration
  - Add custom categories for personalized tracking
  - Separate income and expense categories

![Transactions](screenshots/transactions.png)

## 🛠️ Tech Stack

### Backend
- **C# .NET 8** - Modern, cross-platform framework
- **ASP.NET Core Web API** - RESTful API architecture
- **Entity Framework Core** - ORM for database operations
- **MySQL** - Relational database
- **JWT (JSON Web Tokens)** - Stateless authentication
- **BCrypt.Net** - Secure password hashing

### Frontend
- **React 18** - UI library with hooks
- **Vite** - Fast build tool and dev server
- **Tailwind CSS** - Utility-first CSS framework
- **Recharts** - Composable charting library
- **Axios** - HTTP client for API calls
- **React Router** - Client-side routing

## 📋 Prerequisites

- .NET 8.0 SDK
- Node.js 18+ and npm
- MySQL 8.0+
- Git

## ⚙️ Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/SamarthhD/personal-finance-dashboard.git
cd personal-finance-dashboard
```

### 2. Backend Setup

```bash
cd FinanceAPI

# Install dependencies (restore NuGet packages)
dotnet restore

# Configure database connection
# Copy appsettings.example.json to appsettings.json
cp appsettings.example.json appsettings.json

# Edit appsettings.json and update:
# - MySQL connection string (server, user, password)
# - JWT secret key

# Create database and run migrations
dotnet ef database update

# Run the API
dotnet run
```

The API will be available at `http://localhost:5038`

### 3. Frontend Setup

```bash
cd ../finance-frontend

# Install dependencies
npm install

# Start development server
npm run dev
```

The frontend will be available at `http://localhost:5173`

## 🗄️ Database Schema

### Users
- Id, Name, Email, PasswordHash, CreatedAt

### Categories
- Id, Name, Type (Income/Expense), IsDefault, UserId

### Transactions
- Id, Amount, Date, Description, CategoryId, UserId, CreatedAt

### Budgets
- Id, CategoryId, MonthlyLimit, Month, Year, UserId, CreatedAt

**Relationships:**
- One User has many Transactions, Categories, and Budgets
- One Category has many Transactions and Budgets
- Cascade delete on User (deletes all related data)
- Restrict delete on Category (prevents deletion if transactions exist)

## 🔌 API Endpoints

### Authentication
```
POST /api/auth/register     - Register new user
POST /api/auth/login        - Login and receive JWT token
```

### Transactions
```
GET    /api/transactions              - Get all transactions (with filters)
GET    /api/transactions/{id}         - Get single transaction
POST   /api/transactions              - Create transaction
PUT    /api/transactions/{id}         - Update transaction
DELETE /api/transactions/{id}         - Delete transaction
```

### Categories
```
GET    /api/categories                - Get all categories
POST   /api/categories                - Create custom category
DELETE /api/categories/{id}           - Delete category
```

### Budgets
```
GET    /api/budgets                   - Get all budgets
GET    /api/budgets/{id}              - Get single budget
POST   /api/budgets                   - Create budget
PUT    /api/budgets/{id}              - Update budget
DELETE /api/budgets/{id}              - Delete budget
```

### Dashboard Analytics
```
GET /api/dashboard/summary              - Monthly income/expense summary
GET /api/dashboard/category-breakdown   - Spending by category
GET /api/dashboard/monthly-trends       - 6-month trend data
GET /api/dashboard/recent-transactions  - Last 10 transactions
```

All endpoints (except auth) require JWT token in Authorization header:
```
Authorization: Bearer {token}
```

## 🎯 Key Features Implemented

### Backend
- **Security**: BCrypt password hashing, JWT authentication, user data isolation
- **Validation**: DTOs with data annotations, model validation
- **Database**: Normalized schema, migrations, foreign key constraints
- **Business Logic**: Budget calculations, category-wise analytics, date filtering
- **CORS**: Configured for React frontend

### Frontend
- **Authentication Flow**: Login/register with token storage
- **Protected Routes**: Authentication-based navigation
- **State Management**: React Context API for global auth state
- **Responsive Design**: Mobile-friendly Tailwind CSS
- **Data Visualization**: Interactive charts with Recharts
- **Form Handling**: Modals for CRUD operations with validation
- **Error Handling**: User-friendly error messages

## 🚧 Future Enhancements

- [ ] Export transactions to CSV/Excel
- [ ] Recurring transactions support
- [ ] Multi-currency support
- [ ] Dark mode toggle
- [ ] Email notifications for budget alerts
- [ ] Advanced filtering and search
- [ ] Financial reports generation
- [ ] Mobile app (React Native)
- [ ] Cloud deployment (Azure/AWS)

## 📝 License

This project is open source and available under the MIT License.

## 👤 Author

**Samarth Deshpande**
- GitHub: [@SamarthhD](https://github.com/SamarthhD)
- LinkedIn: [samarth-deshpande](https://www.linkedin.com/in/samarth-deshpande-0709aa249/)
- Email: samarthdeshpande467@gmail.com

## 🙏 Acknowledgments

- Built as a learning project to demonstrate full-stack development skills
- Inspired by personal finance management tools like Mint and YNAB
- Uses modern web development best practices and design patterns