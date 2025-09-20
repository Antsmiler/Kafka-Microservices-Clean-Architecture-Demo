CREATE DATABASE inventorydb;
CREATE USER inventoryuser WITH ENCRYPTED PASSWORD 'inventorypass';
GRANT ALL PRIVILEGES ON DATABASE inventorydb TO inventoryuser;
