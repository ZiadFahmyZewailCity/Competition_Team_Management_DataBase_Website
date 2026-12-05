
IF DB_ID('competition_team_manager') IS NULL
    CREATE DATABASE competition_team_manager;
GO
USE competition_team_manager;
GO

IF OBJECT_ID('[User]', 'U') IS NULL
CREATE TABLE [User] (
    UserID INT PRIMARY KEY,
    Username VARCHAR(50) UNIQUE,
    First_Name VARCHAR(50) NOT NULL,
    Last_Name VARCHAR(50) NOT NULL,
    Password_ VARCHAR(50) NOT NULL,
    IsActive BIT,
    Enrollment_Year INT,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Major VARCHAR(50),
    Join_Day INT, Join_Month INT, Join_year INT
);

IF OBJECT_ID('[Admin]', 'U') IS NULL
CREATE TABLE [Admin] (
    UserID INT PRIMARY KEY,
    Appointment_Date DATE,
    Admin_Leave_Date DATE,
    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);

IF OBJECT_ID('[MEMBER]', 'U') IS NULL
CREATE TABLE [MEMBER] (
    UserID INT PRIMARY KEY,
    Team_join_date DATE,
    Leave_Date DATE,
    FOREIGN KEY (UserID) REFERENCES [User](UserID)
);

IF OBJECT_ID('[TEAM]', 'U') IS NULL
CREATE TABLE [TEAM] (
    Team_ID INT PRIMARY KEY,
    Team_Name VARCHAR(100) NOT NULL,
    Team_Mission VARCHAR(MAX),
    Team_Vision VARCHAR(MAX),
    Address VARCHAR(255),
    Email VARCHAR(100),
    Phone VARCHAR(50)
);

IF OBJECT_ID('SUBTEAM', 'U') IS NULL
CREATE TABLE SUBTEAM (
    Subteam_ID INT PRIMARY KEY,
    Subteam_Name VARCHAR(100) NOT NULL,
    Subteam_Description TEXT,
    Team_ID INT NOT NULL,
    FOREIGN KEY (Team_ID) REFERENCES TEAM(Team_ID)
);

IF OBJECT_ID('PROJECT', 'U') IS NULL
CREATE TABLE PROJECT (
    Project_ID INT PRIMARY KEY,
    Project_Name VARCHAR(150) NOT NULL,
    Project_Status VARCHAR(30),
    P_Start_Date_Day INT, P_Start_Date_Month INT, P_Start_Date_Year INT,
    Project_IsVisible BIT DEFAULT 1
);

IF OBJECT_ID('TASK', 'U') IS NULL
CREATE TABLE TASK (
    Task_ID INT PRIMARY KEY,
    Task_Title VARCHAR(150) NOT NULL,
    Task_Description TEXT,
    Task_Deliverables TEXT,
    Task_Status VARCHAR(30),
    Task_Priority VARCHAR(20),
    T_Start_Date_Day INT, T_Start_Date_Month INT, T_Start_Date_Year INT,
    T_Due_Date_Day INT, T_Due_Date_Month INT,
    Project_ID INT NOT NULL,
    Subteam_ID INT NOT NULL,
    Lead_Member_ID INT,
    FOREIGN KEY (Project_ID) REFERENCES PROJECT(Project_ID),
    FOREIGN KEY (Subteam_ID) REFERENCES SUBTEAM(Subteam_ID),
    FOREIGN KEY (Lead_Member_ID) REFERENCES MEMBER(UserID)
);

IF OBJECT_ID('DOCUMENT', 'U') IS NULL
CREATE TABLE DOCUMENT (
    Document_ID INT PRIMARY KEY,
    Document_Filename VARCHAR(255) NOT NULL,
    Document_FilePath VARCHAR(500),
    Document_Type VARCHAR(50),
    Document_Fileformat VARCHAR(20),
    D_Upload_Date_Day INT, D_Upload_Date_Month INT, D_Upload_Date_Year INT,
    [User_ID] INT NOT NULL,
    FOREIGN KEY ([User_ID]) REFERENCES [User](UserID)
);

