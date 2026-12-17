using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;

namespace Student_Assessment_System_with_Item_Analysis
{
    internal static class AssessmentWorkspace
    {
        internal static readonly List<AssessmentQuestion> Questions = new List<AssessmentQuestion>();
        internal static readonly List<AssessmentTest> Tests = new List<AssessmentTest>();
        internal static readonly List<AssessmentSubmission> Submissions = new List<AssessmentSubmission>();
        internal static string LastError { get; private set; }
        private static bool schemaReady;

        internal static void Refresh()
        {
            if (!schemaReady)
            {
                AppData.EnsureDatabase();
                schemaReady = true;
            }

            var questions = new List<AssessmentQuestion>();
            var tests = new List<AssessmentTest>();
            var submissions = new List<AssessmentSubmission>();
            var questionsById = new Dictionary<int, AssessmentQuestion>();
            var testsById = new Dictionary<int, AssessmentTest>();

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                string subjectId = HasColumn(connection, "subjects", "subject_id") ? "subject_id" : "id";
                string subjectName = HasColumn(connection, "subjects", "subject_name") ? "subject_name" : "name";

                using (var command = new MySqlCommand(@"SELECT q.question_id, q.subject_id, s." + subjectName + @" AS subject_name,
                    q.topic, q.points, q.question_text, q.choice_a, q.choice_b, q.choice_c, q.choice_d,
                    q.correct_answer, q.difficulty, q.cognitive_level
                    FROM questions q INNER JOIN subjects s ON s." + subjectId + @"=q.subject_id ORDER BY q.question_id", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var question = new AssessmentQuestion
                        {
                            Id = Convert.ToInt32(reader["question_id"]),
                            SubjectId = Convert.ToInt32(reader["subject_id"]),
                            Subject = Convert.ToString(reader["subject_name"]),
                            Topic = Convert.ToString(reader["topic"]),
                            Points = Math.Max(1, ReadInt(reader["points"], 1)),
                            Prompt = Convert.ToString(reader["question_text"]),
                            Choices = new[] { Convert.ToString(reader["choice_a"]), Convert.ToString(reader["choice_b"]),
                                Convert.ToString(reader["choice_c"]), Convert.ToString(reader["choice_d"]) },
                            CorrectChoice = ChoiceIndex(Convert.ToString(reader["correct_answer"])),
                            Difficulty = string.IsNullOrWhiteSpace(Convert.ToString(reader["difficulty"])) ? "Average" : Convert.ToString(reader["difficulty"]),
                            Cognitive = string.IsNullOrWhiteSpace(Convert.ToString(reader["cognitive_level"])) ? "Understand" : Convert.ToString(reader["cognitive_level"])
                        };
                        questions.Add(question);
                        questionsById[question.Id] = question;
                    }
                }

                using (var command = new MySqlCommand(@"SELECT t.test_id, t.subject_id, t.section_id, t.title, t.test_type,
                    t.passing_score, t.instructions, t.due_date, t.duration, t.status, t.randomize_questions,
                    t.randomize_choices, t.show_answers, t.allow_review, s." + subjectName + @" AS subject_name,
                    sec.section_name, sec.academic_term
                    FROM tests t INNER JOIN subjects s ON s." + subjectId + @"=t.subject_id
                    LEFT JOIN sections sec ON sec.section_id=t.section_id ORDER BY t.test_id", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int sectionId = reader["section_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["section_id"]);
                        string section = Convert.ToString(reader["section_name"]);
                        string term = Convert.ToString(reader["academic_term"]);
                        var test = new AssessmentTest
                        {
                            Id = Convert.ToInt32(reader["test_id"]),
                            SubjectId = Convert.ToInt32(reader["subject_id"]),
                            Title = Convert.ToString(reader["title"]),
                            Subject = Convert.ToString(reader["subject_name"]),
                            SectionId = sectionId,
                            Section = sectionId == 0 ? "Unassigned" : section + " | " + term,
                            Type = Convert.ToString(reader["test_type"]),
                            PassingScore = Math.Max(1, Math.Min(100, ReadInt(reader["passing_score"], 75))),
                            Instructions = Convert.ToString(reader["instructions"]),
                            DurationMinutes = Math.Max(1, ReadInt(reader["duration"], 60)),
                            Status = string.IsNullOrWhiteSpace(Convert.ToString(reader["status"])) ? "Closed" : Convert.ToString(reader["status"]),
                            RandomizeQuestions = ReadBool(reader["randomize_questions"]),
                            RandomizeChoices = ReadBool(reader["randomize_choices"]),
                            ShowAnswers = ReadBool(reader["show_answers"], true),
                            AllowReview = ReadBool(reader["allow_review"], true),
                            DueDate = reader["due_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["due_date"]),
                            Questions = new List<AssessmentQuestion>()
                        };
                        tests.Add(test);
                        testsById[test.Id] = test;
                    }
                }

                using (var command = new MySqlCommand("SELECT test_id, question_id FROM test_questions ORDER BY test_id, test_question_id", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int testId = Convert.ToInt32(reader["test_id"]);
                        int questionId = Convert.ToInt32(reader["question_id"]);
                        AssessmentTest test;
                        AssessmentQuestion question;
                        if (testsById.TryGetValue(testId, out test) && questionsById.TryGetValue(questionId, out question))
                            test.Questions.Add(question);
                    }
                }

                string userId = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                using (var command = new MySqlCommand(@"SELECT a.attempt_id, a.test_id, a.student_id, u.username,
                    a.submitted_at, a.score FROM test_attempts a INNER JOIN users u ON u." + userId + @"=a.student_id
                    ORDER BY a.submitted_at, a.attempt_id", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AssessmentTest test;
                        if (!testsById.TryGetValue(Convert.ToInt32(reader["test_id"]), out test)) continue;
                        DateTime submittedAt = reader["submitted_at"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["submitted_at"]);
                        int total = test.Questions.Sum(q => q.Points);
                        submissions.Add(new AssessmentSubmission
                        {
                            AttemptId = Convert.ToInt32(reader["attempt_id"]),
                            Test = test,
                            StudentId = Convert.ToInt32(reader["student_id"]),
                            Student = Convert.ToString(reader["username"]),
                            Score = ReadInt(reader["score"], 0),
                            Total = total,
                            SubmittedAt = submittedAt,
                            Answers = Enumerable.Repeat(-1, test.Questions.Count).ToArray(),
                            Flagged = new bool[test.Questions.Count]
                        });
                    }
                }

                var submissionsByAttempt = submissions.ToDictionary(s => s.AttemptId);
                using (var command = new MySqlCommand("SELECT attempt_id, question_id, selected_choice, is_flagged FROM student_answers", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AssessmentSubmission submission;
                        if (!submissionsByAttempt.TryGetValue(Convert.ToInt32(reader["attempt_id"]), out submission)) continue;
                        int questionIndex = submission.Test.Questions.FindIndex(q => q.Id == Convert.ToInt32(reader["question_id"]));
                        if (questionIndex < 0) continue;
                        submission.Answers[questionIndex] = reader["selected_choice"] == DBNull.Value ? -1 : ChoiceIndex(Convert.ToString(reader["selected_choice"]));
                        submission.Flagged[questionIndex] = ReadBool(reader["is_flagged"]);
                    }
                }
            }

