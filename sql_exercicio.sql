
USE exercicioUniversidade;
GO

CREATE TABLE aluno (
    nome VARCHAR(50) NOT NULL,
    ra NVARCHAR(10) NOT NULL,
    cpf NVARCHAR(11) NOT NULL,

    CONSTRAINT pk_aluno PRIMARY KEY (ra),
    CONSTRAINT uq_aluno_cpf UNIQUE (cpf)
);
GO


CREATE TABLE fone_aluno (
    ra_aluno NVARCHAR(10) NOT NULL,
    telefone NVARCHAR(11) NOT NULL,
    tipo VARCHAR(20) NOT NULL,

    CONSTRAINT pk_fone_aluno
        PRIMARY KEY (ra_aluno, telefone),

    CONSTRAINT fk_fone_aluno
        FOREIGN KEY (ra_aluno) REFERENCES aluno(ra)
);
GO

CREATE TABLE matricula (
    codigo INT IDENTITY(1,1) NOT NULL,
    ra_aluno NVARCHAR(10) NOT NULL,
    ano SMALLINT NOT NULL,
    semestre SMALLINT NOT NULL,
    situacao VARCHAR(30) NOT NULL DEFAULT 'Ativa',

    CONSTRAINT pk_matricula PRIMARY KEY (codigo),

    CONSTRAINT fk_matricula_aluno
        FOREIGN KEY (ra_aluno) REFERENCES aluno(ra),

    CONSTRAINT uq_matricula
        UNIQUE (ra_aluno, ano, semestre),

    CONSTRAINT ck_matricula_ano
        CHECK (ano > 2000 and ano < 2028),

    CONSTRAINT ck_matricula_semestre
        CHECK (semestre BETWEEN 1 AND 2)
);
GO

CREATE TABLE disciplina (
    sigla CHAR(3) NOT NULL,
    nome VARCHAR(50) NOT NULL,
    ementa VARCHAR(500) NULL,
    carga_horaria INT NOT NULL,

    CONSTRAINT pk_disciplina PRIMARY KEY (sigla),
    CONSTRAINT ck_disciplina_carga_horaria CHECK (carga_horaria > 0)
);
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = 'ck_disciplina_carga_horaria'
      AND parent_object_id = OBJECT_ID('disciplina')
)
BEGIN
    ALTER TABLE disciplina WITH CHECK
        ADD CONSTRAINT ck_disciplina_carga_horaria CHECK (carga_horaria > 0);
END;
GO


CREATE TABLE disciplina_matricula (
    id INT IDENTITY(1,1) NOT NULL,
    sigla_disciplina CHAR(3) NOT NULL,
    codigo_matricula INT NOT NULL,
    faltas INT NOT NULL DEFAULT 0,

    nota1 FLOAT NULL,
    nota2 FLOAT NULL,
    sub FLOAT NULL,

    media_final AS (
        CASE
            WHEN nota1 IS NULL OR nota2 IS NULL
                THEN NULL

            WHEN (nota1 + nota2) / 2.0 < 6
                 AND sub IS NOT NULL
                THEN
                    CASE
                        WHEN nota1 <= nota2
                            THEN (sub + nota2) / 2.0
                        ELSE (nota1 + sub) / 2.0
                    END

            ELSE (nota1 + nota2) / 2.0
        END
    ),

    situacao VARCHAR(30) NOT NULL DEFAULT 'Cursando',

    CONSTRAINT pk_disciplina_matricula
        PRIMARY KEY (id),

    CONSTRAINT fk_disciplina_sigla
        FOREIGN KEY (sigla_disciplina)
        REFERENCES disciplina(sigla),

    CONSTRAINT fk_disciplina_matricula
        FOREIGN KEY (codigo_matricula)
        REFERENCES matricula(codigo),

    CONSTRAINT uq_disciplina_matricula
        UNIQUE (codigo_matricula, sigla_disciplina),

    CONSTRAINT ck_disciplina_faltas
        CHECK (faltas >= 0)
);
GO

CREATE TABLE [Log] (
    id INT IDENTITY(1,1) NOT NULL,
    IP VARCHAR(45) NOT NULL
        DEFAULT CONVERT(VARCHAR(45),
            CONNECTIONPROPERTY('client_net_address')),

    DATAHORA DATETIME NOT NULL DEFAULT GETDATE(),
    TABELA VARCHAR(20) NOT NULL,
    ACAO VARCHAR(MAX) NOT NULL,

    CONSTRAINT pk_log PRIMARY KEY (id)
);
GO


CREATE OR ALTER PROC SP_CadastrarMatricula
    @pANO SMALLINT,
    @pSEMESTRE SMALLINT,
    @pRA_Aluno NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO matricula (
        ano,
        semestre,
        ra_aluno
    )
    VALUES (
        @pANO,
        @pSEMESTRE,
        @pRA_Aluno
    );
END;
GO

CREATE OR ALTER PROC SP_InserirFoneAluno
    @pRA_Aluno NVARCHAR(10),
    @pFone NVARCHAR(11),
    @tipo VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO fone_aluno (
        ra_aluno,
        telefone,
        tipo
    )
    VALUES (
        @pRA_Aluno,
        @pFone,
        @tipo
    );
END;
GO

