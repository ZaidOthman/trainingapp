# 04 - Testing and Bug Log
NOS: Perform coding for simple business problems (TECHDUCO1) - Performance Criterion 5

## 1. Automated tests
Run from the project folder:
```
dotnet test TrainingApp.Tests
```
| Test file | What it proves |
|-----------|----------------|
| PasswordServiceTests | Different salt each time; plain password never in the hash; correct password passes; wrong password fails; empty/damaged input is handled |
| AuthServiceTests | Correct login works; wrong password, unknown user, disabled user and blank input are all refused |
| SidebarServiceTests | Admin sees 4 links in order; Staff sees 2; Staff is not allowed on Users; unknown role gets nothing |
| UserServiceTests | A created user can sign in; only a hash is stored; duplicate username and short password are refused; blank password on edit keeps the old one; a user cannot delete themself |
| ProductServiceTests | Valid product saved (name trimmed); duplicate name, unknown category and negative price are refused |
| DashboardServiceTests | Counts, low-stock count and empty database are correct |

Result of the last run (fill in): ____ passed, ____ failed.

### Added in version 1.1.0 (month 5)
| Test file | What it proves |
|-----------|----------------|
| RequestMetricsTests | availability and p95 latency are calculated correctly; 4xx do not count as failures; only the last 1000 samples are kept |
| SecurityHeadersTests | all protective headers are set; CSP blocks framing and inline scripts |
| IntegrationTests | real HTTP: health endpoints, metrics, signed-out redirect, security headers, login with anti-forgery token, wrong password, staff cannot open Users, admin can |
| AccessibilityTests | language, title, main landmark, skip link, labelled menu, labels on every field, alt on images (login, dashboard, products) |
| PerformanceSmokeTests | p95 latency of 100 requests under 500 ms |
| OpenApiContractTests | every endpoint in docs/openapi.json exists and answers with a documented status code |

Result of the last run (fill in): ____ passed, ____ failed.
See `docs/TEST_STRATEGY.md` for the whole strategy.

## 2. Manual test checklist (run the app)
| # | Steps | Expected | Pass? |
|---|-------|----------|-------|
| 1 | Open the site while signed out | Redirected to the sign-in page | |
| 2 | Sign in `admin` / `Admin@123` | Dashboard; sidebar shows Dashboard, Products, Employees, Users | |
| 3 | Sign in with a wrong password | "Invalid username or password." | |
| 4 | Sign in as `staff` / `Staff@123` | Sidebar shows only Dashboard, Products | |
| 5 | As staff, type `/Users` in the address bar | "You do not have access" page | |
| 6 | As manager, type `/Users` | "You do not have access" page | |
| 7 | Add a product with a negative price | Validation message, nothing saved | |
| 8 | Add a product with an existing name | "A product with this name already exists." | |
| 9 | Edit a product and delete it | List updates; green message shown | |
| 10 | As admin add a user with a 3-character password | Validation message | |
| 11 | As admin add a user, sign out, sign in as that user | Works; role menu matches | |
| 12 | As admin try to delete your own user | "You cannot delete the account you are signed in with." | |
| 13 | Sign out | Back at sign-in; address bar pages redirect to sign-in | |

## 3. Bug log
Record **real** defects you meet while building and testing. Keep the table honest: your advisor may ask about it.

| # | Date | What happened | Cause | How it was fixed | Re-tested? |
|---|------|---------------|-------|------------------|------------|
| 1 | | | | | |
| 2 | | | | | |
| 3 | | | | | |

How a row looks when filled (example of the format only):
`| 1 | 02 Nov | dotnet ef said "No project was found" | I ran it from the wrong folder | cd into TrainingApp first | yes |`