            Questions.Clear(); Questions.AddRange(questions);
            Tests.Clear(); Tests.AddRange(tests);
            Submissions.Clear(); Submissions.AddRange(submissions);
            LastError = null;
        }

        internal static List<AssessmentQuestion> GetQuestionsForTeacher(string username)
        {
            var subjects = AppData.GetTeacherSubjects(username);
            var subjectIds = new HashSet<int>(subjects.Rows.Cast<DataRow>().Select(row => Convert.ToInt32(row["id"])));
            return Questions.Where(question => subjectIds.Contains(question.SubjectId)).ToList();
        }

        internal static List<AssessmentTest> GetTestsForTeacher(string username)
        {
            var sections = AppData.GetSections(username);
            var sectionIds = new HashSet<int>(sections.Rows.Cast<DataRow>().Select(row => Convert.ToInt32(row["id"])));
            return Tests.Where(test => sectionIds.Contains(test.SectionId)).ToList();
        }

        internal static List<AssessmentTest> GetAvailableTestsForStudent(string username)
        {
            var sections = AppData.GetSectionsForStudent(username);
            var sectionIds = new HashSet<int>(sections.Rows.Cast<DataRow>().Select(row => Convert.ToInt32(row["id"])));
            return Tests.Where(test => test.Status == "Open" && test.Questions != null && test.Questions.Count > 0 &&
                sectionIds.Contains(test.SectionId) &&
                (!test.DueDate.HasValue || test.DueDate.Value >= DateTime.Now)).ToList();
        }

