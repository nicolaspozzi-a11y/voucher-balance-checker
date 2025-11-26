# Voucher Balance Checker

A professional demo application for checking employee voucher balances. Built with React frontend and .NET 8 Web API backend.

## Features

- Employee voucher balance lookup by ID
- Display of Meal Vouchers and Gift Vouchers balances
- Last 5 transactions history
- Clean, modern UI with Tailwind CSS
- Mobile-responsive design

## Tech Stack

**Frontend:**
- React 18 with Vite
- Tailwind CSS
- Modern responsive design

**Backend:**
- .NET 8 Web API
- Minimal API architecture
- In-memory data (no database required)
- CORS enabled for local development

## Sample Employee IDs

The application includes hardcoded data for demo purposes. Try these employee IDs:

- **E001** - John Smith
- **E002** - Sarah Johnson
- **E003** - Michael Chen
- **E004** - Emma Williams

## Prerequisites

Make sure you have the following installed:

- **Node.js** (v18 or higher)
- **.NET 8 SDK**

## Installation & Setup

### 1. Clone or Download the Project

Navigate to the `VoucherBalanceChecker` directory.

### 2. Backend Setup (.NET API)

Open a terminal and run:

```bash
cd backend/VoucherApi
dotnet restore
dotnet run
```

The API will start at `http://localhost:5000` (or `https://localhost:5001`).

You should see output similar to:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

**API Endpoints:**
- `GET /api/employee/{id}/balance` - Get employee balance information
- `GET /api/employee/{id}/transactions` - Get last 5 transactions

### 3. Frontend Setup (React)

Open a **new terminal** and run:

```bash
cd frontend
npm install
npm run dev
```

The React app will start at `http://localhost:5173`.

You should see:
```
  VITE v5.x.x  ready in xxx ms

  ➜  Local:   http://localhost:5173/
```

### 4. Access the Application

Open your browser and navigate to:
```
http://localhost:5173
```

## How to Use

1. Enter an Employee ID (e.g., `E001`, `E002`, `E003`, or `E004`)
2. Click "Check Balance" or press Enter
3. View the employee's:
   - Name and ID
   - Meal Vouchers balance
   - Gift Vouchers balance
   - Last 5 transactions

## Project Structure

```
VoucherBalanceChecker/
├── backend/
│   └── VoucherApi/
│       ├── Controllers/
│       │   └── EmployeeController.cs
│       ├── Models/
│       │   ├── EmployeeBalance.cs
│       │   └── Transaction.cs
│       ├── Services/
│       │   └── EmployeeDataService.cs
│       └── Program.cs
├── frontend/
│   └── src/
│       ├── App.jsx
│       ├── App.css
│       └── index.css
└── README.md
```

## API Configuration

The frontend is configured to connect to the backend at `http://localhost:5000`. If you need to change the API port:

1. Update `Program.cs` in the backend to use a different port
2. Update `API_BASE_URL` in `frontend/src/App.jsx`

## CORS Configuration

The backend is configured to accept requests from:
- `http://localhost:5173` (Vite dev server)
- `http://localhost:3000` (Alternative React port)

To add more origins, edit the CORS policy in `backend/VoucherApi/Program.cs`.

## Troubleshooting

**API not starting:**
- Ensure .NET 8 SDK is installed: `dotnet --version`
- Check if port 5000 is available
- Try running on a different port: `dotnet run --urls "http://localhost:5001"`

**Frontend not connecting to API:**
- Verify the backend is running at `http://localhost:5000`
- Check browser console for CORS errors
- Ensure the API URL in `App.jsx` matches your backend port

**Tailwind styles not working:**
- Run `npm install` in the frontend directory
- Restart the Vite dev server

## Development Notes

- All data is hardcoded in `EmployeeDataService.cs`
- No database or persistent storage
- Perfect for demos and presentations
- HTTPS redirection is enabled in the API (dev environment uses HTTP)

## Demo-Ready Features

- Professional, modern UI
- Smooth animations and transitions
- Error handling and loading states
- Mobile-responsive design
- Clean, readable code structure
- Sample data for immediate testing

## Future Enhancements (Not Implemented)

- Database integration
- Authentication/Authorization
- Transaction filtering and search
- Export transaction history
- Admin panel for managing vouchers
- Real-time balance updates

---

**Built for demonstration purposes** | Clean, simple, and ready to present!
