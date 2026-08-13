# Onnorokom-Projukti-recruitment-project

Full-stack assignment management system with student file submission, Excel reporting, and comprehensive role-based access control.

## Tech Stack

### Backend
- **Framework:** ASP.NET Core 8
- **Language:** C#
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Authentication:** JWT Bearer Tokens
- **PDF Generation:** QuestPDF
- **Excel Generation:** ClosedXML
- **Logging:** Serilog
- **API Documentation:** Swagger/OpenAPI

### Frontend
- **Framework:** Next.js 16.3.0
- **Language:** TypeScript
- **Styling:** Tailwind CSS
- **State Management:** React Hooks
- **HTTP Client:** Fetch API

## Features

### Core Functionality
- **Role-Based Authentication:** Admin, Teacher, Student with JWT tokens
- **Assignment Management:** Create, edit, delete assignments with deadlines
- **Submission System:** Students can submit text answers and/or file attachments
- **Grading System:** Teachers can grade submissions, provide feedback, and re-grade
- **Classroom/Batch Management:** Admin can create and manage classrooms
- **Course/Subject Management:** Admin can create and manage subjects
- **Teacher Assignment:** Admin can assign teachers to specific courses and batches
- **Student Enrollment:** Admin can enroll students in specific classrooms

### File Submission System
- **Supported Formats:** PDF, DOC, DOCX
- **File Size Limit:** 10 MB per submission
- **Security:** File validation (extension, content-type, size), unique filename generation, path traversal prevention
- **Storage:** Secure local file storage with metadata in database
- **Download:** Students download own files, Teachers download authorized assignment files, Admin has full access

### Excel Reporting System
- **Batch/Classroom Reports:** Generate comprehensive Excel reports for specific classrooms showing all students and their submissions
- **Assignment Reports:** Generate detailed Excel reports for specific assignments including submission status, marks, and feedback
- **Professional Formatting:** Includes summary statistics, headers, auto-filters, percentage formatting
- **Role-Based Access:** Admin can generate any report, Teachers only their authorized assignments, Students no access

### Navigation & UI
- **Role-Specific Navigation:** Different navigation items for Admin, Teacher, Student
- **Default Landing Page:** All roles land on Assignments page after login
- **Active State Highlighting:** Current page is visually highlighted in navigation
- **Cursor Behavior:** Hand cursor on all clickable elements, normal cursor on non-clickable text
- **Responsive Design:** Clean UI with Tailwind CSS

### Administrative Controls
- **Global Status Controls:** Admin can activate/deactivate classrooms, courses, and teachers
- **Historical Data Preservation:** No deletion of historical academic records when entities are ended/deactivated
- **User Management:** Admin can create, update, and delete users with role assignments
- **Teacher Management:** Admin can disable/enable teachers (affects login and API access)

### Security Features
- **Password Recovery:** Admin-only forgot password flow with secure reset tokens
- **Token-Based Password Reset:** One-hour expiration, single-use tokens, cryptographic randomness
- **Show/Hide Password:** Reusable PasswordInput component for all password fields
- **JWT Authentication:** Secure token generation with 6-hour lifetime
- **Role Authorization:** Policy-based authorization for all protected endpoints
- **File Upload Security:** Type validation, size limits, content-type verification

### Data Management
- **Numeric Student IDs:** Human-readable numeric IDs alongside Guid primary keys
- **Bangladesh Timezone:** Assignment deadlines handled in Bangladesh local time, stored as UTC
- **DTO-Based Responses:** Prevents EF Core JSON circular reference issues
- **Database Migrations:** Proper EF Core migration system for schema changes

## How to Run This Project

### Prerequisites
- .NET 8 SDK
- Node.js 18+ 
- PostgreSQL database (or use the development SQLite fallback)
- Git

### Backend Setup

1. **Navigate to backend directory:**
   ```bash
   cd backend/AssignmentApi
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Configure database connection:**
   - Update `appsettings.json` with your PostgreSQL connection string
   - For development, you can use the SQLite fallback in code

4. **Run database migrations:**
   ```bash
   dotnet ef database update
   ```

5. **Build and run:**
   ```bash
   dotnet build
   dotnet run
   ```

The backend API will start on `http://localhost:5284`

### Frontend Setup

1. **Navigate to frontend directory:**
   ```bash
   cd frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Run development server:**
   ```bash
   npm run dev
   ```

The frontend will start on `http://localhost:3000`

### Demo Accounts

- **Admin:** `admin@onnorokom.com` / `Admin123!`
- **Teacher:** `teacher@onnorokom.com` / `Teacher123!`
- **Student:** `student@onnorokom.com` / `Student123!`

## Project Structure