IF OBJECT_ID('EVENT', 'U') IS NULL
CREATE TABLE EVENT (
    Event_ID INT PRIMARY KEY,
    Event_Title VARCHAR(150) NOT NULL,
    Event_Description TEXT,
    Event_Date_Day INT, Event_Date_Month INT, Event_Date_Year INT,
    Member_ID INT,
    Admin_ID INT,
    FOREIGN KEY (Member_ID) REFERENCES MEMBER(UserID),
    FOREIGN KEY (Admin_ID) REFERENCES [Admin](UserID)
);

IF OBJECT_ID('[TIMELINE]', 'U') IS NULL
CREATE TABLE [TIMELINE] (
    timeLine_ID INT PRIMARY KEY,
    title VARCHAR(500) NOT NULL,
    DESCRIPTION_ VARCHAR(MAX),
    isVisible BIT NOT NULL DEFAULT 1,
    member_ID INT,
    Admin_ID INT,
    FOREIGN KEY (member_ID) REFERENCES [MEMBER](UserID),
    FOREIGN KEY (Admin_ID) REFERENCES [Admin](UserID)
);

IF OBJECT_ID('[MILESTONE]', 'U') IS NULL
CREATE TABLE [MILESTONE] (
    mileStone_ID INT PRIMARY KEY,
    title VARCHAR(500) NOT NULL,
    status_ VARCHAR(250) NOT NULL,
    target_date DATE,
    DESCRIPTION_ VARCHAR(MAX),
    Admin_ID INT NOT NULL,
    FOREIGN KEY (Admin_ID) REFERENCES [Admin](UserID)
);

IF OBJECT_ID('[DISCUSSION_PAGE]', 'U') IS NULL
CREATE TABLE [DISCUSSION_PAGE] (
    page_ID INT PRIMARY KEY,
    title VARCHAR(500) NOT NULL,
    topic VARCHAR(MAX) NOT NULL,
    creation_date DATE,
    User_ID INT,
    FOREIGN KEY (User_ID) REFERENCES [User](UserID)
);

IF OBJECT_ID('[MESSAGE]', 'U') IS NULL
CREATE TABLE [MESSAGE] (
    msg_ID INT PRIMARY KEY,
    Content VARCHAR(MAX) NOT NULL,
    post_date DATE,
    User_ID INT NOT NULL,
    Page_ID INT NOT NULL,
    FOREIGN KEY (User_ID) REFERENCES [User](UserID),
    FOREIGN KEY (Page_ID) REFERENCES [DISCUSSION_PAGE](page_ID)
);

IF OBJECT_ID('[FEEDBACK]', 'U') IS NULL
CREATE TABLE [FEEDBACK] (
    Feedback_ID INT PRIMARY KEY,
    Comment VARCHAR(MAX),
    Rating INT,
    feedback_date DATE,
    UserID INT,
    Document_ID INT,
    FOREIGN KEY (UserID) REFERENCES [MEMBER](UserID),
    FOREIGN KEY (Document_ID) REFERENCES [DOCUMENT](Document_ID)
);

IF OBJECT_ID('[ASSISTANCE_REQUEST]', 'U') IS NULL
CREATE TABLE [ASSISTANCE_REQUEST] (
    Request_ID INT PRIMARY KEY,
    Title VARCHAR(500),
    Status VARCHAR(100),
    feedback_date DATE,
    Description VARCHAR(MAX),
    UserID INT,
    FOREIGN KEY (UserID) REFERENCES [MEMBER](UserID)
);

IF OBJECT_ID('[ACHIEVEMENT]', 'U') IS NULL
CREATE TABLE [ACHIEVEMENT] (
    Achievement_ID INT PRIMARY KEY,
    Category VARCHAR(255),
    Rank VARCHAR(255),
    Title VARCHAR(500),
    Description VARCHAR(MAX),
    Achievement_date DATE,
    IsVisible BIT DEFAULT 1,
    Team_ID INT,
    FOREIGN KEY (Team_ID) REFERENCES [TEAM](Team_ID)
);

IF OBJECT_ID('[SPONSOR]', 'U') IS NULL
CREATE TABLE [SPONSOR] (
    Sponsor_ID INT PRIMARY KEY,
    Sponsor_Name VARCHAR(255),
    Sponsor_Type VARCHAR(100),
    Sponsor_Logo VARCHAR(500),
    Email VARCHAR(255),
    Phone VARCHAR(20),
    Sponsor_Description VARCHAR(MAX),
    Team_ID INT,
    FOREIGN KEY (Team_ID) REFERENCES [TEAM](Team_ID)
);

