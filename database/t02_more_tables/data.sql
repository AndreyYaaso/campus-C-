use campus_web;

INSERT INTO powers(name, type)
VALUES 
('bloody fist','attack'),
('iron shield','defense'),
('time-stop','attack'),
('regeneration','defense'),
('zipper-shield','defense'),
('rapid-slash','attack'),
('life-creation','defense'),
('epitafia','defense'),
('space-erasure','attack');

-- скорее всего тоже переделаю вставить доп

INSERT INTO heroes_powers(hero_id, power_id, power_points)
VALUES
((SELECT id FROM heroes WHERE name = 'Killer Queen'),    (SELECT id FROM powers WHERE name = 'bloody fist'),   110),
((SELECT id FROM heroes WHERE name = 'Joseph'),          (SELECT id FROM powers WHERE name = 'iron shield'),   200),
((SELECT id FROM heroes WHERE name = 'Crazy Diamond'),   (SELECT id FROM powers WHERE name = 'regeneration'),   60),
((SELECT id FROM heroes WHERE name = 'Star Platinum'),   (SELECT id FROM powers WHERE name = 'time-stop'),      90),
((SELECT id FROM heroes WHERE name = 'Gold Experience'), (SELECT id FROM powers WHERE name = 'life-creation'), 100),
((SELECT id FROM heroes WHERE name = 'The World'),       (SELECT id FROM powers WHERE name = 'time-stop'),      89),
((SELECT id FROM heroes WHERE name = 'The Hand'),        (SELECT id FROM powers WHERE name = 'space-erasure'),  90),
((SELECT id FROM heroes WHERE name = 'King Crimsan'),    (SELECT id FROM powers WHERE name = 'bloody fist'),  90),
((SELECT id FROM heroes WHERE name = 'King Crimsan'),    (SELECT id FROM powers WHERE name = 'epitafia'),  120),
((SELECT id FROM heroes WHERE name = 'Sticky Fingers'),  (SELECT id FROM powers WHERE name = 'zipper-shield'),  75);

INSERT INTO races(name)
VALUES 
('Human'),
('Kree'),
('Stand');

UPDATE heroes
SET race_id = (SELECT id FROM races WHERE name = 'Human')
WHERE name IN ('Joseph', 'Speed Wagon');

UPDATE heroes
SET race_id = (SELECT id FROM races WHERE name = 'Kree')
WHERE name IN ('Dio', 'Kars');

UPDATE heroes
SET race_id = (SELECT id FROM races WHERE name = 'Stand')
WHERE name IN ('Crazy Diamond', 'Star Platinum', 'Gold Experience', 'The World','The Hand', 'Silver Chariot', 'Sticky Fingers', 'Killer Queen', 'King Crimsan');


INSERT INTO teams(name)
VALUES
('Avengers'),
('Hydra'),
('Evil Stands'),
('PillarMan');


-- мб переделаю вставить доп

INSERT INTO heroes_teams(hero_id, team_id)
VALUES
((SELECT id FROM heroes WHERE name = 'Speed Wagon'),     (SELECT id FROM teams WHERE name = 'Avengers')),
((SELECT id FROM heroes WHERE name = 'Joseph'),          (SELECT id FROM teams WHERE name = 'Avengers')),
((SELECT id FROM heroes WHERE name = 'Dio'),          (SELECT id FROM teams WHERE name = 'PillarMan')),
((SELECT id FROM heroes WHERE name = 'Kars'),          (SELECT id FROM teams WHERE name = 'PillarMan')),

((SELECT id FROM heroes WHERE name = 'Crazy Diamond'),   (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'Star Platinum'),   (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'Gold Experience'),   (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'The World'),   (SELECT id FROM teams WHERE name = 'Evil Stands')),
((SELECT id FROM heroes WHERE name = 'The Hand'),   (SELECT id FROM teams WHERE name = 'Evil Stands')),
((SELECT id FROM heroes WHERE name = 'The Hand'),     (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'Silver Chariot'),   (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'Sticky Fingers'),   (SELECT id FROM teams WHERE name = 'Hydra')),

((SELECT id FROM heroes WHERE name = 'King Crimsan'),   (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'King Crimsan'),   (SELECT id FROM teams WHERE name = 'Avengers')),

((SELECT id FROM heroes WHERE name = 'Killer Queen'), (SELECT id FROM teams WHERE name = 'Hydra')),
((SELECT id FROM heroes WHERE name = 'Killer Queen'),   (SELECT id FROM teams WHERE name = 'Avengers'));
