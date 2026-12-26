# FoodOrdering

A food ordering app (a basic Zomato) built with microservices in .NET and a React frontend. Customers browse restaurants, order food and track the order live. Admins manage restaurants, menus and orders from an admin panel. I built it to practice JWT auth across services, messaging and an API gateway.

## Flow

```
React (5173)  -- /api and /uploads via Vite proxy -->
   |
API Gateway - Ocelot (5000)
   |                     |                          |
Identity (5004)   Restaurant service (5001)  <--HTTP--  Order service (5002)
   |                     |                          |
Identity DB        Restaurants DB              Orders DB
   |                                                |
   +------------------- RabbitMQ -------------------+
                    /        |          \
          OrderPlaced  PaymentSucceeded         OrderStatusChanged, UserRegistered,
               |             |                  PasswordResetRequested ...
       Payment service  Order service           Notification service
        (Payments DB)  (updates status)          (sends emails)
```

1. User registers / logs in. Identity service returns a JWT. Every service checks the same token, so there is no call back to Identity.
2. User places an order. Order service gets the real prices from Restaurant service over HTTP (retry, circuit breaker and timeout with Polly), saves the order as `Pending` and publishes `OrderPlaced`.
3. Payment service picks up `OrderPlaced`, creates a pending payment. The customer pays in the Razorpay popup (test mode), Payment service (5003) checks the signature and publishes `PaymentSucceeded`. If the popup is closed, the order is cancelled. Cancelling a paid order refunds it.
4. Admin moves the order forward: Preparing → Out for delivery → Delivered. Each step publishes `OrderStatusChanged`.
5. Notification service sends the emails: welcome, order placed, payment, out for delivery, delivered, cancelled, password reset.
6. The order page refreshes by itself and shows a timeline.

Each service has its own database. Consumers ignore duplicate messages.

Delivery is free above ₹499, otherwise ₹40.

## Features

- JWT login with User and Admin roles, register, forgot / reset password (rate limited)
- Restaurant list with search, cuisine filter, veg filter, sorting
- Menu by category, veg / non-veg marks, bestsellers, cart saved per user in the browser
- Razorpay checkout (test mode) with signature check and refunds
- Order tracking with a status timeline, my orders, cancel while not yet preparing
- Admin dashboard: revenue, last 7 days, top dishes, revenue by restaurant, orders by status
- Admin orders board (auto refresh), restaurant add / edit / open-close, menu add / edit / delete, image upload
- Emails through SMTP. Without SMTP settings they are saved as .eml files in `NotificationService/emails`
- Intro screen, lazy loaded admin pages, error boundary, toasts, confirm dialogs

## Tech

- .NET 8, ASP.NET Core Web API, Worker services
- EF Core + SQL Server, JWT bearer auth
- Ocelot, MassTransit + RabbitMQ, MediatR (CQRS), Polly
- React + Vite, React Router, Context API (auth, cart, toasts), hooks (useMemo, useCallback, useReducer, useDeferredValue), Axios

## Running locally

Needs .NET 8 SDK, SQL Server / LocalDB, Node 20+ and RabbitMQ (Docker `docker compose up -d`, or a free CloudAMQP instance in user secrets: `RabbitMq:Host`, `RabbitMq:VirtualHost`, `RabbitMq:Username`, `RabbitMq:Password`).

1. Create migrations (Package Manager Console, pick the project in "Default project")
   ```
   Add-Migration InitialCreate -Project FoodOrdering.IdentityService -StartupProject FoodOrdering.IdentityService
   Add-Migration InitialCreate -Project FoodOrdering.RestaurantService -StartupProject FoodOrdering.RestaurantService
   Add-Migration InitialCreate -Project FoodOrdering.OrderService -StartupProject FoodOrdering.OrderService
   Add-Migration InitialCreate -Project FoodOrdering.PaymentService -StartupProject FoodOrdering.PaymentService
   ```
   In Development every service applies its migrations on startup, so `Update-Database` is optional.

2. Run all services (Visual Studio: multiple startup projects)
   - FoodOrdering.IdentityService
   - FoodOrdering.RestaurantService
   - FoodOrdering.OrderService
   - FoodOrdering.PaymentService
   - FoodOrdering.NotificationService
   - FoodOrdering.Gateway

   The gateway also starts the React app (SpaProxy) and opens http://localhost:5173.

3. Admin login (created on first run in Development): `admin@foodordering.dev` / `Admin@123`

### Razorpay

Add your **test** keys to the same user secrets. http://localhost:5003 tells you if they are missing.

```json
"Razorpay": {
  "KeyId": "rzp_test_...",
  "KeySecret": "..."
}
```

### Email (optional)

Add to the user secrets of NotificationService (Order, Payment, Identity and Notification share one secrets.json) (for example Brevo free SMTP):

```json
"Email": {
  "Host": "smtp-relay.brevo.com",
  "Port": 587,
  "UserName": "your-login",
  "Password": "your-smtp-key",
  "From": "you@example.com"
}
```

## Structure

```
src/
  FoodOrdering.Gateway               Ocelot API gateway
  FoodOrdering.IdentityService       users, login, JWT
  FoodOrdering.RestaurantService     restaurants, menu, images
  FoodOrdering.OrderService          orders, admin dashboard (MediatR, Polly, consumers)
  FoodOrdering.PaymentService        payments API (Razorpay) + consumers
  FoodOrdering.NotificationService   worker, emails
  FoodOrdering.Contracts             shared message contracts
  FoodOrdering.Shared                JWT setup, roles, error handling
  foodordering.client                React app (Vite), started by the gateway in dev
```

## To do

- Outbox pattern so messages are not lost if RabbitMQ is down
- Docker setup for all services
- Unit tests
