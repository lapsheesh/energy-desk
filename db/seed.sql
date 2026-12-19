BEGIN;
INSERT INTO roles(code, name) VALUES
    ('Dispatcher', 'Оператор учёта'),
    ('Engineer', 'Контролёр'),
    ('Manager', 'Руководитель');
INSERT INTO statuses(code, name) VALUES
    ('New', 'Ожидает проверки'),
    ('InProgress', 'На проверке'),
    ('Closed', 'Проверена'),
    ('Cancelled', 'Отменена');

INSERT INTO sites(name) VALUES ('УУ-17');
INSERT INTO sites(name) VALUES ('УУ-34');
INSERT INTO sites(name) VALUES ('УУ-58');
INSERT INTO users(login,display_name,role,password_hash) VALUES ('desk','Оператор','Dispatcher','!disabled');
INSERT INTO users(login,display_name,role,password_hash) VALUES ('field','Контролёр центра','Engineer','!disabled');
INSERT INTO users(login,display_name,role,password_hash) VALUES ('second','Контролёр выездной','Engineer','!disabled');
INSERT INTO users(login,display_name,role,password_hash) VALUES ('lead','Руководитель группы','Manager','!disabled');
INSERT INTO tickets(number,title,description,site_id,status,created_by_user_id,assignee_user_id) VALUES ('UC-000001','Сверка показаний УУ-17','Проверки узлов учёта. Учебная запись 1.',3,'New',1,NULL);
INSERT INTO tickets(number,title,description,site_id,status,created_by_user_id,assignee_user_id) VALUES ('UC-000002','Выезд по нулевому расходу','Проверки узлов учёта. Учебная запись 2.',1,'InProgress',1,2);
INSERT INTO tickets(number,title,description,site_id,status,created_by_user_id,assignee_user_id) VALUES ('UC-000003','Проверка номера счётчика','Проверки узлов учёта. Учебная запись 3.',2,'Closed',1,3);
INSERT INTO tickets(number,title,description,site_id,status,created_by_user_id,assignee_user_id) VALUES ('UC-000004','Контроль даты съёма','Проверки узлов учёта. Учебная запись 4.',2,'Cancelled',1,2);
COMMIT;
