# Nidaamka Maamulka Iibka (Sales Management System)
ASP.NET Core MVC + Entity Framework Core (SQLite)

## Waxa ku jira
- **Alaabta (Products):** Ku dar, bedel, tirtir, raadi alaabaha iyo qiimaha/stock-ga.
- **Macaamiisha (Customers):** Maamul macaamiisha iyo xogtooda.
- **Iibka (Sales):** Diiwaan geli iib leh dhowr alaabood, eeg faahfaahinta, tirtir.
- **Dashboard:** Tirakoob guud (alaab, macaamiil, iib, dakhli).
- Xog tusaale ah (seed data) ayaa si otomaatig ah loogu daraa marka aad markii ugu horeysa orgaaniso barnaamijka.

## Sida loo orgaaniyo (How to run)

1. Hubso inaad haysato **.NET 8 SDK** (https://dotnet.microsoft.com/download)
2. Furo terminal/cmd gudaha foolder-ka `SalesApp`
3. Fuli amarradan:

```bash
dotnet restore
dotnet run
```

4. Browser-ka ku fur ciwaanka muujiyay terminal-ka (tusaale: `http://localhost:5000` ama `https://localhost:5001`)

Database-ka (`salesapp.db`) ayaa si otomaatig ah loo abuuraa marka aad markii hore orgaaniso.

## Tignoolajiyada la isticmaalay
- ASP.NET Core 8 MVC
- Entity Framework Core + SQLite
- Razor Views (server-rendered, JavaScript yar oo simple ah)
- CSS gaar ah (ma jiraan framework-yo dibadda ah)

## Qaab-dhismeedka Foolderka
```
SalesApp/
 ├─ Controllers/      (Home, Products, Customers, Sales)
 ├─ Models/           (Product, Customer, Sale, SaleItem)
 ├─ Data/             (AppDbContext)
 ├─ Views/            (Razor views - hal foolder oo Controller kasta)
 ├─ wwwroot/css/       (site.css - styling)
 └─ Program.cs         (entry point + seed data)
```

## Talooyin si aad u balaariso
- Ku dar authentication/login (ASP.NET Identity)
- Ku dar invoice/PDF generation
- Beddel SQLite -> SQL Server haddii loo baahdo production
