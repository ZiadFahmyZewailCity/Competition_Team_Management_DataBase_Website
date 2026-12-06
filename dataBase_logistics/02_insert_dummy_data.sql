/* Select Database */
USE competition_team_manager;
GO


/* ============================================================
   SECTION 1: INDEPENDENT / PARENT TABLES
   ============================================================ */

/* 1.1 [User] (1 & 6 = Admins; 2, 3, 4, 5, 7 = Members; 7 = Inactive) */
INSERT INTO [User] (
    UserID, Username, First_Name, Last_Name, Password_,
    IsActive, Enrollment_Year, Email, Major,
    Join_Day, Join_Month, Join_year
)
VALUES
    (1, 'Guardiansof_Galaxy', 'Ziad',    'Haithem',   'myPassword123', 1, 2022, 'ziad.admin@windteam.edu',    'CIE',         15, 9, 2023),
    (2, 'ali_controls',       'Ali',     'Hassan',    'passAli2026',   1, 2023, 'ali.hassan@windteam.edu',    'Mechatronics',10, 9, 2024),
    (3, 'mai_comm',           'Mai',     'Elsherif',  'passMai2026',   1, 2022, 'mai.elsherif@windteam.edu',  'CIE',         12, 9, 2023),
    (4, 'salma_mech',         'Salma',   'Hesham',    'passSalma2026', 1, 2025, 'salma.hesham@windteam.edu',  'Aerospace',   20, 9, 2025),
    (5, 'doaa_aero',          'Doaa',    'Ahmed',     'passDoaa2026',  1, 2025, 'doaa.ahmed@windteam.edu',    'Mechanical',  20, 9, 2025),
    (6, 'admin_2020',         'Khadija', 'Abdelrhman','passAdmin2026', 1, 2025, 'khadija.admin@windteam.edu', 'CIE',          1, 9, 2025),
    (7, 'former_member',      'Youssef', 'Nabil',     'oldPass2024',   0, 2021, 'youssef.nabil@windteam.edu', 'Mechanical',  15, 9, 2022);

/* 1.2 [TEAM] */
INSERT INTO [TEAM] (
    Team_ID, Team_Name, Team_Mission, Team_Vision, Address, Email, Phone
)
VALUES
    (
        1,
        'The Wind Turbine Competition Team',
        'Design, build, and test high-efficiency small-scale wind turbines for national and international engineering competitions.',
        'Lead student-driven renewable energy innovation across Egypt and the MENA region.',
        'Zewail City of Science and Technology, October Gardens, Giza, Egypt',
        'contact@windteam.edu',
        '01012345678'
    );

/* 1.3 [PROJECT] (Project 3 is hidden from Guests to test visibility filters) */
INSERT INTO [PROJECT] (
    Project_ID, Project_Name, Project_Status,
    P_Start_Date_Day, P_Start_Date_Month, P_Start_Date_Year, Project_IsVisible
)
VALUES
    (1, 'Wind Turbine Braking System',   'In Progress', 10, 1, 2026, 1),
    (2, 'Telemetry & Pitch Control Unit','In Progress', 15, 2, 2026, 1),
    (3, '2027 Confidential Blade Concept','Planning',    1, 9, 2026, 0);


/* ============================================================
   SECTION 2: SPECIALIZATION SUBTYPE TABLES (Disjoint -> [User])
   ============================================================ */

/* 2.1 [Admin] */
INSERT INTO [Admin] (UserID, Appointment_Date, Admin_Leave_Date)
VALUES
    (1, '2024-09-01', NULL),
    (6, '2025-09-15', NULL);

/* 2.2 [MEMBER] */
INSERT INTO [MEMBER] (UserID, Team_join_date, Leave_Date)
VALUES
    (2, '2024-09-10', NULL),
    (3, '2023-09-12', NULL),
    (4, '2025-09-20', NULL),
    (5, '2025-09-20', NULL),
    (7, '2022-09-15', '2025-06-30');


/* ============================================================
   SECTION 3: CHILD ENTITY TABLES
   ============================================================ */

/* 3.1 [SUBTEAM] */
INSERT INTO [SUBTEAM] (Subteam_ID, Subteam_Name, Subteam_Description, Team_ID)
VALUES
    (1, 'Communication & Control', 'Handles sensors, telemetry, pitch control, and embedded firmware.', 1),
    (2, 'Mechanical & Braking',    'Designs the drivetrain, nacelle structure, and mechanical braking system.', 1),
    (3, 'Aerodynamics & Blades',   'Simulates airfoil profiles and manufactures composite turbine blades.', 1);

/* 3.2 [SPONSOR] */
INSERT INTO [SPONSOR] (
    Sponsor_ID, Sponsor_Name, Sponsor_Type, Sponsor_Logo,
    Email, Phone, Sponsor_Description, Team_ID
)
VALUES
    (1, 'Nile Energy Systems', 'Platinum', '/logos/nile_energy.png', 'partners@nileenergy.eg', '0238540000', 'Local renewable energy company supporting the 2026 season.', 1),
    (2, 'Delta CNC Works',     'Gold',     '/logos/delta_cnc.png',   'info@deltacnc.eg',       '01098765432','Precision machining partner for rotor hub fabrication.',     1);

