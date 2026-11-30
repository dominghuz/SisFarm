-- =====================================================================
--  SisFarm - Estrutura da base de dados (SQL Server 2022)
--
--  Este script corre sempre que a aplicação arranca (ver InicializadorBaseDados.cs)
--  e também pode ser aberto e executado à mão no SQL Server Management Studio (F5).
--
--  É seguro correr várias vezes:
--    - IF DB_ID(...) IS NULL         -> só cria a base de dados se não existir
--    - IF OBJECT_ID(...) IS NULL     -> só cria a tabela se ainda não existir
--    - IF NOT EXISTS (SELECT ...)    -> só insere os dados de exemplo se a tabela estiver vazia
--
--  "GO" separa o script em blocos (batches). Não é T-SQL: é o SSMS (e o nosso
--  InicializadorBaseDados) que corta o script em cada GO e envia bloco a bloco.
--
--  N'texto' = texto Unicode (NVARCHAR). Sem o N, os acentos podem ficar estragados.
-- =====================================================================

IF DB_ID(N'SisFarm') IS NULL
    CREATE DATABASE SisFarm;
GO

USE SisFarm;
GO

-- ---------------------------------------------------------------------
--  Tabelas
-- ---------------------------------------------------------------------

IF OBJECT_ID(N'dbo.Categorias', N'U') IS NULL
CREATE TABLE Categorias (
    CategoriaID  INT IDENTITY(1,1) PRIMARY KEY,
    Nome         NVARCHAR(100) NOT NULL UNIQUE
);
GO

IF OBJECT_ID(N'dbo.Fornecedores', N'U') IS NULL
CREATE TABLE Fornecedores (
    FornecedorID INT IDENTITY(1,1) PRIMARY KEY,
    Nome         NVARCHAR(150) NOT NULL,
    Telefone     NVARCHAR(20)  NULL,
    Endereco     NVARCHAR(200) NULL,
    NIF          NVARCHAR(14)  NULL
);
GO

-- NIF único, mas permitindo vários fornecedores sem NIF (NULL).
-- (Uma constraint UNIQUE normal no SQL Server só deixa existir UM NULL.)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Fornecedores_NIF')
    CREATE UNIQUE INDEX UX_Fornecedores_NIF ON Fornecedores(NIF) WHERE NIF IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Clientes', N'U') IS NULL
CREATE TABLE Clientes (
    ClienteID    INT IDENTITY(1,1) PRIMARY KEY,
    Nome         NVARCHAR(150) NOT NULL,
    Telefone     NVARCHAR(20)  NULL,
    Endereco     NVARCHAR(200) NULL
);
GO

IF OBJECT_ID(N'dbo.Produtos', N'U') IS NULL
CREATE TABLE Produtos (
    ProdutoID    INT IDENTITY(1,1) PRIMARY KEY,
    Nome         NVARCHAR(150) NOT NULL,
    Descricao    NVARCHAR(300) NULL,
    Preco        DECIMAL(10,2) NOT NULL CHECK (Preco > 0),
    Estoque      INT           NOT NULL DEFAULT 0 CHECK (Estoque >= 0),
    Status       NVARCHAR(20)  NOT NULL DEFAULT N'Ativo'
                               CHECK (Status IN (N'Ativo', N'Inativo', N'Esgotado')),
    DataValidade DATETIME      NULL,
    CategoriaID  INT           NOT NULL REFERENCES Categorias(CategoriaID),
    FornecedorID INT           NOT NULL REFERENCES Fornecedores(FornecedorID)
);
GO

IF OBJECT_ID(N'dbo.Vendas', N'U') IS NULL
CREATE TABLE Vendas (
    VendaID      INT IDENTITY(1,1) PRIMARY KEY,
    DataVenda    DATETIME      NOT NULL DEFAULT GETDATE(),
    ClienteID    INT           NOT NULL REFERENCES Clientes(ClienteID),
    Total        DECIMAL(10,2) NOT NULL CHECK (Total >= 0),
    Status       NVARCHAR(20)  NOT NULL
);
GO

-- ON DELETE CASCADE: se a venda for apagada, os seus itens também são.
IF OBJECT_ID(N'dbo.DetalhesVendas', N'U') IS NULL
CREATE TABLE DetalhesVendas (
    DetalheID     INT IDENTITY(1,1) PRIMARY KEY,
    VendaID       INT           NOT NULL REFERENCES Vendas(VendaID) ON DELETE CASCADE,
    ProdutoID     INT           NOT NULL REFERENCES Produtos(ProdutoID),
    Quantidade    INT           NOT NULL CHECK (Quantidade > 0),
    PrecoUnitario DECIMAL(10,2) NOT NULL,
    TotalItem     DECIMAL(10,2) NOT NULL
);
GO

