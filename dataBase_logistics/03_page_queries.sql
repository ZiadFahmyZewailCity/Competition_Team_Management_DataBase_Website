USE competition_team_manager;
GO

-- ============================================================
-- COMPETITION TEAM MANAGER - ALL PAGE SQL QUERIES (FROM DB_class.cs)
-- ============================================================


--****Sign In Page****

/*
// SQL Retrieval Query
// Gets the active user, their saved password hash and role (the password is checked in C#)
*/
SELECT U.UserID, U.Username, U.First_Name, U.Last_Name, U.Password_,
    CASE
        WHEN A.UserID IS NOT NULL THEN 'Admin'
        WHEN EXISTS (SELECT 1 FROM [LEADS_SUBTEAM] L WHERE L.Member_ID = U.UserID) THEN 'Subteam Lead'
        WHEN M.UserID IS NOT NULL THEN 'Member'
        ELSE 'Unknown'
    END AS UserRole
FROM [User] U
LEFT JOIN [Admin]  A ON U.UserID = A.UserID
LEFT JOIN [MEMBER] M ON U.UserID = M.UserID
WHERE U.Username = @Username AND U.IsActive = 1;


// ****Welcome & Contact Us Pages****

/*
// SQL Retrieval Query
// Returns the team name, mission, vision, and contact information for the Welcome/Home page
*/
SELECT Team_Name, Team_Mission, Team_Vision, Address, Email, Phone
FROM [TEAM];



// ****Team Members Page****

/*
// SQL Retrieval Query
// Returns all active team members with aggregated subteams and visible projects, filtered by name or subteam
*/
SELECT
    U.UserID,
    U.First_Name,
    U.Last_Name,
    ISNULL(STRING_AGG(S.Subteam_Name, ', '), 'Unassigned') AS Subteam_Name,
    ISNULL((
        SELECT STRING_AGG(P.Project_Name, ', ')
        FROM [PROJECT] P
        WHERE P.Project_IsVisible = 1
          AND P.Project_ID IN (
              SELECT W.Project_ID
              FROM [BELONGS_TO] B2
              JOIN [SUBTEAM_WORKS_ON_PROJECT] W ON B2.Subteam_ID = W.Subteam_ID
              WHERE B2.Member_ID = U.UserID)
    ), 'None') AS Projects
FROM [User] U
JOIN [MEMBER] M          ON U.UserID     = M.UserID
LEFT JOIN [BELONGS_TO] B ON M.UserID     = B.Member_ID
LEFT JOIN [SUBTEAM] S    ON B.Subteam_ID = S.Subteam_ID
WHERE U.IsActive = 1
  AND (
        @SearchTerm = ''
     OR (@SearchBy = 'name'
         AND (U.First_Name + ' ' + U.Last_Name) LIKE '%' + @SearchTerm + '%')
     OR (@SearchBy = 'subteam'
         AND S.Subteam_Name LIKE '%' + @SearchTerm + '%')
  )
GROUP BY U.UserID, U.First_Name, U.Last_Name
ORDER BY U.First_Name, U.Last_Name;


// ****Subteams & Subteam Details Pages****

/*
// SQL Retrieval Query
// Returns all subteam IDs and names ordered alphabetically for Admin views and dropdowns
*/
SELECT
    Subteam_ID,
    Subteam_Name
FROM [SUBTEAM]
ORDER BY Subteam_Name;

/*
// SQL Retrieval Query
// Returns all subteams led by a specific Subteam Lead
*/
SELECT
    S.Subteam_ID,
    S.Subteam_Name
FROM [LEADS_SUBTEAM] L
JOIN [SUBTEAM] S
    ON L.Subteam_ID = S.Subteam_ID
WHERE L.Member_ID = @Member_ID;

/*
// SQL Retrieval Query
// Returns all subteams with descriptions and comma-separated lead names for the Subteams overview page
*/
SELECT
    S.Subteam_ID,
    S.Subteam_Name,
    S.Subteam_Description,
    (
        SELECT STRING_AGG(CONCAT(U.First_Name, ' ', U.Last_Name), ', ')
        FROM [LEADS_SUBTEAM] L
        JOIN [User] U
            ON U.UserID = L.Member_ID
        WHERE L.Subteam_ID = S.Subteam_ID
          AND U.IsActive = 1
    ) AS LeadNames
FROM [SUBTEAM] S
ORDER BY S.Subteam_Name;

/*
// SQL Retrieval Query
// Returns a single subteam's details and parent team name for the Subteam detail page
*/
SELECT
    S.Subteam_ID,
    S.Subteam_Name,
    S.Subteam_Description,
    T.Team_Name
FROM [SUBTEAM] S
JOIN [TEAM] T
    ON S.Team_ID = T.Team_ID
WHERE S.Subteam_ID = @Subteam_ID;

/*
// SQL Retrieval Query
// Returns active subteam leads for a specific subteam
*/
SELECT
    U.UserID,
    U.First_Name,
    U.Last_Name,
    U.Email
FROM [LEADS_SUBTEAM] L
JOIN [User] U
    ON L.Member_ID = U.UserID
WHERE L.Subteam_ID = @Subteam_ID
  AND U.IsActive = 1;

/*
// SQL Retrieval Query
// Returns all active members belonging to a specific subteam along with their role (Subteam Lead or Member)
*/
SELECT
    U.UserID,
    U.First_Name,
    U.Last_Name,
    U.Email,
    M.Team_join_date,
    CASE
        WHEN EXISTS
        (
            SELECT 1
            FROM [LEADS_SUBTEAM] L
            WHERE L.Subteam_ID = B.Subteam_ID
              AND L.Member_ID = B.Member_ID
        )
        THEN 'Subteam Lead'
        ELSE 'Member'
    END AS Member_Role
FROM [BELONGS_TO] B
JOIN [MEMBER] M
    ON B.Member_ID = M.UserID
JOIN [User] U
    ON M.UserID = U.UserID
WHERE B.Subteam_ID = @Subteam_ID
  AND U.IsActive = 1
ORDER BY U.First_Name, U.Last_Name;

/*
// SQL Retrieval Query
// Returns all discussion pages associated with a specific subteam
*/
SELECT
    DP.page_ID,
    DP.title,
    DP.topic,
    DP.creation_date,
    CONCAT(U.First_Name, ' ', U.Last_Name) AS CreatedBy
