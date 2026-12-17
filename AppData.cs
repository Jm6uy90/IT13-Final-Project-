using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace Student_Assessment_System_with_Item_Analysis
{
    internal static class AppData
    {
        internal static void EnsureDatabase()
        {
            var builder = new MySqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["db"].ConnectionString);
            string database = builder.Database;
            builder.Database = "";
            using (var connection = new MySqlConnection(builder.ConnectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand("CREATE DATABASE IF NOT EXISTS `" + database.Replace("`", "``") + "` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci", connection))
                    command.ExecuteNonQuery();
            }

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                Execute(connection, @"CREATE TABLE IF NOT EXISTS users (
                    user_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    first_name VARCHAR(100) NOT NULL,
                    middle_name VARCHAR(100) NULL,
                    last_name VARCHAR(100) NOT NULL,
                    email VARCHAR(254) NOT NULL,
                    username VARCHAR(100) NOT NULL UNIQUE,
                    password VARCHAR(255) NOT NULL,
                    role VARCHAR(30) NOT NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'Active',
                    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS subjects (
                    subject_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    subject_name VARCHAR(150) NOT NULL UNIQUE,
                    subject_code VARCHAR(50) NOT NULL,
                    topic VARCHAR(150) NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'Active',
                    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                EnsureColumn(connection, "subjects", "topic", "VARCHAR(150) NULL");
                EnsureColumn(connection, "subjects", "status", "VARCHAR(20) NOT NULL DEFAULT 'Active'");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS teacher_assignments (
                    assignment_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    teacher_id INT NOT NULL,
                    subject_code VARCHAR(50) NOT NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'Active',
                    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE KEY uq_teacher_subject (teacher_id, subject_code)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS sections (
                    section_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    subject_id INT NOT NULL,
                    section_name VARCHAR(100) NOT NULL,
                    academic_term VARCHAR(80) NOT NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'Active',
                    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE KEY uq_section_term (subject_id, section_name, academic_term),
                    KEY idx_sections_subject (subject_id)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS student_sections (
                    enrollment_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    student_id INT NOT NULL,
                    section_id INT NOT NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'Active',
                    enrolled_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE KEY uq_student_section (student_id, section_id),
                    KEY idx_student_sections_section (section_id)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS questions (
                    question_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    subject_id INT NOT NULL,
                    topic VARCHAR(100) NULL,
                    points DECIMAL(10,2) NOT NULL DEFAULT 1,
                    question_text TEXT NOT NULL,
                    choice_a VARCHAR(255) NULL,
                    choice_b VARCHAR(255) NULL,
                    choice_c VARCHAR(255) NULL,
                    choice_d VARCHAR(255) NULL,
                    correct_answer CHAR(1) NOT NULL,
                    difficulty VARCHAR(30) NOT NULL DEFAULT 'Average',
                    cognitive_level VARCHAR(30) NOT NULL DEFAULT 'Understand',
                    KEY idx_questions_subject (subject_id),
                    KEY idx_questions_topic (topic)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                EnsureColumn(connection, "questions", "cognitive_level", "VARCHAR(30) NOT NULL DEFAULT 'Understand'");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS tests (
                    test_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    subject_id INT NOT NULL,
                    section_id INT NULL,
                    title VARCHAR(150) NOT NULL,
                    test_type VARCHAR(20) NULL,
                    passing_score DECIMAL(5,2) NOT NULL DEFAULT 75,
                    instructions TEXT NULL,
                    due_date DATETIME NULL,
                    duration INT NOT NULL DEFAULT 60,
                    status VARCHAR(20) NOT NULL DEFAULT 'Open',
                    randomize_questions TINYINT(1) NOT NULL DEFAULT 0,
                    randomize_choices TINYINT(1) NOT NULL DEFAULT 0,
                    show_answers TINYINT(1) NOT NULL DEFAULT 1,
                    allow_review TINYINT(1) NOT NULL DEFAULT 1,
                    KEY idx_tests_subject (subject_id),
                    KEY idx_tests_section (section_id),
                    KEY idx_tests_status (status)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                EnsureColumn(connection, "tests", "section_id", "INT NULL");
                EnsureColumn(connection, "tests", "due_date", "DATETIME NULL");
                EnsureColumn(connection, "tests", "duration", "INT NOT NULL DEFAULT 60");
                EnsureColumn(connection, "tests", "randomize_questions", "TINYINT(1) NOT NULL DEFAULT 0");
                EnsureColumn(connection, "tests", "randomize_choices", "TINYINT(1) NOT NULL DEFAULT 0");
                EnsureColumn(connection, "tests", "show_answers", "TINYINT(1) NOT NULL DEFAULT 1");
                EnsureColumn(connection, "tests", "allow_review", "TINYINT(1) NOT NULL DEFAULT 1");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS test_questions (
                    test_question_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    test_id INT NOT NULL,
                    question_id INT NOT NULL,
                    UNIQUE KEY uq_test_question (test_id, question_id),
                    KEY idx_test_questions_question (question_id)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS test_attempts (
                    attempt_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    test_id INT NOT NULL,
                    student_id INT NOT NULL,
                    submitted_at DATETIME NULL,
                    score DECIMAL(10,2) NOT NULL DEFAULT 0,
                    percentage DECIMAL(5,2) NOT NULL DEFAULT 0,
                    grade VARCHAR(10) NULL,
                    result VARCHAR(20) NULL,
                    KEY idx_attempts_test (test_id),
                    KEY idx_attempts_student (student_id)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
                Execute(connection, @"CREATE TABLE IF NOT EXISTS student_answers (
                    answer_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    attempt_id INT NOT NULL,
                    question_id INT NOT NULL,
                    selected_choice CHAR(1) NULL,
                    is_flagged TINYINT(1) NOT NULL DEFAULT 0,
                    UNIQUE KEY uq_attempt_question (attempt_id, question_id),
                    KEY idx_answers_question (question_id)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
            }
        }

        internal static DataTable GetUsers(string role = null, string query = null)
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                using (var command = new MySqlCommand(@"SELECT " + userIdColumn + @" AS id, first_name, middle_name, last_name,
                CONCAT_WS(' ', first_name, NULLIF(middle_name,''), last_name) AS full_name, username, email, role, status FROM users
                WHERE (@role IS NULL OR role=@role) AND (@query IS NULL OR CAST(" + userIdColumn + @" AS CHAR) LIKE @like
                    OR first_name LIKE @like OR middle_name LIKE @like OR last_name LIKE @like OR username LIKE @like OR email LIKE @like)
                ORDER BY " + userIdColumn, connection))
                {
                    command.Parameters.AddWithValue("@role", string.IsNullOrWhiteSpace(role) || role == "All" ? (object)DBNull.Value : role);
                    command.Parameters.AddWithValue("@query", string.IsNullOrWhiteSpace(query) ? (object)DBNull.Value : query);
                    command.Parameters.AddWithValue("@like", "%" + (query ?? "") + "%");
                    using (var adapter = new MySqlDataAdapter(command)) adapter.Fill(table);
                }
            }
            return table;
        }

        internal static DataTable GetTeacherAssignments()
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                using (var adapter = new MySqlDataAdapter(@"SELECT a.assignment_id AS id, a.teacher_id, a.subject_code,
                    u.role, a.status FROM teacher_assignments a
                    INNER JOIN users u ON u." + userIdColumn + @"=a.teacher_id
                    ORDER BY a.assignment_id", connection)) adapter.Fill(table);
            }
            return table;
        }

        internal static void SaveTeacherAssignment(int teacherId, string subjectCode)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                string subjectCodeColumn = HasColumn(connection, "subjects", "subject_code") ? "subject_code" : "code";
                using (var teacherCheck = new MySqlCommand("SELECT COUNT(*) FROM users WHERE " + userIdColumn + "=@id AND role='Teacher' AND status='Active'", connection))
                {
                    teacherCheck.Parameters.AddWithValue("@id", teacherId);
                    if (Convert.ToInt32(teacherCheck.ExecuteScalar()) == 0)
                        throw new InvalidOperationException("The active teacher ID could not be found.");
                }
                using (var subjectCheck = new MySqlCommand("SELECT COUNT(*) FROM subjects WHERE " + subjectCodeColumn + "=@code AND status='Active'", connection))
                {
                    subjectCheck.Parameters.AddWithValue("@code", subjectCode);
                    if (Convert.ToInt32(subjectCheck.ExecuteScalar()) == 0)
                        throw new InvalidOperationException("The active subject code could not be found.");
                }
                using (var command = new MySqlCommand("INSERT INTO teacher_assignments (teacher_id,subject_code,status) VALUES (@teacher,@subject,'Active')", connection))
                {
                    command.Parameters.AddWithValue("@teacher", teacherId);
                    command.Parameters.AddWithValue("@subject", subjectCode);
                    command.ExecuteNonQuery();
                }
            }
        }

        internal static void SetTeacherAssignmentStatus(int id, string status)
        {
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand("UPDATE teacher_assignments SET status=@status WHERE assignment_id=@id", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                    EnsureRowExists(connection, "teacher_assignments", "assignment_id", id, "The assignment record could not be found.");
                    command.ExecuteNonQuery();
            }
        }

        internal static DataTable GetTeacherSubjects(string username)
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                string subjectIdColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string subjectNameColumn = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";
                string subjectCodeColumn = HasColumn(connection, "subjects", "subject_code") ? "subject_code" : "code";
                using (var command = new MySqlCommand(@"SELECT DISTINCT s." + subjectIdColumn + @" AS id,
                    s." + subjectNameColumn + @" AS name, s." + subjectCodeColumn + @" AS code, s.topic, s.status
                    FROM teacher_assignments a
                    INNER JOIN users u ON u." + userIdColumn + @"=a.teacher_id
                    INNER JOIN subjects s ON s." + subjectCodeColumn + @"=a.subject_code
                    WHERE u.username=@username AND u.role='Teacher' AND u.status='Active'
                        AND a.status='Active' AND s.status='Active' ORDER BY s." + subjectNameColumn, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var adapter = new MySqlDataAdapter(command)) adapter.Fill(table);
                }
            }
            return table;
        }

        internal static DataTable GetSections(string teacherUsername = null)
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string subjectIdColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string subjectNameColumn = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";
                string subjectCodeColumn = HasColumn(connection, "subjects", "subject_code") ? "subject_code" : "code";
                string sql = @"SELECT DISTINCT sec.section_id AS id, sec.subject_id, sec.section_name AS name,
                    sec.academic_term AS term, sec.status, s." + subjectNameColumn + @" AS subject_name,
                    s." + subjectCodeColumn + @" AS subject_code
                    FROM sections sec INNER JOIN subjects s ON s." + subjectIdColumn + @"=sec.subject_id ";
                if (!string.IsNullOrWhiteSpace(teacherUsername))
                {
                    string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                    sql += @"INNER JOIN teacher_assignments a ON a.subject_code=s." + subjectCodeColumn + @"
                        INNER JOIN users u ON u." + userIdColumn + @"=a.teacher_id
                        WHERE u.username=@username AND u.role='Teacher' AND u.status='Active'
                            AND a.status='Active' AND sec.status='Active' AND s.status='Active' ";
                }
                sql += " ORDER BY s." + subjectNameColumn + ", sec.academic_term, sec.section_name";
                using (var command = new MySqlCommand(sql, connection))
                {
                    if (!string.IsNullOrWhiteSpace(teacherUsername)) command.Parameters.AddWithValue("@username", teacherUsername);
                    using (var adapter = new MySqlDataAdapter(command)) adapter.Fill(table);
                }
            }
            return table;
        }

        internal static DataTable GetSectionsForStudent(string username)
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                string subjectIdColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string subjectNameColumn = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";
                using (var command = new MySqlCommand(@"SELECT sec.section_id AS id, sec.subject_id,
                    sec.section_name AS name, sec.academic_term AS term, sec.status,
                    s." + subjectNameColumn + @" AS subject_name
                    FROM student_sections e
                    INNER JOIN users u ON u." + userIdColumn + @"=e.student_id
                    INNER JOIN sections sec ON sec.section_id=e.section_id
                    INNER JOIN subjects s ON s." + subjectIdColumn + @"=sec.subject_id
                    WHERE u.username=@username AND u.role='Student' AND u.status='Active'
                        AND e.status='Active' AND sec.status='Active' AND s.status='Active'
                    ORDER BY sec.academic_term DESC, sec.section_name", connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var adapter = new MySqlDataAdapter(command)) adapter.Fill(table);
                }
            }
            return table;
        }

        internal static DataTable GetSectionEnrollments()
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                string subjectIdColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string subjectNameColumn = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";
                using (var command = new MySqlCommand(@"SELECT e.enrollment_id AS id, e.student_id, e.section_id,
                    u.username, CONCAT_WS(' ',u.first_name,NULLIF(u.middle_name,''),u.last_name) AS student_name,
                    sec.section_name, sec.academic_term, s." + subjectNameColumn + @" AS subject_name, e.status
                    FROM student_sections e
                    INNER JOIN users u ON u." + userIdColumn + @"=e.student_id
                    INNER JOIN sections sec ON sec.section_id=e.section_id
                    INNER JOIN subjects s ON s." + subjectIdColumn + @"=sec.subject_id
                    WHERE u.role='Student' ORDER BY sec.academic_term DESC, sec.section_name, student_name", connection))
                    using (var adapter = new MySqlDataAdapter(command)) adapter.Fill(table);
            }
            return table;
        }

        internal static void SaveSection(string subjectCode, string sectionName, string academicTerm)
        {
            if (string.IsNullOrWhiteSpace(sectionName) || string.IsNullOrWhiteSpace(academicTerm))
                throw new ArgumentException("Enter a section name and academic term.");
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string subjectIdColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string subjectCodeColumn = HasColumn(connection, "subjects", "subject_code") ? "subject_code" : "code";
                using (var command = new MySqlCommand(@"INSERT INTO sections(subject_id,section_name,academic_term,status)
                    SELECT " + subjectIdColumn + @",@section,@term,'Active' FROM subjects
                    WHERE " + subjectCodeColumn + @"=@code AND status='Active'", connection))
                {
                    command.Parameters.AddWithValue("@section", sectionName.Trim());
                    command.Parameters.AddWithValue("@term", academicTerm.Trim());
                    command.Parameters.AddWithValue("@code", subjectCode);
                    if (command.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Select an active subject before creating a section.");
                }
            }
        }

        internal static void EnrollStudent(int studentId, int sectionId)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                using (var validate = new MySqlCommand(@"SELECT COUNT(*) FROM users u
                    CROSS JOIN sections sec WHERE u." + userIdColumn + @"=@student AND u.role='Student'
                    AND u.status='Active' AND sec.section_id=@section AND sec.status='Active'", connection))
                {
                    validate.Parameters.AddWithValue("@student", studentId);
                    validate.Parameters.AddWithValue("@section", sectionId);
                    if (Convert.ToInt32(validate.ExecuteScalar()) == 0)
                        throw new InvalidOperationException("Select an active student and section.");
                }
                using (var command = new MySqlCommand(@"INSERT INTO student_sections(student_id,section_id,status)
                    SELECT u." + userIdColumn + @",sec.section_id,'Active' FROM users u
                    CROSS JOIN sections sec WHERE u." + userIdColumn + @"=@student AND u.role='Student'
                    AND u.status='Active' AND sec.section_id=@section AND sec.status='Active'
                    ON DUPLICATE KEY UPDATE status='Active'", connection))
                {
                    command.Parameters.AddWithValue("@student", studentId);
                    command.Parameters.AddWithValue("@section", sectionId);
                    command.ExecuteNonQuery();
                }
            }
        }

        internal static void SetStudentSectionStatus(int enrollmentId, string status)
        {
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand("UPDATE student_sections SET status=@status WHERE enrollment_id=@id", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", enrollmentId);
                connection.Open();
                    EnsureRowExists(connection, "student_sections", "enrollment_id", enrollmentId, "The enrollment record could not be found.");
                    command.ExecuteNonQuery();
            }
        }

        internal static void CreateUser(string first, string middle, string last, string email, string username, string password, string role, string status)
        {
            // New demo accounts use readable passwords. Reserve the legacy hash format for existing users.
            if (string.IsNullOrWhiteSpace(password) || password.Length > 255)
                throw new ArgumentException("Enter a nonblank password of up to 255 characters.");
            if (PasswordHasher.IsLegacyHashFormat(password))
                throw new ArgumentException("This password resembles a stored password hash. Choose another password.");

            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand(@"INSERT INTO users (first_name,middle_name,last_name,email,username,password,role,status)
                VALUES (@first,@middle,@last,@email,@username,@password,@role,@status)", connection))
            {
                command.Parameters.AddWithValue("@first", first);
                command.Parameters.AddWithValue("@middle", string.IsNullOrWhiteSpace(middle) ? (object)DBNull.Value : middle);
                command.Parameters.AddWithValue("@last", last);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);
                command.Parameters.AddWithValue("@role", role);
                command.Parameters.AddWithValue("@status", status);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        internal static void SetUserStatus(int id, string status)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                using (var command = new MySqlCommand("UPDATE users SET status=@status WHERE " + userIdColumn + "=@id", connection))
                {
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@id", id);
                    EnsureRowExists(connection, "users", userIdColumn, id, "The user record could not be found.");
                    command.ExecuteNonQuery();
                }
            }
        }

        internal static DataTable GetSubjects()
        {
            var table = new DataTable();
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string idColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string nameColumn = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";
                string codeColumn = HasColumn(connection, "subjects", "subject_code") ? "subject_code" : "code";
                using (var adapter = new MySqlDataAdapter("SELECT " + idColumn + " AS id, " + nameColumn + " AS name, " + codeColumn + " AS code, topic, status FROM subjects ORDER BY " + nameColumn, connection)) adapter.Fill(table);
            }
            return table;
        }

        internal static void SaveSubject(string name, string code, string topic, string status)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string nameColumn = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";
                string codeColumn = HasColumn(connection, "subjects", "subject_code") ? "subject_code" : "code";
                using (var command = new MySqlCommand("INSERT INTO subjects(" + nameColumn + "," + codeColumn + ",topic,status) VALUES(@name,@code,@topic,@status)", connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@code", code);
                    command.Parameters.AddWithValue("@topic", string.IsNullOrWhiteSpace(topic) ? (object)DBNull.Value : topic);
                    command.Parameters.AddWithValue("@status", status);
                    command.ExecuteNonQuery();
                }
            }
        }

        internal static void SetSubjectStatus(int id, string status)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string idColumn = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                using (var command = new MySqlCommand("UPDATE subjects SET status=@status WHERE " + idColumn + "=@id", connection))
                {
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@id", id);
                    EnsureRowExists(connection, "subjects", idColumn, id, "The subject record could not be found.");
                    command.ExecuteNonQuery();
                }
            }
        }

        internal static int Count(string role = null)
        {
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand("SELECT COUNT(*) FROM users WHERE (@role IS NULL OR role=@role) AND status='Active'", connection))
            {
                command.Parameters.AddWithValue("@role", (object)role ?? DBNull.Value);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        internal static int CountSubjects()
        {
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand("SELECT COUNT(*) FROM subjects WHERE status='Active'", connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void Execute(MySqlConnection connection, string sql)
        {
            using (var command = new MySqlCommand(sql, connection)) command.ExecuteNonQuery();
        }

        private static bool HasColumn(MySqlConnection connection, string table, string column)
        {
            using (var command = new MySqlCommand(@"SELECT COUNT(*) FROM information_schema.columns
                WHERE table_schema=DATABASE() AND table_name=@table AND column_name=@column", connection))
            {
                command.Parameters.AddWithValue("@table", table);
                command.Parameters.AddWithValue("@column", column);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static void EnsureColumn(MySqlConnection connection, string table, string column, string definition)
        {
            if (HasColumn(connection, table, column)) return;
            using (var command = new MySqlCommand("ALTER TABLE `" + table + "` ADD COLUMN `" + column + "` " + definition, connection)) command.ExecuteNonQuery();
        }

        private static void EnsureRowExists(MySqlConnection connection, string table, string idColumn, int id, string message)
        {
            using (var command = new MySqlCommand("SELECT COUNT(*) FROM `" + table + "` WHERE `" + idColumn + "`=@id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                if (Convert.ToInt32(command.ExecuteScalar()) == 0) throw new InvalidOperationException(message);
            }
        }
    }

    internal static class PasswordHasher
    {
        internal static bool IsLegacyHashFormat(string value)
        {
            return value.StartsWith("PBKDF2$", StringComparison.Ordinal) && value.Split('$').Length == 4;
        }

        internal static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored) || string.IsNullOrEmpty(password)) return false;
            if (!IsLegacyHashFormat(stored)) return string.Equals(password, stored, StringComparison.Ordinal);

            string[] parts = stored.Split('$');
            int iterations;
            byte[] salt, expected;
            try
            {
                iterations = int.Parse(parts[1]);
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch { return false; }
            if (iterations < 1 || salt.Length < 8 || expected.Length == 0) return false;
            using (var derive = new System.Security.Cryptography.Rfc2898DeriveBytes(password, salt, iterations))
            {
                byte[] actual = derive.GetBytes(expected.Length);
                int diff = 0;
                for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
        }
    }
}
