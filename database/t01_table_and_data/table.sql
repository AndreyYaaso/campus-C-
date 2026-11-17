use campus_web;
CREATE TABLE IF NOT EXISTS heroes(
    id int NOT NULL auto_increment PRIMARY KEY,   
    name varchar(30) NOT NULL UNIQUE,       
    description TEXT  NOT NULL,     
    class_role ENUM('tankman','healer','dps') NOT NULL      
);

