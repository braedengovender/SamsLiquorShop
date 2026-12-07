# Sam's Liquor Shop - Online Storefront

An ASP.NET Web Forms e-commerce and management system for Sam's Liquor Shop. It extends the shop's [Windows Forms POS system](https://github.com/braedengovender/TheByteClubPOS) into a role-based web platform for customers, cashiers and managers, using the same SQL Server database.

This project was developed as part of the ISTN3SI: Applied Systems Implementation 2 module at the University of KwaZulu-Natal by **The Byte Club** using .NET Web Forms, SQL Server, C#, HTML, CSS, JavaScript and Azure

**Live site:** [ist-wst-group-15.azurewebsites.net](https://ist-wst-group-15.azurewebsites.net/)

![C#](https://img.shields.io/badge/C%23-512BD4?logo=csharp&logoColor=white)
![ASP.NET](https://img.shields.io/badge/ASP.NET%20Web%20Forms-5C2D91?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?logo=javascript&logoColor=black)

<p align="center">
  <img src="Screenshots/3.png" alt="Sam's Liquor Shop home page" width="100%">
</p>

## Features

### Customers
- Age verification gate before entering the site
- Browse the shop with search suggestions, category and price filters and sorting
- Product detail pop-ups with rating, category, description, origin, flavour and alcohol percentage
- Wishlist, shopping cart and checkout
- Order confirmation, printable PDF invoice and emailed receipts
- Order history with live order status
- Loyalty rewards and points, plus specials and promotions
- "Find My Drink" quiz that matches customers to a drink
- Sam's Assistant chatbot that answers questions about products, prices, stock and specials from the database
- Customer reviews, blog, newsletter signup and expert guides
- Dark mode and an English/isiZulu language toggle
- Responsive layout for mobile and tablet, installable as a progressive web app

### Managers and Cashiers
- Role-based dashboards with sales and performance statistics
- Manage sales, with detailed sale views and PDF and Excel exports
- Manage online orders, with order progress tracking and new order email alerts
- Manage products, categories, suppliers and discounts
- Manage employees, with staff performance reports
- Manage customers, with PDF and Excel exports

### Security and Accounts
- Database-backed login with username or email
- Email OTP verification and password reset via email OTP
- Google reCAPTCHA on login, register and forgot password
- Login and logout notification emails
- Registration with ID image verification
- Suggested passwords

## Screenshots

> Click any image to view it full size.

<summary><b>Entry Experience</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/0.png" alt="Age verification" width="100%"><br><sub>Age verification gate with date picker</sub></td>
    <td><img src="Screenshots/1.png" alt="Loading screen" width="100%"><br><sub>Loading screen between slower pages</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/2.png" alt="Newsletter pop-up" width="100%"><br><sub>Newsletter signup pop-up</sub></td>
    <td></td>
  </tr>
</table>

<summary><b>Home Page</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/3.png" alt="Home page hero" width="100%"><br><sub>Home page hero</sub></td>
    <td><img src="Screenshots/4.png" alt="Get to know us" width="100%"><br><sub>Get to Know Us section</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/5.png" alt="Featured products" width="100%"><br><sub>Featured products (rotating)</sub></td>
    <td><img src="Screenshots/6.png" alt="Shop by category" width="100%"><br><sub>Shop by category (rotating)</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/7.png" alt="Expert guides" width="100%"><br><sub>Expert guides and external resources</sub></td>
    <td><img src="Screenshots/8.png" alt="Blog section" width="100%"><br><sub>Blog section</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/11.png" alt="Reviews and statistics" width="100%"><br><sub>Customer reviews and site statistics</sub></td>
    <td><img src="Screenshots/12.png" alt="Footer" width="100%"><br><sub>Footer with contact details, map, trading hours and quick links</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/13.png" alt="Footer newsletter and language toggle" width="100%"><br><sub>Newsletter signup, responsible drinking banner and English/isiZulu toggle</sub></td>
    <td></td>
  </tr>
</table>

<summary><b>Interactive Features</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/9.png" alt="Find My Drink quiz" width="100%"><br><sub>Find My Drink quiz</sub></td>
    <td><img src="Screenshots/10.png" alt="Quiz result" width="100%"><br><sub>Quiz result (red wine match)</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/14.png" alt="Chatbot" width="50%"><br><sub>Sam's Assistant chatbot</sub></td>
    <td></td>
  </tr>
</table>

<summary><b>Shop</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/15.png" alt="Shop page" width="100%"><br><sub>Shop page with filters and products</sub></td>
    <td><img src="Screenshots/16.png" alt="Specials page" width="100%"><br><sub>Specials page</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/17.png" alt="Product details" width="100%"><br><sub>Product details: rating, category, description, origin, flavour and alcohol %</sub></td>
    <td></td>
  </tr>
</table>

<summary><b>Information Pages</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/18.png" alt="Shipping and delivery" width="100%"><br><sub>Shipping and delivery</sub></td>
    <td><img src="Screenshots/19.png" alt="Rewards" width="100%"><br><sub>Rewards</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/20.png" alt="About us" width="100%"><br><sub>About us</sub></td>
    <td><img src="Screenshots/21.png" alt="Blog entry" width="100%"><br><sub>Blog entry: 5 Wines to Try This Summer</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/22.png" alt="Sustainability" width="100%"><br><sub>Sustainability</sub></td>
    <td><img src="Screenshots/23.png" alt="Responsible drinking support" width="100%"><br><sub>Responsible drinking support</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/24.png" alt="FAQ" width="100%"><br><sub>FAQ</sub></td>
    <td><img src="Screenshots/25.png" alt="Legal and policies" width="100%"><br><sub>Privacy, cookies, terms and website policies</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/26.png" alt="Contact" width="100%"><br><sub>Contact page with email message form</sub></td>
    <td></td>
  </tr>
</table>

<summary><b>Accounts and Security</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/27.png" alt="Login" width="100%"><br><sub>Login</sub></td>
    <td><img src="Screenshots/28.png" alt="Reset password" width="100%"><br><sub>Reset password</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/29.png" alt="Email OTP" width="50%"><br><sub>Email OTP verification</sub></td>
    <td><img src="Screenshots/30.png" alt="Login notification email" width="50%"><br><sub>Login notification email</sub></td>
  </tr>
</table>

<summary><b>Checkout and Orders</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/31.png" alt="Checkout" width="100%"><br><sub>Checkout</sub></td>
    <td><img src="Screenshots/32.png" alt="Checkout continued" width="100%"><br><sub>Checkout (continued)</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/33.png" alt="Order confirmation" width="100%"><br><sub>Order confirmation</sub></td>
    <td><img src="Screenshots/34.png" alt="Invoice" width="100%"><br><sub>Printable PDF invoice</sub></td>
  </tr>
</table>

<summary><b>Customer Dashboard</b></summary>

<table>
  <tr>
    <td><img src="Screenshots/35.png" alt="Dark mode and isiZulu" width="100%"><br><sub>Dark mode with isiZulu language enabled</sub></td>
    <td><img src="Screenshots/36.png" alt="Customer overview" width="100%"><br><sub>Overview: total spent, orders, offers, average order value and loyalty points</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/37.png" alt="Customer orders" width="100%"><br><sub>Orders page with latest order status</sub></td>
    <td><img src="Screenshots/38.png" alt="Emailed receipt" width="50%"><br><sub>Emailed receipt</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/39.png" alt="Account details" width="100%"><br><sub>Account details</sub></td>
    <td><img src="Screenshots/40.png" alt="Account details continued" width="100%"><br><sub>Account details (continued)</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/41.png" alt="Account details continued" width="70%"><br><sub>Account details (continued)</sub></td>
    <td><img src="Screenshots/42.png" alt="Logout email" width="50%"><br><sub>Logout notification email</sub></td>
  </tr>
</table>

<summary><b>Manager Dashboard</b></summary>

**Overview**

<table>
  <tr>
    <td><img src="Screenshots/43.png" alt="Manager overview" width="100%"><br><sub>Manager overview dashboard</sub></td>
    <td><img src="Screenshots/44.png" alt="Manager overview continued" width="100%"><br><sub>Overview (continued)</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/45.png" alt="Manager overview continued" width="100%"><br><sub>Overview (continued)</sub></td>
    <td></td>
  </tr>
</table>

**Sales**

<table>
  <tr>
    <td><img src="Screenshots/46.png" alt="Manage sales" width="100%"><br><sub>Manage sales</sub></td>
    <td><img src="Screenshots/47.png" alt="Sales PDF export" width="100%"><br><sub>Sales PDF export</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/48.png" alt="Sales Excel export" width="100%"><br><sub>Sales Excel export</sub></td>
    <td><img src="Screenshots/49.png" alt="Sale details" width="100%"><br><sub>Detailed view of a specific sale</sub></td>
  </tr>
</table>

**Online Orders**

<table>
  <tr>
    <td><img src="Screenshots/50.png" alt="Manage online orders" width="100%"><br><sub>Manage online orders</sub></td>
    <td><img src="Screenshots/51.png" alt="Online order details" width="100%"><br><sub>Order details with progress status</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/52.png" alt="New order email" width="50%"><br><sub>New online order email alert (manager only)</sub></td>
    <td></td>
  </tr>
</table>

**Products, Categories and Suppliers**

<table>
  <tr>
    <td><img src="Screenshots/53.png" alt="Manage products" width="100%"><br><sub>Manage products</sub></td>
    <td><img src="Screenshots/54.png" alt="Manage categories" width="100%"><br><sub>Manage categories</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/55.png" alt="Products in category" width="100%"><br><sub>Products in a selected category (wine)</sub></td>
    <td><img src="Screenshots/56.png" alt="Manage suppliers" width="100%"><br><sub>Manage suppliers</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/57.png" alt="Supplier products" width="100%"><br><sub>Products from a specific supplier (Bacardi Martini SA)</sub></td>
    <td></td>
  </tr>
</table>

**Employees and Customers**

<table>
  <tr>
    <td><img src="Screenshots/58.png" alt="Manage employees" width="100%"><br><sub>Manage employees</sub></td>
    <td><img src="Screenshots/59.png" alt="Staff performance report" width="100%"><br><sub>Employee staff performance report</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/60.png" alt="Manage customers" width="100%"><br><sub>Manage customers</sub></td>
    <td><img src="Screenshots/61.png" alt="Customers PDF export" width="100%"><br><sub>Customers PDF export</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/62.png" alt="Customers Excel export" width="100%"><br><sub>Customers Excel export</sub></td>
    <td></td>
  </tr>
</table>

**Discounts and Account**

<table>
  <tr>
    <td><img src="Screenshots/63.png" alt="Manage discounts" width="100%"><br><sub>Manage discounts</sub></td>
    <td><img src="Screenshots/64.png" alt="Discount products" width="100%"><br><sub>Products under a discount (Wine Wednesday, 10% off)</sub></td>
  </tr>
  <tr>
    <td><img src="Screenshots/65.png" alt="My account" width="100%"><br><sub>My account: managing personal details</sub></td>
    <td><img src="Screenshots/66.png" alt="My account continued" width="100%"><br><sub>My account (continued)</sub></td>
  </tr>
</table>

## Built With

- C# and ASP.NET Web Forms (.NET Framework)
- Microsoft SQL Server
- JavaScript, HTML and CSS
- Chart.js
- Visual Studio 2022/ 2026
- Azure App Service (hosting)
- Git and GitHub

## Related Project

- [TheByteClubPOS](https://github.com/braedengovender/TheByteClubPOS): the Windows Forms POS and inventory system that uses the same database

## Project Status

This project was completed as part of a third-year software development group assignment for ISTN3SI: Applied Systems Implementation 2 at the University of KwaZulu-Natal and is no longer under active development. It is being shared to showcase the work completed during the project.

## Authors (The Byte Club):

- Braeden Govender
- Divani Pillay
- Keenan Nainaar
- Kiyan Krishna
- Rashiven Govender
