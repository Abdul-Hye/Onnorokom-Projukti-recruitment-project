'use client';

import { FormEvent, useEffect, useMemo, useState } from 'react';
import {
  login,
  forgotPassword,
  resetPassword,
  fetchAssignments,
  fetchStudentAssignments,
  createAssignment,
  updateAssignment,
  deleteAssignment,
  fetchSubjects,
  fetchClassrooms,
  createClassroom,
  createSubject,
  fetchSubmissionsForAssignment,
  submitAssignment,
  updateSubmission,
  reviewSubmission,
  fetchMySubmissions,
  fetchUsers,
  createUser,
  updateUser,
  deleteUser,
  fetchTeachers,
  fetchTeacherAssignments,
  createTeacherAssignment,
  deleteTeacherAssignment,
  fetchMyTeacherAssignments,
  fetchMyCourses,
  fetchEnrollments,
  createEnrollment,
  deleteEnrollment,
  AssignmentResponse,
  SubjectResponse,
  ClassroomResponse,
  UserResponse,
  TeacherAssignmentResponse,
  MyTeacherAssignmentsResponse,
  StudentCoursesResponse,
  EnrollmentResponse,
  downloadSubmissionPdf,
  downloadSubmissionFile,
  uploadSubmissionFile,
  downloadClassroomReport,
  downloadAssignmentReport,
} from '@/lib/api';
import { setToken, getToken, clearToken } from '@/lib/auth';
import { PasswordInput } from './components';

interface SubmissionItem {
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

export default function HomePage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [token, setTokenState] = useState<string | null>(null);
  const [role, setRole] = useState('');
  const [userFullName, setUserFullName] = useState('');
  const [userNumericId, setUserNumericId] = useState<number | null>(null);
  const [assignments, setAssignments] = useState<AssignmentResponse[]>([]);
  const [subjects, setSubjects] = useState<SubjectResponse[]>([]);
  const [classrooms, setClassrooms] = useState<ClassroomResponse[]>([]);
  const [submissions, setSubmissions] = useState<SubmissionItem[]>([]);
  const [mySubmissions, setMySubmissions] = useState<SubmissionItem[]>([]);
  const [users, setUsers] = useState<UserResponse[]>([]);
  const [teachers, setTeachers] = useState<UserResponse[]>([]);
  const [teacherAssignments, setTeacherAssignments] = useState<TeacherAssignmentResponse[]>([]);
  const [myTeacherAssignments, setMyTeacherAssignments] = useState<MyTeacherAssignmentsResponse | null>(null);
  const [myCourses, setMyCourses] = useState<StudentCoursesResponse | null>(null);
  const [enrollments, setEnrollments] = useState<EnrollmentResponse[]>([]);
  const [selectedAssignmentId, setSelectedAssignmentId] = useState('');
  const [editingAssignment, setEditingAssignment] = useState<AssignmentResponse | null>(null);
  const [editingSubmission, setEditingSubmission] = useState<SubmissionItem | null>(null);
  const [editingUser, setEditingUser] = useState<UserResponse | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [tab, setTab] = useState<'assignments' | 'submissions' | 'my-submissions' | 'admin' | 'users' | 'teacher-assignments' | 'enrollments' | 'my-courses' | 'classroom-management' | 'course-management' | 'teacher-access' | 'reports'>('assignments');
  const [searchNumericId, setSearchNumericId] = useState('');
  const [adminClassrooms, setAdminClassrooms] = useState<ClassroomResponse[]>([]);
  const [adminCourses, setAdminCourses] = useState<SubjectResponse[]>([]);
  const [adminTeachers, setAdminTeachers] = useState<UserResponse[]>([]);
  const [showForgotPassword, setShowForgotPassword] = useState(false);
  const [showResetPassword, setShowResetPassword] = useState(false);
  const [resetEmail, setResetEmail] = useState('');
  const [resetToken, setResetToken] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');

  const [assignmentForm, setAssignmentForm] = useState({
    title: '',
    description: '',
    deadline: '',
    maxMarks: 100,
    subjectId: '',
    classroomId: '',
    status: 'Published',
  });

  const [classroomName, setClassroomName] = useState('');
  const [subjectForm, setSubjectForm] = useState({ name: '', code: '', description: '' });
  const [submissionForm, setSubmissionForm] = useState({ 
    content: '', 
    filePath: '',
    originalFileName: null as string | null,
    storedFileName: null as string | null,
    contentType: null as string | null,
    fileSize: null as number | null,
  });
  const [userForm, setUserForm] = useState({ email: '', password: '', fullName: '', role: 'Student' });
  const [reviewForm, setReviewForm] = useState({ marks: 0, feedback: '', status: 'Graded' });
  const [teacherAssignmentForm, setTeacherAssignmentForm] = useState({ teacherId: '', subjectId: '', classroomId: '' });
  const [enrollmentForm, setEnrollmentForm] = useState({ studentId: '', classroomId: '' });
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [uploadingFile, setUploadingFile] = useState(false);
  const [reportClassroomId, setReportClassroomId] = useState('');
  const [reportAssignmentId, setReportAssignmentId] = useState('');
  const [reportType, setReportType] = useState<'classroom' | 'assignment'>('classroom');

  useEffect(() => {
    const stored = getToken();
    if (stored) {
      setTokenState(stored);
    }
  }, []);

