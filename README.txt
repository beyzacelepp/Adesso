# Adesso World League - Kura Çekme Sistemi


## Mimari

Proje Clean Architecture** prensiplerine göre geliştirilmiştir ve CQRS + MediatR + Repository + Unit Of Work pattern'leri kullanılmıştır.


##  Özellikler

- Clean Architecture** - Katmanlar arası net bağımlılık yönetimi
- CQRS Pattern** - Command ve Query ayrımı
- MediatR** - Request/Response pattern ile loose coupling
- Repository & Unit of Work** - Data access abstraction
- FluentValidation** - Input validation
- AutoMapper - Object-to-object mapping
- Entity Framework Core** - ORM
- SQL Server - Database
- In-Memory Cache - Team ve Country verileri için performans optimizasyonu
- Swagger/OpenAPI - API documentation
- Global Exception Handling** - Merkezi hata yönetimi
- Serilog** - Structured logging (Console + File)
- Elastic APM - Application Performance Monitoring
- Unit Tests - MSTest + Moq + FluentAssertions 

## Teknoloji Stack

- .NET 9.0
- C# 12
- ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server
- MediatR 
- FluentValidation 
- AutoMapper 
- Swagger
- Serilog 
- Elastic APM 
- MSTest + Moq + FluentAssertions (Unit Tests)



##  Kurulum

Elastic linki : http://localhost:5601/

Connection String'i güncelleyin

`src/AdessoWorldLeague.API/appsettings.json` dosyasında SQL Server bağlantı bilgilerinizi güncelleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AdessoWorldLeague;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

API projesini run edin. Otomatik olarak db ve tablolar oluşacaktır. Tablolar casede belirtilen datalarla oluşturulacaktır.