FROM [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP
JOIN [DISCUSSION_PAGE] DP
    ON SADP.page_ID = DP.page_ID
JOIN [User] U
    ON DP.User_ID = U.UserID
WHERE SADP.Subteam_ID = @Subteam_ID
ORDER BY DP.creation_date DESC;

/*
// SQL Retrieval Query
// Returns upcoming events created by the lead(s) of a specific subteam
*/
SELECT DISTINCT
    E.Event_ID,
    E.Event_Title,
    E.Event_Description,
    E.Event_Date_Day,
    E.Event_Date_Month,
    E.Event_Date_Year,
    CONCAT(U.First_Name, ' ', U.Last_Name) AS CreatedBy
FROM [EVENT] E
JOIN [LEADS_SUBTEAM] L
    ON E.Member_ID = L.Member_ID
JOIN [User] U
    ON E.Member_ID = U.UserID
WHERE L.Subteam_ID = @Subteam_ID
  AND E.Event_Date_Year IS NOT NULL
  AND E.Event_Date_Month IS NOT NULL
  AND E.Event_Date_Day IS NOT NULL
  AND TRY_CONVERT(
        DATE,
        CONCAT(
            E.Event_Date_Year, '-',
            E.Event_Date_Month, '-',
            E.Event_Date_Day
        )
      ) >= CAST(GETDATE() AS DATE)
ORDER BY
    E.Event_Date_Year,
    E.Event_Date_Month,
    E.Event_Date_Day;

/*
// SQL Retrieval Query
// Returns all documents attached to projects worked on by a specific subteam
*/
SELECT DISTINCT
    D.Document_ID,
    D.Document_Filename AS Filename,
    D.Document_FilePath AS FilePath,
    D.Document_Type AS Type,
    D.Document_Fileformat AS Fileformat,
    D.D_Upload_Date_Day,
    D.D_Upload_Date_Month,
    D.D_Upload_Date_Year,
    P.Project_Name,
    CONCAT(U.First_Name, ' ', U.Last_Name) AS UploadedBy
FROM [SUBTEAM_WORKS_ON_PROJECT] SWP
JOIN [PROJECT] P
    ON SWP.Project_ID = P.Project_ID
JOIN [ATTACHED_TO] A
    ON P.Project_ID = A.Project_ID
JOIN [DOCUMENT] D
    ON A.Document_ID = D.Document_ID
JOIN [User] U
    ON D.User_ID = U.UserID
WHERE SWP.Subteam_ID = @Subteam_ID
ORDER BY
    D.D_Upload_Date_Year DESC,
    D.D_Upload_Date_Month DESC,
    D.D_Upload_Date_Day DESC;


// ****Subteam Views Members & SubTeam Lead****

/*
// SQL Retrieval Query
// Returns active members not currently belonging to a specific subteam for the Add Member dropdown
*/
SELECT
    U.UserID,
    U.First_Name,
    U.Last_Name,
    U.Email
FROM [MEMBER] M
JOIN [User] U
    ON M.UserID = U.UserID
WHERE U.IsActive = 1
  AND NOT EXISTS (
      SELECT 1
      FROM [BELONGS_TO] B
      WHERE B.Subteam_ID = @Subteam_ID
        AND B.Member_ID = M.UserID
  )
ORDER BY U.First_Name, U.Last_Name;

/*
// SQL Insert Query
// Adds an existing member to a subteam if they are not already assigned to it
*/
IF NOT EXISTS (
    SELECT 1
    FROM [BELONGS_TO]
    WHERE Subteam_ID = @Subteam_ID
      AND Member_ID = @Member_ID
)
BEGIN
    INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
    VALUES (@Subteam_ID, @Member_ID);

    SELECT 1;
END
ELSE
BEGIN
    SELECT 0;
END;

/*
// SQL Delete Query
// Removes a member from a subteam (and revokes lead role if applicable) atomically
*/
BEGIN TRANSACTION;

DELETE FROM [LEADS_SUBTEAM]
WHERE Subteam_ID = @Subteam_ID
  AND Member_ID = @Member_ID;

DELETE FROM [BELONGS_TO]
WHERE Subteam_ID = @Subteam_ID
  AND Member_ID = @Member_ID;

COMMIT TRANSACTION;


// ****Subteam Leads Management (Admin)****

/*
// SQL Retrieval Query
// Returns all subteams along with their assigned lead details for the Admin Subteam Leads page
*/
SELECT
    S.Subteam_ID,
    S.Subteam_Name,
    U.UserID AS Member_ID,
    U.First_Name + ' ' + U.Last_Name AS LeadName,
    U.Email
FROM [SUBTEAM] S
LEFT JOIN [LEADS_SUBTEAM] L ON S.Subteam_ID = L.Subteam_ID
LEFT JOIN [User] U          ON L.Member_ID  = U.UserID AND U.IsActive = 1
ORDER BY S.Subteam_Name ASC;

/*
// SQL Retrieval Query
// Returns detailed lead information (major, join date, active status) for a specific subteam
*/
SELECT
    U.UserID,
    U.First_Name + ' ' + U.Last_Name AS FullName,
    U.Email,
    ISNULL(U.Major, '') AS Major,
    M.Team_join_date,
    ISNULL(U.IsActive, 1) AS IsActive
FROM [LEADS_SUBTEAM] L
JOIN [User] U          ON L.Member_ID = U.UserID
LEFT JOIN [MEMBER] M   ON U.UserID    = M.UserID
WHERE L.Subteam_ID = @SubteamID
  AND U.IsActive = 1
ORDER BY U.First_Name ASC, U.Last_Name ASC;

/*
// SQL Insert/Update Query
// Assigns or replaces a subteam's lead (ensuring active member and BELONGS_TO membership) atomically
*/
BEGIN TRANSACTION;

SET NOCOUNT ON;
IF EXISTS (SELECT 1 FROM [MEMBER] M
           JOIN [User] U ON U.UserID = M.UserID
           WHERE M.UserID = @MemberID AND U.IsActive = 1)
   AND EXISTS (SELECT 1 FROM [SUBTEAM] WHERE Subteam_ID = @SubteamID)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [BELONGS_TO]
                   WHERE Subteam_ID = @SubteamID AND Member_ID = @MemberID)
        INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
        VALUES (@SubteamID, @MemberID);

    DELETE FROM [LEADS_SUBTEAM] WHERE Subteam_ID = @SubteamID;

    INSERT INTO [LEADS_SUBTEAM] (Subteam_ID, Member_ID)
    VALUES (@SubteamID, @MemberID);

    SELECT 1;
END
ELSE
    SELECT 0;

COMMIT TRANSACTION;

