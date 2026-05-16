# 🔔 Real-Time Notification System

> **ASP.NET Core MVC + SignalR + Quartz.NET + jQuery**
> 
> A complete web-based notification system with scheduled background jobs, user segmentation, and multiple notification types.


## Features

### Real-Time Notifications
- **Instant Delivery** via SignalR - no page refresh needed
- **Toast Notifications** with different styles per type
- **Bell Icon** with unread badge counter
- **Notification History** dropdown in navbar

### Scheduled Notifications (Quartz.NET)
- **One-time Schedule** - Send at specific date/time
- **Recurring Jobs** - Daily, Weekly, Monthly via Cron expressions
- **Job Status Tracking** - Pending, Running, Completed, Failed, Cancelled
- **Background Execution** - Runs even when admin closes browser

### User Targeting
- **All Users** - Broadcast to everyone
- **User Segments** - VIP, Regular, New users
- **Specific User** - Target by User ID
- **Group Notifications** - Role-based targeting

### 🎨 Notification Types
| Type | Icon | Color | Use Case |
|------|------|-------|----------|
| `info` | ℹ️ | Blue | General information |
| `promotion` | 🎁 | Purple | Sales, offers, marketing |
| `warning` | ⚠️ | Yellow | Important alerts |
| `alert` | 🚨 | Red | Critical notifications |

### 📊 Dashboard & Analytics
- Live statistics cards (Total, Pending, Completed, Today)
- Scheduled jobs table with status
- Job execution history
- Cancel/reschedule pending jobs

## Usage

### For Administrators

#### Send Instant Notification
1. Navigate to `/Notification/Dashboard`
2. Fill **Send Now** form
3. Select target segment (All/VIP/Regular/New)
4. Choose notification type
5. Click **Send Immediately**

#### Schedule Future Notification
1. Fill **Schedule for Later** form
2. Select date and time
3. Check **Recurring** for repeating jobs
4. Choose Cron pattern (Daily/Weekly/Monthly)
5. Click **Schedule Job**

#### Manage Scheduled Jobs
- View all jobs in the table
- Cancel pending jobs
- Monitor execution status
- Track success/failure history

### For End Users

- Receive real-time toast notifications
- Click bell icon to see history
- Notifications persist across page navigation
- Visual distinction by type (color + icon)

## Tech Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **Backend** | ASP.NET Core MVC 8.0 | Web framework |
| **Real-Time** | SignalR | WebSocket communication |
| **Scheduling** | Quartz.NET 3.8+ | Background job scheduler |
| **Frontend** | jQuery 3.7+ | DOM manipulation |
| **UI Framework** | Bootstrap 5.3 | Responsive design |
| **Database** | SQL Server | Data persistence |
| **ORM** | Entity Framework Core | Database access |
| **Icons** | Font Awesome 6 | UI icons |

## 🔄 Cron Expression Reference

| Expression | Schedule | Example Use |
|-----------|----------|-------------|
| `0 9 * * *` | Daily at 9:00 AM | Daily newsletter |
| `0 */6 * * *` | Every 6 hours | Health check alerts |
| `0 9 * * 1` | Every Monday 9AM | Weekly report |
| `0 9 1 * *` | 1st of month 9AM | Monthly billing |
| `0 9 * * 1-5` | Weekdays 9AM | Workday reminders |
| `0 0 * * *` | Every midnight | Daily cleanup |
