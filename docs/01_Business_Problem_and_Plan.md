# 01 - Business Problem and Plan
NOS: Perform coding for simple business problems (TECHDUCO1) - Performance Criterion 1

## 1. The business problem
GCE Soft's internal training application stores products, employees and users. Today anyone who reaches
the site can see every page. The company needs:

* staff to **sign in** with a username and password,
* passwords to be **stored safely** (never as plain text),
* each person to see and open **only the pages their role allows**,
* authorised people to **add, change and delete** products, employees and users,
* a **dashboard** that shows the current state of the data.

## 2. Users and roles
| Role | Dashboard | Products | Employees | Users |
|---------|:---:|:---:|:---:|:---:|
| Admin   | yes | yes | yes | yes |
| Manager | yes | yes | yes | no  |
| Staff   | yes | yes | no  | no  |

The permissions are stored in the database (table `Role_Sidebar`), so they can change without changing code.

## 3. Requirements
| ID | Requirement |
|----|-------------|
| FR1 | A user can sign in with username and password and sign out. |
| FR2 | A wrong username or a wrong password gives the same message ("Invalid username or password"). |
| FR3 | A disabled user cannot sign in. |
| FR4 | Passwords are stored as a salted PBKDF2 hash; the plain password is never saved. |
| FR5 | The sidebar shows only the links the signed-in role is allowed to use. |
| FR6 | Opening a page by typing its address is blocked when the role is not allowed (Access denied page). |
| FR7 | Products, Employees and Users each have list, add, edit and delete pages. |
| FR8 | Inputs are validated (required fields, valid email, price/quantity not negative, password at least 8 characters). |
| FR9 | Business rules are enforced: unique product name, unique username and email, a user cannot delete their own account. |
| FR10 | Errors are caught, logged, and shown to the user as a clear message, not a crash. |
| FR11 | The dashboard shows counts, low-stock count and total inventory value. |

## 4. Out of scope (this version)
Password reset by email, two-factor sign-in, file uploads, reports export.

## 5. Data (database TrainingDB_Month4)
Role, Sidebar, Role_Sidebar (many-to-many, composite key), User, Gender, Employee, ProductCategory, Product.

## 6. Plan (stages)
1. Password hashing + its tests.
2. Sign in / sign out with cookie authentication.
3. Role-based sidebar and page protection from `Role_Sidebar`.
4. Service layer and structured exception handling.
5. CRUD pages for Product, Employee, User, and the dashboard.
6. Testing, bug fixing, release notes and user guide.

## 7. Done when
All requirements FR1-FR11 work, all automated tests pass, and the manual checklist in
`04_Testing_and_Bug_Log.md` passes for all three roles.
