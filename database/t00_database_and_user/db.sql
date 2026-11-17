CREATE DATABASE campus_web;
CREATE USER 'akulyk'@'localhost' IDENTIFIED BY 'securepass';
GRANT ALL PRIVILEGES ON campus_web.* TO 'akulyk'@'localhost';
FLUSH PRIVILEGES;