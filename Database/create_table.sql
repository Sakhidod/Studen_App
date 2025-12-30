CREATE DATABASE IF NOT EXISTS finalexams;
USE finalexams;

-- Table for students
CREATE TABLE IF NOT EXISTS candidates (
    id INT PRIMARY KEY,
    studentname VARCHAR(255) NOT NULL,
    grade INT NOT NULL,
    class VARCHAR(1) NOT NULL
);

-- Table for teachers (ID is usually initials)
CREATE TABLE IF NOT EXISTS teachers (
    id VARCHAR(10) PRIMARY KEY,
    tname VARCHAR(255) NOT NULL
);

-- Table for exam schedules
CREATE TABLE IF NOT EXISTS exams (
    id INT AUTO_INCREMENT PRIMARY KEY,
    committee VARCHAR(50) NOT NULL,
    subject VARCHAR(100) NOT NULL,
    candidateid INT,
    teacherid VARCHAR(10),
    FOREIGN KEY (candidateid) REFERENCES candidates(id),
    FOREIGN KEY (teacherid) REFERENCES teachers(id)
);