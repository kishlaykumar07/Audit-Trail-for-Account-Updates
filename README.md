# Audit Trail for Account Updates - .NET Application

## Directory Structure

```
AuditTrailApp/
├── AuditTrailApp.API/              # Web API project
│   ├── Controllers/
│   │   └── AccountController.cs
│   └── Program.cs
│
├── AuditTrailApp.Core/             # Domain layer (DTOs, Entities, Interfaces)
│   ├── DTOs/
│   │   ├── AccountDto.cs
│   │   ├── AuditTrailDto.cs
│   │   └── UpdateBalanceRequestDto.cs
│   ├── Entities/
│   │   ├── Account.cs
│   │   └── AuditTrail.cs
│   └── Interfaces/
│       ├── IAccountService.cs
│       ├── IAuditTrailService.cs
│       ├── IAccountRepository.cs
│       └── IAuditTrailRepository.cs
│
├── AuditTrailApp.Services/         # Business logic layer
│   ├── Implementations/
│   │   ├── AccountService.cs
│   │   └── AuditTrailService.cs
│
└── AuditTrailApp.Infrastructure/   # Data access layer
    ├── Data/
    │   └── ApplicationDbContext.cs
    └── Repositories/
        ├── AccountRepository.cs
        └── AuditTrailRepository.cs
```

## Features

- Account balance update tracking
- Audit trail recording with old and new balance values
- Complete separation of concerns (API, Services, Infrastructure)
- Repository pattern implementation
- DTO pattern for data transfer

## Audit Trail Fields

- AccountId
- OldBalance
- NewBalance
- ModifiedBy
- ModifiedDate
