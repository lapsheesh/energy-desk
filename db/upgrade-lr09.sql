-- Только для заполненной учебной базы ЛР9 прежней версии. Выполнить один раз.
BEGIN;
CREATE TABLE roles (
    code varchar(24) PRIMARY KEY,
    name varchar(80) NOT NULL
);
CREATE TABLE statuses (
    code varchar(24) PRIMARY KEY,
    name varchar(80) NOT NULL
);
INSERT INTO roles(code, name) VALUES
    ('Dispatcher', 'Оператор учёта'),
    ('Engineer', 'Контролёр'),
    ('Manager', 'Руководитель');
INSERT INTO statuses(code, name) VALUES
    ('New', 'Ожидает проверки'),
    ('InProgress', 'На проверке'),
    ('Closed', 'Проверена'),
    ('Cancelled', 'Отменена');
ALTER TABLE sites ALTER COLUMN name TYPE varchar(120);
ALTER TABLE users
    ALTER COLUMN login TYPE varchar(64),
    ALTER COLUMN display_name TYPE varchar(120),
    ALTER COLUMN password_hash TYPE varchar(512),
    ALTER COLUMN role TYPE varchar(24),
    ADD FOREIGN KEY (role) REFERENCES roles(code) ON DELETE RESTRICT;
CREATE INDEX ix_users_role ON users(role);
ALTER TABLE tickets
    ALTER COLUMN number TYPE varchar(40),
    ALTER COLUMN status TYPE varchar(24),
    ADD FOREIGN KEY (status) REFERENCES statuses(code) ON DELETE RESTRICT;
COMMIT;
