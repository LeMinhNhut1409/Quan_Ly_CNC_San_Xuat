# CNC Production Management - ASP.NET Core 10 MVC

## 1. Prerequisites
- .NET 10 SDK
- SQL Server 2022 (Developer/Express/Standard)
- Visual Studio 2026 or VS Code
- SQL Server Management Studio (optional)

## 2. Configure SQL Server
Edit `appsettings.json` and change `DefaultConnection`.
Windows authentication example:
`Server=localhost;Database=CNCProductionDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

SQL login example:
`Server=localhost;Database=CNCProductionDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;`

## 3. Create and migrate database
Open terminal in this folder:
```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.14
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Open the HTTPS URL printed in terminal.

## 4. Important first setup
Create employees, machines, products, and shifts. The current starter has CRUD screens for employees, machines and products. Add at least one shift row in SQL:
```sql
INSERT INTO Shifts(Name, StartTime, EndTime, IsOvernight, IsActive)
VALUES
(N'Ca sáng', '07:30', '19:30', 0, 1),
(N'Ca đêm', '19:30', '07:30', 1, 1);
```

## 5. Production calculation rules
- `Product.CycleTimeSeconds` = standard seconds per piece for that product/process; `ProductionRun.CycleTimeSecondsOverride` can override it for a specific machine/run.
- Machine default cycle time is a fallback / machine reference.
- Shift target is `ManualShiftTarget` when supplied, otherwise `RequiredQuantity`.
- Hourly target is distributed over productive time slots. The final productive slot receives the remainder so the sum equals the shift target.
- Actual quantity must be entered by the operator; the system does not invent actual output.
- Operators can edit both planned target and actual quantity in each hourly record.
- Notes are editable/deletable in the current details page (notes can be deleted); production master records are soft-deactivated for employees/machines/products to preserve historical references.

## 6. Important limitations before production deployment
This is a starter foundation, not a finished validated factory system:
- Break intervals are supported by the calculation service but the Create screen does not yet expose break configuration.
- After saving an hourly record, the remaining target is automatically redistributed across future non-break, non-manually-adjusted slots. Review this rule with production supervisors before using it for live KPI decisions.
- Language buttons currently switch ASP.NET culture; full Vietnamese/Chinese/English resource dictionaries and translated labels still need to be added.
- Authentication/roles, audit log, concurrency protection, export Excel/PDF, barcode input, and real-time multi-user refresh are not included yet.
- For night shift, set StartAt on the selected production date at 19:30 and EndAt on the following date at 07:30.
- For exact hourly windows and actual output, use machine-specific product/process cycle time and verify it with real shop-floor measurements. Theoretical output = productive seconds / cycle seconds; real output may be lower due to setup, downtime, quality checks, material waiting and operator tasks.

## 7. Suggested next development stages
1. Add authentication and roles (Admin, Supervisor, Operator, Viewer).
2. Add configurable break periods and shift templates.
3. Add hourly auto-rebalance preview/approval, respecting remaining available capacity.
4. Add audit trail for every edit/delete.
5. Add localization resource files (`.resx`) for vi-VN, zh-CN, en-US.
6. Add reporting and shift handover export.
