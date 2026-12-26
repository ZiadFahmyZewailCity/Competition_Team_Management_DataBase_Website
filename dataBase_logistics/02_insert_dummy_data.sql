 -- Select Database 
USE competition_team_manager;
GO


 -- ============================================================
   -- SECTION 1: INDEPENDENT / PARENT TABLES
   -- ============================================================ 

 -- 1.1 [User] (1, 6, 8..25 = Admins [20]; 2..5, 7, 26..42 = Members [22]; 7, 25, 42 = Inactive) 
INSERT INTO [User] (
    UserID, Username, First_Name, Last_Name, Password_,
    IsActive, Enrollment_Year, Email, Major,
    Join_Day, Join_Month, Join_year
)
VALUES
        (1, 'Guardiansof_Galaxy', 'Ziad', 'Haithem', 'AQAAAAIAAYagAAAAEErHH1bLO8StM9b+bCx+EOnQJSAnDH9Gmgw4SG7xnbvct1bK3ahLoohpZXYEkk1ltQ==', 1, 2022, 'ziad.admin@windteam.edu', 'CIE', 15, 9, 2023),
    (2, 'ali_controls', 'Ali', 'Hassan', 'AQAAAAIAAYagAAAAEH9o5atLoedWwehZy5hQ6wK1eV1Hv9BtgMVBNRX1FfiRPn1Yddf2Bu8MgYZjDi+q+Q==', 1, 2023, 'ali.hassan@windteam.edu', 'Mechatronics', 10, 9, 2024),
    (3, 'mai_comm', 'Mai', 'Elsherif', 'AQAAAAIAAYagAAAAEAzbuBXE0Cl4ut1Iv3vVRUWfd1Vj/27zDL6W9MRp34Rv1Z2dKzUtBK9AJ/UrUBmSjA==', 1, 2022, 'mai.elsherif@windteam.edu', 'CIE', 12, 9, 2023),
    (4, 'salma_mech', 'Salma', 'Hesham', 'AQAAAAIAAYagAAAAECHqpgptE00pzLdoEukANGl2QOJkCjIxJULKVTaO1j0PQTtPyTSKdS1L5mOWmg5s3w==', 1, 2025, 'salma.hesham@windteam.edu', 'Aerospace', 20, 9, 2025),
    (5, 'doaa_aero', 'Doaa', 'Ahmed', 'AQAAAAIAAYagAAAAEHC2xOaGlEs84pnG9AiWdU12R7ELA7wB2+ueBIu6APfHBxYcycF5Gv3aMUdxhixNYg==', 1, 2025, 'doaa.ahmed@windteam.edu', 'Mechanical', 20, 9, 2025),
    (6, 'admin_2020', 'Khadija', 'Abdelrhman', 'AQAAAAIAAYagAAAAELqHczsNyzOWtf+Sn2xPQfpFLGesuqXUIoMMMsgaTo5FX4WiCxR5ks3jPmZbFLee+g==', 1, 2025, 'khadija.admin@windteam.edu', 'CIE', 1, 9, 2025),
    (7, 'former_member', 'Youssef', 'Nabil', 'AQAAAAIAAYagAAAAEFzpKPjyxxYWAb8CRuIDsY7Qoe2HuSmNhyw+yuuaWnHMm18n/9FU7ABl1bOL00SK+Q==', 0, 2021, 'youssef.nabil@windteam.edu', 'Mechanical', 15, 9, 2022),
    (8, 'omar_admin', 'Omar', 'Tarek', 'AQAAAAIAAYagAAAAEDQvWOxLPk1R3nB45r1rQy6V92w4SeG5s7C5ajVcJeZT7xVotz2RR98BW7WaKy8Tmg==', 1, 2022, 'omar.tarek@windteam.edu', 'Mechanical', 5, 9, 2023),
    (9, 'nour_admin', 'Nour', 'ElDin', 'AQAAAAIAAYagAAAAECD8fXU4n6PEId8lN4WxgcHu+Ek+XKGwr5+L4nB9+THb1fbUEBPjq2/BoOXGPLad2g==', 1, 2022, 'nour.eldin@windteam.edu', 'CIE', 6, 9, 2023),
    (10, 'karim_admin', 'Karim', 'Mahmoud', 'AQAAAAIAAYagAAAAEKNyzMTDwS/PfV/hHFOlo0xT2G5VwRE/IJTNz/mvlkH0srJDAseiSf1u8jZwf2cyaw==', 1, 2023, 'karim.mahmoud@windteam.edu', 'Aerospace', 7, 9, 2024),
    (11, 'hana_admin', 'Hana', 'Mostafa', 'AQAAAAIAAYagAAAAEJ+nPJcOIshHfMV/FD4ZSwQvqIxEWjjGWOqpGmn28eKXc236yiq6dSiUBux5IX4hQQ==', 1, 2023, 'hana.mostafa@windteam.edu', 'Mechatronics', 8, 9, 2024),
    (12, 'tarek_admin', 'Tarek', 'Adel', 'AQAAAAIAAYagAAAAEMOAYo+HU/i0l+SYZnB8MRwO1y7pcDfvb+ryrThugS377dJq1ifkk67E0FpxpNwTyg==', 1, 2021, 'tarek.adel@windteam.edu', 'Electrical', 9, 9, 2022),
    (13, 'layla_admin', 'Layla', 'Ibrahim', 'AQAAAAIAAYagAAAAELMyismMQ0j/QKS6BgDAwdIixGtHVQ4PAmfWyyV72DWA+wgYNq7rDGj+OyopZBy11w==', 1, 2023, 'layla.ibrahim@windteam.edu', 'CIE', 10, 9, 2024),
    (14, 'mostafa_admin', 'Mostafa', 'Samir', 'AQAAAAIAAYagAAAAEE/FGL7pO1H6d2vgEfOsCj/c1ZLFlpRjbgw0RWlBObqxficE9rfcP2N2emoP6CLD/w==', 1, 2022, 'mostafa.samir@windteam.edu', 'Mechanical', 11, 9, 2023),
    (15, 'yasmin_admin', 'Yasmin', 'Fathy', 'AQAAAAIAAYagAAAAEDGZY3iRMkXesypBs98dG60+4dftPDogtXDNTdYTHhim5dx0b3kiQM2ZjkC10d1ZFA==', 1, 2024, 'yasmin.fathy@windteam.edu', 'Aerospace', 12, 9, 2024),
    (16, 'amr_admin', 'Amr', 'Khaled', 'AQAAAAIAAYagAAAAEC8zjRi0yFD2Vp9t9tLHm8FQLRMVETqgFaKj2WxTDJZ1LC+aus7a/sfcEU1cYdHQdA==', 1, 2022, 'amr.khaled@windteam.edu', 'Mechatronics', 13, 9, 2023),
    (17, 'nadia_admin', 'Nadia', 'Saeed', 'AQAAAAIAAYagAAAAEJmpvPAB0L7JwlTtgoL2Whl7FOy/4eK3UREz15hw10gm7cX3qIO5I3WfYL/j/ZAmuQ==', 1, 2023, 'nadia.saeed@windteam.edu', 'Renewable', 14, 9, 2024),
    (18, 'sherif_admin', 'Sherif', 'Gamal', 'AQAAAAIAAYagAAAAEKSwVrRpXSMMl5HmcqabXiRd3V9jt03oE2yYUacERJbDgG+xdBZPuIjErCWoPdUV/A==', 1, 2021, 'sherif.gamal@windteam.edu', 'Electrical', 15, 9, 2022),
    (19, 'dina_admin', 'Dina', 'Magdy', 'AQAAAAIAAYagAAAAEDoGDL2i3QT7PooygdtIvXF0g+9NbuPWV14dAYljbHdtHINFfTsOOiJBkNr78ownrg==', 1, 2024, 'dina.magdy@windteam.edu', 'CIE', 16, 9, 2024),
    (20, 'hassan_admin', 'Hassan', 'Reda', 'AQAAAAIAAYagAAAAEH6Jy/4fnexZwIUZezRIe/0XrixqzHkSeSI+E8WFWSy3UNxs/MelGq591orNE66zQg==', 1, 2022, 'hassan.reda@windteam.edu', 'Mechanical', 17, 9, 2023),
    (21, 'reem_admin', 'Reem', 'Ashraf', 'AQAAAAIAAYagAAAAEKIS9Lanq1lWNVLwXRfF2kPZRg5ELQh7DSH8O22cv7I2mzu+er4eLw713RzhY/tx9A==', 1, 2023, 'reem.ashraf@windteam.edu', 'Aerospace', 18, 9, 2024),
    (22, 'bassem_admin', 'Bassem', 'Wael', 'AQAAAAIAAYagAAAAEHWIxqugjdrLa116DtL5Hwl3EJmTD/y6yo+HHYpADvdmH6KHJbPad6ZL0ToZrZIVMg==', 1, 2023, 'bassem.wael@windteam.edu', 'Mechatronics', 19, 9, 2024),
    (23, 'farida_admin', 'Farida', 'Hany', 'AQAAAAIAAYagAAAAEImJXM54p7WsWmSUlYGbPNEvMi8430SZMC7DdAnTTeAetFGa4tCYz401Y7FtoVQ9AQ==', 1, 2024, 'farida.hany@windteam.edu', 'Renewable', 20, 9, 2024),
    (24, 'seif_admin', 'Seif', 'Ayman', 'AQAAAAIAAYagAAAAEI/6SpJo/Z9L30XirazHqfCbPABS6/0ies7SHvmgtey6+GnB1AyUoe3ZEX03HJrMnQ==', 1, 2021, 'seif.ayman@windteam.edu', 'Electrical', 21, 9, 2022),
    (25, 'malak_admin', 'Malak', 'Sherif', 'AQAAAAIAAYagAAAAEFNakgRQX79qy5AxKp0TqXnSzqY7v8IOLuaWF2pDaQGlI4ApimpkqgloTXp4vwG6FA==', 0, 2020, 'malak.sherif@windteam.edu', 'CIE', 22, 9, 2021),
    (26, 'ahmed_mech', 'Ahmed', 'Mansour', 'AQAAAAIAAYagAAAAEMhQF0AtQtgjw6PAFGf9os6U67Yd6e6EibZjZCNjt68bFszJYdSU84b4UzG5j9CmOw==', 1, 2024, 'ahmed.mansour@windteam.edu', 'Mechanical', 2, 10, 2024),
    (27, 'sara_aero', 'Sara', 'Kamel', 'AQAAAAIAAYagAAAAEBd0a7lN8u5vnombNMUx1x1dHJ2SL0AUT8t5sD/gRw5Hzfk2c8KqEsViNFc0YIFS0w==', 1, 2024, 'sara.kamel@windteam.edu', 'Aerospace', 3, 10, 2024),
    (28, 'yassin_ctrl', 'Yassin', 'Fouad', 'AQAAAAIAAYagAAAAEOtXj4ljSKUVa+f6kJ9OwFsX4DjmBoJyfxtoi2MvoDbCxDr3z9gYlf5Io2PgwActsQ==', 1, 2025, 'yassin.fouad@windteam.edu', 'Mechatronics', 4, 10, 2025),
    (29, 'mariam_elec', 'Mariam', 'Nasser', 'AQAAAAIAAYagAAAAELUrOQUoSAaNCdXLTMN043+NoN9lk4P6JYUhZfgR3iu0rqJxIbNmz1KVAFjz2Y9uag==', 1, 2024, 'mariam.nasser@windteam.edu', 'Electrical', 5, 10, 2024),
    (30, 'ziad_sim', 'Ziad', 'Soliman', 'AQAAAAIAAYagAAAAEMJE0VJ6OhiBLciHgrqcniD9ZoFZFM7yq3l8Pa6HUIB3sg1xZ9wPywq6TBL1icJfSg==', 1, 2023, 'ziad.soliman@windteam.edu', 'Aerospace', 6, 10, 2023),
    (31, 'jana_cad', 'Jana', 'Hossam', 'AQAAAAIAAYagAAAAEAI4am5+DcoH0m7glTeDliZyA0Xo8p/7f8HK7xuf9gJJ0Qydj3qLaIi5jN9vGCFozw==', 1, 2025, 'jana.hossam@windteam.edu', 'Mechanical', 7, 10, 2025),
    (32, 'belal_fw', 'Belal', 'Osama', 'AQAAAAIAAYagAAAAEH4FgUcqoBAm6NF5haQiTmARAQFya1U4YmMMZnAb2fE9oefvoxgHk4GLW93ztlz53g==', 1, 2024, 'belal.osama@windteam.edu', 'CIE', 8, 10, 2024),
    (33, 'habiba_mat', 'Habiba', 'Tamer', 'AQAAAAIAAYagAAAAENzpjsYI+PdTgpuc+0bZm+2t+7rTkqAV/WJuFiJsFIHS4qrVLsp3TOzvrgVS+uXuYw==', 1, 2025, 'habiba.tamer@windteam.edu', 'Materials', 9, 10, 2025),
    (34, 'mostafa_pcb', 'Mostafa', 'Ehab', 'AQAAAAIAAYagAAAAECwi020KbGuZD1slCJHJFQknwxIeM8WXnJldmX1MWVOnYgUKgE4EHxcjWS9KOCN0ZQ==', 1, 2023, 'mostafa.ehab@windteam.edu', 'Electrical', 10, 10, 2023),
    (35, 'rana_cfd', 'Rana', 'Lotfy', 'AQAAAAIAAYagAAAAEIeEKyA9LWHPr3NsUmw5Xrb68PI8inj+ZKUCLOT+xG1vFJow9qFS1Q5b/WSvUsbupw==', 1, 2024, 'rana.lotfy@windteam.edu', 'Aerospace', 11, 10, 2024),
    (36, 'adham_struct', 'Adham', 'Maged', 'AQAAAAIAAYagAAAAEHSxBsP5k0W5YePPzZ/nmbNs3d/+Z0dx/NsuQl2wHmjQxWvgDJzv9XGHDuvq2q40zg==', 1, 2024, 'adham.maged@windteam.edu', 'Mechanical', 12, 10, 2024),
    (37, 'salma_grid', 'Salma', 'Essam', 'AQAAAAIAAYagAAAAEENGHCSYAC/jDOX5QDkzCmzmlYUnGlqwVduuk6vmuc5OJ5ni3NmkS3D9cJYvXaz3sA==', 1, 2025, 'salma.essam@windteam.edu', 'Renewable', 13, 10, 2025),
    (38, 'mahmoud_test', 'Mahmoud', 'Zaki', 'AQAAAAIAAYagAAAAEMtzVl48RCd16Vd6D/6BF7piz7Z74nqiJtBTFQb51/Hkjo4esmj3kkKVR96g1l6opg==', 1, 2023, 'mahmoud.zaki@windteam.edu', 'Mechatronics', 14, 10, 2023),
    (39, 'aya_daq', 'Aya', 'Hamdy', 'AQAAAAIAAYagAAAAEKFiUPJ6MF3VU+UvFMRLBa81Dh9F3zxTMlAYYvOf26ynlDb94LFD/2yQAnisiFosxA==', 1, 2024, 'aya.hamdy@windteam.edu', 'CIE', 15, 10, 2024),
    (40, 'khaled_ops', 'Khaled', 'Shawky', 'AQAAAAIAAYagAAAAEHUltagjegaS6NmA8aC2eJqXOqnBP0yIHkkShvm7MuxOgywqo6rRAhSsaynNaMppOg==', 1, 2025, 'khaled.shawky@windteam.edu', 'Industrial', 16, 10, 2025),
    (41, 'menna_pr', 'Menna', 'Galal', 'AQAAAAIAAYagAAAAEKIHQP4yO1L40NeqJuUE+Lq4DbPGjMtRiYFnvdijs9nxPwMoEr/f8jAC2Oapkx1JSg==', 1, 2024, 'menna.galal@windteam.edu', 'Management', 17, 10, 2024),
    (42, 'hazem_comp', 'Hazem', 'Badr', 'AQAAAAIAAYagAAAAEJDWWd76WoLgPQ3IYbGRzFcrOj5w7UVjjHpUlHVx8k66sXcwnWlYGYmvisSIxwXNZQ==', 0, 2021, 'hazem.badr@windteam.edu', 'Materials', 18, 10, 2021);


 -- 1.2 [TEAM] (20 tuples) 
