USE [milshop2_dev];

CREATE TABLE [tb_usuario] (
    [id_usuario] int NOT NULL IDENTITY,
    [nm_email] nvarchar(100) NOT NULL,
    [nm_usuario] nvarchar(100) NOT NULL,
    [nr_cpf] nvarchar(11) NOT NULL,
    [dt_nascimento] nvarchar(8) NOT NULL,
    [dm_sexo] nvarchar(max) NOT NULL,
    [nr_telefone] nvarchar(15) NOT NULL,
    [nr_cep] nvarchar(max) NOT NULL,
    [nm_rua] nvarchar(max) NOT NULL,
    [nm_numero_residencia] nvarchar(max) NOT NULL,
    [nm_bairro] nvarchar(max) NOT NULL,
    [nm_complemento] nvarchar(max) NOT NULL,
    [dm_ativo] bit NOT NULL,
    CONSTRAINT [PK_tb_usuario] PRIMARY KEY ([id_usuario])
);
GO

CREATE TABLE [tb_produtos] (
    [Id] uniqueidentifier NOT NULL,
    [Nome] nvarchar(max) NOT NULL,
    [Descricao] nvarchar(max) NOT NULL,
    [Preco] decimal(18,2) NOT NULL,
    [Estoque] int NOT NULL,
    [Categoria] nvarchar(max) NOT NULL,
    [Cidade] nvarchar(max) NOT NULL,
    [Tipo] nvarchar(max) NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [UsuarioId] int NULL,
    [Destaque] bit NOT NULL,
    [Visualizacoes] int NOT NULL,
    [Imagens] nvarchar(max) NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_tb_produtos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_produtos_tb_usuario_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [tb_usuario] ([id_usuario]) ON DELETE SET NULL
);
GO

CREATE TABLE [tb_favoritos] (
    [Id] uniqueidentifier NOT NULL,
    [UsuarioId] int NOT NULL,
    [ProdutoId] uniqueidentifier NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_tb_favoritos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_favoritos_tb_usuario_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [tb_usuario] ([id_usuario]) ON DELETE CASCADE,
    CONSTRAINT [FK_tb_favoritos_tb_produtos_ProdutoId] FOREIGN KEY ([ProdutoId]) REFERENCES [tb_produtos] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [tb_produto_imagens] (
    [Id] uniqueidentifier NOT NULL,
    [ProdutoId] uniqueidentifier NULL,
    [Dados] varbinary(max) NOT NULL,
    [ContentType] nvarchar(max) NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_tb_produto_imagens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_produto_imagens_tb_produtos_ProdutoId] FOREIGN KEY ([ProdutoId]) REFERENCES [tb_produtos] ([Id]) ON DELETE SET NULL
);
GO

CREATE INDEX [IX_tb_produtos_UsuarioId] ON [tb_produtos] ([UsuarioId]);
GO

CREATE INDEX [IX_tb_favoritos_ProdutoId] ON [tb_favoritos] ([ProdutoId]);
GO

CREATE UNIQUE INDEX [IX_tb_favoritos_UsuarioId_ProdutoId] ON [tb_favoritos] ([UsuarioId], [ProdutoId]);
GO

CREATE INDEX [IX_tb_produto_imagens_ProdutoId] ON [tb_produto_imagens] ([ProdutoId]);
GO
