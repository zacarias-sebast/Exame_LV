CREATE DATABASE IF NOT EXISTS gestao_eventos
CHARACTER SET utf8mb4
default COLLATE utf8mb4_unicode_ci;

-- ============================================================
-- BANCO DE DADOS: Sistema de Gestão de Eventos
-- Compatível com MySQL 8.0+
-- ============================================================

CREATE DATABASE IF NOT EXISTS gestao_eventos
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE gestao_eventos;

-- ============================================================
-- TABELA 1: Evento
-- ============================================================
CREATE TABLE Evento (
  IdEvento    INT  primary key NOT NULL AUTO_INCREMENT,
  Nome   VARCHAR(150)   NOT NULL,
  Local   VARCHAR(200)   NOT NULL,
  DataInicio  DATE NOT NULL,
  DataFim     DATE  NOT NULL,
  Capacidade  INT  NOT NULL CHECK (Capacidade > 0),
  TipoEvento  varchar(200),
  Estado    varchar(30)
);

CREATE TABLE Orador (
  IdOrador      INT primary key NOT NULL AUTO_INCREMENT,
  Nome          VARCHAR(150)  NOT NULL,
  Email         VARCHAR(150)  NOT NULL UNIQUE,
  Telefone      VARCHAR(20),
  Especialidade VARCHAR(150)
);
select nome, local, DataInicio, DataFim,  Capacidade, tipoevento, estado  from evento;
 select *from evento;
UPDATE `evento` SET `Local` = 'Candombe' WHERE `evento`.`IdEvento` = 1;

UPDATE evento SET nome=@nome, local=@local, DataInicio=@DataInicio,DataFim=@DataFim, Capacidade=@Capacidade, tipoevento=@tipoevento, estado=@estado WHERE IdEvento= @IdEvento ;

-- ============================================================
-- TABELA 6: Patrocinador
-- ============================================================
CREATE TABLE Patrocinador (
  IdPatrocinador  INT primary key  NOT NULL AUTO_INCREMENT,
  Nome    VARCHAR(150)   NOT NULL,
  ValorPatrocinio float  NOT NULL CHECK (ValorPatrocinio >= 0),
  Beneficios   TEXT
);
select *from Orador;


select *from  Patrocinador;

-- ============================================================
-- TABELA 2: Sessao
-- ============================================================
CREATE TABLE Sessao (
  IdSessao    INT  NOT null primary key AUTO_INCREMENT,
  IdEvento int,
  Titulo      VARCHAR(200)  NOT NULL,
  HoraInicio  DATETIME      NOT NULL,
  HoraFim     DATETIME      NOT NULL,
  Sala        VARCHAR(80)   NOT NULL,
  foreign key ( IdEvento) references  Evento( IdEvento) 
);
 INSERT INTO  Sessao (Titulo,  HoraInicio,  HoraFim,  Sala,  IdEvento) 
 VALUES (@Titulo, @HoraInicio, @HoraFim,@Sala, @IdEvento);
select *from sessao;
 SELECT s.IdSessao AS ID, s.Titulo AS Sessao, s.HoraInicio, s.HoraFim, s.Sala,
  e.nome, e.Local, e.capacidade, e.tipoEvento, e.estado
FROM Sessao s INNER JOIN evento e ON s.IdEvento = e.idEvento;

-- ============================================================
-- TABELA 4: Participante
-- ============================================================
select *from Participante;
CREATE TABLE Participante (
  IdParticipante INT  primary key NOT NULL AUTO_INCREMENT,
  Nome  VARCHAR(150) NOT NULL,
  Email   VARCHAR(150) NOT NULL UNIQUE,
  Telefone VARCHAR(20) not null
);

-- ============================================================
-- TABELA 5: Bilhete
-- ============================================================
CREATE TABLE Bilhete (
  IdEvento       INT ,
  IdParticipante INT,
  IdBilhete   INT  NOT NULL primary key AUTO_INCREMENT,
  Categoria  ENUM('VIP','Normal','Estudante','Imprensa') NOT NULL DEFAULT 'Normal',
  Preco  float NOT NULL CHECK (Preco >= 0),
  DataCompra     DATETIME       NOT NULL,
  Estado ENUM('Ativo','Usado','Cancelado','Expirado' ) NOT NULL DEFAULT 'Ativo',
  foreign key (IdEvento) references Evento(IdEvento ),
  foreign key (IdParticipante) references Participante(IdParticipante)
);

 SELECT 
	p.nome AS Participante,
    p.email,
    p.telefone,
    
    b.categoria AS Area,
    b.preco,
    b.dataCompra,
    b.estado AS EstadoBilhete,
    
    e.nome AS Evento, 
    e.local,
    e.dataInicio,
    e.dataFim,
    e.capacidade,
    e.tipoEvento,
    e.estado AS EstadoEvento
          
FROM Bilhete b
INNER JOIN Evento e ON b.IdEvento = e.IdEvento
INNER JOIN Participante p ON b.IdParticipante = p.IdParticipante;

