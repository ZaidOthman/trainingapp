# 03 - Coding Standards (notation)
NOS: Perform coding for simple business problems (TECHDUCO1) - Performance Criterion 6

These rules were used in every file so the code is easy to read and maintain.

## Naming
| Item | Style | Example |
|------|-------|---------|
| Class, method, property | PascalCase | `PasswordService`, `HashPassword` |
| Local variable, parameter | camelCase | `controllerName`, `roleId` |
| Private field | `_camelCase` | `_db`, `_passwords` |
| Interface | `I` + name | `IAuthService` |
| Constant | PascalCase inside `AppConstants` | `Pbkdf2Iterations` |
| Async method | ends with `Async` | `GetForRoleAsync` |
| Database ID property | table name + ID | `ProductCategoryID` |

## Variables and constants
* No "magic numbers": salt size, iterations, minimum password length, session time and the
  low-stock limit are named constants in `Common/AppConstants.cs`.
* Variables have meaningful names (`expectedHash`, not `x`).

## Structure (one job per layer)
| Folder | Job |
|--------|-----|
| Entities | Mirror the database tables |
| Models | Shape of the data for the pages, with validation rules |
| Data | `AppDbContext` and the seeder |
| Services | Business rules and database work (each has an interface) |
| Controllers | Receive the request, call a service, choose the view |
| Views | Show the page |

## Comments
* Every class and every public method has a short `///` summary comment explaining its purpose.
* Inline comments explain **why**, not what (for example: "same message so attackers learn nothing").

## Error handling
* Services throw `BusinessRuleException` for broken rules; controllers catch it and show the message.
* Low-level database errors are logged, then replaced with a friendly message.
* Unexpected errors go to the global error page.
