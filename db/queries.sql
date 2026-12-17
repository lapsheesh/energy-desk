-- Выборки предметной области
SELECT number,site_id FROM tickets WHERE status='New' ORDER BY number;
SELECT s.name,t.status,t.number FROM sites s JOIN tickets t ON s.id=t.site_id ORDER BY s.name,t.number;
SELECT coalesce(u.display_name,'Без назначения') AS responsible,count(*) AS checks FROM tickets t LEFT JOIN users u ON t.assignee_user_id=u.id GROUP BY u.display_name ORDER BY checks DESC,responsible;

-- ЛР9. Новые записи, справочник, число записей каждого статуса
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

SELECT t.number, t.title, s.name AS site_name, t.status
FROM tickets AS t
JOIN sites AS s ON s.id = t.site_id
ORDER BY t.created_at DESC;

SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;