INSERT INTO [TEAM] (
    Team_ID, Team_Name, Team_Mission, Team_Vision, Address, Email, Phone
)
VALUES
    (1, 'The Wind Turbine Competition Team', 'Design, build, and test high-efficiency small-scale wind turbines for national and international engineering competitions.', 'Lead student-driven renewable energy innovation across Egypt and the MENA region.', 'Zewail City of Science and Technology, October Gardens, Giza, Egypt', 'contact@windteam.edu', '01012345678'),
    (2, 'Solar Car Engineering Team', 'Build ultra-efficient solar-electric vehicles for endurance racing.', 'Pioneer clean mobility across North Africa.', 'Building B, Lab 102, Zewail City, Giza', 'solar@windteam.edu', '01012345679'),
    (3, 'Formula Student Racing Team', 'Engineer single-seat electric formula racecars.', 'Train world-class automotive engineers.', 'Workshop 3, Zewail City, Giza', 'formula@windteam.edu', '01012345680'),
    (4, 'Mars Rover Robotics Team', 'Develop autonomous planetary exploration rovers.', 'Advance space robotics research in Egypt.', 'Robotics Lab 201, Zewail City, Giza', 'rover@windteam.edu', '01012345681'),
    (5, 'Autonomous UAV Drone Team', 'Design fixed-wing and multi-rotor autonomous aerial systems.', 'Lead aerial autonomy and search-and-rescue drones.', 'Aero Hangar 1, Zewail City, Giza', 'uav@windteam.edu', '01012345682'),
    (6, 'Underwater ROV Marine Team', 'Construct tethered remotely operated underwater vehicles.', 'Innovate marine inspection and ocean robotics.', 'Hydraulics Lab 105, Zewail City, Giza', 'rov@windteam.edu', '01012345683'),
    (7, 'CubeSat Nanosatellite Team', 'Develop 3U educational nanosatellites and ground stations.', 'Make orbital engineering accessible to students.', 'Space Systems Lab 304, Zewail City, Giza', 'cubesat@windteam.edu', '01012345684'),
    (8, 'Hyperloop Pod Design Team', 'Prototype magnetic levitation and vacuum-tube transit pods.', 'Accelerate high-speed sustainable transport.', 'MagLev Bay 2, Zewail City, Giza', 'hyperloop@windteam.edu', '01012345685'),
    (9, 'Eco-Marathon Urban Concept Team', 'Maximize fuel and battery efficiency in urban prototype cars.', 'Achieve record kilometers per kilowatt-hour.', 'Garage Bay 4, Zewail City, Giza', 'ecomarathon@windteam.edu', '01012345686'),
    (10, 'Autonomous Ground Vehicle Team', 'Build self-driving electric shuttles with LiDAR perception.', 'Shape safe autonomous campus transport.', 'AI & Vision Lab 210, Zewail City, Giza', 'agv@windteam.edu', '01012345687'),
    (11, 'Rocketry & Propulsion Team', 'Design high-powered sounding rockets and hybrid motors.', 'Reach 30,000 ft apogee with student avionics.', 'Propulsion Test Stand 1, Zewail City, Giza', 'rocketry@windteam.edu', '01012345688'),
    (12, 'Hydrogen Fuel Cell Team', 'Integrate PEM hydrogen fuel cells into clean powertrains.', 'Champion green hydrogen energy storage.', 'Energy Lab 112, Zewail City, Giza', 'hydrogen@windteam.edu', '01012345689'),
    (13, 'Smart Microgrid & Storage Team', 'Simulate and build hybrid wind-solar microgrid controllers.', 'Enable resilient off-grid renewable power.', 'Power Systems Lab 118, Zewail City, Giza', 'microgrid@windteam.edu', '01012345690'),
    (14, 'Bio-Inspired Robotics Team', 'Create soft and legged robots modeled after nature.', 'Bridge biomechanics and mechatronic control.', 'BioMechatronics Lab 215, Zewail City, Giza', 'biorobotics@windteam.edu', '01012345691'),
    (15, 'Concrete Canoe Civil Team', 'Engineer lightweight floatable fiber-reinforced concrete canoes.', 'Push boundaries in sustainable civil materials.', 'Materials Lab 109, Zewail City, Giza', 'canoe@windteam.edu', '01012345692'),
    (16, 'Steel Bridge Structural Team', 'Fabricate rapid-assembly high-load modular steel bridges.', 'Excel in structural optimization and welding.', 'Structures Bay 5, Zewail City, Giza', 'bridge@windteam.edu', '01012345693'),
    (17, 'Wave & Tidal Energy Team', 'Harvest marine wave energy using oscillating water columns.', 'Expand coastal renewable energy technologies.', 'Fluid Mechanics Lab 107, Zewail City, Giza', 'tidal@windteam.edu', '01012345694'),
    (18, 'Combat Robotics Arena Team', 'Build rugged 60-lb kinetic and lifter combat robots.', 'Master rapid mechanical prototyping and durability.', 'Machine Shop 2, Zewail City, Giza', 'combatbot@windteam.edu', '01012345695'),
    (19, 'Autonomous Sailboat Team', 'Develop wind-propelled autonomous ocean monitoring vessels.', 'Enable zero-emission long-endurance sea sensing.', 'Marine Basin 3, Zewail City, Giza', 'sailbot@windteam.edu', '01012345696'),
    (20, 'Agricultural Agri-Drone Team', 'Deploy multispectral crop-monitoring and precision spray UAVs.', 'Support sustainable smart agriculture in Egypt.', 'AgriTech Lab 220, Zewail City, Giza', 'agridrone@windteam.edu', '01012345697');

 -- 1.3 [PROJECT] (20 tuples; Projects 3, 11, 18 are hidden from Guests to test visibility filters) 
