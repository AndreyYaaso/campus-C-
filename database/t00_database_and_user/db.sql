CREATE DATABASE IF NOT EXISTS campus_web;
CREATE USER IF NOT EXISTS 'akulyk'@'localhost' IDENTIFIED BY 'securepass';
GRANT ALL PRIVILEGES ON campus_web.* TO 'akulyk'@'localhost';
FLUSH PRIVILEGES;