/*
// SQL Delete Query
// Removes a subteam lead assignment from a subteam
*/
DELETE FROM [LEADS_SUBTEAM]
WHERE Subteam_ID = @SubteamID
  AND Member_ID  = @MemberID;


// ****Projects Pages (Member, Admin & Subteam Lead Views)****

/*
// SQL Retrieval Query
// Returns all projects with comma-separated assigned subteam names for the Member Projects view
*/
SELECT
    P.Project_ID,
    P.Project_Name,
    P.Project_Status,
    P.P_Start_Date_Day,
    P.P_Start_Date_Month,
    P.P_Start_Date_Year,
    P.P_End_Date_Day,
    P.P_End_Date_Month,
    P.P_End_Date_Year,
    P.Project_IsVisible,
    STRING_AGG(S.Subteam_Name, ', ') AS Subteam_Names
FROM [PROJECT] P
LEFT JOIN [SUBTEAM_WORKS_ON_PROJECT] SWP
    ON P.Project_ID = SWP.Project_ID
LEFT JOIN [SUBTEAM] S
    ON SWP.Subteam_ID = S.Subteam_ID
GROUP BY
    P.Project_ID,
    P.Project_Name,
    P.Project_Status,
    P.P_Start_Date_Day,
    P.P_Start_Date_Month,
    P.P_Start_Date_Year,
    P.P_End_Date_Day,
    P.P_End_Date_Month,
    P.P_End_Date_Year,
    P.Project_IsVisible
ORDER BY
    P.P_Start_Date_Year DESC,
    P.P_Start_Date_Month DESC,
    P.P_Start_Date_Day DESC;

/*
// SQL Retrieval Query
// Returns all project-subteam assignments for the Admin Management view
*/
SELECT
    P.Project_ID,
    P.Project_Name,
    P.Project_Status,
    P.P_Start_Date_Day,
    P.P_Start_Date_Month,
    P.P_Start_Date_Year,
    P.P_End_Date_Day,
    P.P_End_Date_Month,
    P.P_End_Date_Year,
    P.Project_IsVisible,
    S.Subteam_ID,
    S.Subteam_Name
FROM [SUBTEAM_WORKS_ON_PROJECT] SWP
JOIN [SUBTEAM] S
    ON SWP.Subteam_ID = S.Subteam_ID
JOIN [PROJECT] P
    ON SWP.Project_ID = P.Project_ID
ORDER BY
    P.P_Start_Date_Year DESC,
    P.P_Start_Date_Month DESC,
    P.P_Start_Date_Day DESC;

/*
// SQL Retrieval Query
// Returns all projects belonging to subteams led by a specific Subteam Lead
*/
SELECT
    P.Project_ID,
    P.Project_Name,
    P.Project_Status,
    P.P_Start_Date_Day,
    P.P_Start_Date_Month,
    P.P_Start_Date_Year,
    P.P_End_Date_Day,
    P.P_End_Date_Month,
    P.P_End_Date_Year,
    P.Project_IsVisible,
    S.Subteam_ID,
    S.Subteam_Name
FROM [LEADS_SUBTEAM] L
JOIN [SUBTEAM] S
    ON L.Subteam_ID = S.Subteam_ID
JOIN [SUBTEAM_WORKS_ON_PROJECT] SWP
    ON S.Subteam_ID = SWP.Subteam_ID
JOIN [PROJECT] P
    ON SWP.Project_ID = P.Project_ID
WHERE L.Member_ID = @Member_ID
ORDER BY
    P.P_Start_Date_Year DESC,
    P.P_Start_Date_Month DESC,
    P.P_Start_Date_Day DESC;


/* SQL Insert Query
// Creates a new project with an auto-incremented ID and links it to a subteam.
// The MAX+1 read and both inserts run in ONE transaction, so UPDLOCK/HOLDLOCK
// keeps the lock until COMMIT and two users can't get the same Project_ID.
*/ 

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @NewProjectID INT;

    SELECT @NewProjectID = ISNULL(MAX(Project_ID), 0) + 1
    FROM [PROJECT] WITH (UPDLOCK, HOLDLOCK);

    INSERT INTO [PROJECT]
    (
        Project_ID,
        Project_Name,
        Project_Status,
        P_Start_Date_Day,
        P_Start_Date_Month,
        P_Start_Date_Year,
        P_End_Date_Day,
        P_End_Date_Month,
        P_End_Date_Year,
        Project_IsVisible
    )
    VALUES
    (
        @NewProjectID,
        @Project_Name,
        @Project_Status,
        @Start_Day,
        @Start_Month,
        @Start_Year,
        @End_Day,
        @End_Month,
        @End_Year,
        @IsVisible
    );

    INSERT INTO [SUBTEAM_WORKS_ON_PROJECT]
    (Subteam_ID, Project_ID)
    VALUES
    (@Subteam_ID, @NewProjectID);

    COMMIT TRANSACTION;

    SELECT 1;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;



/*
// SQL Update Query
// Updates an existing project's details, start/end dates, and visibility if linked to the specified subteam
*/


IF EXISTS
(
    SELECT 1
    FROM [SUBTEAM_WORKS_ON_PROJECT]
    WHERE Subteam_ID = @Subteam_ID
      AND Project_ID = @Project_ID
)
BEGIN
    UPDATE [PROJECT]
    SET
        Project_Name = @Project_Name,
        Project_Status = @Project_Status,
        P_Start_Date_Day = @Start_Day,
        P_Start_Date_Month = @Start_Month,
        P_Start_Date_Year = @Start_Year,
        P_End_Date_Day = @End_Day,
        P_End_Date_Month = @End_Month,
        P_End_Date_Year = @End_Year,
        Project_IsVisible = @IsVisible
    WHERE Project_ID = @Project_ID;

    SELECT @@ROWCOUNT;
END
ELSE
BEGIN
    SELECT 0;
END;

/*
// SQL Delete Query
// Unlinks a subteam from a project only if more than one subteam is assigned to that project
*/
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @LinkCount INT;
    DECLARE @RowsDeleted INT = 0;

    SELECT @LinkCount = COUNT(*)
    FROM [SUBTEAM_WORKS_ON_PROJECT] WITH (UPDLOCK, HOLDLOCK)
    WHERE Project_ID = @Project_ID;

    IF @LinkCount > 1
    BEGIN
        DELETE FROM [SUBTEAM_WORKS_ON_PROJECT]
        WHERE Subteam_ID = @Subteam_ID
          AND Project_ID = @Project_ID;

        SET @RowsDeleted = @@ROWCOUNT;
    END;

    COMMIT TRANSACTION;

    SELECT @RowsDeleted;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