INSERT INTO [PROJECT] (
    Project_ID, Project_Name, Project_Status,
    P_Start_Date_Day, P_Start_Date_Month, P_Start_Date_Year, Project_IsVisible
)
VALUES
    (1, 'Wind Turbine Braking System', 'In Progress', 10, 1, 2026, 1),
    (2, 'Telemetry & Pitch Control Unit', 'In Progress', 15, 2, 2026, 1),
    (3, '2027 Confidential Blade Concept', 'Planning', 1, 9, 2026, 0),
    (4, 'Variable Pitch Hub Mechanism', 'In Progress', 20, 1, 2026, 1),
    (5, 'Carbon Fiber Composite Blade Layup', 'Completed', 5, 11, 2025, 1),
    (6, 'Permanent Magnet Generator Winding', 'In Progress', 12, 2, 2026, 1),
    (7, 'MPPT Rectifier & Load Bank Controller', 'In Progress', 18, 2, 2026, 1),
    (8, 'Nacelle Structural Finite Element Frame', 'Completed', 10, 12, 2025, 1),
    (9, 'Active Yaw Alignment Drive', 'Planning', 1, 3, 2026, 1),
    (10, 'Ultrasonic Anemometer Mast Array', 'Completed', 14, 1, 2026, 1),
    (11, 'Acoustic Noise Reduction Trailing Edge', 'Planning', 22, 3, 2026, 0),
    (12, 'Emergency Overspeed Centrifugal Lock', 'In Progress', 8, 2, 2026, 1),
    (13, 'LoRaWAN Long-Range Ground Telemetry', 'Completed', 19, 11, 2025, 1),
    (14, 'Tower Vibration Damping Collar', 'In Progress', 25, 1, 2026, 1),
    (15, 'Blade Root Tensile Test Rig', 'Completed', 3, 12, 2025, 1),
    (16, 'Digital Twin Simulink Power Predictor', 'In Progress', 11, 2, 2026, 1),
    (17, 'Weatherproof IP65 Nacelle Enclosure', 'In Progress', 17, 2, 2026, 1),
    (18, 'High-Torque Eddy Current Brake Study', 'Planning', 5, 4, 2026, 0),
    (19, 'Automated Wind Tunnel Pitot Traverse', 'Completed', 28, 10, 2025, 1),
    (20, 'Battery Dump-Load Thermal Dissipation Unit', 'In Progress', 14, 2, 2026, 1);


 -- ============================================================
   -- SECTION 2: SPECIALIZATION SUBTYPE TABLES (Disjoint -> [User])
   -- ============================================================ 

 -- 2.1 [Admin] (20 tuples) 
INSERT INTO [Admin] (UserID, Appointment_Date, Admin_Leave_Date)
VALUES
    (1, '2024-09-01', NULL),
    (6, '2025-09-15', NULL),
    (8, '2024-09-01', NULL),
    (9, '2024-09-02', NULL),
    (10, '2024-09-03', NULL),
    (11, '2024-09-04', NULL),
    (12, '2024-09-05', NULL),
    (13, '2024-09-06', NULL),
    (14, '2024-09-07', NULL),
    (15, '2024-09-08', NULL),
    (16, '2024-09-09', NULL),
    (17, '2024-09-10', NULL),
    (18, '2024-09-11', NULL),
    (19, '2024-09-12', NULL),
    (20, '2024-09-13', NULL),
    (21, '2024-09-14', NULL),
    (22, '2024-09-15', NULL),
    (23, '2024-09-16', NULL),
    (24, '2024-09-17', NULL),
    (25, '2024-09-18', '2025-06-30');

 -- 2.2 [MEMBER] (22 tuples) 
INSERT INTO [MEMBER] (UserID, Team_join_date, Leave_Date)
VALUES
    (2, '2024-09-10', NULL),
    (3, '2023-09-12', NULL),
    (4, '2025-09-20', NULL),
    (5, '2025-09-20', NULL),
    (7, '2022-09-15', '2025-06-30'),
    (26, '2024-10-02', NULL),
    (27, '2024-10-03', NULL),
    (28, '2024-10-04', NULL),
    (29, '2024-10-05', NULL),
    (30, '2024-10-06', NULL),
    (31, '2024-10-07', NULL),
    (32, '2024-10-08', NULL),
    (33, '2024-10-09', NULL),
    (34, '2024-10-10', NULL),
    (35, '2024-10-11', NULL),
    (36, '2024-10-12', NULL),
    (37, '2024-10-13', NULL),
    (38, '2024-10-14', NULL),
    (39, '2024-10-15', NULL),
    (40, '2024-10-16', NULL),
    (41, '2024-10-17', NULL),
    (42, '2024-10-18', '2025-07-01');


 -- ============================================================
   -- SECTION 3: CHILD ENTITY TABLES
   -- ============================================================ 

 -- 3.1 [SUBTEAM] (20 tuples) 
INSERT INTO [SUBTEAM] (Subteam_ID, Subteam_Name, Subteam_Description, Team_ID)
VALUES
    (1, 'Communication & Control', 'Handles sensors, telemetry, pitch control, and embedded firmware.', 1),
    (2, 'Mechanical & Braking', 'Designs the drivetrain, nacelle structure, and mechanical braking system.', 1),
    (3, 'Aerodynamics & Blades', 'Simulates airfoil profiles and manufactures composite turbine blades.', 1),
    (4, 'Power Electronics & Generator', 'Designs the PMSG, three-phase rectifier, MPPT, and dump load.', 1),
    (5, 'Structural & Materials', 'Performs FEA stress analysis and composite layup testing.', 1),
    (6, 'Embedded Firmware & RTOS', 'Develops real-time STM32 control loops and safety watchdogs.', 1),
    (7, 'Telemetry & Ground Station', 'Builds wireless dashboards, data loggers, and RF links.', 1),
    (8, 'Tower & Foundation Systems', 'Engineers the guy-wired tower, baseplate, and yaw bearing.', 1),
    (9, 'Wind Tunnel Testing & DAQ', 'Manages pitot arrays, torque transducers, and tunnel runs.', 1),
    (10, 'Safety & Compliance Engineering', 'Ensures FMEA standards, emergency stops, and competition rules.', 1),
    (11, 'Operations & Logistics', 'Coordinates lab inventory, procurement, and competition shipping.', 1),
    (12, 'Sponsorship & Media Outreach', 'Manages industry partnerships, branding, and technical documentation.', 1),
    (13, 'Pitch Actuation Systems', 'Designs servo and stepper linkages for variable blade pitch.', 1),
    (14, 'Drivetrain & Gearbox', 'Optimizes shaft couplings, bearings, and transmission efficiency.', 1),
    (15, 'CFD & Wake Modeling', 'Runs OpenFOAM and QBlade simulations for rotor wake recovery.', 1),
    (16, 'PCB Design & Harnessing', 'Routes custom multi-layer PCBs and shielded aerospace harnesses.', 1),
    (17, 'Composite Mold Fabrication', 'Machines CNC molds and vacuum-bags glass/carbon fiber parts.', 1),
    (18, 'Thermal Management', 'Models generator and dump-load heat dissipation.', 1),
    (19, 'Acoustic & Vibration Analysis', 'Measures blade tip noise and structural modal frequencies.', 1),
    (20, 'Simulation & Digital Twin', 'Maintains end-to-end MATLAB/Simulink turbine models.', 1);

 -- 3.2 [SPONSOR] (20 tuples) 
