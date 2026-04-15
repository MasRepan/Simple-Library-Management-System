CREATE TABLE login_table (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username NVARCHAR(100) NOT NULL UNIQUE,
    pass NVARCHAR(100) NOT NULL
);

INSERT INTO login_table (username, pass)
VALUES ('admin', 'admin123');

CREATE TABLE NewBook (
    b_id INT IDENTITY(1,1) PRIMARY KEY,
    b_name NVARCHAR(200) NOT NULL,
    b_author NVARCHAR(150) NOT NULL,
    b_publication NVARCHAR(150) NOT NULL,
    b_date DATE NOT NULL,
    b_price BIGINT NOT NULL CHECK (b_price >= 0),
    b_quantity BIGINT NOT NULL CHECK (b_quantity >= 0)
);

CREATE TABLE NewStudent (
    student_id INT IDENTITY(1,1) PRIMARY KEY,
    student_name NVARCHAR(150) NOT NULL,
    student_enroll NVARCHAR(50) NOT NULL UNIQUE,
    student_departement NVARCHAR(150) NOT NULL,
    student_semester NVARCHAR(20) NOT NULL,
    student_email NVARCHAR(150) NOT NULL,
    student_contact NVARCHAR(30) NOT NULL
);

CREATE TABLE IRBook (
    id INT IDENTITY(1,1) PRIMARY KEY,
    std_enroll NVARCHAR(50) NOT NULL,
    std_name NVARCHAR(150) NOT NULL,
    std_dep NVARCHAR(150) NOT NULL,
    std_sem NVARCHAR(20) NOT NULL,
    std_contact NVARCHAR(30) NOT NULL,
    std_email NVARCHAR(150) NOT NULL,
    book_name NVARCHAR(200) NOT NULL,
    book_issue_date DATE NOT NULL,
    book_return_date DATE NULL,

    CONSTRAINT FK_IRBook_StudentEnroll
        FOREIGN KEY (std_enroll) 
        REFERENCES NewStudent(student_enroll)
);