/*
// SQL Delete Query
// Permanently deletes a project and its dependent task/relationship rows (Admin only)
*/
BEGIN TRY
    BEGIN TRANSACTION;

    DELETE FROM [MEMBER_WORKS_ON_TASK]
    WHERE Task_ID IN (SELECT Task_ID FROM [TASK] WHERE Project_ID = @Project_ID);

    DELETE FROM [TASK_DOCUMENT]
    WHERE Task_ID IN (SELECT Task_ID FROM [TASK] WHERE Project_ID = @Project_ID);

    DELETE FROM [ASSISTANCE_REQUEST]
    WHERE Task_ID IN (SELECT Task_ID FROM [TASK] WHERE Project_ID = @Project_ID);

    DELETE FROM [TASK]
    WHERE Project_ID = @Project_ID;

    DELETE FROM [SUBTEAM_WORKS_ON_PROJECT]
    WHERE Project_ID = @Project_ID;

    DELETE FROM [ATTACHED_TO]
    WHERE Project_ID = @Project_ID;

    DELETE FROM [MILESTONE_PROJECT]
    WHERE Project_ID = @Project_ID;

    DELETE FROM [PROJECT]
    WHERE Project_ID = @Project_ID;

    DECLARE @DeletedProjectRows INT = @@ROWCOUNT;

    IF @DeletedProjectRows = 0
        ROLLBACK TRANSACTION;
    ELSE
        COMMIT TRANSACTION;

    SELECT @DeletedProjectRows;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;


// ****Tasks List & Task Details Pages****

/*
// SQL Retrieval Query
// Returns all tasks assigned to a specific member ordered chronologically by due date
*/
SELECT
    T.Task_ID,
    T.Task_Title,
    T.Task_Status,
    T.Task_Priority,
    T.T_Due_Date_Day,
    T.T_Due_Date_Month,
    T.T_Due_Date_Year,
    P.Project_Name,
    S.Subteam_Name
FROM [TASK] T
JOIN [MEMBER_WORKS_ON_TASK] MWT ON T.Task_ID    = MWT.Task_ID
JOIN [PROJECT] P                ON T.Project_ID = P.Project_ID
JOIN [SUBTEAM] S                ON T.Subteam_ID = S.Subteam_ID
WHERE MWT.Member_ID = @MemberID
ORDER BY T.T_Due_Date_Year ASC, T.T_Due_Date_Month ASC, T.T_Due_Date_Day ASC;

/*
// SQL Retrieval Query
// Returns all tasks belonging to a specific subteam with aggregated assignee names for the Lead view
*/
SELECT
    T.Task_ID,
    T.Task_Title,
    T.Task_Description,
    T.Task_Deliverables,
    T.Task_Status,
    T.Task_Priority,
    T.T_Due_Date_Day,
    T.T_Due_Date_Month,
    T.T_Due_Date_Year,
    ISNULL((
        SELECT STRING_AGG(U.First_Name + ' ' + U.Last_Name, ', ')
        FROM [MEMBER_WORKS_ON_TASK] MWT
        JOIN [User] U ON MWT.Member_ID = U.UserID
        WHERE MWT.Task_ID = T.Task_ID
    ), 'Unassigned') AS AssignedTo
FROM [TASK] T
WHERE T.Subteam_ID = @SubteamID
ORDER BY T.T_Due_Date_Year ASC, T.T_Due_Date_Month ASC, T.T_Due_Date_Day ASC;

/*
// SQL Retrieval Query
// Returns full details for a single task including project, subteam, and assigning lead
*/
SELECT
    T.Task_ID,
    T.Subteam_ID,
    T.Task_Title,
    T.Task_Description,
    T.Task_Deliverables,
    T.Task_Status,
    T.Task_Priority,
    T.T_Start_Date_Day,
    T.T_Start_Date_Month,
    T.T_Start_Date_Year,
    T.T_Due_Date_Day,
    T.T_Due_Date_Month,
    T.T_Due_Date_Year,
    P.Project_Name,
    S.Subteam_Name,
    ISNULL(L.First_Name + ' ' + L.Last_Name, 'N/A') AS AssignedByLead
FROM [TASK] T
JOIN [PROJECT] P ON T.Project_ID = P.Project_ID
JOIN [SUBTEAM] S ON T.Subteam_ID = S.Subteam_ID
LEFT JOIN [User] L ON T.Lead_Member_ID = L.UserID
WHERE T.Task_ID = @TaskID;

/*
// SQL Retrieval Query
// Returns all submitted documents and any lead feedback/ratings for a specific task
*/
SELECT
    D.Document_ID,
    D.Document_Filename,
    D.Document_FilePath,
    D.D_Upload_Date_Day,
    D.D_Upload_Date_Month,
    D.D_Upload_Date_Year,
    ISNULL(UP.First_Name + ' ' + UP.Last_Name, '') AS UploaderName,
    F.Feedback_ID,
    F.Comment,
    F.Rating,
    ISNULL(U.First_Name + ' ' + U.Last_Name, '') AS ReviewedBy
FROM [TASK_DOCUMENT] TD
JOIN [DOCUMENT] D ON TD.Document_ID = D.Document_ID
LEFT JOIN [User] UP    ON D.User_ID     = UP.UserID
LEFT JOIN [FEEDBACK] F ON D.Document_ID = F.Document_ID
LEFT JOIN [User] U     ON F.UserID      = U.UserID
WHERE TD.Task_ID = @TaskID
  AND D.Document_Type = 'Submission'
ORDER BY D.Document_ID DESC;

/*
// SQL Retrieval Query
// Returns all assistance requests submitted for a specific task
*/
SELECT
    AR.Request_ID,
    AR.Title,
    AR.Description,
    AR.Status,
    AR.feedback_date,
    AR.Response,
    AR.Response_Date,
    U.First_Name + ' ' + U.Last_Name AS RequestedBy
FROM [ASSISTANCE_REQUEST] AR
JOIN [User] U ON AR.UserID = U.UserID
WHERE AR.Task_ID = @TaskID
ORDER BY AR.Request_ID DESC;

/*
// SQL Insert Query
// Creates a new task (optionally linked to a timeline) and assigns members to it atomically
*/
BEGIN TRANSACTION;