INSERT INTO [SPONSOR] (
    Sponsor_ID, Sponsor_Name, Sponsor_Type, Sponsor_Logo,
    Email, Phone, Sponsor_Description, Team_ID
)
VALUES
    (1, 'Nile Energy Systems', 'Platinum', '/logos/nile_energy.png', 'partners@nileenergy.eg', '0238540000', 'Local renewable energy company supporting the 2026 season.', 1),
    (2, 'Delta CNC Works', 'Gold', '/logos/delta_cnc.png', 'info@deltacnc.eg', '01098765432', 'Precision machining partner for rotor hub fabrication.', 1),
    (3, 'Cairo Composites Lab', 'Gold', '/logos/cairo_composites.png', 'support@cairocomposites.eg', '01011223344', 'Supplies carbon fiber weave, epoxy resin, and vacuum bagging.', 1),
    (4, 'Pharos Power Electronics', 'Platinum', '/logos/pharos_power.png', 'grants@pharospower.eg', '0227451100', 'Sponsors high-efficiency MOSFETs, inductors, and power analyzers.', 1),
    (5, 'Giza Wind & Solar Corp', 'Platinum', '/logos/giza_wind.png', 'outreach@gizawind.eg', '0238559900', 'Provides full-scale wind tunnel testing hours and anemometers.', 1),
    (6, 'Alexandria Bearings & Drives', 'Silver', '/logos/alex_bearings.png', 'sales@alexbearings.eg', '034821122', 'Donates low-friction ceramic hybrid bearings and shaft couplings.', 1),
    (7, 'Sinai Sensors & Automation', 'Gold', '/logos/sinai_sensors.png', 'edu@sinaisensors.eg', '01122334455', 'Provides rotary encoders, load cells, and optical tachometers.', 1),
    (8, 'Red Sea Alloys & Metals', 'Silver', '/logos/redsea_alloys.png', 'orders@redseaalloys.eg', '01234567890', 'Supplies aerospace-grade 7075 aluminum billets for hub machining.', 1),
    (9, 'Heliopolis PCB Prototyping', 'Silver', '/logos/helio_pcb.png', 'fab@heliopcb.eg', '0224156789', 'Sponsors rapid 4-layer PCB fabrication and stencil assembly.', 1),
    (10, 'Pyramids Logistics Group', 'Bronze', '/logos/pyramids_log.png', 'freight@pyramidslog.eg', '01055667788', 'Handles air-freight crate transport to international competitions.', 1),
    (11, 'Mediterranean Marine Tech', 'Gold', '/logos/med_marine.png', 'partners@medmarine.eg', '035412345', 'Sponsors waterproof connectors and corrosion-resistant coatings.', 1),
    (12, 'Oasis Battery & Storage', 'Silver', '/logos/oasis_battery.png', 'info@oasisbattery.eg', '01144556677', 'Provides LiFePO4 test packs and programmable electronic loads.', 1),
    (13, 'Karnak CAD & Simulation', 'Gold', '/logos/karnak_cad.png', 'academic@karnakcad.eg', '0225198877', 'Provides multi-seat CFD and FEA cloud compute licenses.', 1),
    (14, 'Suez Industrial Fasteners', 'Bronze', '/logos/suez_fasteners.png', 'sales@suezfasteners.eg', '0623344556', 'Supplies titanium and stainless steel locking hardware.', 1),
    (15, 'Luxor Laser Cutting Co.', 'Bronze', '/logos/luxor_laser.png', 'quotes@luxorlaser.eg', '0952233445', 'Provides sheet-metal laser cutting for nacelle panels.', 1),
    (16, 'Nubia CleanTech Ventures', 'Platinum', '/logos/nubia_cleantech.png', 'fund@nubiacleantech.eg', '0227923344', 'Title travel grant sponsor for student engineering teams.', 1),
    (17, 'Mansoura Magnetics Ltd.', 'Silver', '/logos/mansoura_mag.png', 'eng@mansouramag.eg', '0502233112', 'Supplies custom N52 neodymium magnets and stator laminations.', 1),
    (18, 'Aswan Hydro & Wind Grid', 'Gold', '/logos/aswan_grid.png', 'community@aswangrid.eg', '0972314567', 'Mentors students on grid-tie inverter synchronization.', 1),
    (19, 'Tanta Telemetry Systems', 'Bronze', '/logos/tanta_telemetry.png', 'support@tantatel.eg', '0403311223', 'Donates 915 MHz transceivers and high-gain directional antennas.', 1),
    (20, 'New Capital Tech Hub', 'Silver', '/logos/newcap_hub.png', 'events@newcaphub.eg', '0226145566', 'Hosts public prototype showcases and sponsor demo days.', 1);

 -- 3.3 [ACHIEVEMENT] (20 tuples; Achievements 3, 8, 14, 20 are hidden from Guests) 
INSERT INTO [ACHIEVEMENT] (
    Achievement_ID, Category, [Rank], Title, Description,
    Achievement_date, IsVisible, Team_ID
)
VALUES
    (1, 'National Competition', '2nd Place', 'National Wind Turbine Competition 2026', 'Awarded 2nd overall for peak power curve stability.', '2026-05-18', 1, 1),
    (2, 'Technical Award', '1st Place', 'Best Braking Safety Design 2026', 'Zero-fault emergency stop under 18 m/s wind tunnel gusts.', '2026-05-18', 1, 1),
    (3, 'Internal Benchmark', 'Passed', 'Prototype Bench Stress Trial', 'Internal durability validation log (not public).', '2026-08-05', 0, 1),
    (4, 'International Competition', '3rd Place', 'MENA Renewable Energy Challenge 2025', 'Bronze medal among 28 regional university teams.', '2025-11-12', 1, 1),
    (5, 'Technical Award', '1st Place', 'Highest Cut-In Efficiency Award 2025', 'Generated measurable power at 2.8 m/s low wind speed.', '2025-11-12', 1, 1),
    (6, 'Design Review', '1st Place', 'Best Preliminary Design Report (PDR)', 'Top-scored 60-page aerodynamic and structural report.', '2026-02-14', 1, 1),
    (7, 'Innovation Award', 'Winner', 'Smart Telemetry & Pitch Control Prize', 'Recognized for real-time closed-loop blade feathering.', '2026-05-19', 1, 1),
    (8, 'Internal Benchmark', 'Passed', '500-Hour Bearing Endurance Run', 'Continuous dyno run without thermal degradation.', '2026-07-10', 0, 1),
    (9, 'National Competition', '1st Place', 'Egyptian Engineering Day CleanTech Track', 'First place in sustainable power generation prototypes.', '2025-09-25', 1, 1),
    (10, 'Poster Presentation', '2nd Place', 'IEEE PES Student Poster Showcase', 'Presented custom PMSG electromagnetic optimization.', '2025-12-03', 1, 1),
    (11, 'Safety Certification', 'Certified', 'Zero-Incident Wind Tunnel Clearance', 'Passed full mechanical and electrical safety audit.', '2026-04-02', 1, 1),
    (12, 'Manufacturing Award', '1st Place', 'Best Composite Blade Surface Finish', 'Lowest drag coefficient measured in tunnel calibration.', '2026-05-17', 1, 1),
    (13, 'Community Outreach', 'Winner', 'STEM Renewable Energy Workshop Award', 'Trained 150 high school students on mini wind turbines.', '2026-03-21', 1, 1),
    (14, 'Internal Benchmark', 'Draft', '2027 Airfoil Polars Comparison', 'Preliminary confidential CFD sweep across 12 airfoils.', '2026-09-15', 0, 1),
    (15, 'Regional Hackathon', '1st Place', 'Cairo Green Grid Simulation Sprint', 'Built real-time wind forecasting and load balancing model.', '2026-01-29', 1, 1),
    (16, 'Technical Award', '2nd Place', 'Lowest Acoustic Signature Rotor', 'Measured 48 dBA at 10 m/s rated wind speed.', '2026-05-18', 1, 1),
    (17, 'Grant Award', 'Selected', 'ASME Student Design Travel Grant', 'Awarded international competition travel funding.', '2026-03-10', 1, 1),
    (18, 'University Honor', 'Winner', 'Zewail City Dean Innovation Cup', 'Recognized as top student engineering project of the year.', '2026-06-11', 1, 1),
    (19, 'Technical Award', '1st Place', 'Fastest Pitch Feathering Response', 'Full blade feathering achieved in 180 milliseconds.', '2026-05-18', 1, 1),
    (20, 'Internal Benchmark', 'Passed', 'IP65 Rain & Dust Ingress Test', 'Nacelle electronics passed simulated desert storm test.', '2026-08-22', 0, 1);

 -- 3.4 [EVENT] (20 tuples) 
INSERT INTO [EVENT] (
    Event_ID, Event_Title, Event_Description,
    Event_Date_Day, Event_Date_Month, Event_Date_Year, Member_ID, Admin_ID
)
VALUES
    (1, 'Weekly Control Subteam Call', 'Sync on PID pitch controller tuning and sensor wiring.', 28, 11, 2026, 2, NULL),
    (2, 'Full Team Wind Tunnel Demo', 'Public demonstration of the 2026 turbine prototype.', 10, 12, 2026, NULL, 1),
    (3, 'Braking Assembly Workshop', 'Hands-on caliper mounting and torque calibration.', 3, 12, 2026, 4, NULL),
    (4, 'Aerodynamics CFD Review', 'Compare QBlade and OpenFOAM lift-to-drag curves.', 12, 12, 2026, 5, NULL),
    (5, 'Sponsor Pitch & Demo Day', 'Present 2026 season milestones to industry partners.', 18, 12, 2026, NULL, 6),
    (6, 'PCB Soldering & Harnessing Lab', 'Assemble telemetry boards and shielded sensor cables.', 22, 12, 2026, 3, NULL),
    (7, 'Composite Blade Vacuum Infusion', 'Lay up carbon fiber skin for Blade Set B.', 27, 12, 2026, 27, NULL),
    (8, 'New Year Design Freeze Audit', 'Final CAD and BOM sign-off before machining.', 5, 1, 2027, NULL, 8),
    (9, 'Generator Dyno Efficiency Test', 'Measure 3-phase voltage and torque across 200-1500 RPM.', 11, 1, 2027, 29, NULL),
    (10, 'Emergency Brake Drop-Weight Test', 'Verify mechanical caliper stop time under max load.', 16, 1, 2027, 26, NULL),
    (11, 'Telemetry Ground Station Trial', 'Test 100 Hz wireless packet streaming at 500m range.', 21, 1, 2027, 32, NULL),
    (12, 'General Team Townhall Meeting', 'Monthly progress update and competition travel logistics.', 26, 1, 2027, NULL, 9),
    (13, 'Pitch Servo Endurance Cycling', 'Run 10,000 pitch actuation cycles on test bench.', 2, 2, 2027, 28, NULL),
    (14, 'Tower Guy-Wire Tensioning Drill', 'Practice rapid field assembly and laser alignment.', 8, 2, 2027, 36, NULL),
    (15, 'Safety & FMEA Walkthrough', 'Review emergency shutdown procedures with all leads.', 14, 2, 2027, NULL, 10),
    (16, 'Acoustic Microphone Array Run', 'Record rotor noise spectrum inside test section.', 20, 2, 2027, 35, NULL),
    (17, 'MPPT Load Bank Thermal Run', 'Monitor dump-load resistor temperatures at peak power.', 25, 2, 2027, 34, NULL),
    (18, 'Mock Competition Inspection', 'Simulate official scrutineering and rulebook checks.', 4, 3, 2027, NULL, 11),
    (19, 'Final Integrated Tunnel Run', 'Full turbine system test at 5 to 18 m/s wind speeds.', 12, 3, 2027, 30, NULL),
    (20, 'Competition Crate Packing Day', 'Inventory tools, spare blades, and pack shipping crates.', 19, 3, 2027, NULL, 12);

 -- 3.5 [TIMELINE] (20 tuples; odd/even visibility mix for Guest vs Member tests) 
