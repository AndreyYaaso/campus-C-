USE campus_web;

SELECT heroes.name
from heroes
inner join heroes_teams on heroes.id = heroes_teams.hero_id
inner join races on heroes.race_id  = races.id
where races.name != 'Human' and heroes.name like binary '%a%'  and (heroes.class_role = 'healer'  or heroes.class_role = 'tankman') 
GROUP BY heroes.id, heroes.name
HAVING COUNT(DISTINCT heroes_teams.team_id) > 1
order by heroes.id asc
limit 1;