/* 3.3 [ACHIEVEMENT] (Achievement 3 is hidden from Guests) */
INSERT INTO [ACHIEVEMENT] (
    Achievement_ID, Category, [Rank], Title, Description,
    Achievement_date, IsVisible, Team_ID
)
VALUES
    (1, 'National Competition', '2nd Place', 'National Wind Turbine Competition 2026', 'Awarded 2nd overall for peak power curve stability.',         '2026-05-18', 1, 1),
    (2, 'Technical Award',      '1st Place', 'Best Braking Safety Design 2026',        'Zero-fault emergency stop under 18 m/s wind tunnel gusts.',   '2026-05-18', 1, 1),
    (3, 'Internal Benchmark',   'Passed',    'Prototype Bench Stress Trial',           'Internal durability validation log (not public).',            '2026-08-05', 0, 1);

/* 3.4 [EVENT] */
INSERT INTO [EVENT] (
    Event_ID, Event_Title, Event_Description,
    Event_Date_Day, Event_Date_Month, Event_Date_Year, Member_ID, Admin_ID
)
VALUES
    (1, 'Weekly Control Subteam Call',  'Sync on PID pitch controller tuning and sensor wiring.', 28, 11, 2026, 2,    NULL),
    (2, 'Full Team Wind Tunnel Demo',   'Public demonstration of the 2026 turbine prototype.',    10, 12, 2026, NULL, 1),
    (3, 'Braking Assembly Workshop',    'Hands-on caliper mounting and torque calibration.',       3, 12, 2026, 4,    NULL);

/* 3.5 [TIMELINE] (Timeline 2 is hidden from Guests) */
INSERT INTO [TIMELINE] (timeLine_ID, title, DESCRIPTION_, isVisible, member_ID, Admin_ID)
VALUES
    (1, 'Competition Run-up Timeline', 'Master team schedule leading up to the national finals.', 1, NULL, 1),
    (2, 'Control Subteam Sprint 4',    'Internal embedded firmware integration milestones.',      0, 2,    NULL);

/* 3.6 [MILESTONE] */
INSERT INTO [MILESTONE] (mileStone_ID, title, status_, target_date, DESCRIPTION_, Admin_ID)
VALUES
    (1, 'Braking Prototype Tested',  'In Progress', '2026-12-05', 'Complete emergency stop test at max RPM.',       1),
    (2, 'Telemetry Link Verified',   'Completed',   '2026-10-20', 'Achieve stable 100 Hz wireless telemetry stream.',1),
    (3, 'Final Competition Sign-off','Pending',     '2026-12-20', 'Full system integration and safety inspection.', 6);

/* 3.7 [DOCUMENT] (Includes Report, Submission, BOM, and Gallery photos) */
INSERT INTO [DOCUMENT] (
    Document_ID, Document_Filename, Document_FilePath, Document_Type,
    Document_Fileformat, D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year, [User_ID]
)
VALUES
    (1, 'Braking_System_Design_Report.pdf', '/docs/braking_report.pdf',       'Report',     'pdf',  15, 10, 2026, 4),
    (2, 'Brake_Model_Submission_v1.pdf',    '/submissions/brake_model_v1.pdf','Submission', 'pdf',  18, 11, 2026, 2),
    (3, 'Control_PCB_BOM.xlsx',             '/docs/control_pcb_bom.xlsx',     'BOM',        'xlsx',  5, 11, 2026, 3),
    (4, 'Wind_Tunnel_Test_Photo1.jpg',      '/gallery/wind_tunnel_01.jpg',    'Gallery',    'jpg',  20, 10, 2026, 1),
    (5, 'Team_Competition_Photo2.jpg',      '/gallery/team_2026_02.jpg',      'Gallery',    'jpg',  22, 10, 2026, 1);

/* 3.8 [TASK] */
INSERT INTO [TASK] (
    Task_ID, Task_Title, Task_Description, Task_Deliverables,
    Task_Status, Task_Priority,
    T_Start_Date_Day, T_Start_Date_Month, T_Start_Date_Year,
    T_Due_Date_Day, T_Due_Date_Month,
    Project_ID, Subteam_ID, Lead_Member_ID
)
VALUES
    (1, 'Model Braking System',       'Create a mathematical and CAD model of the turbine brake.', 'CAD assembly + PDF calculations', 'In Progress', 'High',   1, 11, 2026, 30, 11, 1, 1, 2),
    (2, 'Calibrate RPM Optical Sensor','Verify Hall-effect and optical RPM readings up to 1500 RPM.','Calibration CSV + test summary',  'Completed',   'Medium', 5, 10, 2026, 25, 10, 2, 1, 2),
    (3, 'Machining Rotor Hub Flange',  'Prepare CNC G-code and tolerance drawings for hub flange.', 'STEP file + tolerance sheet',     'Pending',     'High',  12, 11, 2026,  8, 12, 1, 2, 4);