INSERT INTO [TIMELINE] (timeLine_ID, title, DESCRIPTION_, isVisible, member_ID, Admin_ID)
VALUES
    (1, 'Competition Run-up Timeline', 'Master team schedule leading up to the national finals.', 1, NULL, 1),
    (2, 'Control Subteam Sprint 4', 'Internal embedded firmware integration milestones.', 0, 2, NULL),
    (3, 'Mechanical & Braking Roadmap', 'CAD freeze, CNC machining, and caliper bench testing.', 1, 4, NULL),
    (4, 'Aerodynamics & Blade Production', 'Airfoil selection, mold milling, and composite curing.', 1, 5, NULL),
    (5, 'Power Electronics Integration', 'PMSG winding, rectifier PCB, and MPPT tuning schedule.', 1, 29, NULL),
    (6, 'Public Outreach & Sponsor Events', 'Public demos, STEM workshops, and sponsor showcases.', 1, NULL, 6),
    (7, 'Wind Tunnel Campaign Phase 1', 'Baseline rotor characterization and pitot calibration.', 1, NULL, 8),
    (8, 'Wind Tunnel Campaign Phase 2', 'Closed-loop pitch and emergency braking validation.', 0, 30, NULL),
    (9, 'Safety & Scrutineering Prep', 'FMEA documentation, kill-switch wiring, and safety audits.', 1, NULL, 9),
    (10, 'Telemetry & Ground UI Sprint', 'Real-time dashboard plots and SD-card logging.', 0, 32, NULL),
    (11, 'Structural FEA & Vibration Study', 'Nacelle frame stress verification and modal testing.', 1, 36, NULL),
    (12, '2026-2027 Academic Season Overview', 'High-level public milestones for the entire competition year.', 1, NULL, 10),
    (13, 'Pitch Mechanism Bench Validation', 'Actuator linkage assembly and response-time testing.', 0, 28, NULL),
    (14, 'Tower & Yaw Assembly Schedule', 'Mast fabrication, bearing fitment, and field erection.', 1, 26, NULL),
    (15, 'Procurement & BOM Freeze Timeline', 'Component lead times, vendor orders, and customs tracking.', 0, NULL, 11),
    (16, 'PDR & Technical Report Writing', 'Drafting, peer review, and submission of design reports.', 1, NULL, 12),
    (17, 'Acoustic & Wake Optimization', 'Trailing-edge serration trials and wake measurements.', 0, 35, NULL),
    (18, 'Dump-Load & Thermal Endurance', 'High-current resistor bank testing and cooling validation.', 0, 34, NULL),
    (19, 'Pre-Competition Mock Finals', 'Full dress rehearsal for pitch presentation and live demo.', 1, NULL, 13),
    (20, '2027 R&D Concept Exploration', 'Early feasibility timeline for next-generation blades.', 0, NULL, 14);

 -- 3.6 [MILESTONE] (20 tuples) 
INSERT INTO [MILESTONE] (mileStone_ID, title, status_, target_date, DESCRIPTION_, Admin_ID)
VALUES
    (1, 'Braking Prototype Tested', 'In Progress', '2026-12-05', 'Complete emergency stop test at max RPM.', 1),
    (2, 'Telemetry Link Verified', 'Completed', '2026-10-20', 'Achieve stable 100 Hz wireless telemetry stream.', 1),
    (3, 'Final Competition Sign-off', 'Pending', '2026-12-20', 'Full system integration and safety inspection.', 6),
    (4, 'Preliminary Design Report Submitted', 'Completed', '2026-02-10', 'Submit 60-page PDR to competition judges.', 8),
    (5, 'Blade Mold CNC Machining Complete', 'Completed', '2026-03-15', 'Finish upper and lower aluminum blade molds.', 9),
    (6, 'First Carbon Blade Set Cured', 'Completed', '2026-04-01', 'Demold and weigh three matched composite blades.', 10),
    (7, 'PMSG Stator Winding Verified', 'Completed', '2026-04-18', 'Confirm phase balance and back-EMF constant.', 11),
    (8, 'Nacelle Frame Welded & Coated', 'Completed', '2026-05-02', 'Complete structural welding and anti-rust coating.', 12),
    (9, 'Pitch Control Loop Tuned', 'In Progress', '2026-12-12', 'Eliminate overshoot during step wind gusts.', 13),
    (10, 'MPPT Efficiency Above 94%', 'In Progress', '2026-12-18', 'Validate converter efficiency across rated load.', 14),
    (11, 'Emergency Kill-Switch Certified', 'Completed', '2026-11-05', 'Verify redundant hardware and wireless e-stop.', 15),
    (12, 'Tower Field Erection Under 20 Min', 'Pending', '2027-01-15', 'Time full crew assembly and guy-wire leveling.', 16),
    (13, '1000-Hour Bearing Fatigue Check', 'Pending', '2027-01-28', 'Inspect main shaft bearings after dyno endurance.', 17),
    (14, 'Ground Station Dashboard v2 Live', 'In Progress', '2026-12-14', 'Deploy live power curve and RPM telemetry UI.', 18),
    (15, 'Acoustic Noise Below 50 dBA', 'Pending', '2027-02-10', 'Verify trailing-edge noise mitigation in tunnel.', 19),
    (16, 'Critical Design Review (CDR) Passed', 'Pending', '2027-02-22', 'Present final test data to faculty and judges.', 20),
    (17, 'Spare Parts & Tool Kit Complete', 'Pending', '2027-03-01', 'Pack backup sensors, fasteners, and spare blade.', 21),
    (18, 'Full Wind Tunnel Power Curve Mapped', 'Pending', '2027-03-10', 'Record Cp vs TSR across 3 to 18 m/s wind speeds.', 22),
    (19, 'International Freight Clearance', 'Pending', '2027-03-18', 'Complete ATA Carnet and crate customs paperwork.', 23),
    (20, 'Competition Finals Readiness', 'Pending', '2027-03-25', 'Final pre-flight checklist signed by all leads.', 24);

 -- 3.7 [DOCUMENT] (25 tuples; includes Report, Submission, BOM, and Gallery photos) 
INSERT INTO [DOCUMENT] (
    Document_ID, Document_Filename, Document_FilePath, Document_Type,
    Document_Fileformat, D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year, [User_ID]
)
VALUES
    (1, 'Braking_System_Design_Report.pdf', '/docs/braking_report.pdf', 'Report', 'pdf', 15, 10, 2026, 4),
    (2, 'Brake_Model_Submission_v1.pdf', '/submissions/brake_model_v1.pdf', 'Submission', 'pdf', 18, 11, 2026, 2),
    (3, 'Control_PCB_BOM.xlsx', '/docs/control_pcb_bom.xlsx', 'BOM', 'xlsx', 5, 11, 2026, 3),
    (4, 'Wind_Tunnel_Test_Photo1.jpg', '/gallery/wind_tunnel_01.jpg', 'Gallery', 'jpg', 20, 10, 2026, 1),
    (5, 'Team_Competition_Photo2.jpg', '/gallery/team_2026_02.jpg', 'Gallery', 'jpg', 22, 10, 2026, 1),
    (6, 'Airfoil_CFD_Polars_Report.pdf', '/docs/airfoil_cfd_polars.pdf', 'Report', 'pdf', 25, 10, 2026, 5),
    (7, 'Pitch_Controller_Firmware_v2.zip', '/submissions/pitch_fw_v2.zip', 'Submission', 'zip', 19, 11, 2026, 28),
    (8, 'Mechanical_Fasteners_BOM.xlsx', '/docs/mech_fasteners_bom.xlsx', 'BOM', 'xlsx', 8, 11, 2026, 26),
    (9, 'Nacelle_FEA_Stress_Analysis.pdf', '/docs/nacelle_fea_report.pdf', 'Report', 'pdf', 12, 11, 2026, 36),
    (10, 'Rotor_Hub_Machining_Photo.jpg', '/gallery/rotor_hub_cnc.jpg', 'Gallery', 'jpg', 14, 11, 2026, 6),
    (11, 'Blade_Layup_Workshop_Photo.jpg', '/gallery/blade_layup_03.jpg', 'Gallery', 'jpg', 16, 11, 2026, 27),
    (12, 'PMSG_Electromagnetic_Design.pdf', '/docs/pmsg_em_design.pdf', 'Report', 'pdf', 17, 11, 2026, 29),
    (13, 'MPPT_Schematic_Submission.pdf', '/submissions/mppt_schematic.pdf', 'Submission', 'pdf', 20, 11, 2026, 34),
    (14, 'Telemetry_Packet_Log_Sample.csv', '/submissions/telemetry_log.csv', 'Submission', 'csv', 21, 11, 2026, 32),
    (15, 'Electronics_Bench_Testing.jpg', '/gallery/elec_bench_04.jpg', 'Gallery', 'jpg', 23, 11, 2026, 3),
    (16, 'FMEA_Safety_Risk_Matrix.xlsx', '/docs/fmea_safety_matrix.xlsx', 'BOM', 'xlsx', 24, 11, 2026, 9),
    (17, 'Tower_GuyWire_Load_Calc.pdf', '/submissions/tower_load_calc.pdf', 'Submission', 'pdf', 25, 11, 2026, 36),
    (18, 'Simulink_Digital_Twin_Model.slx', '/submissions/digital_twin.slx', 'Submission', 'slx', 26, 11, 2026, 30),
    (19, 'Team_Award_Ceremony_Photo.jpg', '/gallery/award_ceremony_05.jpg', 'Gallery', 'jpg', 27, 11, 2026, 1),
    (20, 'Acoustic_Tunnel_Calibration.pdf', '/docs/acoustic_calibration.pdf', 'Report', 'pdf', 28, 11, 2026, 35),
    (21, 'Composite_Tensile_Coupon_Data.xlsx', '/submissions/tensile_coupons.xlsx', 'Submission', 'xlsx', 29, 11, 2026, 33),
    (22, 'Yaw_Bearing_Tolerance_Sheet.pdf', '/submissions/yaw_tolerance.pdf', 'Submission', 'pdf', 30, 11, 2026, 31),
    (23, 'Ground_Station_UI_Mockup.png', '/gallery/ground_ui_preview.png', 'Gallery', 'png', 1, 12, 2026, 39),
    (24, 'Dump_Load_Thermal_Curves.pdf', '/submissions/dumpload_thermal.pdf', 'Submission', 'pdf', 2, 12, 2026, 37),
    (25, 'Full_Turbine_Assembly_Render.jpg', '/gallery/turbine_render_06.jpg', 'Gallery', 'jpg', 3, 12, 2026, 4);

 -- 3.8 [TASK] (20 tuples) 