-- ATENÇÃO (didáctico): a password está em texto simples.
-- Num sistema real guarda-se só o hash (ex.: BCrypt). Fica para uma aula futura.
IF OBJECT_ID(N'dbo.tbUsers', N'U') IS NULL
CREATE TABLE tbUsers (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    LoginName    NVARCHAR(50)  NOT NULL UNIQUE,
    Password     NVARCHAR(100) NOT NULL,
    NomeCompleto NVARCHAR(150) NULL
);
GO

-- ---------------------------------------------------------------------
--  Dados de exemplo (só entram se a tabela estiver vazia)
--
--  IDENTITY_INSERT ON permite escrever o ID à mão (normalmente é o SQL Server
--  que o gera). Assim os produtos de exemplo podem apontar para CategoriaID = 1, etc.
-- ---------------------------------------------------------------------

-- Utilizador de teste para entrar na aplicação
IF NOT EXISTS (SELECT 1 FROM tbUsers)
BEGIN
    SET IDENTITY_INSERT tbUsers ON;
    INSERT INTO tbUsers (UserID, LoginName, Password, NomeCompleto) VALUES
        (1, N'admin', N'admin123', N'Administrador');
    SET IDENTITY_INSERT tbUsers OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM Categorias)
BEGIN
    SET IDENTITY_INSERT Categorias ON;
    INSERT INTO Categorias (CategoriaID, Nome) VALUES
        (1, N'Analgésicos'),
        (2, N'Antibióticos'),
        (3, N'Vitaminas e Suplementos'),
        (4, N'Higiene e Cuidados Pessoais'),
        (5, N'Primeiros Socorros');
    SET IDENTITY_INSERT Categorias OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM Fornecedores)
BEGIN
    SET IDENTITY_INSERT Fornecedores ON;
    INSERT INTO Fornecedores (FornecedorID, Nome, Telefone, Endereco, NIF) VALUES
        (1, N'Distribuidora Farmacêutica Central', N'923000001', N'Rua Principal, 10', N'5000000001'),
        (2, N'MedSupply Lda',                      N'923000002', N'Avenida Nova, 25',  N'5000000002'),
        (3, N'Saúde Mais Importações',             N'923000003', N'Rua do Comércio, 7', N'5000000003');
    SET IDENTITY_INSERT Fornecedores OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM Clientes)
BEGIN
    SET IDENTITY_INSERT Clientes ON;
    INSERT INTO Clientes (ClienteID, Nome, Telefone, Endereco) VALUES
        (1, N'Consumidor Final', NULL, NULL),
        (2, N'Ana Manuel',  N'924000001', N'Bairro Azul'),
        (3, N'João Pedro',  N'924000002', N'Bairro Verde');
    SET IDENTITY_INSERT Clientes OFF;
END
GO

-- Datas no formato 'yyyymmdd' (sem traços): é o único que o SQL Server lê
-- sempre da mesma maneira, seja qual for a língua/região do servidor.
IF NOT EXISTS (SELECT 1 FROM Produtos)
BEGIN
    SET IDENTITY_INSERT Produtos ON;
    INSERT INTO Produtos
        (ProdutoID, Nome, Descricao, Preco, Estoque, Status, DataValidade, CategoriaID, FornecedorID) VALUES
        (1, N'Paracetamol 500mg',   N'Caixa com 20 comprimidos',  1500.00, 120, N'Ativo',    '20270630', 1, 1),
        (2, N'Ibuprofeno 400mg',    N'Caixa com 20 comprimidos',  2200.00,   8, N'Ativo',    '20270331', 1, 1),
        (3, N'Amoxicilina 500mg',   N'Caixa com 16 cápsulas',     4500.00,  40, N'Ativo',    '20261231', 2, 2),
        (4, N'Vitamina C 1000mg',   N'Tubo com 20 efervescentes', 3000.00,  60, N'Ativo',    '20280131', 3, 3),
        (5, N'Álcool Gel 500ml',    N'Desinfectante para mãos',   1800.00,   0, N'Esgotado', '20270930', 4, 3),
        (6, N'Ligadura Elástica',   N'10cm x 4m',                  900.00,  25, N'Ativo',    NULL,       5, 2),
        (7, N'Xarope para a Tosse', N'Frasco 150ml',              2800.00,   5, N'Inativo',  '20261130', 1, 1);
    SET IDENTITY_INSERT Produtos OFF;
END
GO
