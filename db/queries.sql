SELECT number,site_id FROM tickets WHERE status='New' ORDER BY number;
SELECT s.name,t.status,t.number FROM sites s JOIN tickets t ON s.id=t.site_id ORDER BY s.name,t.number;
SELECT coalesce(u.display_name,'Без назначения') AS responsible,count(*) AS checks FROM tickets t LEFT JOIN users u ON t.assignee_user_id=u.id GROUP BY u.display_name ORDER BY checks DESC,responsible;