INSERT INTO [TASK] (
    Task_ID, Task_Title, Task_Description, Task_Deliverables,
    Task_Status, Task_Priority,
    T_Start_Date_Day, T_Start_Date_Month, T_Start_Date_Year,
    T_Due_Date_Day, T_Due_Date_Month,
    Project_ID, Subteam_ID, Lead_Member_ID
)
VALUES
    (1, 'Model Braking System', 'Create a mathematical and CAD model of the turbine brake.', 'CAD assembly + PDF calculations', 'In Progress', 'High', 1, 11, 2026, 30, 11, 1, 1, 2),
    (2, 'Calibrate RPM Optical Sensor', 'Verify Hall-effect and optical RPM readings up to 1500 RPM.', 'Calibration CSV + test summary', 'Completed', 'Medium', 5, 10, 2026, 25, 10, 2, 1, 2),
    (3, 'Machining Rotor Hub Flange', 'Prepare CNC G-code and tolerance drawings for hub flange.', 'STEP file + tolerance sheet', 'Pending', 'High', 12, 11, 2026, 8, 12, 1, 2, 4),
    (4, 'Optimize NACA 4412 Blade Twist', 'Run QBlade BEMT sweep for 5 to 14 m/s wind speeds.', 'Polar tables + CAD loft', 'Completed', 'High', 2, 10, 2026, 28, 10, 5, 3, 5),
    (5, 'Wind Stator Coils for PMSG', 'Wind 12 copper stator coils and test phase resistance.', 'Resistance log + continuity check', 'In Progress', 'High', 10, 11, 2026, 12, 12, 6, 4, 29),
    (6, 'Run FEA on Nacelle Welded Joints', 'Apply 2.5x safety factor aerodynamic thrust loads in ANSYS.', 'Von Mises stress report', 'Completed', 'Medium', 15, 10, 2026, 10, 11, 8, 5, 36),
    (7, 'Implement STM32 Watchdog Timer', 'Configure hardware watchdog and overspeed trip interrupt.', 'C firmware module + bench log', 'In Progress', 'High', 14, 11, 2026, 15, 12, 2, 6, 28),
    (8, 'Build WebSocket Telemetry Logger', 'Stream real-time voltage, current, and RPM to CSV.', 'Python/C# logger + sample CSV', 'Completed', 'Medium', 1, 10, 2026, 20, 10, 13, 7, 32),
    (9, 'Calculate Guy-Wire Anchor Loads', 'Determine turnbuckle tension for 20 m/s gust survival.', 'Structural calculation sheet', 'In Progress', 'High', 18, 11, 2026, 18, 12, 14, 8, 36),
    (10, 'Calibrate Pitot-Static Tube Array', 'Zero differential pressure transducers in tunnel.', 'Calibration curve spreadsheet', 'Completed', 'Low', 8, 10, 2026, 22, 10, 19, 9, 30),
    (11, 'Draft Emergency Shutdown SOP', 'Write step-by-step hardware e-stop protocol for judges.', 'Signed FMEA & SOP PDF', 'In Progress', 'High', 20, 11, 2026, 14, 12, 12, 10, 3),
    (12, 'Order Aerospace Bearings & Seals', 'Finalize supplier quotes and delivery schedule.', 'Purchase order + invoice tracker', 'Completed', 'Medium', 3, 11, 2026, 19, 11, 4, 11, 40),
    (13, 'Design Sponsor Brochure Layout', 'Prepare 2026 technical spec sheet for industry sponsors.', 'Print-ready PDF brochure', 'Completed', 'Low', 6, 11, 2026, 24, 11, 16, 12, 41),
    (14, 'Assemble Pitch Servo Linkage', 'Machine aluminum pushrods and test zero-backlash joints.', 'Assembled hub + travel video', 'In Progress', 'High', 15, 11, 2026, 20, 12, 4, 13, 28),
    (15, 'Select Main Shaft Tapered Bearings', 'Verify axial and radial load ratings for 2000 RPM.', 'Bearing life calculation PDF', 'Completed', 'Medium', 12, 10, 2026, 2, 11, 14, 14, 26),
    (16, 'Simulate 3D Rotor Wake in OpenFOAM', 'Run transient k-omega SST wake simulation at rated TSR.', 'Velocity contour plots + report', 'Pending', 'Medium', 22, 11, 2026, 28, 12, 3, 15, 35),
    (17, 'Route 4-Layer MPPT Control PCB', 'Complete DRC check and generate Gerber files for fab.', 'Gerber zip + schematic PDF', 'In Progress', 'High', 16, 11, 2026, 16, 12, 7, 16, 34),
    (18, 'Vacuum Bag Carbon Blade Set B', 'Infuse epoxy resin and cure at 60 C for 8 hours.', 'Cured blades + mass balance log', 'Pending', 'High', 25, 11, 2026, 22, 12, 5, 17, 27),
    (19, 'Test Dump-Load Resistor Heatsink', 'Measure heatsink temperature at 1.5 kW continuous load.', 'Thermal camera images + log', 'In Progress', 'Medium', 19, 11, 2026, 21, 12, 20, 18, 37),
    (20, 'Measure Blade Trailing-Edge Noise', 'Analyze FFT acoustic spectrum with serrated tape.', 'dBA vs frequency plot', 'Pending', 'Low', 26, 11, 2026, 30, 12, 11, 19, 35);


     -- Fix: seed tasks had no due year 
UPDATE [TASK] SET T_Due_Date_Year = 2026 WHERE T_Due_Date_Year IS NULL;

/* Link seeded tasks to timelines so Timeline views display task deadlines (Issue #19 A1) */
UPDATE [TASK] SET Timeline_ID = 1 WHERE Task_ID IN (1, 3, 5, 11);
UPDATE [TASK] SET Timeline_ID = 2 WHERE Task_ID IN (2, 7, 14);
UPDATE [TASK] SET Timeline_ID = 3 WHERE Task_ID IN (6, 9, 15);
UPDATE [TASK] SET Timeline_ID = 4 WHERE Task_ID IN (4, 16, 18);
UPDATE [TASK] SET Timeline_ID = 5 WHERE Task_ID IN (17, 19);
UPDATE [TASK] SET Timeline_ID = 10 WHERE Task_ID IN (8);
UPDATE [TASK] SET Timeline_ID = 7 WHERE Task_ID IN (10);
UPDATE [TASK] SET Timeline_ID = 15 WHERE Task_ID IN (12);
UPDATE [TASK] SET Timeline_ID = 6 WHERE Task_ID IN (13);
UPDATE [TASK] SET Timeline_ID = 17 WHERE Task_ID IN (20);


 -- 3.9 [DISCUSSION_PAGE] (20 tuples) 
INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
VALUES
    (1, 'Braking System Feasibility Discussion', 'Evaluating pad materials and thermal dissipation under load.', '2026-11-10', 2),
    (2, 'Telemetry Packet Loss Troubleshooting', 'Debugging RF interference near the generator coils.', '2026-11-14', 3),
    (3, 'Blade Airfoil Selection for Low Wind', 'Comparing SG6043 vs NACA 4412 cut-in torque performance.', '2026-11-15', 5),
    (4, 'MPPT Converter Switching Frequency', 'Trade-offs between 20 kHz and 40 kHz inductor core losses.', '2026-11-16', 29),
    (5, 'Nacelle Frame Weight Reduction', 'Replacing solid steel gussets with laser-cut aluminum ribs.', '2026-11-17', 36),
    (6, 'Pitch Servo Torque Margin Check', 'Calculating aerodynamic pitching moment at 18 m/s gusts.', '2026-11-18', 28),
    (7, 'Wind Tunnel Mounting Adapter', 'Aligning tower flange bolt pattern with tunnel floor plate.', '2026-11-19', 30),
    (8, 'Emergency E-Stop Circuit Redundancy', 'Wiring dual normally-closed relays for fail-safe braking.', '2026-11-20', 9),
    (9, 'Composite Resin Cure Schedule', 'Adjusting post-cure oven ramp rate to prevent warping.', '2026-11-21', 27),
    (10, 'Ground Station Dashboard Layout', 'Deciding which live KPIs to display for competition judges.', '2026-11-22', 32),
    (11, 'Bearing Preload & Shaft Alignment', 'Preventing thermal binding during extended dyno runs.', '2026-11-23', 26),
    (12, 'Dump-Load Resistor Sizing', 'Selecting wirewound resistor bank for overspeed protection.', '2026-11-24', 34),
    (13, 'Competition Packing & Spare Parts', 'Checklist of critical spares to bring to the competition site.', '2026-11-25', 40),
    (14, 'Acoustic Noise Mitigation Ideas', 'Testing sawtooth trailing-edge serrations on blade tips.', '2026-11-26', 35),
    (15, 'Simulink Model Validation Data', 'Matching simulated Cp curve with October tunnel measurements.', '2026-11-27', 30),
    (16, 'Sponsor Demo Day Presentation Flow', 'Coordinating live rotor spin-up demo with slide deck.', '2026-11-28', 41),
    (17, 'Shielded Cable Routing in Nacelle', 'Separating high-current 3-phase lines from encoder signals.', '2026-11-29', 3),
    (18, 'Yaw Bearing Friction Measurement', 'Testing passive tail-vane tracking vs active stepper yaw.', '2026-11-30', 4),
    (19, 'Coupon Tensile Test Results Review', 'Analyzing carbon-epoxy ultimate tensile strength samples.', '2026-12-01', 33),
    (20, '2027 Next-Gen Shrouded Turbine Brainstorm', 'Early ideas for diffuser-augmented wind turbine concept.', '2026-12-02', 1);

 -- 3.10 [MESSAGE] (23 tuples) - post_date is DATETIME, so each message has a time of day 
