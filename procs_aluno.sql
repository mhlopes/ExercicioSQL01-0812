select aluno.ra, aluno.nome, aluno.cpf, fone.telefone, fone.tipo
from Aluno aluno
left join fone_aluno fone on aluno.ra = fone.ra_aluno;

CREATE OR ALTER PROC sp_atualizar_aluno
    @ra NVARCHAR(10),
    @nome VARCHAR(50),
    @cpf NVARCHAR(11),
    @telefone_antigo NVARCHAR(11),
    @telefone_novo NVARCHAR(11),
    @tipo VARCHAR(20)
AS
BEGIN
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

CREATE OR ALTER PROC sp_excluir_aluno
    @ra NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM aluno WHERE ra = @ra)
        BEGIN
            THROW 50001, 'Aluno nao encontrado.', 1;
        END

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