DECLARE @NextTaskID INT;
SELECT @NextTaskID = ISNULL(MAX(Task_ID), 0) + 1
FROM [TASK] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [TASK] (
    Task_ID, Task_Title, Task_Description, Task_Deliverables,
    Task_Status, Task_Priority,
    T_Start_Date_Day, T_Start_Date_Month, T_Start_Date_Year,
    T_Due_Date_Day, T_Due_Date_Month, T_Due_Date_Year,
    Project_ID, Subteam_ID, Lead_Member_ID, Timeline_ID
)
VALUES (
    @NextTaskID, @Title, @Description, @Deliverables,
    'Pending', @Priority,
    DAY(GETDATE()), MONTH(GETDATE()), YEAR(GETDATE()),
    @DueDay, @DueMonth, @DueYear,
    @ProjectID, @SubteamID, @LeadMemberID, @TimelineID
);

SELECT @NextTaskID;

IF NOT EXISTS (SELECT 1 FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID AND Member_ID = @MemberID)
    INSERT INTO [MEMBER_WORKS_ON_TASK] (Member_ID, Task_ID) VALUES (@MemberID, @TaskID);

COMMIT TRANSACTION;

/*
// SQL Insert Query
// Inserts a submitted document and links it to a specific task atomically
*/
BEGIN TRANSACTION;

DECLARE @NextDocID INT;
SELECT @NextDocID = ISNULL(MAX(Document_ID), 0) + 1
FROM [DOCUMENT] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [DOCUMENT] (
    Document_ID, Document_Filename, Document_FilePath, Document_Type,
    Document_Fileformat, D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year, [User_ID]
)
VALUES (
    @NextDocID, @Filename, @FilePath, 'Submission',
    @Format, DAY(GETDATE()), MONTH(GETDATE()), YEAR(GETDATE()), @UserID
);

INSERT INTO [TASK_DOCUMENT] (Task_ID, Document_ID)
VALUES (@TaskID, @NextDocID);

COMMIT TRANSACTION;

/*
// SQL Insert Query
// Creates a new assistance request linked to a specific task
*/
BEGIN TRANSACTION;

DECLARE @NextReqID INT;
SELECT @NextReqID = ISNULL(MAX(Request_ID), 0) + 1
FROM [ASSISTANCE_REQUEST] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [ASSISTANCE_REQUEST] (Request_ID, Title, Description, Status, feedback_date, UserID, Task_ID)
VALUES (@NextReqID, @Title, @Description, 'Pending', GETDATE(), @UserID, @TaskID);

COMMIT TRANSACTION;

/*
// SQL Insert Query
// Creates a new discussion page for a task and associates it with the task's subteam atomically
*/
BEGIN TRANSACTION;

DECLARE @SubteamID INT = (SELECT Subteam_ID FROM [TASK] WHERE Task_ID = @TaskID);
IF @SubteamID IS NULL
BEGIN
    SELECT 0;
    RETURN;
END;

DECLARE @NextPageID INT;
SELECT @NextPageID = ISNULL(MAX(page_ID), 0) + 1
FROM [DISCUSSION_PAGE] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
VALUES (@NextPageID, @Title, @Topic, GETDATE(), @UserID);

INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
VALUES (@SubteamID, @NextPageID);

SELECT @NextPageID;

COMMIT TRANSACTION;

/*
// SQL Update Query
// Updates the status of a specific task
*/
UPDATE [TASK]
SET Task_Status = @Status
WHERE Task_ID = @TaskID;

/*
// SQL Update Query
// Updates a task's details, priority, status, due date, timeline link, and assigned members atomically
*/
BEGIN TRANSACTION;

UPDATE [TASK]
SET Task_Title        = @Title,
    Task_Description  = @Description,
    Task_Deliverables = @Deliverables,
    Task_Priority     = @Priority,
    Task_Status       = @Status,
    T_Due_Date_Day    = @DueDay,
    T_Due_Date_Month  = @DueMonth,
    T_Due_Date_Year   = @DueYear,
    Timeline_ID       = COALESCE(@TimelineID, Timeline_ID)
WHERE Task_ID = @TaskID;

DELETE FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID;

IF NOT EXISTS (SELECT 1 FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID AND Member_ID = @MemberID)
    INSERT INTO [MEMBER_WORKS_ON_TASK] (Member_ID, Task_ID) VALUES (@MemberID, @TaskID);

COMMIT TRANSACTION;

/*
// SQL Delete Query
// Unlinks member assignments, documents, and assistance requests, deletes the task,
// and cleans up orphaned feedback/documents atomically
*/
BEGIN TRANSACTION;

-- Save document IDs linked to this task before removing the link rows
DECLARE @OrphanDocs TABLE (Document_ID INT);
INSERT INTO @OrphanDocs (Document_ID)
SELECT Document_ID FROM [TASK_DOCUMENT] WHERE Task_ID = @TaskID;

DELETE FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID;
DELETE FROM [TASK_DOCUMENT]        WHERE Task_ID = @TaskID;
DELETE FROM [ASSISTANCE_REQUEST]   WHERE Task_ID = @TaskID;
DELETE FROM [TASK]                 WHERE Task_ID = @TaskID;

-- Delete feedback and documents that are no longer linked to any task or project
DELETE FROM [FEEDBACK]
WHERE Document_ID IN (
    SELECT Document_ID FROM @OrphanDocs
    WHERE Document_ID NOT IN (SELECT Document_ID FROM [TASK_DOCUMENT])
      AND Document_ID NOT IN (SELECT Document_ID FROM [ATTACHED_TO])
);

DELETE FROM [DOCUMENT]
WHERE Document_ID IN (
    SELECT Document_ID FROM @OrphanDocs
    WHERE Document_ID NOT IN (SELECT Document_ID FROM [TASK_DOCUMENT])
      AND Document_ID NOT IN (SELECT Document_ID FROM [ATTACHED_TO])
);

COMMIT TRANSACTION;


// ****Timeline & Timelines Pages****

/*
// SQL Retrieval Query
// Returns only publicly visible timelines ordered by ID (Guest view)
*/
SELECT timeLine_ID, title, DESCRIPTION_, isVisible
FROM [TIMELINE]
WHERE isVisible = 1
ORDER BY timeLine_ID ASC;

/*
// SQL Retrieval Query
// Returns all timelines regardless of visibility ordered by ID (Member, Subteam Lead & Admin view)
*/
SELECT timeLine_ID, title, DESCRIPTION_, isVisible
FROM [TIMELINE]
ORDER BY timeLine_ID ASC;

