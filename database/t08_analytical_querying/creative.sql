use Shield_Intelligence;

with Threats_Full_Info As(
	select
	threats.name,
	threats.description,
	recomend.recomend,
	threats.danger_level,
	reports.threat_id,
	info.reliability_rating,
	reports.resolved
	from reports 
	inner join threats on reports.threat_id  = threats.id
	inner join info on reports.informant_id  = info.id
	inner join recomend on reports.recomend_id  = recomend.id
	where danger_level = 'high'
)
select name, 
	description, 
	GROUP_CONCAT(distinct recomend SEPARATOR ' | ') as recomend, 
	danger_level,
	count(threat_id),
	avg(reliability_rating),
	sum(resolved)
	from Threats_Full_Info
	group by name, description,  danger_level
having sum(resolved)>= 1;

