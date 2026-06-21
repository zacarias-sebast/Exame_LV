CREATE DATABASE IF NOT EXISTS gestao_eventos
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
USE gestao_eventos;
-- ============================================================
-- Limpeza prévia: remove as tabelas pela ordem inversa das
-- dependências de chave estrangeira, para permitir reexecutar
-- o script completo durante o desenvolvimento sem erros de FK
-- ============================================================
DROP TABLE IF EXISTS Evento_Patrocinador;  -- depende de Evento e Patrocinador
DROP TABLE IF EXISTS Sessao_Orador;        -- depende de Sessao e Orador
DROP TABLE IF EXISTS Bilhete;              -- depende de Evento e Participante
DROP TABLE IF EXISTS Sessao;               -- depende de Evento
DROP TABLE IF EXISTS Participante;         -- sem dependências
DROP TABLE IF EXISTS Orador;               -- sem dependências
DROP TABLE IF EXISTS Patrocinador;         -- sem dependências
DROP TABLE IF EXISTS Evento;               -- tabela raiz, sem dependências
-- ============================================================
-- TABELA: Evento
-- Corresponde à classe Evento do diagrama UML; é a entidade
-- raiz do sistema, da qual dependem Sessao (composição) e
-- Bilhete (associação)
-- ============================================================
CREATE TABLE Evento (
  IdEvento    INT          NOT NULL AUTO_INCREMENT,  -- chave primária
  Nome        VARCHAR(150) NOT NULL,                 -- atributo -nome do diagrama UML
  Local       VARCHAR(200) NOT NULL,
  DataInicio  DATE         NOT NULL,
  DataFim     DATE         NOT NULL,
  Capacidade  INT          NOT NULL,                 -- limite usado por VerificarCapacidade()
  TipoEvento  VARCHAR(50)  NOT NULL,                 -- equivalente ao enum TipoEvento
                                                       -- (Conferencia, Workshop, Seminario, Painel)
  Estado      VARCHAR(30)  NOT NULL DEFAULT 'Planeado',
  PRIMARY KEY (IdEvento),
  -- Regra de negócio ao nível da BD: a capacidade tem de ser positiva
  CONSTRAINT chk_evento_capacidade CHECK (Capacidade > 0),
  -- Regra de negócio ao nível da BD: a data de fim não pode ser anterior ao início
  CONSTRAINT chk_evento_datas CHECK (DataFim >= DataInicio)
) ENGINE=InnoDB;  
-- InnoDB é obrigatório para suportar chaves estrangeiras
-- ============================================================
-- TABELA: Orador
-- Corresponde à classe Orador; entidade independente, que só
-- se associa a um Evento indirectamente, através de Sessao
-- ============================================================
CREATE TABLE Orador (
  IdOrador      INT          NOT NULL AUTO_INCREMENT,
  Nome          VARCHAR(150) NOT NULL,
  Email         VARCHAR(150) NOT NULL,
  Telefone      VARCHAR(20),       -- opcional: nem todo o orador disponibiliza contacto
  Especialidade VARCHAR(150),      -- opcional: usado para apresentação no programa do evento
  PRIMARY KEY (IdOrador),
  -- Garante que não existem dois oradores cadastrados com o mesmo email
  UNIQUE KEY uq_orador_email (Email)
) ENGINE=InnoDB;
-- ============================================================
-- TABELA: Patrocinador
-- Corresponde à classe Patrocinador; entidade independente,
-- associada a um ou mais eventos através da tabela de ligação
-- Evento_Patrocinador
-- ============================================================
CREATE TABLE Patrocinador (
  IdPatrocinador  INT           NOT NULL AUTO_INCREMENT,
  Nome            VARCHAR(150)  NOT NULL,
  -- DECIMAL em vez de FLOAT: evita erros de arredondamento em
  -- valores monetários, crítico para relatórios financeiros
  ValorPatrocinio DECIMAL(12,2) NOT NULL,
  Beneficios      TEXT,           -- texto livre, pode ser extenso
  PRIMARY KEY (IdPatrocinador),
  CONSTRAINT chk_patrocinador_valor CHECK (ValorPatrocinio >= 0)
) ENGINE=InnoDB;
-- ============================================================
-- TABELA: Participante
-- Corresponde à classe Participante; pessoa que adquire um ou
-- mais bilhetes para eventos
-- ============================================================
CREATE TABLE Participante (
  IdParticipante INT          NOT NULL AUTO_INCREMENT,
  Nome           VARCHAR(150) NOT NULL,
  Email          VARCHAR(150) NOT NULL,
  Telefone       VARCHAR(20)  NOT NULL,  -- obrigatório, ao contrário do Orador
  PRIMARY KEY (IdParticipante),
  -- O email identifica unicamente o participante no sistema,
  -- evitando registos duplicados na inscrição
  UNIQUE KEY uq_participante_email (Email)
) ENGINE=InnoDB;


