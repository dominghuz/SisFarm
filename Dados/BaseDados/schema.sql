-- =====================================================================
--  SisFarm - Estrutura da base de dados (SQLite)
--
--  Este script corre sempre que a aplicação arranca.
--  É seguro correr várias vezes:
--    - CREATE TABLE IF NOT EXISTS  -> só cria a tabela se ainda não existir
--    - INSERT OR IGNORE            -> só insere se o ID ainda não existir
--
--  Diferenças em relação ao SQL Server:
--    INT IDENTITY(1,1)   ->  INTEGER PRIMARY KEY AUTOINCREMENT
--    SCOPE_IDENTITY()    ->  last_insert_rowid()
--    GETDATE()           ->  datetime('now', 'localtime')
--    NVARCHAR(n)         ->  TEXT (o SQLite não limita o tamanho)
--    DECIMAL / DATETIME  ->  o SQLite guarda como número / texto, mas o
--                            System.Data.SQLite converte para decimal / DateTime no C#
-- =====================================================================

-- ---------------------------------------------------------------------
--  Tabelas
-- ---------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS Categorias (
    CategoriaID  INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome         TEXT    NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Fornecedores (
    FornecedorID INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome         TEXT    NOT NULL,
    Telefone     TEXT,
    Endereco     TEXT,
    NIF          TEXT    UNIQUE
);

CREATE TABLE IF NOT EXISTS Clientes (
    ClienteID    INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome         TEXT    NOT NULL,
    Telefone     TEXT,
    Endereco     TEXT
);

CREATE TABLE IF NOT EXISTS Produtos (
    ProdutoID    INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome         TEXT          NOT NULL,
    Descricao    TEXT,
    Preco        DECIMAL(10,2) NOT NULL CHECK (Preco > 0),
    Estoque      INT           NOT NULL DEFAULT 0 CHECK (Estoque >= 0),
    Status       TEXT          NOT NULL DEFAULT 'Ativo'
                               CHECK (Status IN ('Ativo', 'Inativo', 'Esgotado')),
    DataValidade DATETIME,
    CategoriaID  INT           NOT NULL REFERENCES Categorias(CategoriaID),
    FornecedorID INT           NOT NULL REFERENCES Fornecedores(FornecedorID)
);

CREATE TABLE IF NOT EXISTS Vendas (
    VendaID      INTEGER PRIMARY KEY AUTOINCREMENT,
    DataVenda    DATETIME      NOT NULL DEFAULT (datetime('now', 'localtime')),
    ClienteID    INT           NOT NULL REFERENCES Clientes(ClienteID),
    Total        DECIMAL(10,2) NOT NULL CHECK (Total >= 0),
    Status       TEXT          NOT NULL
);

-- ON DELETE CASCADE: se a venda for apagada, os seus itens também são.
CREATE TABLE IF NOT EXISTS DetalhesVendas (
    DetalheID     INTEGER PRIMARY KEY AUTOINCREMENT,
    VendaID       INT           NOT NULL REFERENCES Vendas(VendaID) ON DELETE CASCADE,
    ProdutoID     INT           NOT NULL REFERENCES Produtos(ProdutoID),
    Quantidade    INT           NOT NULL CHECK (Quantidade > 0),
    PrecoUnitario DECIMAL(10,2) NOT NULL,
    TotalItem     DECIMAL(10,2) NOT NULL
);

-- ATENÇÃO (didáctico): a password está em texto simples.
-- Num sistema real guarda-se só o hash (ex.: BCrypt). Fica para uma aula futura.
CREATE TABLE IF NOT EXISTS tbUsers (
    UserID       INTEGER PRIMARY KEY AUTOINCREMENT,
    LoginName    TEXT    NOT NULL UNIQUE,
    Password     TEXT    NOT NULL,
    NomeCompleto TEXT
);

-- ---------------------------------------------------------------------
--  Dados de exemplo
-- ---------------------------------------------------------------------

-- Utilizador de teste para entrar na aplicação
INSERT OR IGNORE INTO tbUsers (UserID, LoginName, Password, NomeCompleto) VALUES
    (1, 'admin', 'admin123', 'Administrador');

INSERT OR IGNORE INTO Categorias (CategoriaID, Nome) VALUES
    (1, 'Analgésicos'),
    (2, 'Antibióticos'),
    (3, 'Vitaminas e Suplementos'),
    (4, 'Higiene e Cuidados Pessoais'),
    (5, 'Primeiros Socorros');

INSERT OR IGNORE INTO Fornecedores (FornecedorID, Nome, Telefone, Endereco, NIF) VALUES
    (1, 'Distribuidora Farmacêutica Central', '923000001', 'Rua Principal, 10', '5000000001'),
    (2, 'MedSupply Lda', '923000002', 'Avenida Nova, 25', '5000000002'),
    (3, 'Saúde Mais Importações', '923000003', 'Rua do Comércio, 7', '5000000003');

INSERT OR IGNORE INTO Clientes (ClienteID, Nome, Telefone, Endereco) VALUES
    (1, 'Consumidor Final', NULL, NULL),
    (2, 'Ana Manuel', '924000001', 'Bairro Azul'),
    (3, 'João Pedro', '924000002', 'Bairro Verde');

INSERT OR IGNORE INTO Produtos
    (ProdutoID, Nome, Descricao, Preco, Estoque, Status, DataValidade, CategoriaID, FornecedorID) VALUES
    (1, 'Paracetamol 500mg',    'Caixa com 20 comprimidos', 1500.00, 120, 'Ativo',    '2027-06-30 00:00:00', 1, 1),
    (2, 'Ibuprofeno 400mg',     'Caixa com 20 comprimidos', 2200.00,   8, 'Ativo',    '2027-03-31 00:00:00', 1, 1),
    (3, 'Amoxicilina 500mg',    'Caixa com 16 cápsulas',    4500.00,  40, 'Ativo',    '2026-12-31 00:00:00', 2, 2),
    (4, 'Vitamina C 1000mg',    'Tubo com 20 efervescentes', 3000.00, 60, 'Ativo',    '2028-01-31 00:00:00', 3, 3),
    (5, 'Álcool Gel 500ml',     'Desinfectante para mãos',  1800.00,   0, 'Esgotado', '2027-09-30 00:00:00', 4, 3),
    (6, 'Ligadura Elástica',    '10cm x 4m',                 900.00,  25, 'Ativo',    NULL,                  5, 2),
    (7, 'Xarope para a Tosse',  'Frasco 150ml',             2800.00,   5, 'Inativo',  '2026-11-30 00:00:00', 1, 1);
