# 02 - Algorithms Design
NOS: Perform coding for simple business problems (TECHDUCO1) - Performance Criterion 2

Each algorithm is written as plain steps (pseudocode) before it was coded.

## A. Hash a new password  (PasswordService.HashPassword)
```
INPUT  password (text)
1. IF password is empty or only spaces  -> STOP with an error
2. salt  = 16 random bytes
3. hash  = PBKDF2( password, salt, 210000 rounds, SHA-256, 32 bytes )
4. RETURN hash and salt, both converted to Base64 text
```
Why a salt: two users with the same password get different hashes.

## B. Check a password  (PasswordService.Verify)
```
INPUT  password, storedHash, storedSalt
1. IF any input is empty                          -> RETURN false
2. TRY convert storedHash and storedSalt from Base64
      IF conversion fails                         -> RETURN false
3. actual = PBKDF2( password, salt, same settings )
4. RETURN (actual equals storedHash)  using a fixed-time comparison
```

## C. Sign in  (AccountController.Login + AuthService)
```
INPUT  username, password
1. IF the form is invalid (empty fields)          -> show the form again with messages
2. user = find the user whose Username equals the trimmed username (include Role)
3. IF user not found OR user is disabled          -> FAIL
4. IF password does not match the stored hash     -> FAIL
5. On FAIL: log a warning, show "Invalid username or password."
6. On success: build claims (UserID, Username, RoleName, RoleId)
               create the sign-in cookie
               IF a safe local returnUrl exists -> go there
               ELSE                             -> go to the dashboard
```

## D. Build the sidebar  (SidebarService.GetForRoleAsync)
```
INPUT  roleId
1. Take all Sidebar rows that have a Role_Sidebar row for roleId
2. Sort them by DisplayOrder
3. RETURN the list (Title, Controller, Action)
The layout draws one link per item and highlights the link of the current controller.
```

## E. Protect a page  (BaseController.OnActionExecutionAsync)
```
BEFORE every action of a page controller:
1. IF the controller switches the check off (Home)    -> continue
2. controllerName = name from the route
3. IF no Sidebar row exists for (controllerName AND the user's role) -> redirect to Access denied
4. ELSE run the action
```

## F. Create a user  (UserService.CreateAsync)
```
INPUT  user data, password
1. IF password is empty                    -> BusinessRuleException
2. IF password shorter than 8 characters   -> BusinessRuleException
3. Trim username and email
4. IF username already used                -> BusinessRuleException
5. IF email already used                   -> BusinessRuleException
6. IF the role does not exist              -> BusinessRuleException
7. (hash, salt) = HashPassword(password)
8. Save the user; IF the database refuses  -> log the real error, throw a friendly BusinessRuleException
```

## G. Dashboard numbers  (DashboardService.GetSummaryAsync)
```
productCount  = number of products
employeeCount = number of employees
userCount     = number of users
lowStockCount = number of products with Quantity < 10
inventoryValue = SUM( Price * Quantity ) over all products
```

## Input rules used by the algorithms
| Field | Rule |
|-------|------|
| Username | required, 3 to 50 characters |
| Password | at least 8 characters (blank allowed only when editing = keep old) |
| Email | required, valid format |
| Product name | required, max 100, unique |
| Price | 0 to 1,000,000 |
| Quantity | 0 to 100,000 |
