SELECT (SELECT count(*) FROM roles) AS roles,
       (SELECT count(*) FROM statuses) AS statuses,
       (SELECT count(*) FROM users u LEFT JOIN roles r ON r.code = u.role
        WHERE r.code IS NULL) AS missing_roles,
       (SELECT count(*) FROM tickets t LEFT JOIN statuses s ON s.code = t.status
        WHERE s.code IS NULL) AS missing_statuses;
