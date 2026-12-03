
DROP DATABASE IF EXISTS lixeira_rec;

CREATE DATABASE lixeira_rec
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE lixeira_rec;

-- =========================================
-- 1. TABELAS
-- =========================================

CREATE TABLE tipo_residuo (
    id_tipo INT(5) PRIMARY KEY,
    nome_tipo VARCHAR(40),
    descricao VARCHAR(100)
);

CREATE TABLE residuo (
    id_residuo INT(5) PRIMARY KEY,
    nome VARCHAR(40),
    tipo VARCHAR(40),
    data_hora DATETIME,
    confianca_identificacao INT,
    id_tipo_FK INT,
    FOREIGN KEY (id_tipo_FK)
        REFERENCES tipo_residuo(id_tipo)
);

CREATE TABLE compartimento (
    id_compartimento INT(5) PRIMARY KEY,
    nome VARCHAR(40),
    capacidade INT(2),
    quantidade_atual INT(2) DEFAULT 0,
    id_tipo_FK INT,
    FOREIGN KEY (id_tipo_FK)
        REFERENCES tipo_residuo(id_tipo)
);

CREATE TABLE lixeira (
    id_lixeira INT(5) PRIMARY KEY,
    nome VARCHAR(40),
    localizacao VARCHAR(40),
    status_ VARCHAR(20),
    id_compartimento_FK INT,
    FOREIGN KEY (id_compartimento_FK)
        REFERENCES compartimento(id_compartimento)
);

CREATE TABLE registro (
    id_registro INT(5) PRIMARY KEY AUTO_INCREMENT,
    data_hora DATETIME,
    resultado VARCHAR(40),
    id_residuo_FK INT,
    id_lixeira_FK INT,
    FOREIGN KEY (id_residuo_FK)
        REFERENCES residuo(id_residuo),
    FOREIGN KEY (id_lixeira_FK)
        REFERENCES lixeira(id_lixeira)
);

-- =========================================
-- 2. DADOS INICIAIS
-- =========================================

-- TIPOS DE RESIDUOS

INSERT INTO tipo_residuo
(id_tipo, nome_tipo, descricao)
VALUES
(1, 'Plastico', 'Garrafa Pet Plastica'),
(2, 'Vidro', 'Espelho Quebrado'),
(3, 'Metal', 'Lata de Aluminio'),
(4, 'Organico', 'Casca de Banana'),
(5, 'Metal', 'Talher'),
(6, 'Papel', 'Residuos de papel');

-- RESIDUOS

INSERT INTO residuo
(id_residuo, nome, tipo, data_hora, confianca_identificacao, id_tipo_FK)
VALUES
(1, 'Garrafa Pet', 'Plastico', '2026-08-24 10:00:00', 1, 1),
(2, 'Tesoura', 'Metal', '2026-08-25 10:00:00', 2, 3),
(3, 'Embalagem', 'Plastico', '2026-08-25 11:00:00', 3, 1),
(4, 'Garrafa de Vidro', 'Vidro', '2026-07-24 10:00:00', 4, 2);

-- COMPARTIMENTOS

INSERT INTO compartimento
(id_compartimento, nome, capacidade, quantidade_atual, id_tipo_FK)
VALUES
(1, 'Reciclaveis', 15, 0, 1),
(2, 'Metais', 15, 0, 3),
(3, 'Organicos', 15, 0, 4),
(4, 'Vidros', 15, 0, 2);

-- LIXEIRAS

INSERT INTO lixeira
(id_lixeira, nome, localizacao, status_, id_compartimento_FK)
VALUES
(1, 'Reciclaveis', 'Hortolandia-SP', 'Em Funcionamento', 1),
(2, 'Metais', 'Hortolandia-SP', 'Em Funcionamento', 2),
(3, 'Organicos', 'Hortolandia-SP', 'Em Funcionamento', 3),
(4, 'Vidros', 'Hortolandia-SP', 'Em Funcionamento', 4);

-- =========================================
-- 3. CONSULTAS
-- =========================================

-- Media de confianca por tipo

SELECT tr.id_tipo, tr.nome_tipo,
       AVG(r.confianca_identificacao) AS media_confianca
