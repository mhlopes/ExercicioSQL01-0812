CREATE OR ALTER TRIGGER TR_MatriculaStatus
ON Matricula
AFTER INSERT
AS BEGIN
	DECLARE @LastId INT;
	
	SELECT @LastId = codigo FROM inserted
	
	UPDATE Matricula
		SET situacao = 'A'
	WHERE codigo = @LastId
END

CREATE PROC SP_CadastrarMatricula
	@pANO INT,
	@pSEMESTRE INT,
	@pRA_Aluno INT
AS
BEGIN
	INSERT INTO Matricula (
		ANO,
		SEMESTRE,
		RA_Aluno
	)
	VALUES(
		@pANO,
		@pSEMESTRE,
		@pRA_Aluno
	)
END;

CREATE TABLE [Log] (
	[IP] VARCHAR(15) NOT NULL DEFAULT cast(CONNECTIONPROPERTY('client_net_address') as varchar),
	ID INT NOT NULL IDENTITY(1,1),
	DATAHORA DATETIME NOT NULL DEFAULT GETDATE(),
	TABELA VARCHAR(20) NOT NULL,
	ACAO VARCHAR(max) NOT NULL
);

CREATE OR ALTER TRIGGER TR_GerarLogInsert
ON Aluno
AFTER INSERT
AS BEGIN
	INSERT INTO [Log] (TABELA, ACAO) VALUES (
		'dbo.Aluno', 'Inserido um novo aluno'
	)
END
GO

CREATE OR ALTER TRIGGER TR_GerarLogUpdate
ON Aluno
AFTER UPDATE
AS BEGIN
	INSERT INTO [Log] (TABELA, ACAO) VALUES (
		'dbo.Aluno', 'Alterado o aluno RA: ' + cast((SELECT RA FROM inserted) as varchar)
	)
END
GO

CREATE OR ALTER PROC SP_InserirFoneAluno
	@pRA_Aluno nvarchar(10),
	@pFone NVARCHAR(11),
	@tipo varchar(20)
AS
BEGIN
	INSERT INTO Fone_Aluno (
		RA_Aluno,
		telefone,
		tipo
	)
	VALUES(
		@pRA_Aluno,
		@pFone,
		@tipo
	)
END;
GO