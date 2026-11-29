# TaskManagementSystem

A practice ASP.NET Core Web API project demonstrating **Firebase Cloud Messaging (FCM) push notifications** triggered via **MediatR notification events (`INotification` / `INotificationHandler`) without using the CQRS pattern**.

## Features & Constraints

- **No CQRS**: Uses standard feature-oriented services (`TaskService`, `UserService`, `NotificationService`) instead of Commands/Queries.
- **MediatR Event Handling**: Uses MediatR (`IPublisher` / `INotificationHandler`) purely for domain event publishing when a task is assigned.
- **Firebase Push Notifications**: Uses the `FirebaseAdmin` SDK (`FirebaseMessaging.DefaultInstance.SendAsync`) solely for sending FCM push notifications.
- **SQLite Notification History**: Stores users, tasks, and notification history in SQLite via Entity Framework Core (`Guid` primary keys).
- **Seeded Sample Data**: `DbInitializer` automatically creates the SQLite database and seeds sample users, tasks, device tokens, and notification history on startup.
- **OpenAPI + Scalar**: Interactive API testing via Scalar UI (`/scalar/v1`).
- **No Auth**: Authentication and authorization are intentionally omitted to keep focus on the notification workflow.

## Main Flow

```mermaid
flowchart TD
    A["POST /api/task (Create & Assign Task)"] --> B["TaskService: Validate & Save TblTask to SQLite"]
    B --> C["NotificationService: Save TblNotification History to SQLite"]
    C --> D["MediatR: Publish TaskAssignedNotificationEvent"]
    D --> E["NotificationEventHandler: Handle Event"]
    E --> F["NotificationSender: FirebaseMessaging.DefaultInstance.SendAsync(...)"]
    F --> G["NotificationService: Mark IsSent = true"]
```

## Project Structure

```text
TaskManagementSystem/
├── TaskManagementSystem.slnx
├── TaskManagementSystem.Api/
│   ├── Controllers/
│   │   └── Features/
│   │       ├── Notification/NotificationController.cs
│   │       ├── Task/TaskController.cs
│   │       └── User/UserController.cs
│   ├── appsettings.json
│   └── Program.cs
├── TaskManagementSystem.Domain/
│   ├── FeatureManager.cs
│   └── Features/
│       ├── Notification/
│       │   ├── INotificationService.cs
│       │   ├── NotificationService.cs
│       │   ├── INotificationSender.cs
│       │   ├── NotificationSender.cs
│       │   ├── NotificationModels.cs
│       │   ├── NotificationEvent.cs
│       │   └── NotificationEventHandler.cs
│       ├── Task/
│       │   ├── ITaskService.cs
│       │   ├── TaskService.cs
│       │   ├── TaskValidationPolicy.cs
│       │   └── TaskModels.cs
│       └── User/
│           ├── IUserService.cs
│           ├── UserService.cs
│           ├── UserValidationPolicy.cs
│           └── UserModels.cs
├── TaskManagementSystem.Database/
│   ├── AppDbContextModels/
│   │   ├── AppDbContext.cs
│   │   ├── TblTask.cs
│   │   ├── TblUser.cs
│   │   └── TblNotification.cs
│   └── DbInitializer.cs
└── TaskManagementSystem.Shared/
    ├── Result.cs
    └── Pagination.cs
```

## Tech Stack

- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core + SQLite** (`Microsoft.EntityFrameworkCore.Sqlite`)
- **MediatR** (Event publishing & handling)
- **FirebaseAdmin** (FCM push notifications)
- **OpenAPI + Scalar** (`Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore`)

## Prerequisites & Setup

1. Install the **.NET 10 SDK**.
2. Download your Firebase Admin SDK service account JSON key from the Firebase Console (**Project Settings → Service accounts → Generate new private key**).
3. Save it as:
   ```text
   TaskManagementSystem.Api/serviceAccountKey.json
   ```
   > **Note:** `serviceAccountKey.json` and `*.db` files are already listed in `.gitignore` so credentials and local databases are not committed.

4. Verify `TaskManagementSystem.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Data Source=TaskManagement.db"
     },
     "Firebase": {
       "ServiceAccountPath": "serviceAccountKey.json"
     }
   }
   ```

## Running the Project

```bash
dotnet run --project TaskManagementSystem.Api
```

Once running in `Development` mode:
- **Scalar API UI**: `https://localhost:<port>/scalar/v1` (or `http://localhost:<port>/scalar/v1`)
- **OpenAPI Spec**: `https://localhost:<port>/openapi/v1.json`

## Seeded Sample Users

`DbInitializer` seeds five users with fixed `Guid` IDs for quick testing:

| Name | ID | Email | Default DeviceToken |
| :--- | :--- | :--- | :--- |
| Ko Lynn | `11111111-1111-1111-1111-111111111111` | `kolynn@example.com` | `sample-fcm-token-ko-lynn` |
| Ko Thein | `22222222-2222-2222-2222-222222222222` | `kothein@example.com` | `sample-fcm-token-ko-thein` |
| Ma Hnin | `33333333-3333-3333-3333-333333333333` | `mahnin@example.com` | `sample-fcm-token-ma-hnin` |
| Ko Phone | `44444444-4444-4444-4444-444444444444` | `kophone@example.com` | `sample-fcm-token-ko-phone` |
| Ma Chan | `55555555-5555-5555-5555-555555555555` | `machan@example.com` | `sample-fcm-token-ma-chan` |

## API Endpoints

### Users (`/api/user`)
- `GET /api/user` — List all users
- `GET /api/user/{id}` — Get a user by `Guid`
- `POST /api/user` — Create a new user
- `PATCH /api/user/{id}/device-token` — Update a user's FCM device token

### Tasks (`/api/task`)
- `GET /api/task` — List all tasks
- `POST /api/task` — Create and assign a task in one step (saves task + saves notification history + publishes MediatR event + sends Firebase push)

Example request for `POST /api/task`:
```json
{
  "title": "Prepare sprint demo",
  "description": "Demo MediatR + Firebase push notifications",
  "createdBy": "11111111-1111-1111-1111-111111111111",
  "assignedTo": "22222222-2222-2222-2222-222222222222"
}
```

### Notifications (`/api/notification`)
- `GET /api/notification` — List all notification history from SQLite
- `GET /api/notification?userId={guid}` — Filter notification history by recipient user ID

## Testing a Live Push Notification

1. Start the API and open `/scalar/v1`.
2. Update Ko Thein's device token with a real FCM client token using `PATCH /api/user/22222222-2222-2222-2222-222222222222/device-token`:
   ```json
   {
     "deviceToken": "<your-real-fcm-registration-token>"
   }
   ```
3. Call `POST /api/task` with `createdBy` set to Ko Lynn's ID and `assignedTo` set to Ko Thein's ID.
4. Confirm the push notification arrives on the target device and `GET /api/notification` shows `isSent: true`.