FROM tipo_residuo tr
INNER JOIN residuo r
    ON tr.id_tipo = r.id_tipo_FK
GROUP BY tr.id_tipo, tr.nome_tipo;

-- Historico de descartes

SELECT r.id_registro, r.data_hora,
       res.nome AS nome_residuo,
       l.nome AS nome_lixeira,
       r.resultado
FROM registro r
INNER JOIN residuo res
    ON r.id_residuo_FK = res.id_residuo
INNER JOIN lixeira l
    ON r.id_lixeira_FK = l.id_lixeira;

-- Quantidade de descartes por lixeira

SELECT l.id_lixeira, l.nome,
       COUNT(r.id_registro) AS total_descartes
FROM lixeira l
LEFT JOIN registro r
    ON l.id_lixeira = r.id_lixeira_FK
GROUP BY l.id_lixeira, l.nome;

-- =========================================
-- 4. VIEWS
-- =========================================

CREATE VIEW lista_lixeiras AS
SELECT l.nome, l.localizacao, l.status_,
       c.nome AS compartimento,
       c.capacidade, c.quantidade_atual
FROM lixeira l
INNER JOIN compartimento c
    ON l.id_compartimento_FK = c.id_compartimento;

CREATE VIEW lista_residuos AS
SELECT r.nome, tr.nome_tipo AS tipo,
       r.confianca_identificacao
FROM residuo r
INNER JOIN tipo_residuo tr
    ON r.id_tipo_FK = tr.id_tipo;

CREATE VIEW lista_tipos AS
SELECT nome_tipo, descricao
FROM tipo_residuo;

CREATE VIEW lista_compartimentos AS
SELECT c.nome, c.capacidade,
       c.quantidade_atual,
       tr.nome_tipo AS tipo_residuo
FROM compartimento c
INNER JOIN tipo_residuo tr
    ON c.id_tipo_FK = tr.id_tipo;

-- =========================================
-- 5. PROCEDURES ORIGINAIS
-- =========================================

DELIMITER //

CREATE PROCEDURE mesmotipo()
BEGIN
    SELECT *
    FROM tipo_residuo
    WHERE nome_tipo = 'Metal';
END //

CREATE PROCEDURE mesmadata()
BEGIN
    SELECT *
    FROM registro
    WHERE data_hora = '2026-08-25 10:32:22';
END //

DELIMITER ;

-- =========================================
-- 6. TRIGGERS DE COMPATIBILIDADE
-- =========================================

-- Preenche automaticamente o tipo do residuo
-- caso o DAO nao envie id_tipo_FK.

DELIMITER //

CREATE TRIGGER trg_definir_tipo_residuo
BEFORE INSERT ON residuo
FOR EACH ROW
BEGIN
    IF NEW.id_tipo_FK IS NULL THEN
        SET NEW.id_tipo_FK = (
            SELECT id_tipo
            FROM tipo_residuo
            WHERE LOWER(nome_tipo) = LOWER(NEW.tipo)
            ORDER BY id_tipo
            LIMIT 1
        );
    END IF;
END //

CREATE TRIGGER trg_atualizar_tipo_residuo
BEFORE UPDATE ON residuo
FOR EACH ROW
BEGIN
    IF NEW.id_tipo_FK IS NULL
       OR NEW.tipo <> OLD.tipo THEN

        SET NEW.id_tipo_FK = (
            SELECT id_tipo
            FROM tipo_residuo
            WHERE LOWER(nome_tipo) = LOWER(NEW.tipo)
            ORDER BY id_tipo
            LIMIT 1
        );

    END IF;
END //

-- Vincula compartimentos aos tipos de residuos
-- quando o DAO nao informa id_tipo_FK.