INSERT INTO [MESSAGE] (msg_ID, Content, post_date, User_ID, Page_ID)
VALUES
    (1, 'Should we go with sintered metallic pads or ceramic pads for the emergency brake?', '2026-11-10 09:15:00', 2, 1),
    (2, 'Sintered pads handle wet/dusty outdoor testing better—uploading the friction table.', '2026-11-11 10:40:00', 4, 1),
    (3, 'Shielding the UART cable cut packet drops from 8% down to under 1%.', '2026-11-14 11:05:00', 3, 2),
    (4, 'I also added a 100 uF decoupling capacitor across the transceiver 3.3V rail.', '2026-11-14 13:20:00', 28, 2),
    (5, 'SG6043 gives 11% higher Cp at Reynolds number 150,000 in QBlade.', '2026-11-15 14:45:00', 5, 3),
    (6, 'Let us verify the root thickness so the spar fits cleanly inside SG6043.', '2026-11-15 16:10:00', 27, 3),
    (7, 'At 30 kHz the ferrite core stays under 55 C at full 1.2 kW output.', '2026-11-16 17:30:00', 29, 4),
    (8, 'Switching to 6061-T6 aluminum ribs saves 3.4 kg on the nacelle frame.', '2026-11-17 19:05:00', 36, 5),
    (9, 'Peak pitching torque at 18 m/s is 2.1 Nm; our servo is rated for 4.5 Nm.', '2026-11-18 09:15:00', 28, 6),
    (10, 'The tunnel adapter plate CAD has been verified against the facility drawing.', '2026-11-19 10:40:00', 30, 7),
    (11, 'Dual series relays ensure power cuts immediately if either loop opens.', '2026-11-20 11:05:00', 9, 8),
    (12, 'Ramping at 1 C/min up to 65 C prevented any trailing-edge twist on the test coupon.', '2026-11-21 13:20:00', 27, 9),
    (13, 'Judges loved seeing live Cp and wind speed plotted side-by-side last year.', '2026-11-22 14:45:00', 32, 10),
    (14, 'Using a wave spring washer on the rear bearing eliminated axial play.', '2026-11-23 16:10:00', 26, 11),
    (15, 'Four 2-ohm 500W aluminum-housed resistors in series-parallel handle worst-case load.', '2026-11-24 17:30:00', 34, 12),
    (16, 'Added a spare optical encoder and crimping tool kit to the travel crate list.', '2026-11-25 19:05:00', 40, 13),
    (17, 'Serrated trailing-edge tape dropped high-frequency whistle by 4 dBA.', '2026-11-26 09:15:00', 35, 14),
    (18, 'Simulink power curve matches tunnel data within 3.2% across the whole range.', '2026-11-27 10:40:00', 30, 15),
    (19, 'Slides are locked—we will run the live telemetry demo at minute 6 of the pitch.', '2026-11-28 11:05:00', 41, 16),
    (20, 'Routed encoder twisted pairs along the top channel away from generator phases.', '2026-11-29 13:20:00', 3, 17),
    (21, 'Teflon thrust washer reduced yaw breakaway torque by nearly half.', '2026-11-30 14:45:00', 4, 18),
    (22, 'All five carbon-epoxy coupons exceeded 580 MPa ultimate tensile strength.', '2026-12-01 16:10:00', 33, 19),
    (23, 'Let us archive all 2027 diffuser concepts in the confidential project folder.', '2026-12-02 17:30:00', 1, 20);

 -- 3.11 [FEEDBACK] (20 tuples) 
INSERT INTO [FEEDBACK] (Feedback_ID, Comment, Rating, feedback_date, UserID, Document_ID)
VALUES
    (1, 'The model is missing the friction calculations for emergency stop torque.', 3, '2026-11-19', 4, 2),
    (2, 'BOM part numbers and supplier links are complete and verified.', 5, '2026-11-08', 2, 3),
    (3, 'Clean CFD convergence plots; add a summary table at 8 m/s and 12 m/s.', 4, '2026-10-27', 5, 6),
    (4, 'Watchdog reset timing tested and verified on the STM32 board—great work.', 5, '2026-11-20', 2, 7),
    (5, 'Include McMaster-Carr equivalent metric thread specs for backup sourcing.', 4, '2026-11-10', 4, 8),
    (6, 'Mesh refinement around the main bearing housing looks very solid.', 5, '2026-11-14', 4, 9),
    (7, 'Stator slot fill factor calculations are accurate and well documented.', 5, '2026-11-18', 29, 12),
    (8, 'Add snubber diodes across the buck converter MOSFETs before fab.', 3, '2026-11-21', 29, 13),
    (9, 'Zero packet loss over 10-minute bench capture; timestamps are monotonic.', 5, '2026-11-22', 3, 14),
    (10, 'Add severity rating for sudden loss of grid load during high wind.', 4, '2026-11-25', 3, 16),
    (11, 'Safety factor of 3.1 on guy-wire anchors exceeds competition requirements.', 5, '2026-11-26', 4, 17),
    (12, 'Simulink block diagram is modular and matches physical sensor scaling.', 5, '2026-11-27', 2, 18),
    (13, 'Include background tunnel noise floor curve on the same figure.', 4, '2026-11-29', 5, 20),
    (14, 'Coupon failure modes were all valid gauge-section breaks—approved.', 5, '2026-11-30', 4, 21),
    (15, 'Specify H7/g6 shaft fit tolerance explicitly on the hub drawing.', 4, '2026-12-01', 4, 22),
    (16, 'Steady-state heatsink temp of 68 C is well within safe limits.', 5, '2026-12-03', 29, 24),
    (17, 'Braking report executive summary is clear and ready for PDR inclusion.', 5, '2026-10-18', 2, 1),
    (18, 'Great photo documentation of the wind tunnel pitot setup.', 5, '2026-10-21', 3, 4),
    (19, 'Clear close-up of the CNC machined hub bore and keyway.', 5, '2026-11-15', 4, 10),
    (20, 'Clean vacuum bag seal with zero resin starvation along the leading edge.', 5, '2026-11-17', 5, 11);

 -- 3.12 [ASSISTANCE_REQUEST] (20 tuples) 
INSERT INTO [ASSISTANCE_REQUEST] (
    Request_ID, Title, Status, feedback_date, Description, UserID, Task_ID
)
VALUES
    (1, 'Help choosing brake pad material', 'Pending', '2026-11-18', 'Need guidance comparing friction coefficients at 120 C.', 2, 1),
    (2, 'Access to lab oscilloscope', 'Resolved', '2026-11-12', 'Need booking slot to test RPM sensor noise.', 3, 2),
    (3, 'ANSYS Fluent license checkout issue', 'Resolved', '2026-11-13', 'Floating license server timed out during 3D mesh run.', 35, 6),
    (4, 'CNC 4-axis post-processor verification', 'Pending', '2026-11-19', 'Need lead review of G-code toolpaths before cutting hub.', 26, 3),
    (5, 'Epoxy hardener ratio for cold weather', 'Resolved', '2026-11-15', 'Workshop temperature dropped to 17 C; need cure adjustment.', 27, 18),
    (6, 'STM32 CAN bus termination resistor value', 'Resolved', '2026-11-16', 'Confirming 120-ohm termination on both ends of mast bus.', 28, 7),
    (7, '3-phase rectifier heatsink thermal paste', 'Pending', '2026-11-20', 'Requesting high-conductivity thermal pads from electronics stock.', 29, 5),
    (8, 'Pitot tube differential sensor calibration', 'Resolved', '2026-11-17', 'Need reference manometer to verify zero-offset drift.', 30, 10),
    (9, 'SolidWorks PDM vault check-in conflict', 'Resolved', '2026-11-18', 'Nacelle subassembly file locked by another user.', 31, 14),
    (10, '915 MHz antenna SMA bulkhead adapter', 'Pending', '2026-11-21', 'Need right-angle SMA adapter to clear nacelle top hatch.', 32, 8),
    (11, 'Instron tensile machine booking', 'Resolved', '2026-11-19', 'Requesting 2-hour slot in Materials Lab for coupon testing.', 33, 12),
    (12, 'Gate driver bootstrap capacitor sizing', 'Pending', '2026-11-22', 'Verifying high-side MOSFET turn-on time at 100% duty cycle.', 34, 17),
    (13, 'Weld inspection dye-penetrant kit', 'Resolved', '2026-11-20', 'Need NDT spray kit to inspect tower baseplate fillet welds.', 36, 6),
    (14, 'Programmable DC load bank reservation', 'Pending', '2026-11-23', 'Testing dump-load switching transient at 48V 30A.', 37, 19),
    (15, 'Torque transducer shaft coupling bore', 'Resolved', '2026-11-21', 'Need 12mm-to-15mm flexible beam coupling for dyno bench.', 38, 15),
    (16, 'Grafana dashboard port forwarding', 'Resolved', '2026-11-22', 'Need local network port rule for live tunnel telemetry screen.', 39, 8),
    (17, 'Customs invoice format for bearings', 'Pending', '2026-11-24', 'Need university tax exemption letter for imported bearings.', 40, 12),
    (18, 'High-res team logo vector file', 'Resolved', '2026-11-23', 'Need SVG version of team crest for sponsor banner printing.', 41, 13),
    (19, 'Keyway broach tool availability', 'Pending', '2026-11-25', 'Checking if machine shop has 5mm metric keyway broach.', 4, 3),
    (20, 'Backup LiPo battery safety storage bag', 'Resolved', '2026-11-24', 'Requesting fireproof charging bag for pitch servo battery.', 5, 14),
    (6, 'STM32 CAN bus termination resistor value', 'Resolved', '2026-11-16', 'Confirming 120-ohm termination on both ends of mast bus.', 28, 7),
    (7, '3-phase rectifier heatsink thermal paste', 'Pending', '2026-11-20', 'Requesting high-conductivity thermal pads from electronics stock.', 29, 19),
    (8, 'Pitot tube differential sensor calibration', 'Resolved', '2026-11-17', 'Need reference manometer to verify zero-offset drift.', 30, 10),
    (9, 'SolidWorks PDM vault check-in conflict', 'Resolved', '2026-11-18', 'Nacelle subassembly file locked by another user.', 31, 13),
    (10, '915 MHz antenna SMA bulkhead adapter', 'Pending', '2026-11-21', 'Need right-angle SMA adapter to clear nacelle top hatch.', 32, 8),
    (11, 'Instron tensile machine booking', 'Resolved', '2026-11-19', 'Requesting 2-hour slot in Materials Lab for coupon testing.', 33, 6),
    (12, 'Gate driver bootstrap capacitor sizing', 'Pending', '2026-11-22', 'Verifying high-side MOSFET turn-on time at 100% duty cycle.', 34, 17),
    (13, 'Weld inspection dye-penetrant kit', 'Resolved', '2026-11-20', 'Need NDT spray kit to inspect tower baseplate fillet welds.', 36, 6),
    (14, 'Programmable DC load bank reservation', 'Pending', '2026-11-23', 'Testing dump-load switching transient at 48V 30A.', 37, 19),
    (15, 'Torque transducer shaft coupling bore', 'Resolved', '2026-11-21', 'Need 12mm-to-15mm flexible beam coupling for dyno bench.', 38, 3),
    (16, 'Grafana dashboard port forwarding', 'Resolved', '2026-11-22', 'Need local network port rule for live tunnel telemetry screen.', 39, 8),
    (17, 'Customs invoice format for bearings', 'Pending', '2026-11-24', 'Need university tax exemption letter for imported bearings.', 40, 12),
    (18, 'High-res team logo vector file', 'Resolved', '2026-11-23', 'Need SVG version of team crest for sponsor banner printing.', 41, 13),
    (19, 'Keyway broach tool availability', 'Pending', '2026-11-25', 'Checking if machine shop has 5mm metric keyway broach.', 4, 3),
    (20, 'Backup LiPo battery safety storage bag', 'Resolved', '2026-11-24', 'Requesting fireproof charging bag for pitch servo battery.', 5, 14);

 -- ============================================================
   -- SECTION 4: MULTI-VALUED (1NF) TABLE
   -- ============================================================ 

 -- 4.1 [SPONSOR_CONTRIBUTION] (21 tuples) 