```
onnorokom projukti/
├── backend/
│   ├── AssignmentApi/           # .NET 8 Web API
│   │   ├── Controllers/           # API controllers (Auth, Assignments, Submissions, Reports, etc.)
│   │   ├── Services/              # Business logic (FileStorage, ExcelReport, PdfService, etc.)
│   │   ├── Models/                # Database entities (User, Assignment, Submission, etc.)
│   │   ├── Dtos/                  # Data transfer objects
│   │   ├── Data/                  # Database context and migrations
│   │   └── Program.cs            # Application configuration
│   └── AssignmentApi.Tests/      # Unit tests
└── frontend/
    ├── src/
    │   ├── app/                   # Next.js app pages and components
    │   ├── lib/                   # API wrappers and authentication utilities
    │   └── components.tsx         # Reusable React components
    ├── public/                    # Static assets
    └── package.json              # Frontend dependencies
```

## Database Schema

Key entities:
- **Users:** Admin, Teacher, Student with Guid primary keys and numeric IDs
- **Classrooms:** Physical classrooms/batches
- **Subjects:** Courses/subjects
- **Assignments:** Assignment details with deadlines and marks
- **Submissions:** Student submissions with text and file attachments
- **TeacherAssignments:** Teacher to course/batch assignments
- **Enrollments:** Student to classroom enrollments
- **PasswordResetTokens:** Admin password recovery tokens

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/forgot-password` - Request password reset (Admin only)
- `POST /api/auth/reset-password` - Reset password with token

### Assignments
- `GET /api/assignments` - Get assignments (role-filtered)
- `POST /api/assignments` - Create assignment
- `PUT /api/assignments/{id}` - Update assignment
- `DELETE /api/assignments/{id}` - Delete assignment

### Submissions
- `POST /api/submissions` - Create submission
- `PUT /api/submissions/{id}` - Update submission
- `POST /api/submissions/{id}/review` - Grade/re-grade submission
- `POST /api/submissions/upload` - Upload file attachment
- `GET /api/submissions/{id}/file` - Download file attachment
- `GET /api/submissions/{id}/pdf` - Download system-generated PDF report
- `GET /api/submissions/assignment/{assignmentId}` - Get submissions for assignment
- `GET /api/submissions/student/me` - Get current student's submissions

### Reports
- `GET /api/reports/classroom/{classroomId}` - Download classroom Excel report
- `GET /api/reports/assignment/{assignmentId}` - Download assignment Excel report

### Admin
- `GET /api/admin/classrooms` - Get all classrooms
- `POST /api/admin/classrooms` - Create classroom
- `GET /api/admin/subjects` - Get all subjects
- `POST /api/admin/subjects` - Create subject
- `GET /api/admin/teachers` - Get teachers for admin controls
- `PUT /api/admin/teachers/{id}/disable` - Disable teacher
- `PUT /api/admin/teachers/{id}/enable` - Enable teacher

### User Management
- `GET /api/users` - Get users (with optional numeric ID search)
- `POST /api/users` - Create user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user
- `GET /api/users/teachers` - Get active teachers

### Teacher Assignments
- `GET /api/teacher-assignments` - Get all teacher assignments
- `POST /api/teacher-assignments` - Create teacher assignment
- `DELETE /api/teacher-assignments/{assignmentId}` - Delete teacher assignment
- `GET /api/teacher-assignments/my-assignments` - Get current teacher's assignments

### Enrollments
- `GET /api/enrollments` - Get all enrollments
- `POST /api/enrollments` - Create enrollment
- `DELETE /api/enrollments/{id}` - Delete enrollment

## Business Rules

### Assignment Rules
- Students can only submit to published assignments
- Students must be enrolled in the assignment's classroom
- Students cannot submit after deadline
- Students cannot modify submissions after grading
- Teachers can edit assignments before deadline regardless of grading state
- Teachers cannot edit assignments after deadline

### Submission Rules
- Students can submit text only, file only, or both
- File submissions limited to PDF, DOC, DOCX formats
- Maximum file size: 10 MB
- Submissions are locked after teacher grading
- Teachers can re-grade submissions

### Authorization Rules
- Admin has full access to all endpoints
- Teachers can only access their own assignments and enrolled students
- Students can only access their own data and enrolled assignments
- File downloads are role-restricted based on assignment ownership

### Data Preservation
- Historical academic records are never deleted
- Disabling teachers ends their access but preserves their data
- Ending classrooms/courses prevents new activity but preserves historical data
- Only inactive status is changed, data remains intact

## Notes

- Backend uses PostgreSQL in production with local SQLite fallback for development
- Frontend uses Next.js 16 with breaking changes - consult `node_modules/next/dist/docs/` for specific documentation
- All datetime values are stored in UTC and converted to Bangladesh local time for display
- File uploads are stored in the `uploads/` directory with unique GUID-based filenames
- Excel reports are generated on-demand with current database data (no caching)

## Future Enhancements

Potential areas for expansion:
- Docker containerization for easier deployment
- Email notifications for assignment deadlines
- Real-time collaboration features
- Advanced analytics and student performance tracking
- Mobile app development