/*
// SQL Retrieval Query
// Returns a single timeline's details for the Timeline detail page
*/
SELECT timeLine_ID, title, DESCRIPTION_, isVisible
FROM [TIMELINE]
WHERE timeLine_ID = @TimelineID;

/*
// SQL Retrieval Query
// Returns all events linked to a specific timeline ordered chronologically
*/
SELECT
    E.Event_ID,
    E.Event_Title,
    E.Event_Description,
    E.Event_Date_Day,
    E.Event_Date_Month,
    E.Event_Date_Year
FROM [TIMELINE_EVENT] TE
JOIN [EVENT] E ON TE.Event_ID = E.Event_ID
WHERE TE.timeLine_ID = @TimelineID
ORDER BY E.Event_Date_Year ASC, E.Event_Date_Month ASC, E.Event_Date_Day ASC;

/*
// SQL Retrieval Query
// Returns all milestones linked to a specific timeline ordered by target date
*/
SELECT
    M.mileStone_ID,
    M.title,
    M.status_,
    M.target_date,
    M.DESCRIPTION_
FROM [TIMELINE_MILESTONE] TM
JOIN [MILESTONE] M ON TM.mileStone_ID = M.mileStone_ID
WHERE TM.timeLine_ID = @TimelineID
ORDER BY M.target_date ASC;

/*
// SQL Retrieval Query
// Returns all tasks linked to a specific timeline ordered by due date
*/
SELECT
    T.Task_ID,
    T.Task_Title,
    T.Task_Description,
    T.Task_Status,
    T.Task_Priority,
    T.T_Due_Date_Day,
    T.T_Due_Date_Month,
    T.T_Due_Date_Year,
    S.Subteam_Name
FROM [TASK] T
LEFT JOIN [SUBTEAM] S ON T.Subteam_ID = S.Subteam_ID
WHERE T.Timeline_ID = @TimelineID
ORDER BY
    CASE WHEN T.T_Due_Date_Year IS NULL THEN 1 ELSE 0 END,
    T.T_Due_Date_Year ASC,
    T.T_Due_Date_Month ASC,
    T.T_Due_Date_Day ASC;

/*
// SQL Insert Query
// Adds a new timeline to [TIMELINE] with an auto-incremented ID
*/
BEGIN TRANSACTION;

DECLARE @NextTimelineID INT;
SELECT @NextTimelineID = ISNULL(MAX(timeLine_ID), 0) + 1
FROM [TIMELINE] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [TIMELINE] (timeLine_ID, title, DESCRIPTION_, isVisible, member_ID, Admin_ID)
VALUES (
    @NextTimelineID,
    @Title,
    @Description,
    @IsVisible,
    @MemberID,
    @AdminID
);

COMMIT TRANSACTION;

/*
// SQL Insert Query
// Creates a new event and links it to a specific timeline
*/
BEGIN TRANSACTION;

DECLARE @NextEventID INT;
SELECT @NextEventID = ISNULL(MAX(Event_ID), 0) + 1
FROM [EVENT] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [EVENT] (
    Event_ID, Event_Title, Event_Description,
    Event_Date_Day, Event_Date_Month, Event_Date_Year,
    Member_ID, Admin_ID
)
VALUES (
    @NextEventID, @Title, @Description,
    @Day, @Month, @Year,
    @MemberID, @AdminID
);

INSERT INTO [TIMELINE_EVENT] (timeLine_ID, Event_ID)
VALUES (@TimelineID, @NextEventID);

COMMIT TRANSACTION;

/*
// SQL Update Query
// Updates an existing timeline's title, description, and visibility
*/
UPDATE [TIMELINE]
SET title        = @Title,
    DESCRIPTION_ = @Description,
    isVisible    = @IsVisible
WHERE timeLine_ID = @TimelineID;

/*
// SQL Delete Query
// Clears TASK.Timeline_ID, unlinks junction rows, and deletes a timeline by ID
*/
BEGIN TRANSACTION;

UPDATE [TASK] SET Timeline_ID = NULL WHERE Timeline_ID = @TimelineID;
DELETE FROM [TIMELINE_EVENT]     WHERE timeLine_ID = @TimelineID;
DELETE FROM [TIMELINE_MILESTONE] WHERE timeLine_ID = @TimelineID;
DELETE FROM [TIMELINE]           WHERE timeLine_ID = @TimelineID;

COMMIT TRANSACTION;

/*
// SQL Delete Query
// Unlinks an event from [TIMELINE_EVENT] and deletes it from [EVENT]
*/
BEGIN TRANSACTION;

DELETE FROM [TIMELINE_EVENT] WHERE Event_ID = @EventID;
DELETE FROM [EVENT]          WHERE Event_ID = @EventID;

COMMIT TRANSACTION;


// ****Events, Team History (Milestones), Achievements & Gallery Pages****

/*
// SQL Retrieval Query
// Returns all events ordered chronologically with a combined Event_Date column for the Events page
*/
SELECT
    Event_ID,
    Event_Title,
    Event_Description,
    TRY_CONVERT(DATE, CONCAT(Event_Date_Year, '-', Event_Date_Month, '-', Event_Date_Day)) AS Event_Date
FROM [EVENT]
WHERE (@PublicOnly = 0 OR IsVisible = 1)
ORDER BY Event_Date_Year ASC, Event_Date_Month ASC, Event_Date_Day ASC;

/*
// Returns completed milestones within a date range (undated ones last) for the Team History page
*/
SELECT mileStone_ID, title, status_, target_date, DESCRIPTION_
FROM [MILESTONE]
WHERE status_ = 'Completed'
  AND (target_date BETWEEN @StartDate AND @EndDate OR target_date IS NULL)
ORDER BY CASE WHEN target_date IS NULL THEN 1 ELSE 0 END, target_date ASC;
/*
// SQL Retrieval Query
// Returns publicly visible achievements within a date range ordered newest first
*/
SELECT Achievement_ID, Title, Category, [Rank], Description, Achievement_date
FROM [ACHIEVEMENT]
WHERE IsVisible = 1
  AND Achievement_date BETWEEN @StartDate AND @EndDate
ORDER BY Achievement_date DESC;

/*
// SQL Retrieval Query
// Returns all gallery photos ordered by upload date newest first
*/
SELECT Document_ID, Document_Filename, Document_FilePath,
       D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year
FROM [DOCUMENT]
WHERE Document_Type = 'Gallery' AND (@PublicOnly = 0 OR IsVisible = 1)
ORDER BY D_Upload_Date_Year DESC, D_Upload_Date_Month DESC, D_Upload_Date_Day DESC;


// ****Discussion Pages & Discussion Page****

