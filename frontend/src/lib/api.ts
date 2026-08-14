const API_BASE = process.env.NEXT_PUBLIC_API_BASE_URL || 'http://localhost:5284';

export interface LoginResponse {
  token: string;
  role: string;
  email: string;
  fullName: string;
  numericId: number;
}

export interface AssignmentResponse {
  id: string;
  title: string;
  description: string;
  deadline: string;
  maxMarks: number;
  status: string;
  subjectId: string;
  subjectName: string;
  classroomId: string;
  classroomName: string;
  createdById: string;
  createdByName: string;
  createdAt: string;
  isDeadlinePassed: boolean;
}

export interface SubmissionResponse {
  id: string;
  assignmentId: string;
  assignmentTitle: string;
  studentId: string;
  studentName: string;
  content: string;
  filePath: string;
  originalFileName: string | null;
  storedFileName: string | null;
  contentType: string | null;
  fileSize: number | null;
  submittedAt: string;
  marks: number | null;
  feedback: string;
  status: string;
}

export interface ClassroomResponse {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface SubjectResponse {
  id: string;
  name: string;
  code: string | null;
  description: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface AssignmentCreateRequest {
  title: string;
  description: string;
  deadline: string;
  maxMarks: number;
  status: string;
  subjectId: string;
  classroomId: string;
}

export interface AssignmentUpdateRequest {
  title: string;
  description: string;
  deadline: string;
  maxMarks: number;
  status: string;
}

export interface SubmissionCreateRequest {
  assignmentId: string;
  content: string;
  filePath: string;
  originalFileName: string | null;
  storedFileName: string | null;
  contentType: string | null;
  fileSize: number | null;
}

export interface SubmissionUpdateRequest {
  content: string;
  filePath: string;
  originalFileName: string | null;
  storedFileName: string | null;
  contentType: string | null;
  fileSize: number | null;
}

export interface SubmissionReviewRequest {
  marks: number;
  feedback: string;
  status: string;
}

export interface ClassroomCreateRequest {
  name: string;
}

export interface SubjectCreateRequest {
  name: string;
  code?: string | null;
  description?: string | null;
}

export interface UserResponse {
  id: string;
  numericId: number;
  email: string;
  fullName: string;
  role: string;
  isActive: boolean;
  createdAt: string;
}

export interface UserCreateRequest {
  email: string;
  password: string;
  fullName: string;
  role: string;
}

export interface UserUpdateRequest {
  fullName: string;
  role: string;
  password?: string;
}

export interface TeacherAssignmentResponse {
  assignmentId: string;
  teacherId: string;
  teacherFullName: string;
  teacherEmail: string;
  subjectId: string;
  subjectName: string;
  subjectCode: string | null;
  classroomId: string;
  classroomName: string;
  assignedAt: string;
}

export interface TeacherAssignmentCreateRequest {
  teacherId: string;
  subjectId: string;
  classroomId: string;
}

export interface MyTeacherAssignmentsResponse {
  teacherId: string;
  teacherName: string;
  assignments: Array<{
    assignmentId: string;
    subjectId: string;
    subjectName: string;
    subjectCode: string | null;
    classroomId: string;
    classroomName: string;
    assignedAt: string;
  }>;
}

export interface StudentCoursesResponse {
  studentId: string;
  studentName: string;
  courses: Array<{
    classroomId: string;
    classroomName: string;
    subjectId: string;
    subjectName: string;
    subjectCode: string | null;
    teacherId: string;
    teacherName: string;
  }>;
}

export interface EnrollmentResponse {
  id: string;
  studentId: string;
  studentNumericId: number;
  studentFullName: string;
  studentEmail: string;
  classroomId: string;
  classroomName: string;
  enrolledAt: string;
}

export interface EnrollmentCreateRequest {
  studentId: string;
  classroomId: string;
}

export async function login(email: string, password: string): Promise<LoginResponse> {
  const response = await fetch(`${API_BASE}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });

  if (!response.ok) {
    throw new Error('Login failed');
  }

  return response.json();
}

export async function forgotPassword(email: string): Promise<{ message: string; developmentToken?: string }> {
  const response = await fetch(`${API_BASE}/api/auth/forgot-password`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email }),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to process password reset';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function resetPassword(token: string, newPassword: string, confirmPassword: string): Promise<{ message: string }> {
  const response = await fetch(`${API_BASE}/api/auth/reset-password`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ token, newPassword, confirmPassword }),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to reset password';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

function authHeaders(token: string) {
  return { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' };
}

export async function fetchAssignments(token: string): Promise<AssignmentResponse[]> {
  const response = await fetch(`${API_BASE}/api/assignments`, {
    headers: authHeaders(token),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to load assignments';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function fetchStudentAssignments(token: string): Promise<AssignmentResponse[]> {
  const response = await fetch(`${API_BASE}/api/assignments/student`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load student assignments');
  return response.json();
}

export async function createAssignment(token: string, request: AssignmentCreateRequest) {
  console.log('[DEBUG] Creating assignment with request:', request);
  const response = await fetch(`${API_BASE}/api/assignments`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  console.log('[DEBUG] Response status:', response.status);
  if (!response.ok) {
    const text = await response.text();
    console.log('[DEBUG] Response body:', text);
    let errorMessage = `Failed to create assignment`;
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function updateAssignment(token: string, assignmentId: string, request: AssignmentUpdateRequest) {
  const response = await fetch(`${API_BASE}/api/assignments/${assignmentId}`, {
    method: 'PUT',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Unable to update assignment';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function deleteAssignment(token: string, assignmentId: string) {
  const response = await fetch(`${API_BASE}/api/assignments/${assignmentId}`, {
    method: 'DELETE',
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to delete assignment');
}

export async function fetchSubjects(token: string): Promise<SubjectResponse[]> {
  const response = await fetch(`${API_BASE}/api/references/subjects`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load subjects');
  return response.json();
}

export async function fetchClassrooms(token: string): Promise<ClassroomResponse[]> {
  const response = await fetch(`${API_BASE}/api/references/classrooms`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load classrooms');
  return response.json();
}

export async function createClassroom(token: string, request: ClassroomCreateRequest) {
  const response = await fetch(`${API_BASE}/api/references/classrooms`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) throw new Error('Unable to create classroom');
  return response.json();
}

export async function createSubject(token: string, request: SubjectCreateRequest) {
  const response = await fetch(`${API_BASE}/api/references/subjects`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to create subject';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function fetchSubmissionsForAssignment(token: string, assignmentId: string): Promise<SubmissionResponse[]> {
  const response = await fetch(`${API_BASE}/api/submissions/assignment/${assignmentId}`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load submissions');
  return response.json();
}

export async function submitAssignment(token: string, request: SubmissionCreateRequest) {
  const response = await fetch(`${API_BASE}/api/submissions`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to submit assignment';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function updateSubmission(token: string, submissionId: string, request: SubmissionUpdateRequest) {
  const response = await fetch(`${API_BASE}/api/submissions/${submissionId}`, {
    method: 'PUT',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) throw new Error('Unable to update submission');
  return response.json();
}

export async function reviewSubmission(token: string, submissionId: string, request: SubmissionReviewRequest) {
  const response = await fetch(`${API_BASE}/api/submissions/${submissionId}/review`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to review submission';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function fetchMySubmissions(token: string): Promise<SubmissionResponse[]> {
  const response = await fetch(`${API_BASE}/api/submissions/student/me`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load my submissions');
  return response.json();
}

export async function fetchUsers(token: string, numericId?: number): Promise<UserResponse[]> {
  const url = numericId 
    ? `${API_BASE}/api/users?numericId=${numericId}`
    : `${API_BASE}/api/users`;
  const response = await fetch(url, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load users');
  return response.json();
}

export async function createUser(token: string, request: UserCreateRequest) {
  const response = await fetch(`${API_BASE}/api/users`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to create user';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function updateUser(token: string, userId: string, request: UserUpdateRequest) {
  const response = await fetch(`${API_BASE}/api/users/${userId}`, {
    method: 'PUT',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) throw new Error('Unable to update user');
  return response.json();
}

export async function deleteUser(token: string, userId: string) {
  const response = await fetch(`${API_BASE}/api/users/${userId}`, {
    method: 'DELETE',
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to delete user');
}

export async function fetchTeachers(token: string): Promise<UserResponse[]> {
  const response = await fetch(`${API_BASE}/api/users/teachers`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load teachers');
  return response.json();
}

export async function downloadSubmissionPdf(token: string, submissionId: string): Promise<Blob> {
  const response = await fetch(`${API_BASE}/api/submissions/${submissionId}/pdf`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to download PDF';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.blob();
}

export async function uploadSubmissionFile(token: string, file: File, assignmentId: string): Promise<{
  originalFileName: string;
  storedFileName: string;
  contentType: string;
  fileSize: number;
}> {
  const formData = new FormData();
  formData.append('file', file);
  formData.append('assignmentId', assignmentId);

  const response = await fetch(`${API_BASE}/api/submissions/upload`, {
    method: 'POST',
    headers: { Authorization: `Bearer ${token}` },
    body: formData,
  });

  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to upload file';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }

  return response.json();
}

export async function downloadSubmissionFile(token: string, submissionId: string): Promise<Blob> {
  const response = await fetch(`${API_BASE}/api/submissions/${submissionId}/file`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to download file';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.blob();
}

export async function downloadClassroomReport(token: string, classroomId: string): Promise<Blob> {
  const response = await fetch(`${API_BASE}/api/reports/classroom/${classroomId}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to download classroom report';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.blob();
}

export async function downloadAssignmentReport(token: string, assignmentId: string): Promise<Blob> {
  const response = await fetch(`${API_BASE}/api/reports/assignment/${assignmentId}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to download assignment report';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.blob();
}

export async function fetchTeacherAssignments(token: string): Promise<TeacherAssignmentResponse[]> {
  const response = await fetch(`${API_BASE}/api/teacher-assignments`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load teacher assignments');
  return response.json();
}

export async function createTeacherAssignment(token: string, request: TeacherAssignmentCreateRequest) {
  const response = await fetch(`${API_BASE}/api/teacher-assignments`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to create teacher assignment';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function deleteTeacherAssignment(token: string, assignmentId: string) {
  const response = await fetch(`${API_BASE}/api/teacher-assignments/${assignmentId}`, {
    method: 'DELETE',
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to delete teacher assignment');
}

export async function fetchMyTeacherAssignments(token: string): Promise<MyTeacherAssignmentsResponse> {
  const response = await fetch(`${API_BASE}/api/teacher-assignments/my-assignments`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load my teacher assignments');
  return response.json();
}

export async function fetchMyCourses(token: string): Promise<StudentCoursesResponse> {
  const response = await fetch(`${API_BASE}/api/teacher-assignments/my-courses`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load my courses');
  return response.json();
}

// Admin management APIs
export async function fetchAdminClassrooms(token: string): Promise<ClassroomResponse[]> {
  const response = await fetch(`${API_BASE}/api/admin/classrooms`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load classrooms');
  return response.json();
}

export async function fetchAdminCourses(token: string): Promise<SubjectResponse[]> {
  const response = await fetch(`${API_BASE}/api/admin/courses`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load courses');
  return response.json();
}

export async function fetchAdminTeachers(token: string): Promise<UserResponse[]> {
  const response = await fetch(`${API_BASE}/api/admin/teachers`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load teachers');
  return response.json();
}

export async function updateClassroomStatus(token: string, classroomId: string, isActive: boolean) {
  const response = await fetch(`${API_BASE}/api/admin/classrooms/${classroomId}/status`, {
    method: 'PATCH',
    headers: authHeaders(token),
    body: JSON.stringify({ isActive }),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to update classroom status';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function updateCourseStatus(token: string, courseId: string, isActive: boolean) {
  const response = await fetch(`${API_BASE}/api/admin/courses/${courseId}/status`, {
    method: 'PATCH',
    headers: authHeaders(token),
    body: JSON.stringify({ isActive }),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to update course status';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function updateTeacherStatus(token: string, teacherId: string, isActive: boolean) {
  const response = await fetch(`${API_BASE}/api/admin/teachers/${teacherId}/status`, {
    method: 'PATCH',
    headers: authHeaders(token),
    body: JSON.stringify({ isActive }),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to update teacher status';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function fetchEnrollments(token: string): Promise<EnrollmentResponse[]> {
  const response = await fetch(`${API_BASE}/api/enrollments`, {
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to load enrollments');
  return response.json();
}

export async function createEnrollment(token: string, request: EnrollmentCreateRequest) {
  const response = await fetch(`${API_BASE}/api/enrollments`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify(request),
  });
  if (!response.ok) {
    const text = await response.text();
    let errorMessage = 'Failed to create enrollment';
    try {
      const errorData = JSON.parse(text);
      errorMessage = errorData.message || errorMessage;
    } catch {
      errorMessage = text || errorMessage;
    }
    throw new Error(errorMessage);
  }
  return response.json();
}

export async function deleteEnrollment(token: string, enrollmentId: string) {
  const response = await fetch(`${API_BASE}/api/enrollments/${enrollmentId}`, {
    method: 'DELETE',
    headers: authHeaders(token),
  });
  if (!response.ok) throw new Error('Unable to delete enrollment');
}
