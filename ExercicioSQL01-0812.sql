create table aluno(
	nome varchar(50) not null,
	ra nvarchar(10) unique not null,
	cpf nvarchar(11) unique not null,

	constraint pk_aluno primary key (ra)
);

create table fone_aluno(

	ra_aluno nvarchar(10) not null,
	telefone nvarchar(11) not null,
	tipo varchar(20) not null,

	constraint pk_fone_aluno primary key (ra_aluno, telefone),
	constraint fk_fone_aluno foreign key (ra_aluno) references aluno (ra)
);

create table matricula(
	codigo int identity(1,1) unique not null,
	ra_aluno nvarchar(10) not null,
	ano smallint not null,
	semestre smallint not null,

	constraint pk_matricula primary key (codigo),
	constraint fk_matricula_aluno foreign key (ra_aluno) references aluno (ra),
	constraint uq_matricula unique (ra_aluno, ano, semestre),
	constraint ck_matricula_ano check (ano > 2000),
	constraint ck_matricula_semestre check (semestre between 1 and 2)
);

create table disciplina(
	sigla char(3) unique not null,
	nome varchar(50) not null,
	ementa varchar(500) default null,
	carga_horaria int not null,

	constraint pk_disciplina primary key (sigla)
);

create table disciplina_matricula(
	id int identity(1,1) unique not null,
	sigla_disciplina char(3) not null,
	codigo_matricula int not null, 
	faltas int not null default '0',
	nota1 float null,
	nota2 float null,
	sub float null,
	media_final as ((nota1 + nota2) / 2),
	situacao varchar(10) not null default 'n/a',

	constraint pk_disciplina_matricula primary key (id),
	constraint fk_disciplina_sigla foreign key (sigla_disciplina) references disciplina (sigla),
	constraint fk_disciplina_matricula foreign key (codigo_matricula) references matricula (codigo),
	constraint uq_disciplina_matricula unique (codigo_matricula, sigla_disciplina)
);

insert into aluno (nome, ra, cpf)
values ('matheus',  '0000000001', '12312312300'),
       ('matheus2', '0000000002', '12312312301'),
       ('matheus3', '0000000003', '12312312302'),
       ('matheus4', '0000000004', '12312312303'),
       ('matheus5', '0000000005', '12312312304'),
       ('matheus6', '0000000006', '12312312305');

insert into fone_aluno (ra_aluno, telefone, tipo)
values ('0000000001', '16998876655', 'whatsapp'),
       ('0000000002', '16998876651', 'whatsapp'),
       ('0000000003', '16998876652', 'whatsapp'),
       ('0000000004', '16998876653', 'whatsapp'),
       ('0000000005', '16998876654', 'whatsapp'),
       ('0000000006', '16998876655', 'whatsapp');

insert into disciplina(sigla, nome, ementa, carga_horaria)
values ('SGI', 'segurança da informacao', 'ementa 1', '10'),
		('TSI', 'sistemas para internet', 'ementa 2', '10'),
		('ADS', 'analise desenvolvimento de sistemas', 'ementa 3', '10');

insert into matricula (ra_aluno, ano, semestre)
values ('0000000001',  '2026', '2'),
       ('0000000002', '2025', '1'),
	   ('0000000003',  '2026', '2'),
       ('0000000004', '2025', '1'),
	   ('0000000005',  '2026', '2'),
       ('0000000006', '2025', '2');

insert into disciplina_matricula (sigla_disciplina, codigo_matricula, faltas)
values ('SGI',  '0000000001', '0'),
       ('TSI',  '0000000003', '3'),
	   ('ADS',  '0000000002', '0'),
       ('TSI',  '0000000001', '0'),
	   ('ADS',  '0000000001', '0'),
       ('SGI',  '0000000003', '0');

select a.nome, a.cpf, m.codigo
from aluno a
inner join matricula m on a.ra = m.ra_aluno;

select * from aluno;
select * from fone_aluno;
select * from matricula;
select * from disciplina;
select * from disciplina_matricula;