IF OBJECT_ID('[SPONSOR_CONTRIBUTION]', 'U') IS NULL
CREATE TABLE [SPONSOR_CONTRIBUTION] (
    Sponsor_ID INT,
    Contract_Details VARCHAR(255),
    PRIMARY KEY (Sponsor_ID, Contract_Details),
    FOREIGN KEY (Sponsor_ID) REFERENCES [SPONSOR](Sponsor_ID)
);

-- 3. جداول الربط
IF OBJECT_ID('SUBTEAM_WORKS_ON_PROJECT', 'U') IS NULL
CREATE TABLE SUBTEAM_WORKS_ON_PROJECT (
    Subteam_ID INT NOT NULL,
    Project_ID INT NOT NULL,
    PRIMARY KEY (Subteam_ID, Project_ID),
    FOREIGN KEY (Subteam_ID) REFERENCES SUBTEAM(Subteam_ID),
    FOREIGN KEY (Project_ID) REFERENCES PROJECT(Project_ID)
);

IF OBJECT_ID('[BELONGS_TO]', 'U') IS NULL
CREATE TABLE [BELONGS_TO] (
    Subteam_ID INT NOT NULL,
    Member_ID INT NOT NULL,
    PRIMARY KEY (Subteam_ID, Member_ID),
    FOREIGN KEY (Subteam_ID) REFERENCES [SUBTEAM](Subteam_ID),
    FOREIGN KEY (Member_ID) REFERENCES [MEMBER](UserID)
);

IF OBJECT_ID('[ATTACHED_TO]', 'U') IS NULL
CREATE TABLE [ATTACHED_TO] (
    Project_ID INT NOT NULL,
    Document_ID INT NOT NULL,
    PRIMARY KEY (Project_ID, Document_ID),
    FOREIGN KEY (Project_ID) REFERENCES [PROJECT](Project_ID),
    FOREIGN KEY (Document_ID) REFERENCES [DOCUMENT](Document_ID)
);

IF OBJECT_ID('MEMBER_WORKS_ON_TASK', 'U') IS NULL
CREATE TABLE MEMBER_WORKS_ON_TASK (
    Member_ID INT NOT NULL,
    Task_ID INT NOT NULL,
    PRIMARY KEY (Member_ID, Task_ID),
    FOREIGN KEY (Member_ID) REFERENCES MEMBER(UserID),
    FOREIGN KEY (Task_ID) REFERENCES TASK(Task_ID)
);

IF OBJECT_ID('LEADS_SUBTEAM', 'U') IS NULL
CREATE TABLE LEADS_SUBTEAM (
    Subteam_ID INT NOT NULL,
    Member_ID INT NOT NULL,
    PRIMARY KEY (Subteam_ID, Member_ID),
    FOREIGN KEY (Subteam_ID) REFERENCES SUBTEAM(Subteam_ID),
    FOREIGN KEY (Member_ID) REFERENCES MEMBER(UserID)
);

IF OBJECT_ID('TASK_DOCUMENT', 'U') IS NULL
CREATE TABLE TASK_DOCUMENT (
    Task_ID INT NOT NULL,
    Document_ID INT NOT NULL,
    PRIMARY KEY (Task_ID, Document_ID),
    FOREIGN KEY (Task_ID) REFERENCES TASK(Task_ID),
    FOREIGN KEY (Document_ID) REFERENCES DOCUMENT(Document_ID)
);

IF OBJECT_ID('[MILESTONE_PROJECT]', 'U') IS NULL
CREATE TABLE [MILESTONE_PROJECT] (
    mileStone_ID INT NOT NULL,
    Project_ID INT NOT NULL,
    PRIMARY KEY (mileStone_ID, Project_ID),
    FOREIGN KEY (mileStone_ID) REFERENCES [MILESTONE](mileStone_ID),
    FOREIGN KEY (Project_ID) REFERENCES [PROJECT](Project_ID)
);

IF OBJECT_ID('[TIMELINE_EVENT]', 'U') IS NULL
CREATE TABLE [TIMELINE_EVENT] (
    timeLine_ID INT NOT NULL,
    Event_ID INT NOT NULL,
    PRIMARY KEY (timeLine_ID, Event_ID),
    FOREIGN KEY (timeLine_ID) REFERENCES [TIMELINE](timeLine_ID),
    FOREIGN KEY (Event_ID) REFERENCES [EVENT](Event_ID)
);

