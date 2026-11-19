use Shield_Intelligence;

CREATE TABLE IF NOT EXISTS info (
    id int AUTO_INCREMENT PRIMARY KEY,
    name varchar(30) NOT NULL UNIQUE,
    affiliation varchar(100) not null,
    reliability_rating int not null CHECK (reliability_rating > 0 and reliability_rating <11)
); 

CREATE TABLE IF NOT EXISTS threats (
    id int AUTO_INCREMENT PRIMARY KEY,
    name varchar(30) NOT NULL UNIQUE,
    description TEXT not null,
    danger_level ENUM('low', 'medium', 'high') not null
);  

CREATE TABLE IF NOT EXISTS recomend (
    id int AUTO_INCREMENT PRIMARY KEY,
    recomend VARCHAR(100) not null UNIQUE
);  

CREATE TABLE IF NOT EXISTS reports
(
    id int AUTO_INCREMENT PRIMARY KEY,
    informant_id INT not null,
    threat_id INT not null,
    recomend_id INT not null,
    Report_Date Date not null,
    resolved BOOLEAN NOT NULL DEFAULT FALSE,
    FOREIGN KEY (informant_id)  REFERENCES info(id) ON DELETE CASCADE,
    FOREIGN KEY (recomend_id)  REFERENCES recomend(id) ON DELETE CASCADE,
    FOREIGN KEY (threat_id)  REFERENCES threats(id) ON DELETE CASCADE
);

create index report_data ON reports (Report_Date);
create index reliability_idx ON info (reliability_rating);
create index affiliation_idx ON info (affiliation);
create index danger_level_index ON threats (danger_level);

--  заполняю


INSERT INTO info(name, affiliation, reliability_rating)
VALUES 
('Hermit Purple','Joseph Joestar', '8'),
('Moody Blues','Leone Abbacchio', '10'),
('Heavens Door','Rohan Kishibe','9'),
('Hierophant Green','Noriaki Kakyoin','8'),
('Bad Company','Keicho Nijimura','7'),
('Stone Free','Jolyne Cujoh','7'),
('Sticky Fingers','Bruno Bucciarati','8'),
('Weather Report','Domenico Pucci','8'),
('Soft & Wet','Josuke Higashikata','9'),
('Metallica','Risotto Nero','7');


INSERT INTO threats(name, description, danger_level)
VALUES 
('The World','time stop for 9 second','high'),
('King Crimson','cuts out 10 second','high'),
('Killer Queen','transform anything in bomb','medium'),
('Made in Heaven','restart univers','high'),
('Wonder of U','cause disaster','high'),
('D4C','move between univers','high'),
('Cream','Absorption of matter into the void','medium'),
('Purple Haze','deadly virus','medium'),
('Notorious B.I.G','indestructible automatic Stand','low'),
('White Snake','extract DVD with stand or memory','medium'),
('Super Fly','An autonomous transmission tower that traps one person inside and reflects all damage','low');


INSERT INTO recomend(recomend)
VALUES 
('distance over 2 meters'),
('Target the Stand user directly'),
('Deploy UV radiation lamps'),
('Avoid pursuing the target'),
('Move to higher ground immediately'),
('Maintain complete stillness'),
('Use reflective surfaces for vision'),
('Quarantine zone with intense light'),
('Deploy Requiem Stand Arrow'),
('Isolate memory and Stand discs'),
('Evacuate civilians and set perimeter'),
('Send Speedwagon Foundation support team');

INSERT INTO reports(informant_id, threat_id,recomend_id,Report_Date,resolved)
VALUES 
(
    (SELECT id FROM info WHERE name = 'Hermit Purple'),    
    (SELECT id FROM threats WHERE name = 'The World'),
    (SELECT id FROM recomend WHERE recomend = 'distance over 2 meters'),   
    '2026-01-12', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Hierophant Green'),    
    (SELECT id FROM threats WHERE name = 'The World'),
    (SELECT id FROM recomend WHERE recomend = 'Deploy UV radiation lamps'),   
    '2026-01-15', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Moody Blues'),    
    (SELECT id FROM threats WHERE name = 'King Crimson'),
    (SELECT id FROM recomend WHERE recomend = 'Deploy Requiem Stand Arrow'),   
    '2026-02-04', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Sticky Fingers'),    
    (SELECT id FROM threats WHERE name = 'King Crimson'),
    (SELECT id FROM recomend WHERE recomend = 'Target the Stand user directly'),   
    '2026-02-19', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Heavens Door'),    
    (SELECT id FROM threats WHERE name = 'Killer Queen'),
    (SELECT id FROM recomend WHERE recomend = 'Evacuate civilians and set perimeter'),   
    '2026-03-08', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Bad Company'),    
    (SELECT id FROM threats WHERE name = 'Killer Queen'),
    (SELECT id FROM recomend WHERE recomend = 'Target the Stand user directly'),   
    '2026-03-22', 
    false
),
(
    (SELECT id FROM info WHERE name = 'Stone Free'),    
    (SELECT id FROM threats WHERE name = 'Made in Heaven'),
    (SELECT id FROM recomend WHERE recomend = 'Target the Stand user directly'),   
    '2026-04-11', 
    false
),
(
    (SELECT id FROM info WHERE name = 'Weather Report'),    
    (SELECT id FROM threats WHERE name = 'Made in Heaven'),
    (SELECT id FROM recomend WHERE recomend = 'Evacuate civilians and set perimeter'),   
    '2026-05-03', 
    false
),
(
    (SELECT id FROM info WHERE name = 'Soft & Wet'),    
    (SELECT id FROM threats WHERE name = 'Wonder of U'),
    (SELECT id FROM recomend WHERE recomend = 'Avoid pursuing the target'),   
    '2026-06-14', 
    false
),
(
    (SELECT id FROM info WHERE name = 'Soft & Wet'),    
    (SELECT id FROM threats WHERE name = 'D4C'),
    (SELECT id FROM recomend WHERE recomend = 'Deploy Requiem Stand Arrow'),   
    '2026-07-09', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Hermit Purple'),    
    (SELECT id FROM threats WHERE name = 'Cream'),
    (SELECT id FROM recomend WHERE recomend = 'Use reflective surfaces for vision'),   
    '2026-08-18', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Sticky Fingers'),    
    (SELECT id FROM threats WHERE name = 'Purple Haze'),
    (SELECT id FROM recomend WHERE recomend = 'Quarantine zone with intense light'),   
    '2026-09-02', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Moody Blues'),    
    (SELECT id FROM threats WHERE name = 'Notorious B.I.G'),
    (SELECT id FROM recomend WHERE recomend = 'Maintain complete stillness'),   
    '2026-09-25', 
    true
),(
    (SELECT id FROM info WHERE name = 'Stone Free'),    
    (SELECT id FROM threats WHERE name = 'White Snake'),
    (SELECT id FROM recomend WHERE recomend = 'Isolate memory and Stand discs'),   
    '2026-10-12', 
    true
),
(
    (SELECT id FROM info WHERE name = 'Metallica'),    
    (SELECT id FROM threats WHERE name = 'Super Fly'),
    (SELECT id FROM recomend WHERE recomend = 'Send Speedwagon Foundation support team'),   
    '2026-11-05', 
    false
);