-- ============================================================
-- TABELA: Sessao
-- Corresponde à classe Sessao; representa uma composição com
-- Evento (UML: "Evento agrega Sessao - composição 1..*")
-- ============================================================
CREATE TABLE Sessao (
  IdSessao   INT          NOT NULL AUTO_INCREMENT,
  IdEvento   INT          NOT NULL,        -- FK obrigatória: uma sessão não existe sem evento
  Titulo     VARCHAR(200) NOT NULL,
  HoraInicio DATETIME     NOT NULL,
  HoraFim    DATETIME     NOT NULL,
  Sala       VARCHAR(80)  NOT NULL,
  PRIMARY KEY (IdSessao),

  -- Índice na FK: acelera consultas e JOINs filtrados por evento
  KEY idx_sessao_evento (IdEvento),

  -- ON DELETE CASCADE traduz a COMPOSIÇÃO do diagrama UML:
  -- se o Evento for eliminado, as suas Sessões são eliminadas
  -- automaticamente (ciclo de vida dependente)
  CONSTRAINT fk_sessao_evento
    FOREIGN KEY (IdEvento) REFERENCES Evento (IdEvento)
    ON DELETE CASCADE
    ON UPDATE CASCADE,
  CONSTRAINT chk_sessao_horas CHECK (HoraFim > HoraInicio)
) ENGINE=InnoDB;
-- ============================================================
-- TABELA: Bilhete
-- Corresponde à classe Bilhete; representa uma ASSOCIAÇÃO
-- (não composição) entre Evento e Participante — o bilhete
-- depende de ambos existirem, mas não é "parte" deles
-- ============================================================
CREATE TABLE Bilhete (
  IdBilhete      INT NOT NULL AUTO_INCREMENT,
  IdEvento       INT NOT NULL,
  IdParticipante INT NOT NULL,
  -- ENUM reflecte directamente o enum CategoriaIngresso do UML
  Categoria      ENUM('VIP','Normal','Estudante','Imprensa') NOT NULL DEFAULT 'Normal',
  Preco          DECIMAL(10,2) NOT NULL,
  DataCompra     DATETIME NOT NULL,

  -- Estado do bilhete: usado por ValidarAcesso() no controlo
  -- de entrada do evento
  Estado         ENUM('Ativo','Usado','Cancelado','Expirado') NOT NULL DEFAULT 'Ativo',
  PRIMARY KEY (IdBilhete),
  KEY idx_bilhete_evento (IdEvento),
  KEY idx_bilhete_participante (IdParticipante),
  -- ON DELETE RESTRICT: ao contrário de Sessao, um Bilhete NÃO
  -- deve ser apagado automaticamente — impede eliminar um Evento
  -- ou Participante que já tenha bilhetes vendidos, preservando
  -- o histórico financeiro
  CONSTRAINT fk_bilhete_evento
    FOREIGN KEY (IdEvento) REFERENCES Evento (IdEvento)
    ON DELETE RESTRICT
    ON UPDATE CASCADE,
  CONSTRAINT fk_bilhete_participante
    FOREIGN KEY (IdParticipante) REFERENCES Participante (IdParticipante)
    ON DELETE RESTRICT
    ON UPDATE CASCADE,
  CONSTRAINT chk_bilhete_preco CHECK (Preco >= 0)
) ENGINE=InnoDB;
-- ============================================================
-- TABELA DE LIGAÇÃO: Sessao_Orador
-- Resolve a associação muitos-para-muitos "Sessao associa
-- Orador (0..*)": uma sessão pode ter vários oradores, e um
-- orador pode leccionar várias sessões. Uma relação N..N não
-- pode ser representada com uma única FK — exige tabela própria
-- ============================================================
CREATE TABLE Sessao_Orador (
  IdSessao INT NOT NULL,
  IdOrador INT NOT NULL,
  -- Chave primária composta: impede o mesmo orador ser associado
  -- duas vezes à mesma sessão
  PRIMARY KEY (IdSessao, IdOrador),
  -- Se a sessão for apagada, a associação desaparece (mas o
  -- Orador continua a existir, pois é uma entidade independente)
  CONSTRAINT fk_sessaoorador_sessao
    FOREIGN KEY (IdSessao) REFERENCES Sessao (IdSessao)
    ON DELETE CASCADE
    ON UPDATE CASCADE,
  CONSTRAINT fk_sessaoorador_orador
    FOREIGN KEY (IdOrador) REFERENCES Orador (IdOrador)
    ON DELETE CASCADE
    ON UPDATE CASCADE
) ENGINE=InnoDB;
-- ============================================================
-- TABELA DE LIGAÇÃO: Evento_Patrocinador
-- Resolve a associação muitos-para-muitos "Evento associa
-- Patrocinador (0..*)": um evento pode ter vários patrocinadores,
-- e um patrocinador pode financiar vários eventos
-- ============================================================
CREATE TABLE Evento_Patrocinador (
  IdEvento       INT NOT NULL,
  IdPatrocinador INT NOT NULL,
  PRIMARY KEY (IdEvento, IdPatrocinador),
  CONSTRAINT fk_eventopatroc_evento
    FOREIGN KEY (IdEvento) REFERENCES Evento (IdEvento)
    ON DELETE CASCADE
    ON UPDATE CASCADE,
  CONSTRAINT fk_eventopatroc_patrocinador
    FOREIGN KEY (IdPatrocinador) REFERENCES Patrocinador (IdPatrocinador)
    ON DELETE CASCADE
    ON UPDATE CASCADE
) ENGINE=InnoDB;
