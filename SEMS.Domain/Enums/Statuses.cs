namespace SEMS.Domain.Enums;

public enum DocumentStatus { NotUploaded, Uploaded, PendingReview, Approved, Rejected }
public enum PaymentStatus { NotSubmitted, PendingVerification, Approved, Rejected }
public enum EnrollmentStatus { Registered, DocumentsUploaded, PaymentSubmitted, Verified, SubjectsSelected, Enrolled, Rejected }
public enum Semester { First = 1, Second = 2, Summer = 3 }
public enum NotificationType { Info, Success, Warning, Danger }
