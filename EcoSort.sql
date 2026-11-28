create database lixeira_rec;
use lixeira_rec;

drop database if exists lixeira_rec;
-- TABLE

create table residuo (
id_residuo int (5) primary key,
nome varchar (40),
tipo varchar (40),
data_hora datetime,
confianca_identificacao int
);
desc residuo;

create table tipo_residuo (
id_tipo int (5) primary key,
nome_tipo varchar (40),
descricao varchar (100)
);

create table compartimento (
id_compartimento int (5) primary key,
nome varchar (40),
capacidade int (2)
);

create table lixeira (
id_lixeira int (5) primary key,
nome varchar (40),
localizacao varchar (40),
status_ varchar (20)
);

create table registro (
id_registro int (5) primary key,
data_hora datetime,
resultado varchar (40),
id_residuo_FK int,
id_lixeira_FK int,
foreign key (id_residuo_FK) references residuo(id_residuo),
foreign key (id_lixeira_FK) references lixeira(id_lixeira)
);