INSERT INTO [SPONSOR_CONTRIBUTION] (Sponsor_ID, Contract_Details)
VALUES
    (1, '75,000 EGP cash sponsorship for 2026 competition season'),
    (1, 'Access to industrial wind-tunnel testing facility'),
    (2, 'Free 5-axis CNC machining for rotor hub and brake disc'),
    (3, '15 meters of aerospace-grade unidirectional carbon fiber fabric'),
    (4, '50,000 EGP grant for power electronics and bench test gear'),
    (5, '40 hours of subsonic wind tunnel testing and calibration support'),
    (6, 'Full set of ceramic hybrid main-shaft bearings and seals'),
    (7, 'High-resolution optical encoders and S-beam load cells'),
    (8, '7075-T6 aluminum round bars and sheet stock donation'),
    (9, '10 complimentary 4-layer PCB fabrication and assembly runs'),
    (10, 'International air-freight crate shipping sponsorship'),
    (11, 'IP68 circular bulkhead connectors and marine sealant kit'),
    (12, 'Two 48V 20Ah LiFePO4 battery packs for ground testing'),
    (13, '20 floating licenses for CFD and structural FEA software'),
    (14, 'Complete assortment of A4 stainless steel locking fasteners'),
    (15, 'Laser-cut aluminum nacelle enclosure panels'),
    (16, '100,000 EGP international competition travel grant'),
    (17, 'Custom arc-shaped N52 neodymium magnets for PMSG rotor'),
    (18, 'Technical mentorship on grid-tie inverter protection'),
    (19, 'Long-range 915 MHz telemetry radio modules and antennas'),
    (20, 'Exhibition booth and AV setup for annual sponsor showcase');


 -- ============================================================
   -- SECTION 5: M:N JUNCTION / RELATION TABLES (All 10)
   -- ============================================================ 

 -- 5.1 [BELONGS_TO] (28 tuples; Member 3 is intentionally NOT in Subteam 1 so Query 3.3 can test INSERT) 
INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
VALUES
    (1, 2),
    (1, 5),
    (2, 3),
    (2, 4),
    (3, 5),
    (3, 27),
    (4, 29),
    (4, 34),
    (5, 33),
    (5, 36),
    (6, 28),
    (6, 32),
    (7, 32),
    (7, 39),
    (8, 36),
    (9, 30),
    (9, 38),
    (10, 3),
    (11, 40),
    (12, 41),
    (13, 28),
    (14, 26),
    (15, 35),
    (16, 34),
    (17, 27),
    (18, 37),
    (19, 35),
    (20, 30),
    (2, 31);

 -- 5.2 [LEADS_SUBTEAM] (20 tuples) 
INSERT INTO [LEADS_SUBTEAM] (Subteam_ID, Member_ID)
VALUES
    (1, 2),
    (2, 4),
    (3, 5),
    (4, 29),
    (5, 36),
    (6, 28),
    (7, 32),
    (8, 36),
    (9, 30),
    (10, 3),
    (11, 40),
    (12, 41),
    (13, 28),
    (14, 26),
    (15, 35),
    (16, 34),
    (17, 27),
    (18, 37),
    (19, 35),
    (20, 30);

 -- 5.3 [SUBTEAM_WORKS_ON_PROJECT] (23 tuples) 
INSERT INTO [SUBTEAM_WORKS_ON_PROJECT] (Subteam_ID, Project_ID)
VALUES
    (1, 1),
    (1, 2),
    (2, 1),
    (3, 3),
    (3, 5),
    (4, 6),
    (4, 7),
    (5, 8),
    (5, 15),
    (6, 2),
    (7, 13),
    (8, 9),
    (8, 14),
    (9, 10),
    (9, 19),
    (10, 12),
    (13, 4),
    (14, 4),
    (15, 11),
    (16, 17),
    (18, 20),
    (19, 11),
    (20, 16),
     (2, 18);

 -- 5.4 [MEMBER_WORKS_ON_TASK] (25 tuples) 
INSERT INTO [MEMBER_WORKS_ON_TASK] (Member_ID, Task_ID)
VALUES
    (2, 1),
    (5, 1),
    (3, 2),
    (4, 3),
    (26, 3),
    (27, 4),
    (29, 5),
    (36, 6),
    (28, 7),
    (32, 8),
    (39, 8),
    (36, 9),
    (30, 10),
    (38, 10),
    (3, 11),
    (40, 12),
    (41, 13),
    (28, 14),
    (26, 15),
    (35, 16),
    (34, 17),
    (27, 18),
    (33, 18),
    (37, 19),
    (35, 20);

 -- 5.5 [ATTACHED_TO] (20 tuples; PROJECT <-> DOCUMENT) 
INSERT INTO [ATTACHED_TO] (Project_ID, Document_ID)
VALUES
    (1, 1),
    (2, 3),
    (5, 6),
    (1, 8),
    (8, 9),
    (6, 12),
    (12, 16),
    (11, 20),
    (1, 4),
    (4, 10),
    (5, 11),
    (7, 15),
    (1, 19),
    (13, 23),
    (1, 25),
    (2, 14),
    (14, 17),
    (16, 18),
    (15, 21),
    (20, 24);

 -- 5.6 [TASK_DOCUMENT] (20 tuples; TASK <-> DOCUMENT) 
INSERT INTO [TASK_DOCUMENT] (Task_ID, Document_ID)
VALUES
    (1, 2),
    (7, 7),
    (17, 13),
    (8, 14),
    (9, 17),
    (16, 18),
    (18, 21),
    (15, 22),
    (19, 24),
    (4, 6),
    (6, 9),
    (5, 12),
    (11, 16),
    (20, 20),
    (1, 1),
    (2, 3),
    (3, 8),
    (10, 4),
    (12, 10),
    (14, 11);

 -- 5.7 [MILESTONE_PROJECT] (20 tuples; MILESTONE <-> PROJECT) 
INSERT INTO [MILESTONE_PROJECT] (mileStone_ID, Project_ID)
VALUES
    (1, 1),
    (2, 2),
    (3, 1),
    (4, 1),
    (5, 5),
    (6, 5),
    (7, 6),
    (8, 8),
    (9, 4),
    (10, 7),
    (11, 12),
    (12, 14),
    (13, 15),
    (14, 13),
    (15, 11),
    (16, 16),
    (17, 17),
    (18, 19),
    (19, 1),
    (20, 2);

 -- 5.8 [TIMELINE_EVENT] (21 tuples; TIMELINE <-> EVENT) 
INSERT INTO [TIMELINE_EVENT] (timeLine_ID, Event_ID)
VALUES
    (1, 1),
    (1, 2),
    (2, 1),
    (3, 3),
    (4, 4),
    (6, 5),
    (2, 6),
    (4, 7),
    (12, 8),
    (5, 9),
    (3, 10),
    (10, 11),
    (1, 12),
    (13, 13),
    (14, 14),
    (9, 15),
    (17, 16),
    (18, 17),
    (19, 18),
    (7, 19),
    (15, 20);

 -- 5.9 [TIMELINE_MILESTONE] (21 tuples; TIMELINE <-> MILESTONE) 
INSERT INTO [TIMELINE_MILESTONE] (timeLine_ID, mileStone_ID)
VALUES
    (1, 1),
    (1, 2),
    (1, 3),
    (2, 2),
    (16, 4),
    (4, 5),
    (4, 6),
    (5, 7),
    (11, 8),
    (13, 9),
    (5, 10),
    (9, 11),
    (14, 12),
    (3, 13),
    (10, 14),
    (17, 15),
    (12, 16),
    (15, 17),
    (7, 18),
    (19, 19),
    (1, 20);

 -- 5.10 [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (21 tuples; SUBTEAM <-> DISCUSSION_PAGE) 
INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
VALUES
    (1, 1),
    (2, 1),
    (1, 2),
    (3, 3),
    (4, 4),
    (5, 5),
    (13, 6),
    (9, 7),
    (10, 8),
    (17, 9),
    (7, 10),
    (14, 11),
    (18, 12),
    (11, 13),
    (19, 14),
    (20, 15),
    (12, 16),
    (16, 17),
    (8, 18),
    (5, 19),
    (15, 20);



    INSERT INTO [USER_PHONE] (UserID, Phone)
VALUES (2, '01000000002'), (2, '01100000002'), (31, '01000000031');