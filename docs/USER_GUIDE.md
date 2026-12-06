# User Guide - GCE Soft Training App
NOS: Perform coding for simple business problems (TECHDUCO1) - Performance Criterion 7

## Signing in
1. Open the site address (for example http://localhost:5080).
2. Type your username and password and press **Sign in**.
3. Tick **Keep me signed in** only on your own computer.
4. If you see "Invalid username or password", check both and try again. Ask an administrator if your account is disabled.

## What you can see
The menu on the left depends on your role.

| Role | Pages |
|------|-------|
| Admin | Dashboard, Products, Employees, Users |
| Manager | Dashboard, Products, Employees |
| Staff | Dashboard, Products |

If you open a page you are not allowed to use, you will see "You do not have access to this page".

## Dashboard
Shows the number of products, employees and users, how many products are low in stock (fewer than 10),
and the total value of the stock.

## Products
* **Add product**: enter name, choose a category, price and quantity, then **Save product**.
* **Edit**: change the details and save.
* **Delete**: check the details and confirm. This cannot be undone.
* Quantities below 10 are shown in orange.

## Employees
Add, edit or delete employees (name, email, gender, hire date). Each email can be used once.

## Users (Admin only)
* **Add user**: username (3 to 50 characters), email, password (at least 8 characters), role.
* **Edit**: leave the password blank to keep the current one.
* Untick **Active** to stop someone from signing in.
* You cannot delete the account you are using.

## Signing out
Press **Sign out** at the bottom of the menu. Always sign out on shared computers.

## Problems
| Message | What to do |
|---------|------------|
| "A product with this name already exists." | Use a different name or edit the existing product |
| "This username is already taken." | Choose another username |
| "The system is unavailable right now." | Wait a minute and try again; tell your administrator if it continues |
| "Something went wrong" page | Note the support code shown and give it to the developer |
