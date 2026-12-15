-- Create Database
CREATE DATABASE IF NOT EXISTS student_assessment_db;
USE student_assessment_db;

-- Users Table
CREATE TABLE IF NOT EXISTS users (
	id INT AUTO_INCREMENT PRIMARY KEY,
	username VARCHAR(100) NOT NULL UNIQUE,
	password VARCHAR(255) NOT NULL,
	role ENUM('Admin', 'Teacher', 'Student') NOT NULL,
	email VARCHAR(100),
	full_name VARCHAR(100),
	is_active BOOLEAN DEFAULT TRUE,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
	INDEX idx_username (username),
	INDEX idx_role (role)
);

-- Teachers Table
CREATE TABLE IF NOT EXISTS teachers (
	id INT AUTO_INCREMENT PRIMARY KEY,
	user_id INT NOT NULL UNIQUE,
	department VARCHAR(100),
	qualification VARCHAR(100),
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Students Table
CREATE TABLE IF NOT EXISTS students (
	id INT AUTO_INCREMENT PRIMARY KEY,
	user_id INT NOT NULL UNIQUE,
	grade VARCHAR(50),
	enrollment_date DATE,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
);

-- Subjects Table
CREATE TABLE IF NOT EXISTS subjects (
	id INT AUTO_INCREMENT PRIMARY KEY,
	name VARCHAR(100) NOT NULL UNIQUE,
	code VARCHAR(50),
	description TEXT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Assessments/Tests Table
CREATE TABLE IF NOT EXISTS assessments (
	id INT AUTO_INCREMENT PRIMARY KEY,
	teacher_id INT NOT NULL,
	subject_id INT NOT NULL,
	title VARCHAR(200) NOT NULL,
	description TEXT,
	total_marks INT DEFAULT 100,
	duration_minutes INT,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	due_date DATETIME,
	FOREIGN KEY (teacher_id) REFERENCES teachers(id) ON DELETE CASCADE,
	FOREIGN KEY (subject_id) REFERENCES subjects(id) ON DELETE CASCADE
);

-- Assessment Questions Table
CREATE TABLE IF NOT EXISTS assessment_questions (
	id INT AUTO_INCREMENT PRIMARY KEY,
	assessment_id INT NOT NULL,
	question_text TEXT NOT NULL,
	question_type ENUM('Multiple Choice', 'True/False', 'Short Answer', 'Essay') DEFAULT 'Multiple Choice',
	marks INT DEFAULT 1,
	correct_answer VARCHAR(500),
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (assessment_id) REFERENCES assessments(id) ON DELETE CASCADE
);

-- Student Responses/Answers Table
CREATE TABLE IF NOT EXISTS student_responses (
	id INT AUTO_INCREMENT PRIMARY KEY,
	student_id INT NOT NULL,
	assessment_id INT NOT NULL,
	question_id INT NOT NULL,
	answer_text TEXT,
	marks_obtained INT DEFAULT 0,
	submitted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (student_id) REFERENCES students(id) ON DELETE CASCADE,
	FOREIGN KEY (assessment_id) REFERENCES assessments(id) ON DELETE CASCADE,
	FOREIGN KEY (question_id) REFERENCES assessment_questions(id) ON DELETE CASCADE
);

-- Assessment Results/Item Analysis Table
CREATE TABLE IF NOT EXISTS assessment_results (
	id INT AUTO_INCREMENT PRIMARY KEY,
	student_id INT NOT NULL,
	assessment_id INT NOT NULL,
	total_marks_obtained INT,
	total_marks_possible INT DEFAULT 100,
	percentage DECIMAL(5, 2),
	item_analysis TEXT,
	submitted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
	FOREIGN KEY (student_id) REFERENCES students(id) ON DELETE CASCADE,
	FOREIGN KEY (assessment_id) REFERENCES assessments(id) ON DELETE CASCADE
);

-- Insert Demo Users
INSERT INTO users (username, password, role, email, full_name) VALUES
('admin', 'admin123', 'Admin', 'admin@school.com', 'Administrator'),
('teacher', 'teacher123', 'Teacher', 'teacher@school.com', 'John Teacher'),
('student', 'student123', 'Student', 'student@school.com', 'Jane Student');

-- Insert Demo Teacher
INSERT INTO teachers (user_id, department, qualification) VALUES
(2, 'Mathematics', 'Master of Science');

-- Insert Demo Student
INSERT INTO students (user_id, grade, enrollment_date) VALUES
(3, 'Grade 10', '2024-01-15');

-- Insert Demo Subjects
INSERT INTO subjects (name, code, description) VALUES
('Mathematics', 'MATH101', 'Basic Mathematics Course'),
('English', 'ENG101', 'English Language and Literature'),
('Science', 'SCI101', 'General Science Course');