IF OBJECT_ID('[TIMELINE_MILESTONE]', 'U') IS NULL
CREATE TABLE [TIMELINE_MILESTONE] (
    timeLine_ID INT NOT NULL,
    mileStone_ID INT NOT NULL,
    PRIMARY KEY (timeLine_ID, mileStone_ID),
    FOREIGN KEY (timeLine_ID) REFERENCES [TIMELINE](timeLine_ID),
    FOREIGN KEY (mileStone_ID) REFERENCES [MILESTONE](mileStone_ID)
);

IF OBJECT_ID('[SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE]', 'U') IS NULL
CREATE TABLE [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (
    Subteam_ID INT NOT NULL,
    page_ID INT NOT NULL,
    PRIMARY KEY (Subteam_ID, page_ID),
    FOREIGN KEY (Subteam_ID) REFERENCES [SUBTEAM](Subteam_ID),
    FOREIGN KEY (page_ID) REFERENCES [DISCUSSION_PAGE](page_ID)
);
GO

-- 4. إدخال بيانات تجريبية جاهزة
IF NOT EXISTS (SELECT 1 FROM [TEAM] WHERE Team_ID = 1)
    INSERT INTO [TEAM] VALUES (1, 'Guardians of Galaxy', 'Build winning robotics', 'Lead engineering innovation', 'Cairo', 'team@example.com', '01000000000');

IF NOT EXISTS (SELECT 1 FROM [User] WHERE UserID = 1)
BEGIN
    INSERT INTO [User] VALUES (1, 'admin1', 'Ahmed', 'Ali', '1234', 1, 2023, 'ahmed@example.com', 'Mechatronics', 1, 10, 2025);
    INSERT INTO [User] VALUES (2, 'khadija', 'Khadija', 'Mohamed', '1234', 1, 2024, 'khadija@example.com', 'Computer Engineering', 15, 10, 2025);
    INSERT INTO [User] VALUES (3, 'sara', 'Sara', 'Hassan', '1234', 1, 2024, 'sara@example.com', 'Electronics', 20, 10, 2025);

    INSERT INTO [Admin] VALUES (1, '2025-10-01', NULL);
    INSERT INTO [MEMBER] VALUES (2, '2025-10-15', NULL);
    INSERT INTO [MEMBER] VALUES (3, '2025-10-20', NULL);

    INSERT INTO SUBTEAM VALUES (1, 'Software & Web', 'Responsible for control systems and team website', 1);
    INSERT INTO LEADS_SUBTEAM VALUES (1, 2);
    INSERT INTO [BELONGS_TO] VALUES (1, 2), (1, 3);

    INSERT INTO PROJECT VALUES (1, 'Autonomous Rover 2026', 'In Progress', 1, 11, 2026, 1);
    INSERT INTO SUBTEAM_WORKS_ON_PROJECT VALUES (1, 1);

    INSERT INTO TASK VALUES (1, 'Database Integration', 'Connect Razor Pages to SQL Server', '4 Working Pages + PR', 'In Progress', 'High', 1, 12, 2026, 15, 12, 1, 1, 2);
    INSERT INTO TASK VALUES (2, 'UI Testing & Validation', 'Test forms and SQL inserts', 'Test Report', 'Pending', 'Medium', 2, 12, 2026, 20, 12, 1, 1, 2);

    INSERT INTO MEMBER_WORKS_ON_TASK VALUES (2, 1), (3, 2);

    INSERT INTO DOCUMENT VALUES (1, 'Schema_Draft.pdf', '/submissions/Schema_Draft.pdf', 'Submission', 'pdf', 3, 12, 2026, 2);
    INSERT INTO TASK_DOCUMENT VALUES (1, 1);
    INSERT INTO [FEEDBACK] VALUES (1, 'Great structure, ready for integration.', 5, '2026-12-04', 2, 1);

    INSERT INTO [ASSISTANCE_REQUEST] VALUES (1, 'SQL Connection String Setup', 'Resolved', '2026-12-04', 'Need server name configuration', 2);
END
GO