/*
// SQL Retrieval Query
// Returns all discussion pages with creator name and comma-separated associated subteams
*/
SELECT
    DP.page_ID,
    DP.title,
    DP.topic,
    DP.creation_date,
    DP.User_ID,
    ISNULL(U.First_Name + ' ' + U.Last_Name, 'Team Member') AS CreatedBy,
    ISNULL(STRING_AGG(S.Subteam_Name, ', '), 'General') AS Subteams
FROM [DISCUSSION_PAGE] DP
LEFT JOIN [User] U ON DP.User_ID = U.UserID
LEFT JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON DP.page_ID = SADP.page_ID
LEFT JOIN [SUBTEAM] S ON SADP.Subteam_ID = S.Subteam_ID
GROUP BY DP.page_ID, DP.title, DP.topic, DP.creation_date, DP.User_ID, U.First_Name, U.Last_Name
ORDER BY DP.creation_date DESC, DP.page_ID DESC;


/*
// SQL Retrieval Query
// Returns a single discussion page's details and associated subteams for the DiscussionPage chat view
*/
SELECT
    DP.page_ID,
    DP.title,
    DP.topic,
    DP.creation_date,
    DP.User_ID,
    ISNULL(U.First_Name + ' ' + U.Last_Name, 'Team Member') AS CreatedBy,
    ISNULL(STRING_AGG(S.Subteam_Name, ', '), 'General') AS Subteams
FROM [DISCUSSION_PAGE] DP
LEFT JOIN [User] U ON DP.User_ID = U.UserID
LEFT JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON DP.page_ID = SADP.page_ID
LEFT JOIN [SUBTEAM] S ON SADP.Subteam_ID = S.Subteam_ID
WHERE DP.page_ID = @PageID
GROUP BY DP.page_ID, DP.title, DP.topic, DP.creation_date, DP.User_ID, U.First_Name, U.Last_Name;

/*
// SQL Retrieval Query
// Returns all messages posted in a discussion page ordered chronologically
*/
SELECT
    M.msg_ID,
    M.Content,
    M.post_date,
    M.User_ID,
    U.Username,
    U.First_Name + ' ' + U.Last_Name AS SenderName
FROM [MESSAGE] M
JOIN [User] U ON M.User_ID = U.UserID
WHERE M.Page_ID = @PageID
ORDER BY M.post_date ASC, M.msg_ID ASC;

/*
// SQL Retrieval Query
// Returns active members and leads belonging to the subteam(s) associated with a discussion page
*/
SELECT DISTINCT
    U.UserID,
    U.First_Name + ' ' + U.Last_Name AS FullName,
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM [LEADS_SUBTEAM] LS
            JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] S2 ON LS.Subteam_ID = S2.Subteam_ID
            WHERE LS.Member_ID = U.UserID AND S2.page_ID = @PageID
        ) THEN 'Subteam Lead'
        ELSE 'Member'
    END AS MemberRole
FROM [User] U
WHERE U.IsActive = 1
  AND (
      U.UserID IN (
          SELECT B.Member_ID
          FROM [BELONGS_TO] B
          JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON B.Subteam_ID = SADP.Subteam_ID
          WHERE SADP.page_ID = @PageID
      )
      OR U.UserID IN (
          SELECT LS.Member_ID
          FROM [LEADS_SUBTEAM] LS
          JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON LS.Subteam_ID = SADP.Subteam_ID
          WHERE SADP.page_ID = @PageID
      )
  )
ORDER BY FullName ASC;

/*
// SQL Insert Query
// Creates a new discussion page and links it to one or more selected subteams
*/
DECLARE @NextPageID INT = (SELECT ISNULL(MAX(page_ID), 0) + 1 FROM [DISCUSSION_PAGE]);

INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
VALUES (@NextPageID, @Title, @Topic, GETDATE(), @UserID);

INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
VALUES (@SubteamID, @NextPageID);

/*
// SQL Insert Query
// Posts a new message to a discussion page.
// post_date is DATETIME (GETDATE() keeps the time of day), and the MAX+1 id
// is read and used inside one transaction so two senders can't get the same msg_ID.
*/
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @NextMsgID INT;

SELECT @NextMsgID = ISNULL(MAX(msg_ID), 0) + 1
FROM [MESSAGE] WITH (UPDLOCK, HOLDLOCK);

INSERT INTO [MESSAGE] (msg_ID, Content, post_date, User_ID, Page_ID)
VALUES (@NextMsgID, @Content, GETDATE(), @UserID, @PageID);

COMMIT TRANSACTION;
/*
// SQL Update Query
// Updates an existing discussion page's title and topic (creator or Admin only)
*/
UPDATE [DISCUSSION_PAGE]
SET title = @Title,
    topic = @Topic
WHERE page_ID = @PageID
  AND (@IsAdmin = 1 OR User_ID = @UserID);

/*
// SQL Update Query
// Edits the content of an existing message (author or Admin only)
*/
UPDATE [MESSAGE]
SET Content = @Content
WHERE msg_ID = @MsgID
  AND (@IsAdmin = 1 OR User_ID = @UserID);

/*
// SQL Delete Query
// Deletes all messages, unlinks subteams, and deletes a discussion page by ID
*/
BEGIN TRANSACTION;

DELETE FROM [MESSAGE]                             WHERE Page_ID = @PageID;
DELETE FROM [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] WHERE page_ID = @PageID;
DELETE FROM [DISCUSSION_PAGE]                     WHERE page_ID = @PageID;

COMMIT TRANSACTION;

/*
// SQL Delete Query
// Deletes a single message from [MESSAGE] by ID (author or Admin only)
*/
DELETE FROM [MESSAGE]
WHERE msg_ID = @MsgID
  AND (@IsAdmin = 1 OR User_ID = @UserID);