CREATE OR ALTER PROC sp_atualizar_aluno
    @ra NVARCHAR(10),
    @nome VARCHAR(50),
    @cpf NVARCHAR(11),
    @telefone_antigo NVARCHAR(11),
    @telefone_novo NVARCHAR(11),
    @tipo VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE aluno
        SET nome = @nome,
            cpf = @cpf
        WHERE ra = @ra;

        IF @@ROWCOUNT = 0
            THROW 50001, 'Aluno nao encontrado.', 1;

        UPDATE fone_aluno
        SET telefone = @telefone_novo,
            tipo = @tipo
        WHERE ra_aluno = @ra
          AND telefone = @telefone_antigo;

        IF @@ROWCOUNT = 0
            THROW 50002, 'Telefone nao encontrado.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROC sp_excluir_aluno
    @ra NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM aluno
            WHERE ra = @ra
        )
            THROW 50001, 'Aluno nao encontrado.', 1;

        DELETE dm
        FROM disciplina_matricula dm
        INNER JOIN matricula m
            ON dm.codigo_matricula = m.codigo
        WHERE m.ra_aluno = @ra;

        DELETE FROM matricula
        WHERE ra_aluno = @ra;

        DELETE FROM fone_aluno
        WHERE ra_aluno = @ra;

        DELETE FROM aluno
        WHERE ra = @ra;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO


CREATE OR ALTER TRIGGER TR_CalcularSituacaoDisciplina
ON disciplina_matricula
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF TRIGGER_NESTLEVEL() > 1
        RETURN;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN disciplina d
            ON i.sigla_disciplina = d.sigla
        WHERE i.faltas < 0
           OR i.faltas > d.carga_horaria
           OR d.carga_horaria <= 0
    )
    BEGIN
        ;THROW 50003, 'As faltas devem estar entre zero e a carga horaria da disciplina.', 1;
    END;

    -- Calcula a situação de cada disciplina
    UPDATE dm
    SET situacao =
        CASE
            -- Reprovado por frequência inferior a 75%
            WHEN ((d.carga_horaria - dm.faltas) * 100.0)
                 / NULLIF(d.carga_horaria, 0) < 75
                THEN 'Reprovado por falta'

            -- Notas ainda não preenchidas
            WHEN dm.nota1 IS NULL OR dm.nota2 IS NULL
                THEN 'Cursando'

            -- Aprovado pela média original
            WHEN (dm.nota1 + dm.nota2) / 2.0 >= 6
                THEN 'Aprovado'

            -- Aguardando substitutiva
            WHEN dm.sub IS NULL
                THEN 'Aguardando substitutiva'

            -- Aprovado pela média com substitutiva
            WHEN dm.media_final >= 6
                THEN 'Aprovado'

            -- Reprovado pelas notas
            ELSE 'Reprovado'
        END
    FROM disciplina_matricula dm
    INNER JOIN inserted i
        ON dm.id = i.id
    INNER JOIN disciplina d
        ON dm.sigla_disciplina = d.sigla;

    -- Atualiza a situação da matrícula
    UPDATE m
    SET situacao =
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM disciplina_matricula dm
                WHERE dm.codigo_matricula = m.codigo
            )
            AND NOT EXISTS (
                SELECT 1
                FROM disciplina_matricula dm
                WHERE dm.codigo_matricula = m.codigo
                  AND dm.situacao NOT IN (
                      'Aprovado',
                      'Reprovado',
                      'Reprovado por falta'
                  )
            )
                THEN 'Inativa'

            ELSE 'Ativa'
        END
    FROM matricula m
    INNER JOIN (
        SELECT DISTINCT codigo_matricula
        FROM inserted
    ) i
        ON m.codigo = i.codigo_matricula;
END;
GO


CREATE OR ALTER TRIGGER TR_ValidarCargaHorariaDisciplina
ON disciplina
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(carga_horaria)
        RETURN;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN disciplina_matricula dm
            ON dm.sigla_disciplina = i.sigla
        WHERE dm.faltas > i.carga_horaria
    )
    BEGIN
        ;THROW 50004, 'A carga horaria nao pode ser menor que faltas ja registradas.', 1;
    END;
END;
GO


CREATE OR ALTER TRIGGER TR_GerarLogInsert
ON aluno
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [Log] (TABELA, ACAO)
    SELECT
        'dbo.Aluno',
        'Inserido novo aluno RA: ' + CAST(ra AS VARCHAR(10))
    FROM inserted;
END;
GO


CREATE OR ALTER TRIGGER TR_GerarLogUpdate
ON aluno
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [Log] (TABELA, ACAO)
    SELECT
        'dbo.Aluno',
        'Alterado o aluno RA: ' + CAST(ra AS VARCHAR(10))
    FROM inserted;
END;
GO

SELECT
    aluno.ra,
    aluno.nome,
    aluno.cpf,
    fone.telefone,
    fone.tipo
FROM aluno
LEFT JOIN fone_aluno fone
    ON aluno.ra = fone.ra_aluno;
GO

CREATE OR ALTER PROC sp_inserir_aluno
    @ra NVARCHAR(10),
    @nome VARCHAR(50),
    @cpf NVARCHAR(11)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO aluno (ra, nome, cpf)
    VALUES (@ra, @nome, @cpf);
END;
GO

