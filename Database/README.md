# EduMetric database and recovery

## Recover a dropped database

1. Close the application on all computers. Start MySQL in XAMPP. Leave the app closed until recovery finishes. Program.Main calls AppData.EnsureDatabase and can recreate an empty database before you restore.
2. Choose **full.sql** to recover accounts, classes, questions, tests and saved results. Choose **schema.sql** only for a blank installation with no login accounts. Both create edumetric_db. Import just one.
3. Open phpMyAdmin at http://localhost/phpmyadmin/ and check that edumetric_db is absent. If it exists, stop and export it separately first. To inspect the backup alongside it, change the database name in the first two lines of a working copy to a new unused name such as edumetric_recovery. Import that copy and compare the databases before deciding which to keep. The application uses the database named in App.config.
4. From the server home page select **Import**, choose the SQL file, select UTF-8 and SQL, then click **Go**. Stop on errors. A partial import may leave tables behind.
5. Verify the counts below in the SQL tab. For a full restore, reopen the app and check a known active login, section roster and test questions.

~~~sql
USE edumetric_db;
SHOW TABLES;
SELECT (SELECT COUNT(*) FROM users) AS accounts,
       (SELECT COUNT(*) FROM student_sections) AS enrollments,
       (SELECT COUNT(*) FROM questions) AS questions,
       (SELECT COUNT(*) FROM tests) AS tests,
       (SELECT COUNT(*) FROM test_attempts) AS attempts,
       (SELECT COUNT(*) FROM student_answers) AS answers;
~~~

## How the system uses the tables

~~~mermaid
flowchart TD
    Login[Active user login] --> Role{Role}
    Role --> Admin[Admin manages users and subjects]
    Admin --> Assign[Assign teachers to subjects]
    Admin --> Enroll[Enroll students in sections]
    Role --> Teacher[Teacher builds question bank]
    Assign --> Teacher
    Teacher --> Test[Select questions and publish a test]
    Role --> Student[Student opens available tests]
    Enroll --> Student
    Test --> Student
    Student --> Submit[Submit test]
    Submit --> Attempt[Save score and individual answers]
    Attempt --> Review[Results and item analysis]
~~~

| Stage | Data and links |
| --- | --- |
| Authentication | DbAuthService finds an active users row by username, verifies the stored password with PasswordHasher and obtains or checks the role. |
| Teaching | teacher_assignments links users.user_id through teacher_id to subjects.subject_code. |
| Enrollment | sections belongs to subjects by subject_id. student_sections pairs a student_id from users with a section_id. |
| Test creation | questions stores the subject, choices, correct answer and points. tests stores subject, optional section and delivery settings. test_questions pairs test_id and question_id. |
| Submission | AssessmentWorkspace saves test_attempts for the test and student, then student_answers for each recorded question in the same transaction. Each answer links an attempt_id and question_id to a selected choice and flag. |
| Analysis | Join student_answers to test_attempts by attempt_id and questions by question_id. Filter by test_id and compare selected_choice with correct_answer. |
| Additional tables | teacher_subjects and student_subjects link users directly to subjects. activity_log records user actions. All three are preserved even though startup does not create them. |

The live schema relies on application logic for teacher_assignments, sections, student_sections and tests.section_id. Keep these links consistent when editing records manually. See schema.sql for the exact database constraints.

## Keep backups current

The full export contains personal information, password material and answer keys in an unencrypted file. Keep it outside Git and store an additional copy on protected separate storage. SHA256.txt lists the original file hashes. Compare them with PowerShell's Get-FileHash before recovery.

After important changes, close the app and use phpMyAdmin's custom SQL export for edumetric_db. Include every table, structure and data, and CREATE DATABASE / USE. Disable DROP statements. Save each export in a new dated folder and test it on a separate server. Database exports do not include MariaDB server accounts or XAMPP settings.