  useEffect(() => {
    if (!token) return;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      // JWT uses ClaimTypes.Role which maps to the full claim type URL
      const roleClaim = payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
      setRole(roleClaim || payload.role || '');
    } catch {
      setRole('');
    }
  }, [token]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken) return;

    async function loadAllData(tokenString: string) {
      setError(null);
      try {
        if (role === 'Student') {
          setAssignments(await fetchStudentAssignments(tokenString));
          setMySubmissions(await fetchMySubmissions(tokenString));
        } else if (role === 'Admin') {
          setSubjects(await fetchSubjects(tokenString));
          setClassrooms(await fetchClassrooms(tokenString));
          setUsers(await fetchUsers(tokenString));
          setTeachers(await fetchTeachers(tokenString));
          setTeacherAssignments(await fetchTeacherAssignments(tokenString));
          setEnrollments(await fetchEnrollments(tokenString));
        } else if (role === 'Teacher') {
          setMyCourses(await fetchMyCourses(tokenString));
        }
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadAllData(currentToken);
  }, [role, token]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken || tab !== 'assignments') return;

    setError(null);
    async function loadAssignmentsData() {
      try {
        if (role === 'Admin' || role === 'Teacher') {
          setAssignments(await fetchAssignments(currentToken!));
        } else if (role === 'Student') {
          setAssignments(await fetchStudentAssignments(currentToken!));
        }
        if (role === 'Teacher') {
          setMyTeacherAssignments(await fetchMyTeacherAssignments(currentToken!));
        }
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadAssignmentsData();
  }, [tab, role]);

  useEffect(() => {
    if (!token || !selectedAssignmentId) return;

    const tokenString = token;
    const assignmentId = selectedAssignmentId;

    const loadSubmissions = async () => {
      setError(null);
      try {
        setSubmissions(await fetchSubmissionsForAssignment(tokenString, assignmentId));
      } catch (err) {
        setError((err as Error).message);
      }
    };

    loadSubmissions();
  }, [token, selectedAssignmentId]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken || tab !== 'admin') return;

    setError(null);
    async function loadAdminAssignments() {
      try {
        setAssignments(await fetchAssignments(currentToken!));
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadAdminAssignments();
  }, [tab, token]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken || tab !== 'teacher-assignments') return;

    setError(null);
    async function loadTeacherAssignments() {
      try {
        setTeacherAssignments(await fetchTeacherAssignments(currentToken!));
        setTeachers(await fetchTeachers(currentToken!));
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadTeacherAssignments();
  }, [tab, token]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken || tab !== 'enrollments') return;

    setError(null);
    async function loadEnrollments() {
      try {
        setEnrollments(await fetchEnrollments(currentToken!));
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadEnrollments();
  }, [tab, token]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken || tab !== 'my-courses') return;

    setError(null);
    async function loadMyCourses() {
      try {
        if (role === 'Teacher') {
          setMyTeacherAssignments(await fetchMyTeacherAssignments(currentToken!));
        } else {
          setMyCourses(await fetchMyCourses(currentToken!));
        }
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadMyCourses();
  }, [tab, token, role]);

  useEffect(() => {
    const currentToken = token;
    if (!currentToken || tab !== 'submissions') return;

    setError(null);
    async function loadSubmissionsAssignments() {
      try {
        if (role === 'Teacher' || role === 'Admin') {
          setAssignments(await fetchAssignments(currentToken!));
        }
      } catch (err) {
        setError((err as Error).message);
      }
    }

    loadSubmissionsAssignments();
  }, [tab, role, token]);

  useEffect(() => {
    setError(null);
  }, [tab]);

  useEffect(() => {
    if (typeof window === 'undefined') return;
    if (!token) return;
    setToken(token);
  }, [token]);

  const assignmentOptions = useMemo(
    () =>
      assignments.map((assignment) => (
        <option key={assignment.id} value={assignment.id}>
          {assignment.title}
        </option>
      )),
    [assignments]
  );

  const handleLogin = async (event: FormEvent) => {
    event.preventDefault();
    setLoading(true);
    setError(null);

    try {
      const response = await login(email, password);
      setToken(response.token);
      setTokenState(response.token);
      setRole(response.role);
      setUserFullName(response.fullName || '');
      setUserNumericId(response.numericId || null);
      setTab('assignments'); // Explicitly set default landing page to Assignments
      setEmail('');
      setPassword('');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleForgotPassword = async (event: FormEvent) => {
    event.preventDefault();
    setLoading(true);
    setError(null);

    try {
      const response = await forgotPassword(resetEmail);
      if (response.developmentToken) {
        setError(`Development mode: Use token: ${response.developmentToken}`);
      } else {
        setError(response.message);
      }
      setResetEmail('');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleResetPassword = async (event: FormEvent) => {
    event.preventDefault();
    setLoading(true);
    setError(null);

    if (newPassword !== confirmPassword) {
      setError('Passwords do not match.');
      setLoading(false);
      return;
    }

    if (newPassword.length < 6) {
      setError('Password must be at least 6 characters.');
      setLoading(false);
      return;
    }

    try {
      const response = await resetPassword(resetToken, newPassword, confirmPassword);
      setError(response.message);
      setResetToken('');
      setNewPassword('');
      setConfirmPassword('');
      setShowResetPassword(false);
      setTimeout(() => {
        setShowForgotPassword(false);
        setError(null);
      }, 2000);
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = () => {
    clearToken();
    setTokenState(null);
    setRole('');
    setAssignments([]);
    setSubmissions([]);
  };

  const handleCreateAssignment = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await createAssignment(currentToken, {
        title: assignmentForm.title,
        description: assignmentForm.description,
        deadline: assignmentForm.deadline,
        maxMarks: assignmentForm.maxMarks,
        subjectId: assignmentForm.subjectId,
        classroomId: assignmentForm.classroomId,
        status: assignmentForm.status,
      });
      setAssignmentForm({
        title: '',
        description: '',
        deadline: '',
        maxMarks: 100,
        subjectId: '',
        classroomId: '',
        status: 'Published',
      });
      setAssignments(await fetchAssignments(currentToken));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateClassroom = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await createClassroom(currentToken, { name: classroomName });
      setClassroomName('');
      setClassrooms(await fetchClassrooms(currentToken));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSubject = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await createSubject(currentToken, {
        name: subjectForm.name,
        code: subjectForm.code || undefined,
        description: subjectForm.description || undefined,
      });
      setSubjectForm({ name: '', code: '', description: '' });
      setSubjects(await fetchSubjects(currentToken));
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmitAssignment = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken || !selectedAssignmentId) return;
    setLoading(true);
    setError(null);

    try {
      await submitAssignment(currentToken, {
        assignmentId: selectedAssignmentId,
        content: submissionForm.content,
        filePath: submissionForm.filePath,
        originalFileName: submissionForm.originalFileName,
        storedFileName: submissionForm.storedFileName,
        contentType: submissionForm.contentType,
        fileSize: submissionForm.fileSize,
      });
      setSubmissionForm({ 
        content: '', 
        filePath: '',
        originalFileName: null,
        storedFileName: null,
        contentType: null,
        fileSize: null,
      });
      setSelectedFile(null);
      setMySubmissions(await fetchMySubmissions(currentToken));
      setError('Submission created successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateAssignment = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken || !editingAssignment) return;
    setLoading(true);
    setError(null);

    try {
      await updateAssignment(currentToken, editingAssignment.id, {
        title: assignmentForm.title,
        description: assignmentForm.description,
        deadline: assignmentForm.deadline,
        maxMarks: assignmentForm.maxMarks,
        status: assignmentForm.status,
      });
      setEditingAssignment(null);
      setAssignmentForm({
        title: '',
        description: '',
        deadline: '',
        maxMarks: 100,
        subjectId: '',
        classroomId: '',
        status: 'Published',
      });
      setAssignments(await fetchAssignments(currentToken));
      setError('Assignment updated successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteAssignment = async (assignmentId: string) => {
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await deleteAssignment(currentToken, assignmentId);
      setAssignments(await fetchAssignments(currentToken));
      setError('Assignment deleted successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateSubmission = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken || !editingSubmission) return;
    setLoading(true);
    setError(null);

    try {
      await updateSubmission(currentToken, editingSubmission.id, {
        content: submissionForm.content,
        filePath: submissionForm.filePath,
        originalFileName: submissionForm.originalFileName,
        storedFileName: submissionForm.storedFileName,
        contentType: submissionForm.contentType,
        fileSize: submissionForm.fileSize,
      });
      setEditingSubmission(null);
      setSubmissionForm({ 
        content: '', 
        filePath: '',
        originalFileName: null,
        storedFileName: null,
        contentType: null,
        fileSize: null,
      });
      setSelectedFile(null);
      setMySubmissions(await fetchMySubmissions(currentToken));
      setError('Submission updated successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleFileSelect = async (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;

    // Validate file type
    const allowedTypes = ['application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'];
    const allowedExtensions = ['.pdf', '.doc', '.docx'];
    const fileExtension = '.' + file.name.split('.').pop()?.toLowerCase();

    if (!allowedExtensions.includes(fileExtension)) {
      setError('Only PDF, DOC, and DOCX files are allowed.');
      return;
    }

    // Validate file size (10 MB)
    const maxSize = 10 * 1024 * 1024; // 10 MB
    if (file.size > maxSize) {
      setError('File size cannot exceed 10 MB.');
      return;
    }

    setUploadingFile(true);
    setError(null);

    try {
      const currentToken = token;
      if (!currentToken || !selectedAssignmentId) return;

      const fileMetadata = await uploadSubmissionFile(currentToken, file, selectedAssignmentId);
      
      setSubmissionForm({
        ...submissionForm,
        originalFileName: fileMetadata.originalFileName,
        storedFileName: fileMetadata.storedFileName,
        contentType: fileMetadata.contentType,
        fileSize: fileMetadata.fileSize,
      });
      setSelectedFile(file);
      setError('File uploaded successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setUploadingFile(false);
    }
  };

  const handleRemoveFile = () => {
    setSelectedFile(null);
    setSubmissionForm({
      ...submissionForm,
      originalFileName: null,
      storedFileName: null,
      contentType: null,
      fileSize: null,
    });
  };

  const handleReviewSubmission = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken || !editingSubmission) return;
    setLoading(true);
    setError(null);

    try {
      await reviewSubmission(currentToken, editingSubmission.id, {
        marks: reviewForm.marks,
        feedback: reviewForm.feedback,
        status: reviewForm.status,
      });
      setEditingSubmission(null);
      setReviewForm({ marks: 0, feedback: '', status: 'Graded' });
      setSubmissions(await fetchSubmissionsForAssignment(currentToken, selectedAssignmentId));
      setError('Submission reviewed successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateUser = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await createUser(currentToken, {
        email: userForm.email,
        password: userForm.password,
        fullName: userForm.fullName,
        role: userForm.role,
      });
      setUserForm({ email: '', password: '', fullName: '', role: 'Student' });
      setUsers(await fetchUsers(currentToken));
      setTeachers(await fetchTeachers(currentToken));
      setError('User created successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateUser = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken || !editingUser) return;
    setLoading(true);
    setError(null);

    try {
      await updateUser(currentToken, editingUser.id, {
        fullName: userForm.fullName,
        role: userForm.role,
        password: userForm.password || undefined,
      });
      setEditingUser(null);
      setUserForm({ email: '', password: '', fullName: '', role: 'Student' });
      setUsers(await fetchUsers(currentToken));
      setError('User updated successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteUser = async (userId: string) => {
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await deleteUser(currentToken, userId);
      setUsers(await fetchUsers(currentToken));
      setTeachers(await fetchTeachers(currentToken));
      setError('User deleted successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleSearchUsers = async () => {
    const currentToken = token;
    if (!currentToken) return;
    
    if (!searchNumericId.trim()) {
      setUsers(await fetchUsers(currentToken));
      setError(null);
      return;
    }

    // Validate numeric input
    if (!/^\d+$/.test(searchNumericId.trim())) {
      setError('Please enter a valid numeric ID.');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const numericId = parseInt(searchNumericId.trim(), 10);
      const users = await fetchUsers(currentToken, numericId);
      
      if (users.length === 0) {
        setError(`No user found with ID ${numericId}.`);
        setUsers([]);
      } else {
        setUsers(users);
      }
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleClearSearch = async () => {
    setSearchNumericId('');
    setError(null);
    const currentToken = token;
    if (!currentToken) return;
    setUsers(await fetchUsers(currentToken));
  };

  const handleCreateTeacherAssignment = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await createTeacherAssignment(currentToken, teacherAssignmentForm);
      setTeacherAssignmentForm({ teacherId: '', subjectId: '', classroomId: '' });
      setTeacherAssignments(await fetchTeacherAssignments(currentToken));
      setError('Teacher assignment created successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteTeacherAssignment = async (assignmentId: string) => {
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await deleteTeacherAssignment(currentToken, assignmentId);
      setTeacherAssignments(await fetchTeacherAssignments(currentToken));
      setError('Teacher assignment deleted successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateEnrollment = async (event: FormEvent) => {
    event.preventDefault();
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await createEnrollment(currentToken, enrollmentForm);
      setEnrollmentForm({ studentId: '', classroomId: '' });
      setEnrollments(await fetchEnrollments(currentToken));
      setError('Enrollment created successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteEnrollment = async (enrollmentId: string) => {
    const currentToken = token;
    if (!currentToken) return;
    setLoading(true);
    setError(null);

    try {
      await deleteEnrollment(currentToken, enrollmentId);
      setEnrollments(await fetchEnrollments(currentToken));
      setError('Enrollment deleted successfully');
    } catch (err) {
      setError((err as Error).message);
    } finally {
      setLoading(false);
    }
  };

  if (!token) {
    return (
      <main className="min-h-screen bg-slate-100 p-6">
        <div className="mx-auto max-w-md rounded-xl bg-white p-8 shadow-md">
          {showForgotPassword ? (
            <>
              <h1 className="text-2xl font-semibold mb-4">Forgot Password</h1>
              <form onSubmit={handleForgotPassword} className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-slate-700">Email</label>
                  <input
                    type="email"
                    value={resetEmail}
                    onChange={(e) => setResetEmail(e.target.value)}
                    required
                    className="mt-1 w-full rounded border px-3 py-2"
                  />
                </div>
                <button
                  type="submit"
                  className="w-full rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer"
                  disabled={loading}
                >
                  {loading ? 'Sending…' : 'Send Reset Link'}
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setShowForgotPassword(false);
                    setResetEmail('');
                    setError(null);
                  }}
                  className="w-full rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                >
                  Back to Login
                </button>
                {error ? <p className="text-sm text-red-600">{error}</p> : null}
              </form>
            </>
          ) : showResetPassword ? (
            <>
              <h1 className="text-2xl font-semibold mb-4">Reset Password</h1>
              <form onSubmit={handleResetPassword} className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-slate-700">New Password</label>
                  <PasswordInput
                    value={newPassword}
                    onChange={setNewPassword}
                    required
                    className="mt-1 w-full rounded border px-3 py-2"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-slate-700">Confirm Password</label>
                  <PasswordInput
                    value={confirmPassword}
                    onChange={setConfirmPassword}
                    required
                    className="mt-1 w-full rounded border px-3 py-2"
                  />
                </div>
                <button
                  type="submit"
                  className="w-full rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer"
                  disabled={loading}
                >
                  {loading ? 'Resetting…' : 'Reset Password'}
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setShowResetPassword(false);
                    setResetToken('');
                    setNewPassword('');
                    setConfirmPassword('');
                    setError(null);
                  }}
                  className="w-full rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                >
                  Back to Login
                </button>
                {error ? <p className="text-sm text-red-600">{error}</p> : null}
              </form>
            </>
          ) : (
            <>
              <h1 className="text-2xl font-semibold mb-4">Assignment Portal Login</h1>
              <form onSubmit={handleLogin} className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-slate-700">Email</label>
                  <input
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                    className="mt-1 w-full rounded border px-3 py-2"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium text-slate-700">Password</label>
                  <PasswordInput
                    value={password}
                    onChange={setPassword}
                    required
                    className="mt-1 w-full rounded border px-3 py-2"
                  />
                </div>
                <button
                  type="submit"
                  className="w-full rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer"
                  disabled={loading}
                >
                  {loading ? 'Signing in…' : 'Sign in'}
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setShowForgotPassword(true);
                    setError(null);
                  }}
                  className="w-full text-sm text-sky-600 hover:text-sky-700 cursor-pointer"
                >
                  Forgot Password?
                </button>
                {error ? <p className="text-sm text-red-600">{error}</p> : null}
              </form>
            </>
          )}
        </div>
      </main>
    );
  }

  return (
    <main className="min-h-screen bg-slate-100 p-6">
      <div className="mx-auto max-w-7xl space-y-6">
        <header className="flex flex-col gap-4 rounded-xl bg-white p-6 shadow-md sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h1 className="text-2xl font-semibold">Assignment Portal</h1>
            <p className="text-sm text-slate-600">Role: {role}</p>
            {role !== 'Admin' && (
              <>
                <p className="text-sm text-slate-600">Name: {userFullName || '—'}</p>
                <p className="text-sm text-slate-600">ID: {userNumericId || '—'}</p>
              </>
            )}
          </div>
          <div className="flex flex-wrap gap-2">
            <button
              onClick={() => setTab('assignments')}
              className={`rounded px-4 py-2 cursor-pointer ${tab === 'assignments' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
            >
              Assignments
            </button>
            {role === 'Student' ? (
              <button
                onClick={() => setTab('my-submissions')}
                className={`rounded px-4 py-2 cursor-pointer ${tab === 'my-submissions' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
              >
                My Submissions
              </button>
            ) : null}
            {role !== 'Student' ? (
              <button
                onClick={() => setTab('submissions')}
                className={`rounded px-4 py-2 cursor-pointer ${tab === 'submissions' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
              >
                Submissions
              </button>
            ) : null}
            {role === 'Teacher' || role === 'Student' ? (
              <button
                onClick={() => setTab('my-courses')}
                className={`rounded px-4 py-2 cursor-pointer ${tab === 'my-courses' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
              >
                My Courses
              </button>
            ) : null}
            {role === 'Admin' ? (
              <>
                <button
                  onClick={() => setTab('admin')}
                  className={`rounded px-4 py-2 cursor-pointer ${tab === 'admin' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
                >
                  Admin
                </button>
                <button
                  onClick={() => setTab('users')}
                  className={`rounded px-4 py-2 cursor-pointer ${tab === 'users' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
                >
                  Users
                </button>
                <button
                  onClick={() => setTab('teacher-assignments')}
                  className={`rounded px-4 py-2 cursor-pointer ${tab === 'teacher-assignments' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
                >
                  Teacher Assignments
                </button>
                <button
                  onClick={() => setTab('enrollments')}
                  className={`rounded px-4 py-2 cursor-pointer ${tab === 'enrollments' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
                >
                  Enrollments
                </button>
              </>
            ) : null}
            {role === 'Admin' || role === 'Teacher' ? (
              <button
                onClick={() => setTab('reports')}
                className={`rounded px-4 py-2 cursor-pointer ${tab === 'reports' ? 'bg-sky-600 text-white' : 'bg-slate-100 text-slate-700 hover:bg-slate-200'}`}
              >
                Reports
              </button>
            ) : null}
            <button
              onClick={handleLogout}
              className="rounded bg-red-600 px-4 py-2 text-white hover:bg-red-700 cursor-pointer"
            >
              Logout
            </button>
          </div>
        </header>

        {error ? <div className="rounded-xl bg-red-50 p-4 text-sm text-red-700">{error}</div> : null}

        {tab === 'assignments' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">Assignments</h2>
            {assignments.length === 0 ? (
              <p className="text-slate-600">No assignments available.</p>
            ) : (
              <div className="grid gap-4 md:grid-cols-2">
                {assignments.map((assignment) => (
                  <div key={assignment.id} className="rounded-xl border border-slate-200 p-4">
                    <div className="flex flex-wrap items-center justify-between gap-3">
                      <h3 className="text-lg font-semibold">{assignment.title}</h3>
                      <span className="rounded-full bg-slate-100 px-3 py-1 text-sm text-slate-700">
                        {assignment.classroomName}
                      </span>
                    </div>
                    <p className="mt-2 text-slate-600">{assignment.description}</p>
                    <div className="mt-3 grid gap-2 text-sm text-slate-700 sm:grid-cols-2">
                      <span>Subject: {assignment.subjectName}</span>
                      <span>Deadline: {new Date(assignment.deadline).toLocaleString()}</span>
                    </div>
                  </div>
                ))}
              </div>
            )}

            {role === 'Teacher' && (
              <div className="mt-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Create Assignment</h3>
                <form onSubmit={handleCreateAssignment} className="space-y-4">
                  <div className="grid gap-4 sm:grid-cols-2">
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Title</span>
                      <input
                        value={assignmentForm.title}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, title: e.target.value })}
                        required
                        className="mt-1 w-full rounded border px-3 py-2"
                      />
                    </label>
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Max Marks</span>
                      <input
                        type="number"
                        min={1}
                        value={assignmentForm.maxMarks}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, maxMarks: Number(e.target.value) })}
                        className="mt-1 w-full rounded border px-3 py-2"
                      />
                    </label>
                  </div>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Course + Batch (Authorized)</span>
                    <select
                      value={assignmentForm.subjectId && assignmentForm.classroomId ? `${assignmentForm.subjectId}|${assignmentForm.classroomId}` : ''}
                      onChange={(e) => {
                        const [subjectId, classroomId] = e.target.value.split('|');
                        setAssignmentForm({ ...assignmentForm, subjectId, classroomId });
                      }}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select an authorized course + batch</option>
                      {myTeacherAssignments?.assignments.map((ta) => (
                        <option key={ta.assignmentId} value={`${ta.subjectId}|${ta.classroomId}`}>
                          {ta.subjectName} ({ta.subjectCode || 'N/A'}) - {ta.classroomName}
                        </option>
                      ))}
                    </select>
                  </label>
                  <div className="grid gap-4 sm:grid-cols-2">
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Deadline</span>
                      <input
                        type="datetime-local"
                        value={assignmentForm.deadline}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, deadline: e.target.value })}
                        required
                        className="mt-1 w-full rounded border px-3 py-2"
                      />
                    </label>
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Status</span>
                      <select
                        value={assignmentForm.status}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, status: e.target.value })}
                        className="mt-1 w-full rounded border px-3 py-2"
                      >
                        <option value="Published">Published</option>
                        <option value="Draft">Draft</option>
                      </select>
                    </label>
                  </div>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Description</span>
                    <textarea
                      value={assignmentForm.description}
                      onChange={(e) => setAssignmentForm({ ...assignmentForm, description: e.target.value })}
                      rows={4}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                    Create Assignment
                  </button>
                </form>
              </div>
            )}

            {role === 'Student' && (
              <div className="mt-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Submit Assignment</h3>
                <form onSubmit={handleSubmitAssignment} className="space-y-4">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Assignment</span>
                    <select
                      value={selectedAssignmentId}
                      onChange={(e) => setSelectedAssignmentId(e.target.value)}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select assignment</option>
                      {assignmentOptions}
                    </select>
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Answer</span>
                    <textarea
                      value={submissionForm.content}
                      onChange={(e) => setSubmissionForm({ ...submissionForm, content: e.target.value })}
                      rows={4}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Upload Answer File</span>
                    <input
                      type="file"
                      accept=".pdf,.doc,.docx"
                      onChange={handleFileSelect}
                      disabled={uploadingFile}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                    <p className="mt-1 text-xs text-slate-500">Supported formats: PDF, DOC, DOCX (Maximum size: 10 MB)</p>
                  </label>
                  {selectedFile && (
                    <div className="mt-2 p-2 bg-slate-100 rounded">
                      <span className="text-sm font-medium text-slate-700">Attachment:</span>
                      <span className="ml-2 text-sm text-slate-600">{selectedFile.name}</span>
                      <button
                        type="button"
                        onClick={handleRemoveFile}
                        className="ml-2 text-xs text-red-600 hover:text-red-800 cursor-pointer"
                      >
                        Remove
                      </button>
                    </div>
                  )}
                  <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading || uploadingFile}>
                    {loading ? 'Submitting...' : uploadingFile ? 'Uploading...' : 'Submit'}
                  </button>
                </form>
              </div>
            )}

            {role === 'Teacher' && assignments.length > 0 && (
              <div className="mt-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Manage Assignments</h3>
                <div className="space-y-2">
                  {assignments.map((assignment) => (
                    <div key={assignment.id} className="flex items-center justify-between rounded-lg bg-white p-3 border">
                      <div>
                        <span className="font-medium">{assignment.title}</span>
                        {assignment.isDeadlinePassed && (
                          <span className="ml-2 text-xs text-slate-500">🔒 Deadline Passed</span>
                        )}
                      </div>
                      <div className="flex gap-2">
                        {!assignment.isDeadlinePassed && (
                          <button
                            onClick={() => {
                              setEditingAssignment(assignment);
                              setAssignmentForm({
                                title: assignment.title,
                                description: assignment.description,
                                deadline: assignment.deadline,
                                maxMarks: assignment.maxMarks,
                                subjectId: assignment.subjectId,
                                classroomId: assignment.classroomId,
                                status: assignment.status,
                              });
                            }}
                            className="rounded bg-amber-500 px-3 py-1 text-white text-sm hover:bg-amber-600 cursor-pointer"
                          >
                            Edit
                          </button>
                        )}
                        <button
                          onClick={() => handleDeleteAssignment(assignment.id)}
                          className="rounded bg-red-500 px-3 py-1 text-white text-sm hover:bg-red-600 cursor-pointer"
                        >
                          Delete
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {editingAssignment && (
              <div className="mt-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Edit Assignment</h3>
                <form onSubmit={handleUpdateAssignment} className="space-y-4">
                  <div className="grid gap-4 sm:grid-cols-2">
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Title</span>
                      <input
                        value={assignmentForm.title}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, title: e.target.value })}
                        required
                        className="mt-1 w-full rounded border px-3 py-2"
                      />
                    </label>
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Max Marks</span>
                      <input
                        type="number"
                        min={1}
                        value={assignmentForm.maxMarks}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, maxMarks: Number(e.target.value) })}
                        className="mt-1 w-full rounded border px-3 py-2"
                      />
                    </label>
                  </div>
                  <div className="grid gap-4 sm:grid-cols-2">
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Subject</span>
                      <select
                        value={assignmentForm.subjectId}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, subjectId: e.target.value })}
                        required
                        className="mt-1 w-full rounded border px-3 py-2"
                      >
                        <option value="">Select a subject</option>
                        {subjects.map((subject) => (
                          <option key={subject.id} value={subject.id}>
                            {subject.name} {subject.code ? `(${subject.code})` : ''}
                          </option>
                        ))}
                      </select>
                    </label>
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Classroom</span>
                      <select
                        value={assignmentForm.classroomId}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, classroomId: e.target.value })}
                        required
                        className="mt-1 w-full rounded border px-3 py-2"
                      >
                        <option value="">Select a classroom</option>
                        {classrooms.map((classroom) => (
                          <option key={classroom.id} value={classroom.id}>
                            {classroom.name}
                          </option>
                        ))}
                      </select>
                    </label>
                  </div>
                  <div className="grid gap-4 sm:grid-cols-2">
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Deadline</span>
                      <input
                        type="datetime-local"
                        value={assignmentForm.deadline}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, deadline: e.target.value })}
                        required
                        className="mt-1 w-full rounded border px-3 py-2"
                      />
                    </label>
                    <label className="block">
                      <span className="text-sm font-medium text-slate-700">Status</span>
                      <select
                        value={assignmentForm.status}
                        onChange={(e) => setAssignmentForm({ ...assignmentForm, status: e.target.value })}
                        className="mt-1 w-full rounded border px-3 py-2"
                      >
                        <option value="Published">Published</option>
                        <option value="Draft">Draft</option>
                      </select>
                    </label>
                  </div>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Description</span>
                    <textarea
                      value={assignmentForm.description}
                      onChange={(e) => setAssignmentForm({ ...assignmentForm, description: e.target.value })}
                      rows={4}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <div className="flex gap-2">
                    <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                      Update Assignment
                    </button>
                    <button
                      type="button"
                      onClick={() => {
                        setEditingAssignment(null);
                        setAssignmentForm({
                          title: '',
                          description: '',
                          deadline: '',
                          maxMarks: 100,
                          subjectId: '',
                          classroomId: '',
                          status: 'Published',
                        });
                      }}
                      className="rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                    >
                      Cancel
                    </button>
                  </div>
                </form>
              </div>
            )}
          </section>
        )}

        {tab === 'submissions' && role !== 'Student' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">Submissions</h2>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
              <label className="block">
                <span className="text-sm font-medium text-slate-700">Assignment</span>
                <select
                  value={selectedAssignmentId}
                  onChange={(e) => setSelectedAssignmentId(e.target.value)}
                  className="mt-1 w-full rounded border px-3 py-2"
                >
                  <option value="">Select assignment</option>
                  {assignmentOptions}
                </select>
              </label>
            </div>

            {selectedAssignmentId ? (
              submissions.length === 0 ? (
                <p className="mt-4 text-slate-600">No submissions found for this assignment.</p>
              ) : (
                <div className="mt-4 grid gap-4">
                  {submissions.map((submission) => (
                    <div key={submission.id} className="rounded-xl border border-slate-200 p-4">
                      <div className="flex items-center justify-between gap-3">
                        <p className="font-semibold">{submission.studentName}</p>
                        <span className="rounded-full bg-slate-100 px-3 py-1 text-sm text-slate-700">
                          {submission.status}
                        </span>
                      </div>
                      <div className="mt-3">
                        <label className="text-sm font-medium text-slate-700">Answer:</label>
                        <p className="mt-1 text-slate-600">{submission.content}</p>
                      </div>
                      <div className="mt-3 grid grid-cols-2 gap-4">
                        <div>
                          <label className="text-sm font-medium text-slate-700">Marks:</label>
                          <p className="mt-1 text-slate-600">{submission.marks !== null ? `${submission.marks} / 100` : 'Pending'}</p>
                        </div>
                        <div>
                          <label className="text-sm font-medium text-slate-700">Feedback:</label>
                          <p className="mt-1 text-slate-600">{submission.feedback || 'Not graded yet'}</p>
                        </div>
                      </div>
                      <div className="mt-2 text-sm text-slate-700">Submitted: {new Date(submission.submittedAt).toLocaleString()}</div>
                      {submission.originalFileName && (
                        <div className="mt-2">
                          <label className="text-sm font-medium text-slate-700">Attachment:</label>
                          <p className="mt-1 text-slate-600">{submission.originalFileName}</p>
                          <button
                            onClick={async () => {
                              try {
                                const blob = await downloadSubmissionFile(token, submission.id);
                                const url = window.URL.createObjectURL(blob);
                                const a = document.createElement('a');
                                a.href = url;
                                a.download = submission.originalFileName || `submission_${submission.id}`;
                                document.body.appendChild(a);
                                a.click();
                                window.URL.revokeObjectURL(url);
                                document.body.removeChild(a);
                              } catch (err) {
                                setError((err as Error).message);
                              }
                            }}
                            className="mt-1 rounded bg-sky-600 px-3 py-1 text-white text-sm hover:bg-sky-700 cursor-pointer"
                          >
                            Download Answer File
                          </button>
                        </div>
                      )}
                      {role === 'Teacher' && (
                        <div className="mt-3 flex gap-2">
                          <button
                            onClick={() => {
                              setEditingSubmission(submission);
                              setReviewForm({
                                marks: submission.marks || 0,
                                feedback: submission.feedback,
                                status: submission.status,
                              });
                            }}
                            className="rounded bg-sky-600 px-3 py-1 text-white text-sm hover:bg-sky-700 cursor-pointer"
                          >
                            {submission.marks !== null ? 'Re-grade' : 'Review'}
                          </button>
                          <button
                            onClick={async () => {
                              try {
                                const blob = await downloadSubmissionPdf(token, submission.id);
                                const url = window.URL.createObjectURL(blob);
                                const a = document.createElement('a');
                                a.href = url;
                                a.download = `submission_${submission.id}.pdf`;
                                document.body.appendChild(a);
                                a.click();
                                window.URL.revokeObjectURL(url);
                                document.body.removeChild(a);
                              } catch (err) {
                                setError((err as Error).message);
                              }
                            }}
                            className="rounded bg-sky-600 px-3 py-1 text-white text-sm hover:bg-sky-700 cursor-pointer"
                          >
                            Download PDF
                          </button>
                        </div>
                      )}
                    </div>
                  ))}
                </div>
              )
            ) : (
              <p className="mt-4 text-slate-600">Select an assignment to view submissions.</p>
            )}

            {editingSubmission && role === 'Teacher' && (
              <div className="mt-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Review Submission - {editingSubmission.studentName}</h3>
                <form onSubmit={handleReviewSubmission} className="space-y-4">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Marks</span>
                    <input
                      type="number"
                      min={0}
                      value={reviewForm.marks}
                      onChange={(e) => setReviewForm({ ...reviewForm, marks: Number(e.target.value) })}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Feedback</span>
                    <textarea
                      value={reviewForm.feedback}
                      onChange={(e) => setReviewForm({ ...reviewForm, feedback: e.target.value })}
                      rows={4}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Status</span>
                    <select
                      value={reviewForm.status}
                      onChange={(e) => setReviewForm({ ...reviewForm, status: e.target.value })}
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="Submitted">Submitted</option>
                      <option value="Reviewed">Reviewed</option>
                      <option value="Graded">Graded</option>
                      <option value="Rejected">Rejected</option>
                    </select>
                  </label>
                  <div className="flex gap-2">
                    <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                      Submit Review
                    </button>
                    <button
                      type="button"
                      onClick={() => {
                        setEditingSubmission(null);
                        setReviewForm({ marks: 0, feedback: '', status: 'Graded' });
                      }}
                      className="rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                    >
                      Cancel
                    </button>
                  </div>
                </form>
              </div>
            )}
          </section>
        )}

        {tab === 'my-submissions' && role === 'Student' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">My Submissions</h2>
            {mySubmissions.length === 0 ? (
              <p className="text-slate-600">No submissions yet.</p>
            ) : (
              <div className="grid gap-4">
                {mySubmissions.map((submission) => (
                  <div key={submission.id} className="rounded-xl border border-slate-200 p-4">
                    <div className="flex items-center justify-between gap-3">
                      <p className="font-semibold">{submission.assignmentTitle}</p>
                      <span className="rounded-full bg-slate-100 px-3 py-1 text-sm text-slate-700">
                        {submission.status}
                      </span>
                    </div>
                    <div className="mt-3">
                      <label className="text-sm font-medium text-slate-700">Answer:</label>
                      <p className="mt-1 text-slate-600">{submission.content}</p>
                    </div>
                    <div className="mt-3 grid grid-cols-2 gap-4">
                      <div>
                        <label className="text-sm font-medium text-slate-700">Marks:</label>
                        <p className="mt-1 text-slate-600">{submission.marks !== null ? `${submission.marks} / 100` : 'Pending'}</p>
                      </div>
                      <div>
                        <label className="text-sm font-medium text-slate-700">Feedback:</label>
                        <p className="mt-1 text-slate-600">{submission.feedback || 'Not graded yet'}</p>
                      </div>
                    </div>
                    <div className="mt-2 text-sm text-slate-700">Submitted: {new Date(submission.submittedAt).toLocaleString()}</div>
                    {submission.originalFileName && (
                      <div className="mt-2">
                        <label className="text-sm font-medium text-slate-700">Attachment:</label>
                        <p className="mt-1 text-slate-600">{submission.originalFileName}</p>
                        <button
                          onClick={async () => {
                            try {
                              const blob = await downloadSubmissionFile(token, submission.id);
                              const url = window.URL.createObjectURL(blob);
                              const a = document.createElement('a');
                              a.href = url;
                              a.download = submission.originalFileName || `submission_${submission.id}`;
                              document.body.appendChild(a);
                              a.click();
                              window.URL.revokeObjectURL(url);
                              document.body.removeChild(a);
                            } catch (err) {
                              setError((err as Error).message);
                            }
                          }}
                          className="mt-1 rounded bg-sky-600 px-3 py-1 text-white text-sm hover:bg-sky-700 cursor-pointer"
                        >
                          Download
                        </button>
                      </div>
                    )}
                    {submission.marks !== null && (
                      <div className="mt-2 text-sm text-slate-500 italic">Submission locked after grading.</div>
                    )}
                    <div className="mt-3 flex gap-2">
                      {submission.marks === null && (
                        <button
                          onClick={() => {
                            setEditingSubmission(submission);
                            setSubmissionForm({
                              content: submission.content,
                              filePath: submission.filePath,
                              originalFileName: submission.originalFileName,
                              storedFileName: submission.storedFileName,
                              contentType: submission.contentType,
                              fileSize: submission.fileSize,
                            });
                          }}
                          className="rounded bg-amber-500 px-3 py-1 text-white text-sm hover:bg-amber-600"
                        >
                          Update
                        </button>
                      )}
                      <button
                        onClick={async () => {
                          try {
                            const blob = await downloadSubmissionPdf(token, submission.id);
                            const url = window.URL.createObjectURL(blob);
                            const a = document.createElement('a');
                            a.href = url;
                            a.download = `submission_${submission.id}.pdf`;
                            document.body.appendChild(a);
                            a.click();
                            window.URL.revokeObjectURL(url);
                            document.body.removeChild(a);
                          } catch (err) {
                            setError((err as Error).message);
                          }
                        }}
                        className="rounded bg-sky-600 px-3 py-1 text-white text-sm hover:bg-sky-700 cursor-pointer"
                      >
                        Download PDF
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            )}

            {editingSubmission && role === 'Student' && (
              <div className="mt-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Update Submission</h3>
                <form onSubmit={handleUpdateSubmission} className="space-y-4">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Answer</span>
                    <textarea
                      value={submissionForm.content}
                      onChange={(e) => setSubmissionForm({ ...submissionForm, content: e.target.value })}
                      rows={4}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Upload Answer File</span>
                    <input
                      type="file"
                      accept=".pdf,.doc,.docx"
                      onChange={handleFileSelect}
                      disabled={uploadingFile}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                    <p className="mt-1 text-xs text-slate-500">Supported formats: PDF, DOC, DOCX (Maximum size: 10 MB)</p>
                  </label>
                  {selectedFile && (
                    <div className="mt-2 p-2 bg-slate-100 rounded">
                      <span className="text-sm font-medium text-slate-700">Attachment:</span>
                      <span className="ml-2 text-sm text-slate-600">{selectedFile.name}</span>
                      <button
                        type="button"
                        onClick={handleRemoveFile}
                        className="ml-2 text-xs text-red-600 hover:text-red-800 cursor-pointer"
                      >
                        Remove
                      </button>
                    </div>
                  )}
                  <div className="flex gap-2">
                    <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading || uploadingFile}>
                      {loading ? 'Updating...' : uploadingFile ? 'Uploading...' : 'Update Submission'}
                    </button>
                    <button
                      type="button"
                      onClick={() => {
                        setEditingSubmission(null);
                        setSubmissionForm({ 
                          content: '', 
                          filePath: '',
                          originalFileName: null,
                          storedFileName: null,
                          contentType: null,
                          fileSize: null,
                        });
                        setSelectedFile(null);
                      }}
                      className="rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                    >
                      Cancel
                    </button>
                  </div>
                </form>
              </div>
            )}
          </section>
        )}

        {tab === 'admin' && role === 'Admin' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">Administration</h2>
            <div className="grid gap-6 lg:grid-cols-2">
              <div className="rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Create Classroom</h3>
                <form onSubmit={handleCreateClassroom} className="space-y-4">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Name</span>
                    <input
                      value={classroomName}
                      onChange={(e) => setClassroomName(e.target.value)}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                    Create Classroom
                  </button>
                </form>
              </div>

              <div className="rounded-xl border border-slate-200 bg-slate-50 p-6">
                <h3 className="text-lg font-semibold mb-4">Create Subject</h3>
                <form onSubmit={handleCreateSubject} className="space-y-4">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Name</span>
                    <input
                      value={subjectForm.name}
                      onChange={(e) => setSubjectForm({ ...subjectForm, name: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Code</span>
                    <input
                      value={subjectForm.code}
                      onChange={(e) => setSubjectForm({ ...subjectForm, code: e.target.value })}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Description</span>
                    <textarea
                      value={subjectForm.description}
                      onChange={(e) => setSubjectForm({ ...subjectForm, description: e.target.value })}
                      rows={3}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>

                  <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                    Create Subject
                  </button>
                </form>
              </div>
            </div>

            <div className="mt-8 grid gap-6 lg:grid-cols-2">
              <div className="rounded-xl border border-slate-200 p-6">
                <h3 className="text-lg font-semibold mb-4">Classrooms</h3>
                {classrooms.length === 0 ? (
                  <p className="text-slate-600">No classrooms yet.</p>
                ) : (
                  <ul className="space-y-2">
                    {classrooms.map((classroom) => (
                      <li key={classroom.id} className="rounded-xl bg-slate-50 px-4 py-3">
                        {classroom.name}
                      </li>
                    ))}
                  </ul>
                )}
              </div>
              <div className="rounded-xl border border-slate-200 p-6">
                <h3 className="text-lg font-semibold mb-4">Subjects</h3>
                {subjects.length === 0 ? (
                  <p className="text-slate-600">No subjects yet.</p>
                ) : (
                  <ul className="space-y-2">
                    {subjects.map((subject) => (
                      <li key={subject.id} className="rounded-xl bg-slate-50 px-4 py-3">
                        {subject.name} {subject.code ? `(${subject.code})` : ''} {subject.description ? `- ${subject.description}` : ''}
                      </li>
                    ))}
                  </ul>
                )}
              </div>
            </div>

            <div className="mt-8 rounded-xl border border-slate-200 p-6">
              <h3 className="text-lg font-semibold mb-4">All Assignments</h3>
              {assignments.length === 0 ? (
                <p className="text-slate-600">No assignments yet.</p>
              ) : (
                <div className="grid gap-4 md:grid-cols-2">
                  {assignments.map((assignment) => (
                    <div key={assignment.id} className="rounded-xl border border-slate-200 p-4">
                      <h4 className="font-semibold">{assignment.title}</h4>
                      <p className="text-sm text-slate-600">{assignment.description}</p>
                      <div className="mt-2 text-sm text-slate-700">
                        <span>Subject: {assignment.subjectName}</span>
                        <span className="ml-4">Class: {assignment.classroomName}</span>
                      </div>
                      <div className="mt-1 text-sm text-slate-700">
                        <span>Created by: {assignment.createdByName}</span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </section>
        )}

        {tab === 'users' && role === 'Admin' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">User Management</h2>
            
            <div className="mb-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
              <h3 className="text-lg font-semibold mb-4">{editingUser ? 'Edit User' : 'Create User'}</h3>
              <form onSubmit={editingUser ? handleUpdateUser : handleCreateUser} className="space-y-4">
                <div className="grid gap-4 sm:grid-cols-2">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Email</span>
                    <input
                      type="email"
                      value={userForm.email}
                      onChange={(e) => setUserForm({ ...userForm, email: e.target.value })}
                      required
                      disabled={!!editingUser}
                      className="mt-1 w-full rounded border px-3 py-2 disabled:bg-slate-200"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Password</span>
                    <PasswordInput
                      value={userForm.password}
                      onChange={(value) => setUserForm({ ...userForm, password: value })}
                      required={!editingUser}
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                </div>
                <div className="grid gap-4 sm:grid-cols-2">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Full Name</span>
                    <input
                      value={userForm.fullName}
                      onChange={(e) => setUserForm({ ...userForm, fullName: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    />
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Role</span>
                    <select
                      value={userForm.role}
                      onChange={(e) => setUserForm({ ...userForm, role: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="Student">Student</option>
                      <option value="Teacher">Teacher</option>
                      <option value="Admin">Admin</option>
                    </select>
                  </label>
                </div>
                <div className="flex gap-2">
                  <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                    {editingUser ? 'Update User' : 'Create User'}
                  </button>
                  {editingUser && (
                    <button
                      type="button"
                      onClick={() => {
                        setEditingUser(null);
                        setUserForm({ email: '', password: '', fullName: '', role: 'Student' });
                      }}
                      className="rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                    >
                      Cancel
                    </button>
                  )}
                </div>
              </form>
            </div>

            <div className="mb-6 rounded-xl border border-slate-200 bg-slate-50 p-6">
              <h3 className="text-lg font-semibold mb-4">Search by Numeric ID</h3>
              <div className="flex gap-2">
                <input
                  type="text"
                  value={searchNumericId}
                  onChange={(e) => setSearchNumericId(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter') {
                      e.preventDefault();
                      handleSearchUsers();
                    }
                  }}
                  placeholder="Enter numeric ID..."
                  className="flex-1 rounded border px-3 py-2"
                />
                <button
                  onClick={handleSearchUsers}
                  className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer"
                >
                  Search
                </button>
                <button
                  onClick={handleClearSearch}
                  className="rounded bg-slate-400 px-4 py-2 text-white hover:bg-slate-500 cursor-pointer"
                >
                  Clear
                </button>
              </div>
              {error && <p className="mt-2 text-sm text-red-600">{error}</p>}
            </div>

            <div className="rounded-xl border border-slate-200 p-6">
              <h3 className="text-lg font-semibold mb-4">Teachers</h3>
              {users.filter(u => u.role === 'Teacher').length === 0 ? (
                <p className="text-slate-600">{searchNumericId ? 'No matching teachers.' : 'No teachers yet.'}</p>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full text-left">
                    <thead>
                      <tr className="border-b">
                        <th className="px-4 py-2">ID</th>
                        <th className="px-4 py-2">Name</th>
                        <th className="px-4 py-2">Email</th>
                        <th className="px-4 py-2">Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {users.filter(u => u.role === 'Teacher').map((user) => (
                        <tr key={user.id} className="border-b">
                          <td className="px-4 py-2 font-mono">{user.numericId}</td>
                          <td className="px-4 py-2">{user.fullName}</td>
                          <td className="px-4 py-2">{user.email}</td>
                          <td className="px-4 py-2">
                            <div className="flex gap-2">
                              <button
                                onClick={() => {
                                  setEditingUser(user);
                                  setUserForm({
                                    email: user.email,
                                    password: '',
                                    fullName: user.fullName,
                                    role: user.role,
                                  });
                                }}
                                className="rounded bg-amber-500 px-3 py-1 text-white text-sm hover:bg-amber-600 cursor-pointer"
                              >
                                Edit
                              </button>
                              <button
                                onClick={() => handleDeleteUser(user.id)}
                                className="rounded bg-red-500 px-3 py-1 text-white text-sm hover:bg-red-600 cursor-pointer"
                              >
                                Delete
                              </button>
                            </div>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>

            <div className="mt-6 rounded-xl border border-slate-200 p-6">
              <h3 className="text-lg font-semibold mb-4">Students</h3>
              {users.filter(u => u.role === 'Student').length === 0 ? (
                <p className="text-slate-600">{searchNumericId ? 'No matching students.' : 'No students yet.'}</p>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full text-left">
                    <thead>
                      <tr className="border-b">
                        <th className="px-4 py-2">ID</th>
                        <th className="px-4 py-2">Name</th>
                        <th className="px-4 py-2">Email</th>
                        <th className="px-4 py-2">Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {users.filter(u => u.role === 'Student').map((user) => (
                        <tr key={user.id} className="border-b">
                          <td className="px-4 py-2 font-mono">{user.numericId}</td>
                          <td className="px-4 py-2">{user.fullName}</td>
                          <td className="px-4 py-2">{user.email}</td>
                          <td className="px-4 py-2">
                            <div className="flex gap-2">
                              <button
                                onClick={() => {
                                  setEditingUser(user);
                                  setUserForm({
                                    email: user.email,
                                    password: '',
                                    fullName: user.fullName,
                                    role: user.role,
                                  });
                                }}
                                className="rounded bg-amber-500 px-3 py-1 text-white text-sm hover:bg-amber-600 cursor-pointer"
                              >
                                Edit
                              </button>
                              <button
                                onClick={() => handleDeleteUser(user.id)}
                                className="rounded bg-red-500 px-3 py-1 text-white text-sm hover:bg-red-600 cursor-pointer"
                              >
                                Delete
                              </button>
                            </div>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>

            <div className="mt-6 rounded-xl border border-slate-200 p-6">
              <h3 className="text-lg font-semibold mb-4">Admins</h3>
              {users.filter(u => u.role === 'Admin').length === 0 ? (
                <p className="text-slate-600">{searchNumericId ? 'No matching admins.' : 'No admins yet.'}</p>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full text-left">
                    <thead>
                      <tr className="border-b">
                        <th className="px-4 py-2">ID</th>
                        <th className="px-4 py-2">Name</th>
                        <th className="px-4 py-2">Email</th>
                        <th className="px-4 py-2">Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {users.filter(u => u.role === 'Admin').map((user) => (
                        <tr key={user.id} className="border-b">
                          <td className="px-4 py-2 font-mono">{user.numericId}</td>
                          <td className="px-4 py-2">{user.fullName}</td>
                          <td className="px-4 py-2">{user.email}</td>
                          <td className="px-4 py-2">
                            <div className="flex gap-2">
                              <button
                                onClick={() => {
                                  setEditingUser(user);
                                  setUserForm({
                                    email: user.email,
                                    password: '',
                                    fullName: user.fullName,
                                    role: user.role,
                                  });
                                }}
                                className="rounded bg-amber-500 px-3 py-1 text-white text-sm hover:bg-amber-600 cursor-pointer"
                              >
                                Edit
                              </button>
                              <button
                                onClick={() => handleDeleteUser(user.id)}
                                className="rounded bg-red-500 px-3 py-1 text-white text-sm hover:bg-red-600 cursor-pointer"
                              >
                                Delete
                              </button>
                            </div>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>
          </section>
        )}

        {tab === 'teacher-assignments' && role === 'Admin' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">Teacher Assignments</h2>

            <div className="mb-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
              <h3 className="text-lg font-semibold mb-4">Assign Teacher to Course + Batch</h3>
              <form onSubmit={handleCreateTeacherAssignment} className="space-y-4">
                <div className="grid gap-4 sm:grid-cols-3">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Teacher</span>
                    <select
                      value={teacherAssignmentForm.teacherId}
                      onChange={(e) => setTeacherAssignmentForm({ ...teacherAssignmentForm, teacherId: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select a teacher</option>
                      {teachers.map((teacher) => (
                        <option key={teacher.id} value={teacher.id}>
                          {teacher.fullName} ({teacher.email})
                        </option>
                      ))}
                    </select>
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Course/Subject</span>
                    <select
                      value={teacherAssignmentForm.subjectId}
                      onChange={(e) => setTeacherAssignmentForm({ ...teacherAssignmentForm, subjectId: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select a subject</option>
                      {subjects.map((subject) => (
                        <option key={subject.id} value={subject.id}>
                          {subject.name} {subject.code ? `(${subject.code})` : ''}
                        </option>
                      ))}
                    </select>
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Classroom/Batch</span>
                    <select
                      value={teacherAssignmentForm.classroomId}
                      onChange={(e) => setTeacherAssignmentForm({ ...teacherAssignmentForm, classroomId: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select a classroom</option>
                      {classrooms.map((classroom) => (
                        <option key={classroom.id} value={classroom.id}>
                          {classroom.name}
                        </option>
                      ))}
                    </select>
                  </label>
                </div>
                <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                  Create Assignment
                </button>
              </form>
            </div>

            <div className="rounded-xl border border-slate-200 p-6">
              <h3 className="text-lg font-semibold mb-4">All Teacher Assignments</h3>
              {teacherAssignments.length === 0 ? (
                <p className="text-slate-600">No teacher assignments yet.</p>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full text-left">
                    <thead>
                      <tr className="border-b">
                        <th className="px-4 py-2">Teacher</th>
                        <th className="px-4 py-2">Course</th>
                        <th className="px-4 py-2">Batch</th>
                        <th className="px-4 py-2">Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {teacherAssignments.map((ta) => (
                        <tr key={ta.assignmentId} className="border-b">
                          <td className="px-4 py-2">{ta.teacherFullName}</td>
                          <td className="px-4 py-2">{ta.subjectName}</td>
                          <td className="px-4 py-2">{ta.classroomName}</td>
                          <td className="px-4 py-2">
                            <button
                              onClick={() => handleDeleteTeacherAssignment(ta.assignmentId)}
                              className="rounded bg-red-500 px-3 py-1 text-white text-sm hover:bg-red-600 cursor-pointer"
                            >
                              Delete
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>
          </section>
        )}

        {tab === 'enrollments' && role === 'Admin' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">Student Enrollments</h2>

            <div className="mb-8 rounded-xl border border-slate-200 bg-slate-50 p-6">
              <h3 className="text-lg font-semibold mb-4">Enroll Student in Batch</h3>
              <form onSubmit={handleCreateEnrollment} className="space-y-4">
                <div className="grid gap-4 sm:grid-cols-2">
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Student</span>
                    <select
                      value={enrollmentForm.studentId}
                      onChange={(e) => setEnrollmentForm({ ...enrollmentForm, studentId: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select a student</option>
                      {users.filter(u => u.role === 'Student').map((student) => (
                        <option key={student.id} value={student.id}>
                          {student.numericId} - {student.fullName} ({student.email})
                        </option>
                      ))}
                    </select>
                  </label>
                  <label className="block">
                    <span className="text-sm font-medium text-slate-700">Classroom/Batch</span>
                    <select
                      value={enrollmentForm.classroomId}
                      onChange={(e) => setEnrollmentForm({ ...enrollmentForm, classroomId: e.target.value })}
                      required
                      className="mt-1 w-full rounded border px-3 py-2"
                    >
                      <option value="">Select a classroom</option>
                      {classrooms.map((classroom) => (
                        <option key={classroom.id} value={classroom.id}>
                          {classroom.name}
                        </option>
                      ))}
                    </select>
                  </label>
                </div>
                <button className="rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer" disabled={loading}>
                  Enroll Student
                </button>
              </form>
            </div>

            <div className="rounded-xl border border-slate-200 p-6">
              <h3 className="text-lg font-semibold mb-4">All Enrollments</h3>
              {enrollments.length === 0 ? (
                <p className="text-slate-600">No enrollments yet.</p>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full text-left">
                    <thead>
                      <tr className="border-b">
                        <th className="px-4 py-2">Student ID</th>
                        <th className="px-4 py-2">Student Name</th>
                        <th className="px-4 py-2">Classroom/Batch</th>
                        <th className="px-4 py-2">Enrolled At</th>
                        <th className="px-4 py-2">Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {enrollments.map((enrollment) => (
                        <tr key={enrollment.id} className="border-b">
                          <td className="px-4 py-2">{enrollment.studentNumericId}</td>
                          <td className="px-4 py-2">{enrollment.studentFullName}</td>
                          <td className="px-4 py-2">{enrollment.classroomName}</td>
                          <td className="px-4 py-2">{new Date(enrollment.enrolledAt).toLocaleDateString()}</td>
                          <td className="px-4 py-2">
                            <button
                              onClick={() => handleDeleteEnrollment(enrollment.id)}
                              className="rounded bg-red-500 px-3 py-1 text-white text-sm hover:bg-red-600 cursor-pointer"
                            >
                              Delete
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>
          </section>
        )}

        {tab === 'my-courses' && role === 'Teacher' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">My Authorized Courses</h2>
            {myTeacherAssignments ? (
              <div className="space-y-4">
                <div className="mb-4">
                  <p className="text-slate-600">Teacher: {myTeacherAssignments.teacherName}</p>
                </div>
                {myTeacherAssignments.assignments.length === 0 ? (
                  <p className="text-slate-600">No courses assigned to you yet.</p>
                ) : (
                  <div className="space-y-2">
                    {myTeacherAssignments.assignments.map((assignment) => (
                      <div key={assignment.assignmentId} className="rounded-lg bg-slate-50 p-4 border">
                        <h3 className="font-semibold">{assignment.subjectName}</h3>
                        <p className="text-sm text-slate-600">Code: {assignment.subjectCode || 'N/A'}</p>
                        <p className="text-sm text-slate-600">Batch: {assignment.classroomName}</p>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            ) : (
              <p className="text-slate-600">Loading...</p>
            )}
          </section>
        )}

        {tab === 'my-courses' && role === 'Student' && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">My Courses</h2>
            {myCourses ? (
              <div className="space-y-4">
                <div className="mb-4">
                  <p className="text-slate-600">Student: {myCourses.studentName}</p>
                </div>
                {myCourses.courses.length === 0 ? (
                  <p className="text-slate-600">No courses enrolled yet.</p>
                ) : (
                  <div className="space-y-2">
                    {myCourses.courses.map((course, index) => (
                      <div key={index} className="rounded-lg bg-slate-50 p-4 border">
                        <h3 className="font-semibold">{course.subjectName}</h3>
                        <p className="text-sm text-slate-600">Code: {course.subjectCode || 'N/A'}</p>
                        <p className="text-sm text-slate-600">Batch: {course.classroomName}</p>
                        <p className="text-sm text-slate-600">Teacher: {course.teacherName}</p>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            ) : (
              <p className="text-slate-600">Loading...</p>
            )}
          </section>
        )}

        {tab === 'reports' && (role === 'Admin' || role === 'Teacher') && (
          <section className="rounded-xl bg-white p-6 shadow-md">
            <h2 className="text-xl font-semibold mb-4">Reports</h2>

            <div className="mb-6">
              <label className="block mb-2">
                <span className="text-sm font-medium text-slate-700">Report Type</span>
                <select
                  value={reportType}
                  onChange={(e) => setReportType(e.target.value as 'classroom' | 'assignment')}
                  className="mt-1 w-full rounded border px-3 py-2"
                >
                  <option value="classroom">Batch/Classroom Report</option>
                  <option value="assignment">Assignment Report</option>
                </select>
              </label>
            </div>

            {reportType === 'classroom' && (
              <div className="mb-6">
                <label className="block mb-2">
                  <span className="text-sm font-medium text-slate-700">Classroom/Batch</span>
                  <select
                    value={reportClassroomId}
                    onChange={(e) => setReportClassroomId(e.target.value)}
                    className="mt-1 w-full rounded border px-3 py-2"
                  >
                    <option value="">Select classroom</option>
                    {classrooms.map((classroom) => (
                      <option key={classroom.id} value={classroom.id}>
                        {classroom.name}
                      </option>
                    ))}
                  </select>
                </label>
                <button
                  onClick={async () => {
                    if (!reportClassroomId || !token) return;
                    try {
                      const blob = await downloadClassroomReport(token, reportClassroomId);
                      const url = window.URL.createObjectURL(blob);
                      const a = document.createElement('a');
                      a.href = url;
                      a.download = `Classroom_Report_${reportClassroomId}.xlsx`;
                      document.body.appendChild(a);
                      a.click();
                      window.URL.revokeObjectURL(url);
                      document.body.removeChild(a);
                      setError('Report downloaded successfully');
                    } catch (err) {
                      setError((err as Error).message);
                    }
                  }}
                  disabled={!reportClassroomId}
                  className="mt-2 rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer disabled:bg-slate-300 disabled:cursor-not-allowed"
                >
                  Download Batch Report
                </button>
              </div>
            )}

            {reportType === 'assignment' && (
              <div className="mb-6">
                <label className="block mb-2">
                  <span className="text-sm font-medium text-slate-700">Assignment</span>
                  <select
                    value={reportAssignmentId}
                    onChange={(e) => setReportAssignmentId(e.target.value)}
                    className="mt-1 w-full rounded border px-3 py-2"
                  >
                    <option value="">Select assignment</option>
                    {assignments.map((assignment) => (
                      <option key={assignment.id} value={assignment.id}>
                        {assignment.title} ({assignment.subjectName} - {assignment.classroomName})
                      </option>
                    ))}
                  </select>
                </label>
                <button
                  onClick={async () => {
                    if (!reportAssignmentId || !token) return;
                    try {
                      const blob = await downloadAssignmentReport(token, reportAssignmentId);
                      const url = window.URL.createObjectURL(blob);
                      const a = document.createElement('a');
                      a.href = url;
                      a.download = `Assignment_Report_${reportAssignmentId}.xlsx`;
                      document.body.appendChild(a);
                      a.click();
                      window.URL.revokeObjectURL(url);
                      document.body.removeChild(a);
                      setError('Report downloaded successfully');
                    } catch (err) {
                      setError((err as Error).message);
                    }
                  }}
                  disabled={!reportAssignmentId}
                  className="mt-2 rounded bg-sky-600 px-4 py-2 text-white hover:bg-sky-700 cursor-pointer disabled:bg-slate-300 disabled:cursor-not-allowed"
                >
                  Download Assignment Report
                </button>
              </div>
            )}
          </section>
        )}
      </div>
    </main>
  );
}