CREATE TRIGGER trg_vincular_compartimento
BEFORE INSERT ON compartimento
FOR EACH ROW
BEGIN
    IF NEW.id_tipo_FK IS NULL THEN

        SET NEW.id_tipo_FK = (
            SELECT id_tipo
            FROM tipo_residuo
            WHERE
                (LOWER(nome_tipo) = 'plastico'
                    AND (LOWER(NEW.nome) LIKE '%plast%'
                         OR LOWER(NEW.nome) LIKE '%recicl%'))
                OR
                (LOWER(nome_tipo) = 'metal'
                    AND LOWER(NEW.nome) LIKE '%metal%')
                OR
                (LOWER(nome_tipo) = 'organico'
                    AND LOWER(NEW.nome) LIKE '%organ%')
                OR
                (LOWER(nome_tipo) = 'vidro'
                    AND LOWER(NEW.nome) LIKE '%vidr%')
                OR
                (LOWER(nome_tipo) = 'papel'
                    AND LOWER(NEW.nome) LIKE '%papel%')
            ORDER BY id_tipo
            LIMIT 1
        );

    END IF;
END //

-- Preenche o compartimento da lixeira
-- quando o nome corresponder ao compartimento.

CREATE TRIGGER trg_vincular_lixeira
BEFORE INSERT ON lixeira
FOR EACH ROW
BEGIN
    IF NEW.status_ IS NULL OR TRIM(NEW.status_) = '' THEN
        SET NEW.status_ = 'Em Funcionamento';
    END IF;

    IF NEW.id_compartimento_FK IS NULL THEN
        SET NEW.id_compartimento_FK = (
            SELECT id_compartimento
            FROM compartimento
            WHERE LOWER(nome) = LOWER(NEW.nome)
            ORDER BY id_compartimento
            LIMIT 1
        );
    END IF;
END //

DELIMITER ;

-- =========================================
-- 7. STORED PROCEDURE PRINCIPAL
-- COMPATIVEL COM RegistroDAO
-- =========================================

DELIMITER //

CREATE PROCEDURE sp_registrar_descarte(
    IN p_id_registro INT,
    IN p_data_hora DATETIME,
    IN p_id_residuo INT,
    IN p_id_lixeira INT
)
BEGIN

    DECLARE v_residuo_existe INT DEFAULT 0;
    DECLARE v_lixeira_existe INT DEFAULT 0;
    DECLARE v_relacionamento_existe INT DEFAULT 0;

    DECLARE v_tipo_residuo VARCHAR(40);
    DECLARE v_tipo_compartimento VARCHAR(40);
    DECLARE v_status VARCHAR(20);

    DECLARE v_capacidade INT;
    DECLARE v_quantidade_atual INT;

    DECLARE v_resultado VARCHAR(40);

    -- Verifica se o residuo existe

    SELECT COUNT(*) INTO v_residuo_existe
    FROM residuo
    WHERE id_residuo = p_id_residuo;

    -- Verifica se a lixeira existe

    SELECT COUNT(*) INTO v_lixeira_existe
    FROM lixeira
    WHERE id_lixeira = p_id_lixeira;

    IF v_residuo_existe = 0 OR v_lixeira_existe = 0 THEN

        SET v_resultado = 'Residuo ou lixeira nao encontrado';

    ELSE

        -- Verifica os relacionamentos

        SELECT COUNT(*) INTO v_relacionamento_existe
        FROM residuo r
        INNER JOIN lixeira l
            ON l.id_lixeira = p_id_lixeira
        INNER JOIN compartimento c
            ON l.id_compartimento_FK = c.id_compartimento
        INNER JOIN tipo_residuo tr
            ON c.id_tipo_FK = tr.id_tipo
        WHERE r.id_residuo = p_id_residuo;

        IF v_relacionamento_existe = 0 THEN

            SET v_resultado =
                'Relacionamento incompleto';

        ELSE

            -- Recupera os dados necessarios

            SELECT r.tipo,
                   l.status_,
                   tr.nome_tipo,
                   c.capacidade,
                   c.quantidade_atual

            INTO v_tipo_residuo,
                 v_status,
                 v_tipo_compartimento,
                 v_capacidade,
                 v_quantidade_atual

            FROM residuo r

            INNER JOIN lixeira l
                ON l.id_lixeira = p_id_lixeira

            INNER JOIN compartimento c
                ON l.id_compartimento_FK = c.id_compartimento

            INNER JOIN tipo_residuo tr
                ON c.id_tipo_FK = tr.id_tipo

            WHERE r.id_residuo = p_id_residuo;

            -- Verifica as condicoes do descarte

            IF v_status = 'Em Funcionamento'
               AND v_tipo_residuo = v_tipo_compartimento
               AND IFNULL(v_quantidade_atual, 0) < v_capacidade THEN

                SET v_resultado = 'Descarte aprovado';

            ELSE

                SET v_resultado = 'Descarte recusado';

            END IF;

            -- Registra o descarte com os dados enviados pelo C#

            INSERT INTO registro
            (
                id_registro,
                data_hora,
                resultado,
                id_residuo_FK,
                id_lixeira_FK
            )
            VALUES
            (
                p_id_registro,
                COALESCE(p_data_hora, NOW()),
                v_resultado,
                p_id_residuo,
                p_id_lixeira
            );

        END IF;

    END IF;

    -- Retorno utilizado por ExecuteScalar() no C#

    SELECT v_resultado AS resultado;

