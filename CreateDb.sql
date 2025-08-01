CREATE DATABASE IF NOT EXISTS cities_db;
USE cities_db;

CREATE TABLE cities (
    id INT PRIMARY KEY,
    fias_id VARCHAR(36),
    result TEXT,
    geo_lat DECIMAL(10, 7),
    geo_lon DECIMAL(10, 7),
    timezone DECIMAL(10, 7),
    INDEX idx_fias_id (fias_id)
);