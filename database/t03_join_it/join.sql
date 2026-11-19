    USE campus_web;

    SELECT heroes.name, teams.name as teams
    from heroes
    LEFT JOIN heroes_teams ON heroes.id=heroes_teams.hero_id
    LEFT JOIN teams ON heroes_teams.team_id=teams.id;


    SELECT heroes.name, powers.name as powers
    from heroes
    RIGHT JOIN heroes_powers ON heroes.id = heroes_powers.hero_id
    RIGHT JOIN powers ON heroes_powers.power_id = powers.id;


    SELECT heroes.name, powers.name as powers, teams.name as teams
    from heroes
    INNER JOIN heroes_powers ON heroes.id = heroes_powers.hero_id
    INNER JOIN powers ON heroes_powers.power_id = powers.id
    INNER JOIN heroes_teams ON heroes.id=heroes_teams.hero_id
    INNER JOIN teams ON heroes_teams.team_id=teams.id;