END //

DELIMITER ;

-- =========================================
-- 8. TRIGGERS DE CONTROLE DE CAPACIDADE
-- =========================================

-- Aumenta a quantidade apos descarte aprovado.

DELIMITER //

CREATE TRIGGER trg_atualizar_compartimento
AFTER INSERT ON registro
FOR EACH ROW
BEGIN

    IF NEW.resultado = 'Descarte aprovado' THEN

        UPDATE compartimento c

        INNER JOIN lixeira l
            ON l.id_compartimento_FK = c.id_compartimento

        SET c.quantidade_atual =
            IFNULL(c.quantidade_atual, 0) + 1

        WHERE l.id_lixeira = NEW.id_lixeira_FK;

    END IF;

END //

-- Diminui a quantidade quando um registro aprovado
-- e excluido pelo RegistroDAO.

CREATE TRIGGER trg_excluir_compartimento
AFTER DELETE ON registro
FOR EACH ROW
BEGIN

    IF OLD.resultado = 'Descarte aprovado' THEN

        UPDATE compartimento c

        INNER JOIN lixeira l
            ON l.id_compartimento_FK = c.id_compartimento

        SET c.quantidade_atual =
            GREATEST(IFNULL(c.quantidade_atual, 0) - 1, 0)

        WHERE l.id_lixeira = OLD.id_lixeira_FK;

    END IF;

END //

-- Recalcula a quantidade quando um registro
-- e atualizado pelo RegistroDAO.

CREATE TRIGGER trg_atualizar_registro_compartimento
AFTER UPDATE ON registro
FOR EACH ROW
BEGIN

    IF OLD.resultado = 'Descarte aprovado' THEN

        UPDATE compartimento c

        INNER JOIN lixeira l
            ON l.id_compartimento_FK = c.id_compartimento

        SET c.quantidade_atual =
            GREATEST(IFNULL(c.quantidade_atual, 0) - 1, 0)

        WHERE l.id_lixeira = OLD.id_lixeira_FK;

    END IF;

    IF NEW.resultado = 'Descarte aprovado' THEN

        UPDATE compartimento c

        INNER JOIN lixeira l
            ON l.id_compartimento_FK = c.id_compartimento

        SET c.quantidade_atual =
            IFNULL(c.quantidade_atual, 0) + 1

        WHERE l.id_lixeira = NEW.id_lixeira_FK;

    END IF;

END //

DELIMITER ;

-- =========================================
-- 9. TESTES
-- =========================================

-- Consultar os tipos

SELECT * FROM tipo_residuo;

-- Consultar os residuos

SELECT * FROM residuo;

-- Consultar os compartimentos

SELECT * FROM compartimento;

-- Consultar as lixeiras

SELECT * FROM lixeira;

-- Consultar os registros

SELECT * FROM registro;

-- Consultar as views

SELECT * FROM lista_lixeiras;
SELECT * FROM lista_residuos;
SELECT * FROM lista_tipos;
SELECT * FROM lista_compartimentos;

-- Procedures originais

CALL mesmotipo();
CALL mesmadata();

-- Teste manual da Stored Procedure:
-- Use um ID de registro que ainda nao exista.
-- CALL sp_registrar_descarte(10, NOW(), 1, 1);