/*
// SQL Retrieval Query
// Tasks dashboard (Tasks page, Subteam Lead / Admin only)
// One row per subteam with done vs left counts and overdue tasks.
// @IsAdmin = 1 shows every subteam; otherwise only the subteams @MemberID leads.
*/
-- Overdue = not Completed and the due date is before today
SELECT
    S.Subteam_ID,
    S.Subteam_Name,
    COUNT(T.Task_ID) AS Total_Tasks,
    SUM(CASE WHEN T.Task_Status = 'Completed'   THEN 1 ELSE 0 END) AS Completed_Tasks,
    SUM(CASE WHEN T.Task_Status = 'In Progress' THEN 1 ELSE 0 END) AS InProgress_Tasks,
    SUM(CASE WHEN T.Task_ID IS NOT NULL
              AND ISNULL(T.Task_Status, 'Pending') NOT IN ('Completed', 'In Progress')
             THEN 1 ELSE 0 END) AS Pending_Tasks,
    SUM(CASE WHEN ISNULL(T.Task_Status, '') <> 'Completed'
              AND TRY_CONVERT(DATE, CONCAT(T.T_Due_Date_Year,
                      RIGHT('0' + CAST(T.T_Due_Date_Month AS VARCHAR(2)), 2),
                      RIGHT('0' + CAST(T.T_Due_Date_Day   AS VARCHAR(2)), 2)), 112)
                  < CAST(GETDATE() AS DATE)
             THEN 1 ELSE 0 END) AS Overdue_Tasks
FROM [SUBTEAM] S
LEFT JOIN [TASK] T ON T.Subteam_ID = S.Subteam_ID
WHERE @IsAdmin = 1
   OR S.Subteam_ID IN (SELECT LS.Subteam_ID
                       FROM [LEADS_SUBTEAM] LS
                       WHERE LS.Member_ID = @MemberID)
GROUP BY S.Subteam_ID, S.Subteam_Name
ORDER BY S.Subteam_Name;

-- ****Sponsors Page****

SELECT S.Sponsor_Name, S.Sponsor_Type, S.Sponsor_Description, C.Contract_Details
FROM [SPONSOR] S
LEFT JOIN [SPONSOR_CONTRIBUTION] C ON C.Sponsor_ID = S.Sponsor_ID
ORDER BY S.Sponsor_Name;



-- ****Submission Feedback Page****
SELECT D.Document_ID, D.Document_Filename, T.Task_Title, F.Comment, F.Rating
FROM [LEADS_SUBTEAM] L
JOIN [TASK] T ON T.Subteam_ID = L.Subteam_ID
JOIN [TASK_DOCUMENT] TD ON TD.Task_ID = T.Task_ID
JOIN [DOCUMENT] D ON D.Document_ID = TD.Document_ID
LEFT JOIN [FEEDBACK] F ON F.Document_ID = D.Document_ID
WHERE L.Member_ID = @LeadID
ORDER BY D.Document_ID DESC;

INSERT INTO [FEEDBACK] (Feedback_ID, Comment, Rating, feedback_date, UserID, Document_ID)
SELECT (SELECT ISNULL(MAX(Feedback_ID), 0) + 1 FROM [FEEDBACK] WITH (UPDLOCK, HOLDLOCK)),
       @Comment, @Rating, GETDATE(), @LeadID, @DocumentID
WHERE EXISTS (
    SELECT 1
    FROM [TASK_DOCUMENT] TD
    JOIN [TASK] T ON T.Task_ID = TD.Task_ID
    JOIN [LEADS_SUBTEAM] L ON L.Subteam_ID = T.Subteam_ID
    WHERE TD.Document_ID = @DocumentID AND L.Member_ID = @LeadID);

-- ****Manage Users Page****
SELECT U.UserID, U.Username, U.First_Name, U.Last_Name, U.Email, U.IsActive,
       CASE WHEN A.UserID IS NOT NULL THEN 'Admin' ELSE 'Member' END AS UserType
FROM [User] U LEFT JOIN [Admin] A ON A.UserID = U.UserID
ORDER BY U.UserID;

SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @NewID INT = (SELECT ISNULL(MAX(UserID), 0) + 1 FROM [User] WITH (UPDLOCK, HOLDLOCK));

INSERT INTO [User] (UserID, Username, First_Name, Last_Name, Password_, IsActive, Email)
VALUES (@NewID, @Username, @FirstName, @LastName, @Password, 1, @Email);

IF @IsAdmin = 1
    INSERT INTO [Admin] (UserID, Appointment_Date) VALUES (@NewID, GETDATE());
ELSE
    INSERT INTO [MEMBER] (UserID, Team_join_date) VALUES (@NewID, GETDATE());

COMMIT TRANSACTION;

UPDATE [User] SET IsActive = @IsActive WHERE UserID = @UserID;

-- ****Manage Milestones Page****
SELECT mileStone_ID, title, status_, target_date, DESCRIPTION_
FROM [MILESTONE] ORDER BY target_date;

SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @NewMilestoneID INT = (SELECT ISNULL(MAX(mileStone_ID), 0) + 1 FROM [MILESTONE] WITH (UPDLOCK, HOLDLOCK));

INSERT INTO [MILESTONE] (mileStone_ID, title, status_, target_date, DESCRIPTION_, Admin_ID)
VALUES (@NewMilestoneID, @Title, @Status, @Date, @Description, @AdminID);

IF @TimelineID > 0
    INSERT INTO [TIMELINE_MILESTONE] (timeLine_ID, mileStone_ID) VALUES (@TimelineID, @NewMilestoneID);
IF @ProjectID > 0
    INSERT INTO [MILESTONE_PROJECT] (mileStone_ID, Project_ID) VALUES (@NewMilestoneID, @ProjectID);

COMMIT TRANSACTION;

UPDATE [MILESTONE]
SET title = @Title, status_ = @Status, target_date = @Date, DESCRIPTION_ = @Description
WHERE mileStone_ID = @ID;

SET XACT_ABORT ON;
BEGIN TRANSACTION;
DELETE FROM [TIMELINE_MILESTONE] WHERE mileStone_ID = @ID;
DELETE FROM [MILESTONE_PROJECT] WHERE mileStone_ID = @ID;
DELETE FROM [MILESTONE] WHERE mileStone_ID = @ID;
COMMIT TRANSACTION;

-- ****Manage Visibility Page****
SELECT 'Photo' AS ItemType, Document_ID AS ItemID, Document_Filename AS ItemName, IsVisible
FROM [DOCUMENT] WHERE Document_Type = 'Gallery'
UNION ALL SELECT 'Event', Event_ID, Event_Title, IsVisible FROM [EVENT]
UNION ALL SELECT 'Achievement', Achievement_ID, Title, IsVisible FROM [ACHIEVEMENT];

IF @Type = 'Photo' UPDATE [DOCUMENT] SET IsVisible = @Visible WHERE Document_ID = @ID AND Document_Type = 'Gallery';
IF @Type = 'Event' UPDATE [EVENT] SET IsVisible = @Visible WHERE Event_ID = @ID;
IF @Type = 'Achievement' UPDATE [ACHIEVEMENT] SET IsVisible = @Visible WHERE Achievement_ID = @ID;