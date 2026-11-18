USE campus_web;

--большее
SELECT heroes.id, heroes.name, sum(heroes_powers.power_points) as sum
from heroes
    inner JOIN heroes_powers ON heroes.id = heroes_powers.hero_id
    inner JOIN powers ON heroes_powers.power_id = powers.id
    group by heroes.id
    order by sum(heroes_powers.power_points) desc, heroes.id ASC
    limit 1;

-- меньшее
SELECT heroes.id, heroes.name, sum(heroes_powers.power_points) as sum
from heroes
    inner JOIN heroes_powers ON heroes.id = heroes_powers.hero_id
    inner JOIN powers ON heroes_powers.power_id = powers.id
    where powers.type = 'defense'
    group by heroes.id
    order by sum(heroes_powers.power_points) asc, heroes.id asc
    limit 1;

SELECT heroes.id, heroes.name, sum(heroes_powers.power_points) as sum
from heroes
    left JOIN heroes_powers ON heroes.id = heroes_powers.hero_id
    inner JOIN heroes_teams ON heroes.id = heroes_teams.hero_id
    inner JOIN teams ON heroes_teams.team_id  = teams.id 
    GROUP BY heroes.id, heroes.name
    HAVING COUNT(DISTINCT heroes_teams.team_id) = 1 AND MAX(teams.name) = 'avengers'
    order by sum(heroes_powers.power_points) desc, heroes.id asc;

SELECT teams.name, sum(heroes_powers.power_points) as sum
from heroes
    inner JOIN heroes_powers ON heroes.id = heroes_powers.hero_id
    inner JOIN powers ON heroes_powers.power_id = powers.id
    inner JOIN heroes_teams ON heroes.id = heroes_teams.hero_id
    inner JOIN teams ON heroes_teams.team_id = teams.id
    where teams.name = 'Avengers' or teams.name = 'Hydra'
    group by teams.name
    order by sum(heroes_powers.power_points) asc;