        internal static List<AssessmentSubmission> GetSubmissionsForStudent(string username)
        {
            return Submissions.Where(submission => string.Equals(submission.Student, username, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(submission => submission.SubmittedAt)
                .ThenByDescending(submission => submission.AttemptId).ToList();
        }

        internal static AssessmentQuestion AddQuestion(string teacherUsername, string subject, string topic, int points,
            string prompt, string[] choices, int correctChoice, string difficulty, string cognitive)
        {
            if (choices == null || choices.Length != 4) throw new ArgumentException("A multiple-choice question needs four choices.");
            var availableSubjects = string.IsNullOrWhiteSpace(teacherUsername) ? AppData.GetSubjects() : AppData.GetTeacherSubjects(teacherUsername);
            DataRow selectedSubject = availableSubjects.AsEnumerable().FirstOrDefault(row =>
                string.Equals(Convert.ToString(row["name"]), subject, StringComparison.OrdinalIgnoreCase));
            if (selectedSubject == null) throw new InvalidOperationException("This teacher is not assigned to the selected active subject.");

            int id;
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand(@"INSERT INTO questions
                (subject_id,topic,points,question_text,choice_a,choice_b,choice_c,choice_d,correct_answer,difficulty,cognitive_level)
                VALUES (@subject,@topic,@points,@prompt,@a,@b,@c,@d,@correct,@difficulty,@cognitive)", connection))
            {
                command.Parameters.AddWithValue("@subject", Convert.ToInt32(selectedSubject["id"]));
                command.Parameters.AddWithValue("@topic", string.IsNullOrWhiteSpace(topic) ? (object)DBNull.Value : topic.Trim());
                command.Parameters.AddWithValue("@points", Math.Max(1, points));
                command.Parameters.AddWithValue("@prompt", prompt.Trim());
                command.Parameters.AddWithValue("@a", choices[0].Trim()); command.Parameters.AddWithValue("@b", choices[1].Trim());
                command.Parameters.AddWithValue("@c", choices[2].Trim()); command.Parameters.AddWithValue("@d", choices[3].Trim());
                command.Parameters.AddWithValue("@correct", ChoiceLetter(correctChoice));
                command.Parameters.AddWithValue("@difficulty", difficulty);
                command.Parameters.AddWithValue("@cognitive", cognitive);
                connection.Open();
                command.ExecuteNonQuery();
                using (var lastId = new MySqlCommand("SELECT LAST_INSERT_ID()", connection))
                    id = Convert.ToInt32(lastId.ExecuteScalar());
            }
            Refresh();
            return Questions.FirstOrDefault(question => question.Id == id);
        }

        internal static void DeleteQuestion(AssessmentQuestion question)
        {
            if (question == null) return;
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand("DELETE FROM questions WHERE question_id=@id", connection))
            {
                command.Parameters.AddWithValue("@id", question.Id);
                connection.Open();
                command.ExecuteNonQuery();
            }
            Refresh();
        }

        internal static AssessmentTest AddTest(string teacherUsername, string title, string type, int passing,
            string instructions, List<AssessmentQuestion> questions, int sectionId, int durationMinutes)
        {
            if (questions == null || questions.Count == 0) throw new ArgumentException("Select at least one question.");
            var sections = AppData.GetSections(teacherUsername);
            DataRow section = sections.AsEnumerable().FirstOrDefault(row => Convert.ToInt32(row["id"]) == sectionId);
            if (section == null) throw new InvalidOperationException("Select a section assigned to this teacher.");
            int subjectId = Convert.ToInt32(section["subject_id"]);
            if (questions.Any(question => question.SubjectId != subjectId))
                throw new InvalidOperationException("All selected questions must belong to the section's subject.");

            int testId;
            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var command = new MySqlCommand(@"INSERT INTO tests
                        (subject_id,section_id,title,test_type,passing_score,instructions,duration,status,
                         randomize_questions,randomize_choices,show_answers,allow_review)
                        VALUES (@subject,@section,@title,@type,@passing,@instructions,@duration,'Open',0,0,1,1)", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@subject", subjectId);
                        command.Parameters.AddWithValue("@section", sectionId);
                        command.Parameters.AddWithValue("@title", title.Trim());
                        command.Parameters.AddWithValue("@type", type);
                        command.Parameters.AddWithValue("@passing", Math.Max(1, Math.Min(100, passing)));
                        command.Parameters.AddWithValue("@instructions", string.IsNullOrWhiteSpace(instructions) ? (object)DBNull.Value : instructions.Trim());
                        command.Parameters.AddWithValue("@duration", Math.Max(1, durationMinutes));
                        command.ExecuteNonQuery();
                    }
                    using (var command = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction))
                        testId = Convert.ToInt32(command.ExecuteScalar());
                    foreach (var question in questions)
                    {
                        using (var command = new MySqlCommand("INSERT INTO test_questions(test_id,question_id) VALUES(@test,@question)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@test", testId);
                            command.Parameters.AddWithValue("@question", question.Id);
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }
            Refresh();
            return Tests.FirstOrDefault(test => test.Id == testId);
        }

        internal static void SetTestStatus(AssessmentTest test, string status)
        {
            if (test == null) throw new ArgumentNullException("test");
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand("UPDATE tests SET status=@status WHERE test_id=@id", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", test.Id);
                connection.Open();
                using (var exists = new MySqlCommand("SELECT COUNT(*) FROM tests WHERE test_id=@id", connection))
                {
                    exists.Parameters.AddWithValue("@id", test.Id);
                    if (Convert.ToInt32(exists.ExecuteScalar()) == 0)
                        throw new InvalidOperationException("The test record could not be found.");
                }
                command.ExecuteNonQuery();
            }
            test.Status = status;
        }

        internal static void UpdateTestSettings(AssessmentTest test, bool randomizeQuestions,
            bool randomizeChoices, bool showAnswers, bool allowReview)
        {
            if (test == null) return;
            using (var connection = DBConnection.GetConnection())
            using (var command = new MySqlCommand(@"UPDATE tests SET randomize_questions=@questions,
                randomize_choices=@choices,show_answers=@answers,allow_review=@review WHERE test_id=@id", connection))
            {
                command.Parameters.AddWithValue("@questions", randomizeQuestions);
                command.Parameters.AddWithValue("@choices", randomizeChoices);
                command.Parameters.AddWithValue("@answers", showAnswers);
                command.Parameters.AddWithValue("@review", allowReview);
                command.Parameters.AddWithValue("@id", test.Id);
                connection.Open();
                command.ExecuteNonQuery();
            }
            test.RandomizeQuestions = randomizeQuestions;
            test.RandomizeChoices = randomizeChoices;
            test.ShowAnswers = showAnswers;
            test.AllowReview = allowReview;
        }

        internal static AssessmentSubmission SubmitAttempt(AssessmentTest test, string username,
            int[] questionOrder, int[] attemptAnswers, bool[] attemptFlags)
        {
            if (test == null) throw new ArgumentNullException("test");
            var enrolledSections = AppData.GetSectionsForStudent(username);
            if (!enrolledSections.AsEnumerable().Any(row => Convert.ToInt32(row["id"]) == test.SectionId))
                throw new InvalidOperationException("This student is not enrolled in the section assigned to the test.");

            int[] answers = Enumerable.Repeat(-1, test.Questions.Count).ToArray();
            bool[] flags = new bool[test.Questions.Count];
            for (int i = 0; i < questionOrder.Length && i < attemptAnswers.Length; i++)
            {
                int originalIndex = questionOrder[i];
                if (originalIndex < 0 || originalIndex >= answers.Length) continue;
                answers[originalIndex] = attemptAnswers[i];
                flags[originalIndex] = attemptFlags != null && i < attemptFlags.Length && attemptFlags[i];
            }

            int score = 0;
            int total = test.Questions.Sum(question => question.Points);
            for (int i = 0; i < test.Questions.Count; i++)
                if (test.Questions[i].CorrectChoice >= 0 && answers[i] == test.Questions[i].CorrectChoice) score += test.Questions[i].Points;
            decimal percentage = total == 0 ? 0 : (decimal)score * 100m / total;
            string result = percentage >= test.PassingScore ? "Passed" : "Failed";
            int studentId;
            int attemptId;

            using (var connection = DBConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    string userIdColumn = HasColumn(connection, "users", "user_id") ? "user_id" : "id";
                    using (var command = new MySqlCommand("SELECT " + userIdColumn + " FROM users WHERE username=@username AND role='Student' AND status='Active' LIMIT 1", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        object value = command.ExecuteScalar();
                        if (value == null || value == DBNull.Value) throw new InvalidOperationException("The active student account could not be found.");
                        studentId = Convert.ToInt32(value);
                    }
                    using (var command = new MySqlCommand("SELECT COUNT(*) FROM tests WHERE test_id=@test AND status='Open' AND (due_date IS NULL OR due_date>=NOW())", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@test", test.Id);
                        if (Convert.ToInt32(command.ExecuteScalar()) == 0) throw new InvalidOperationException("This test is closed or past its due date.");
                    }
                    using (var command = new MySqlCommand(@"INSERT INTO test_attempts
                        (test_id,student_id,submitted_at,score,percentage,grade,result)
                        VALUES(@test,@student,@submitted,@score,@percentage,@grade,@result)", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@test", test.Id);
                        command.Parameters.AddWithValue("@student", studentId);
                        command.Parameters.AddWithValue("@submitted", DateTime.Now);
                        command.Parameters.AddWithValue("@score", score);
                        command.Parameters.AddWithValue("@percentage", percentage);
                        command.Parameters.AddWithValue("@grade", Grade(percentage));
                        command.Parameters.AddWithValue("@result", result);
                        command.ExecuteNonQuery();
                    }
                    using (var command = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction))
                        attemptId = Convert.ToInt32(command.ExecuteScalar());
                    for (int i = 0; i < test.Questions.Count; i++)
                    {
                        using (var command = new MySqlCommand(@"INSERT INTO student_answers
                            (attempt_id,question_id,selected_choice,is_flagged) VALUES(@attempt,@question,@choice,@flagged)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@attempt", attemptId);
                            command.Parameters.AddWithValue("@question", test.Questions[i].Id);
                            command.Parameters.AddWithValue("@choice", answers[i] < 0 ? (object)DBNull.Value : ChoiceLetter(answers[i]));
                            command.Parameters.AddWithValue("@flagged", flags[i]);
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }

            var submission = new AssessmentSubmission
            {
                AttemptId = attemptId, Test = test, StudentId = studentId, Student = username,
                Answers = answers, Flagged = flags, Score = score, Total = total, SubmittedAt = DateTime.Now
            };
            Submissions.Add(submission);
            return submission;
        }

        private static string Grade(decimal percentage)
        {
            return percentage >= 90 ? "A" : percentage >= 80 ? "B" : percentage >= 70 ? "C" : percentage >= 60 ? "D" : "F";
        }

        private static int ChoiceIndex(string choice)
        {
            if (string.IsNullOrWhiteSpace(choice)) return -1;
            char letter = char.ToUpperInvariant(choice.Trim()[0]);
            return letter >= 'A' && letter <= 'D' ? letter - 'A' : -1;
        }

        private static string ChoiceLetter(int index)
        {
            if (index < 0 || index > 3) return null;
            return ((char)('A' + index)).ToString();
        }

        private static bool ReadBool(object value, bool defaultValue = false)
        {
            return value == null || value == DBNull.Value ? defaultValue : Convert.ToBoolean(value);
        }

        private static int ReadInt(object value, int defaultValue)
        {
            if (value == null || value == DBNull.Value) return defaultValue;
            try { return Convert.ToInt32(Convert.ToDecimal(value)); }
            catch { return defaultValue; }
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
    }

    internal sealed class AssessmentQuestion
    {
        internal int Id { get; set; }
        internal int SubjectId { get; set; }
        internal string Subject { get; set; }
        internal string Topic { get; set; }
        internal int Points { get; set; }
        internal string Prompt { get; set; }
        internal string[] Choices { get; set; }
        internal int CorrectChoice { get; set; }
        internal string Difficulty { get; set; }
        internal string Cognitive { get; set; }
        public override string ToString() { return Prompt; }
    }

    internal sealed class AssessmentTest
    {
        internal int Id { get; set; }
        internal int SubjectId { get; set; }
        internal string Subject { get; set; }
        internal int SectionId { get; set; }
        internal string Type { get; set; }
        internal int PassingScore { get; set; }
        internal string Instructions { get; set; }
        internal List<AssessmentQuestion> Questions { get; set; }
        internal string Status { get; set; }
        internal string Section { get; set; }
        internal int DurationMinutes { get; set; }
        internal bool RandomizeQuestions { get; set; }
        internal bool RandomizeChoices { get; set; }
        internal bool ShowAnswers { get; set; }
        internal bool AllowReview { get; set; }
        internal DateTime? DueDate { get; set; }
        public override string ToString() { return Title; }
        internal string Title { get; set; }
    }

    internal sealed class AssessmentSubmission
    {
        internal int AttemptId { get; set; }
        internal AssessmentTest Test { get; set; }
        internal int StudentId { get; set; }
        internal string Student { get; set; }
        internal int[] Answers { get; set; }
        internal bool[] Flagged { get; set; }
        internal int Score { get; set; }
        internal int Total { get; set; }
        internal DateTime SubmittedAt { get; set; }
    }
}
