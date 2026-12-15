OOP2 Lab 09 - Login, Registration, Roles and Security   (ID 25-63765-3)
=====================================================================

FOLDER
  Database\ShopEaseDB.sql   SQL script (7 tables + sample data). Re-runnable.
  ShopEase\                 Main project, ONE flat folder, ONE namespace (no Models/Data/Utils/Forms packages)
    User.cs (abstract User + SuperAdmin/ShopOwner/Customer), Cart.cs, Session.cs
    DbHelper.cs, UserRepository.cs, PasswordHasher.cs, Validator.cs
    LoginForm, RegisterForm, SuperAdminForm, ShopOwnerForm, CustomerForm (+ .Designer.cs)
  InjectionDemo\            Section 9.8: unsafe vs safe login
  ShopEase_Lab09.sln        Open this in Visual Studio 2022

HOW TO RUN
 1. Needs Visual Studio 2022 with ".NET desktop development" + "Data storage and processing".
 2. Create the database (do this once):
      View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > right-click > New Query
      Paste Database\ShopEaseDB.sql > Execute (green arrow).
    Check the result grid: PasswordHash shows 64-character hashes, no real password.
 3. Open ShopEase_Lab09.sln, right-click project ShopEase > Set as Startup Project, press F5.
    (Set InjectionDemo as startup project to run the injection demo.)
 4. If the database name or server is different, change the one line in App.config
    (both projects).

LOGINS (password for all: 1234)
  admin   SuperAdmin        karim / nasrin   ShopOwner (Active)
  rafi / sadia   Customer   tanvir  ShopOwner (Pending - cannot log in until approved)

DEMO ORDER FOR THE LAB INSTRUCTOR (10 marks)
 1. (2) Run SQL, show View Data of Users: hashes only; show UNIQUE/CHECK in the script.
 2. (2) Login screen > "New here? Create an account": show red ErrorProvider icons, try a
        taken username (karim) and email, register a Customer (Active) and a ShopOwner (Pending).
 3. (2) Login with a wrong password 3 times: button is disabled. Try tanvir: waiting for approval.
 4. (2) Login as admin / karim / rafi: three different dashboards. Logout returns to a cleared login.
 5. (2) As admin: search box, Role + Status filters, select tanvir > Approve (Yes) > he can now log in;
        try to suspend admin: refused. Then run InjectionDemo with   admin' --   :
        UNSAFE = logs in as Platform Owner, SAFE = refused.

VIVA ANSWERS
 1. Hash: a one-way fingerprint. At login we hash what was typed and compare with the stored hash,
    so a stolen table does not reveal passwords.
 2. admin' -- : the ' closes the string, -- comments out the rest, so the password test disappears:
    WHERE Username = 'admin' --' AND PasswordHash = '...'
 3. LEFT JOIN: customers and the admin have no row in Shops; a plain JOIN would drop them and
    they could never log in.
 4. CreateDashboard() returns SuperAdminForm / ShopOwnerForm / CustomerForm. The same call on a
    User variable runs the child class's override = polymorphism (no if-else on the role).
