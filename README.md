# Repair Shop Management System

A comprehensive, production-ready web application designed to streamline the operations of a computer repair shop. Built with **ASP.NET Core 10 MVC**, **Entity Framework Core**, and **SQL Server**, this system replaces manual processes with a centralized platform for managing customers, tracking repair jobs, invoicing, and keeping track of inventory.

---

## 🚀 Features

- **Role-Based Access Control (RBAC):** Secure access gating for different roles (Admin, Technician, Receptionist) with tailored permissions and dashboards.
- **Customer & Device Management:** Keep detailed records of customers and their devices, including historical repair data.
- **Repair Job Tracking & Workflow:** Manage appointments and track repair progress from intake to completion.
- **Technician Workload Management:** Assign and monitor tasks for technicians to optimize shop efficiency.
- **Inventory & Supplier Management:** Manage stock levels, suppliers, and parts usage on individual repairs.
- **Invoicing & Export:** Generate professional invoices and analytical reports with file exporting capabilities.
- **Advanced File Attachments:** Attach diagnostic logs, photos, and customer documents directly to a repair job or device track record.
- **Activity Logging & Notifications:** Keep an audit trail of sensitive system actions and trigger notifications upon significant status changes.

---

## 🛠 Technology Stack

- **Backend Framework:** ASP.NET Core 10.0 (MVC Pattern)
- **Database ORM:** Entity Framework Core 10.0 (SQL Server)
- **Authentication & Authorization:** ASP.NET Core Identity
- **Logging:** Serilog (Console & File Sinks)
- **Frontend / Views:** Razor Pages / CSHTML with responsive CSS styling.

---

## ⚙️ Setup & Installation

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express, Developer, or localdb)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) / Visual Studio Code

### Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Sheshan-zero/Repair-Shop-Managment.git
   cd Repair-Shop-Managment
   ```

2. **Configure Database Connection:**
   Update the `DefaultConnection` string inside `appsettings.json` to point to your local SQL Server instance.
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RepairShopDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Apply Database Migrations:**
   Open the Package Manager Console or your CLI and apply the latest Entity Framework Core migrations.
   ```bash
   dotnet ef database update
   ```
   *Note: This process will automatically instantiate the schema and seed default administrative access/roles.*

4. **Run the Application:**
   ```bash
   dotnet run
   ```

5. **Access the Web App:**
   Open your browser and navigate to `https://localhost:xxxx/` to log in and access the system.

---

## 🤝 Contributing

1. Fork the repository
2. Create a new branch (`git checkout -b feature/NewFeature`)
3. Commit your changes (`git commit -m 'Add some feature'`)
4. Push the branch (`git push origin feature/NewFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License.
