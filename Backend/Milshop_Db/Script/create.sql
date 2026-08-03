USE [milshop2_dev];
CREATE TABLE [tb_roles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_tb_roles] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [tb_usuarios] (
    [Id] nvarchar(450) NOT NULL,
    [NomeUsuario] nvarchar(max) NOT NULL,
    [CPF] nvarchar(max) NOT NULL,
    [DataNascimento] nvarchar(max) NOT NULL,
    [Sexo] nvarchar(max) NOT NULL,
    [Telefone] nvarchar(max) NOT NULL,
    [CEP] nvarchar(max) NOT NULL,
    [Rua] nvarchar(max) NOT NULL,
    [NumeroResidencia] nvarchar(max) NOT NULL,
    [Bairro] nvarchar(max) NOT NULL,
    [Complemento] nvarchar(max) NOT NULL,
    [Ativo] bit NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_tb_usuarios] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [tb_role_claims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_tb_role_claims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_role_claims_tb_roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [tb_roles] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tb_user_claims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_tb_user_claims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_user_claims_tb_usuarios_UserId] FOREIGN KEY ([UserId]) REFERENCES [tb_usuarios] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tb_user_logins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_tb_user_logins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_tb_user_logins_tb_usuarios_UserId] FOREIGN KEY ([UserId]) REFERENCES [tb_usuarios] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tb_user_roles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_tb_user_roles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_tb_user_roles_tb_roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [tb_roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_tb_user_roles_tb_usuarios_UserId] FOREIGN KEY ([UserId]) REFERENCES [tb_usuarios] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [tb_user_tokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_tb_user_tokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_tb_user_tokens_tb_usuarios_UserId] FOREIGN KEY ([UserId]) REFERENCES [tb_usuarios] ([Id]) ON DELETE CASCADE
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
    [UsuarioId] nvarchar(450) NULL,
    [Destaque] bit NOT NULL,
    [Visualizacoes] int NOT NULL,
    [Imagens] nvarchar(max) NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_tb_produtos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_produtos_tb_usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [tb_usuarios] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [tb_favoritos] (
    [Id] uniqueidentifier NOT NULL,
    [UsuarioId] nvarchar(450) NOT NULL,
    [ProdutoId] uniqueidentifier NOT NULL,
    [CriadoEm] datetime2 NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_tb_favoritos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_tb_favoritos_tb_usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [tb_usuarios] ([Id]) ON DELETE CASCADE,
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


CREATE INDEX [IX_tb_role_claims_RoleId] ON [tb_role_claims] ([RoleId]);
GO


CREATE UNIQUE INDEX [IX_tb_roles_NormalizedName] ON [tb_roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO


CREATE INDEX [IX_tb_user_claims_UserId] ON [tb_user_claims] ([UserId]);
GO


CREATE INDEX [IX_tb_user_logins_UserId] ON [tb_user_logins] ([UserId]);
GO


CREATE INDEX [IX_tb_user_roles_RoleId] ON [tb_user_roles] ([RoleId]);
GO


CREATE INDEX [IX_tb_usuarios_NormalizedEmail] ON [tb_usuarios] ([NormalizedEmail]);
GO


CREATE UNIQUE INDEX [IX_tb_usuarios_NormalizedUserName] ON [tb_usuarios] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO


CREATE INDEX [IX_tb_favoritos_ProdutoId] ON [tb_favoritos] ([ProdutoId]);
GO


CREATE UNIQUE INDEX [IX_tb_favoritos_UsuarioId_ProdutoId] ON [tb_favoritos] ([UsuarioId], [ProdutoId]);
GO


CREATE INDEX [IX_tb_produto_imagens_ProdutoId] ON [tb_produto_imagens] ([ProdutoId]);
GO


CREATE INDEX [IX_tb_produtos_UsuarioId] ON [tb_produtos] ([UsuarioId]);
GO