/* 3.9 [DISCUSSION_PAGE] */
INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
VALUES
    (1, 'Braking System Feasibility Discussion', 'Evaluating pad materials and thermal dissipation under load.', '2026-11-10', 2),
    (2, 'Telemetry Packet Loss Troubleshooting', 'Debugging RF interference near the generator coils.',          '2026-11-14', 3);

/* 3.10 [MESSAGE] */
INSERT INTO [MESSAGE] (msg_ID, Content, post_date, User_ID, Page_ID)
VALUES
    (1, 'Should we go with sintered metallic pads or ceramic pads for the emergency brake?', '2026-11-10', 2, 1),
    (2, 'Sintered pads handle wet/dusty outdoor testing better—uploading the friction table.', '2026-11-11', 4, 1),
    (3, 'Shielding the UART cable cut packet drops from 8% down to under 1%.',               '2026-11-14', 3, 2);

/* 3.11 [FEEDBACK] */
INSERT INTO [FEEDBACK] (Feedback_ID, Comment, Rating, feedback_date, UserID, Document_ID)
VALUES
    (1, 'The model is missing the friction calculations for emergency stop torque.', 3, '2026-11-19', 4, 2),
    (2, 'BOM part numbers and supplier links are complete and verified.',            5, '2026-11-08', 2, 3);

/* 3.12 [ASSISTANCE_REQUEST] */
INSERT INTO [ASSISTANCE_REQUEST] (Request_ID, Title, Status, feedback_date, Description, UserID)
VALUES
    (1, 'Help choosing brake pad material',   'Pending',  '2026-11-18', 'Need guidance comparing friction coefficients at 120 C.', 2),
    (2, 'Access to lab oscilloscope',         'Resolved', '2026-11-12', 'Need booking slot to test RPM sensor noise.',             3);


/* ============================================================
   SECTION 4: MULTI-VALUED (1NF) TABLE
   ============================================================ */

/* 4.1 [SPONSOR_CONTRIBUTION] */
INSERT INTO [SPONSOR_CONTRIBUTION] (Sponsor_ID, Contract_Details)
VALUES
    (1, '75,000 EGP cash sponsorship for 2026 competition season'),
    (1, 'Access to industrial wind-tunnel testing facility'),
    (2, 'Free 5-axis CNC machining for rotor hub and brake disc');


/* ============================================================
   SECTION 5: M:N JUNCTION / RELATION TABLES (All 10)
   ============================================================ */

/* 5.1 [BELONGS_TO] (Note: Member 3 is intentionally NOT in Subteam 1 so Query 3.3 can test INSERT) */
INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
VALUES
    (1, 2),
    (1, 5),
    (2, 3),
    (2, 4),
    (3, 5);

/* 5.2 [LEADS_SUBTEAM] */
INSERT INTO [LEADS_SUBTEAM] (Subteam_ID, Member_ID)
VALUES
    (1, 2),
    (2, 4);

/* 5.3 [SUBTEAM_WORKS_ON_PROJECT] */
INSERT INTO [SUBTEAM_WORKS_ON_PROJECT] (Subteam_ID, Project_ID)
VALUES
    (1, 1),
    (1, 2),
    (2, 1),
    (3, 3);

/* 5.4 [MEMBER_WORKS_ON_TASK] */
INSERT INTO [MEMBER_WORKS_ON_TASK] (Member_ID, Task_ID)
VALUES
    (2, 1),
    (5, 1),
    (3, 2),
    (4, 3);

/* 5.5 [ATTACHED_TO] (PROJECT <-> DOCUMENT) */
INSERT INTO [ATTACHED_TO] (Project_ID, Document_ID)
VALUES
    (1, 1),
    (2, 3);

/* 5.6 [TASK_DOCUMENT] (TASK <-> DOCUMENT) */
INSERT INTO [TASK_DOCUMENT] (Task_ID, Document_ID)
VALUES
    (1, 2);

/* 5.7 [MILESTONE_PROJECT] (MILESTONE <-> PROJECT) */
INSERT INTO [MILESTONE_PROJECT] (mileStone_ID, Project_ID)
VALUES
    (1, 1),
    (2, 2),
    (3, 1);

/* 5.8 [TIMELINE_EVENT] (TIMELINE <-> EVENT) */
INSERT INTO [TIMELINE_EVENT] (timeLine_ID, Event_ID)
VALUES
    (1, 1),
    (1, 2),
    (2, 1);

/* 5.9 [TIMELINE_MILESTONE] (TIMELINE <-> MILESTONE) */
INSERT INTO [TIMELINE_MILESTONE] (timeLine_ID, mileStone_ID)
VALUES
    (1, 1),
    (1, 2),
    (1, 3),
    (2, 2);

/* 5.10 [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] */
INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
VALUES
    (1, 1),
    (2, 1),
    (1, 2);