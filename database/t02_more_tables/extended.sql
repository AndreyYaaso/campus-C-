use campus_web;
CREATE TABLE IF NOT EXISTS powers(
    id int NOT NULL auto_increment PRIMARY KEY,   
    name varchar(30) NOT NULL UNIQUE,       
    type ENUM('attack','defense') NOT NULL      
);

CREATE TABLE IF NOT EXISTS heroes_powers(
    hero_id INT NOT NULL,   
    power_id INT NOT NULL,       
    power_points int NOT NULL,
    PRIMARY KEY (hero_id, power_id),
    FOREIGN KEY (hero_id)  REFERENCES heroes(id) ON DELETE CASCADE,
    FOREIGN KEY (power_id)  REFERENCES powers(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS races(
    id int NOT NULL auto_increment PRIMARY KEY,   
    name varchar(30) NOT NULL UNIQUE      
);

ALTER TABLE heroes
    ADD IF NOT EXISTS race_id int,
    ADD CONSTRAINT race_id
    FOREIGN KEY (race_id)
    REFERENCES races(id)
    ON DELETE CASCADE;

CREATE TABLE IF NOT EXISTS teams(
    id int NOT NULL auto_increment PRIMARY KEY,   
    name varchar(30) NOT NULL UNIQUE      
);


CREATE TABLE IF NOT EXISTS heroes_teams(
    hero_id int not null,
    team_id int not null,
    PRIMARY KEY (hero_id, team_id),
    FOREIGN KEY (hero_id)  REFERENCES heroes(id) ON DELETE CASCADE,
    FOREIGN KEY (team_id)  REFERENCES teams(id) ON DELETE CASCADE
    
);



