IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Proprietarios] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(max) NOT NULL,
    [CPF] nvarchar(11) NOT NULL,
    [Contato] nvarchar(max) NOT NULL,
    [Ativo] bit NOT NULL,
    CONSTRAINT [PK_Proprietarios] PRIMARY KEY ([Id])
);

CREATE TABLE [Veiculos] (
    [Id] int NOT NULL IDENTITY,
    [Placa] nvarchar(7) NOT NULL,
    [Modelo] nvarchar(max) NOT NULL,
    [Marca] nvarchar(max) NOT NULL,
    [Ano] int NOT NULL,
    CONSTRAINT [PK_Veiculos] PRIMARY KEY ([Id])
);

CREATE TABLE [OrdensServicos] (
    [Id] int NOT NULL IDENTITY,
    [VeiculoId] int NOT NULL,
    [DescricaoProblema] nvarchar(max) NOT NULL,
    [DiagnosticoMecanico] nvarchar(max) NULL,
    [Status] nvarchar(max) NOT NULL,
    [ValorPecas] decimal(18,2) NOT NULL,
    [ValorMaoDeObra] decimal(18,2) NOT NULL,
    [DataAbertura] datetime2 NOT NULL,
    [CaminhoFotoPecas] nvarchar(max) NULL,
    [FeedbackCliente] nvarchar(max) NULL,
    CONSTRAINT [PK_OrdensServicos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrdensServicos_Veiculos_VeiculoId] FOREIGN KEY ([VeiculoId]) REFERENCES [Veiculos] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [VeiculoProprietarios] (
    [VeiculoId] int NOT NULL,
    [ProprietarioId] int NOT NULL,
    CONSTRAINT [PK_VeiculoProprietarios] PRIMARY KEY ([VeiculoId], [ProprietarioId]),
    CONSTRAINT [FK_VeiculoProprietarios_Proprietarios_ProprietarioId] FOREIGN KEY ([ProprietarioId]) REFERENCES [Proprietarios] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_VeiculoProprietarios_Veiculos_VeiculoId] FOREIGN KEY ([VeiculoId]) REFERENCES [Veiculos] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_OrdensServicos_VeiculoId] ON [OrdensServicos] ([VeiculoId]);

CREATE UNIQUE INDEX [IX_Proprietarios_CPF] ON [Proprietarios] ([CPF]);

CREATE INDEX [IX_VeiculoProprietarios_ProprietarioId] ON [VeiculoProprietarios] ([ProprietarioId]);

CREATE UNIQUE INDEX [IX_Veiculos_Placa] ON [Veiculos] ([Placa]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260426125351_CriacaoInicial', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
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
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260426131247_AdicionandoIdentity', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Mecanicos] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(max) NOT NULL,
    [Especialidade] nvarchar(max) NULL,
    CONSTRAINT [PK_Mecanicos] PRIMARY KEY ([Id])
);

ALTER TABLE [OrdensServicos] ADD [MecanicoId] int NULL;

CREATE INDEX [IX_OrdensServicos_MecanicoId] ON [OrdensServicos] ([MecanicoId]);

ALTER TABLE [OrdensServicos] ADD CONSTRAINT [FK_OrdensServicos_Mecanicos_MecanicoId] FOREIGN KEY ([MecanicoId]) REFERENCES [Mecanicos] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260504133854_TabelaMecanico', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[OrdensServicos].[DiagnosticoMecanico]', N'DiagnosticoResponsavel', 'COLUMN';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260504141844_SincronizaNomesOS', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Mecanicos]') AND [c].[name] = N'Especialidade');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Mecanicos] DROP CONSTRAINT ' + @var + ';');
UPDATE [Mecanicos] SET [Especialidade] = N'' WHERE [Especialidade] IS NULL;
ALTER TABLE [Mecanicos] ALTER COLUMN [Especialidade] nvarchar(max) NOT NULL;
ALTER TABLE [Mecanicos] ADD DEFAULT N'' FOR [Especialidade];

ALTER TABLE [Mecanicos] ADD [ValorHora] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260504142302_AddValorHoraMecanico', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[OrdensServicos].[ValorMaoDeObra]', N'HorasTrabalhadas', 'COLUMN';

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Mecanicos]') AND [c].[name] = N'Especialidade');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Mecanicos] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Mecanicos] ALTER COLUMN [Especialidade] nvarchar(max) NULL;

CREATE TABLE [Pecas] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(max) NOT NULL,
    [Marca] nvarchar(max) NULL,
    [Estoque] int NOT NULL,
    [PrecoCusto] decimal(18,2) NOT NULL,
    [PrecoVenda] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Pecas] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260504150218_CriarTabelaPecas', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Pecas]') AND [c].[name] = N'Estoque');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Pecas] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [Pecas] DROP COLUMN [Estoque];

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Pecas]') AND [c].[name] = N'Marca');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Pecas] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [Pecas] DROP COLUMN [Marca];

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Pecas]') AND [c].[name] = N'PrecoVenda');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Pecas] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [Pecas] DROP COLUMN [PrecoVenda];

EXEC sp_rename N'[Pecas].[Nome]', N'Descricao', 'COLUMN';

ALTER TABLE [Pecas] ADD [Codigo] nvarchar(max) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260517233551_AdicionarCodigoPeca', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [OrdensServicos] ADD [ProprietarioId] int NOT NULL DEFAULT 0;

CREATE INDEX [IX_OrdensServicos_ProprietarioId] ON [OrdensServicos] ([ProprietarioId]);

ALTER TABLE [OrdensServicos] ADD CONSTRAINT [FK_OrdensServicos_Proprietarios_ProprietarioId] FOREIGN KEY ([ProprietarioId]) REFERENCES [Proprietarios] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260518001809_AdicionarProprietarioNaOS', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'ValorPecas');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [OrdensServicos] DROP COLUMN [ValorPecas];

CREATE TABLE [OrdemServicoPecas] (
    [Id] int NOT NULL IDENTITY,
    [OrdemServicoId] int NOT NULL,
    [PecaId] int NOT NULL,
    [Quantidade] int NOT NULL,
    [PrecoUnitario] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrdemServicoPecas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrdemServicoPecas_OrdensServicos_OrdemServicoId] FOREIGN KEY ([OrdemServicoId]) REFERENCES [OrdensServicos] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrdemServicoPecas_Pecas_PecaId] FOREIGN KEY ([PecaId]) REFERENCES [Pecas] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_OrdemServicoPecas_OrdemServicoId] ON [OrdemServicoPecas] ([OrdemServicoId]);

CREATE INDEX [IX_OrdemServicoPecas_PecaId] ON [OrdemServicoPecas] ([PecaId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260518004008_AdicionarOrdemServicoPecas', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var6 nvarchar(max);
SELECT @var6 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'Status');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var6 + ';');
ALTER TABLE [OrdensServicos] ALTER COLUMN [Status] int NOT NULL;

ALTER TABLE [OrdensServicos] ADD [JustificativaReprovacao] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260519235855_StatusComoEnumEJustificativa', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Proprietarios] ADD [UserId] nvarchar(max) NULL;

ALTER TABLE [Mecanicos] ADD [UserId] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260520000628_AdicionarUserIdProprietarioMecanico', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [OrdensServicos] DROP CONSTRAINT [FK_OrdensServicos_Mecanicos_MecanicoId];

ALTER TABLE [OrdensServicos] DROP CONSTRAINT [FK_OrdensServicos_Proprietarios_ProprietarioId];

ALTER TABLE [OrdensServicos] DROP CONSTRAINT [FK_OrdensServicos_Veiculos_VeiculoId];

DECLARE @var7 nvarchar(max);
SELECT @var7 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'CaminhoFotoPecas');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var7 + ';');
ALTER TABLE [OrdensServicos] DROP COLUMN [CaminhoFotoPecas];

DECLARE @var8 nvarchar(max);
SELECT @var8 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Veiculos]') AND [c].[name] = N'Modelo');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Veiculos] DROP CONSTRAINT ' + @var8 + ';');
ALTER TABLE [Veiculos] ALTER COLUMN [Modelo] nvarchar(60) NOT NULL;

DECLARE @var9 nvarchar(max);
SELECT @var9 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Veiculos]') AND [c].[name] = N'Marca');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Veiculos] DROP CONSTRAINT ' + @var9 + ';');
ALTER TABLE [Veiculos] ALTER COLUMN [Marca] nvarchar(60) NOT NULL;

ALTER TABLE [Veiculos] ADD [Ativo] bit NOT NULL DEFAULT CAST(1 AS bit);

DECLARE @var10 nvarchar(max);
SELECT @var10 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Proprietarios]') AND [c].[name] = N'UserId');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Proprietarios] DROP CONSTRAINT ' + @var10 + ';');
ALTER TABLE [Proprietarios] ALTER COLUMN [UserId] nvarchar(450) NULL;

DECLARE @var11 nvarchar(max);
SELECT @var11 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Proprietarios]') AND [c].[name] = N'Nome');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Proprietarios] DROP CONSTRAINT ' + @var11 + ';');
ALTER TABLE [Proprietarios] ALTER COLUMN [Nome] nvarchar(150) NOT NULL;

DECLARE @var12 nvarchar(max);
SELECT @var12 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Proprietarios]') AND [c].[name] = N'Contato');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Proprietarios] DROP CONSTRAINT ' + @var12 + ';');
ALTER TABLE [Proprietarios] ALTER COLUMN [Contato] nvarchar(100) NOT NULL;

DECLARE @var13 nvarchar(max);
SELECT @var13 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Proprietarios]') AND [c].[name] = N'Ativo');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Proprietarios] DROP CONSTRAINT ' + @var13 + ';');
ALTER TABLE [Proprietarios] ADD DEFAULT CAST(1 AS bit) FOR [Ativo];

ALTER TABLE [Proprietarios] ADD [ConsentimentoLgpd] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Proprietarios] ADD [DataConsentimento] datetime2 NULL;

ALTER TABLE [Proprietarios] ADD [NomeSocial] nvarchar(150) NULL;

DECLARE @var14 nvarchar(max);
SELECT @var14 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Pecas]') AND [c].[name] = N'Descricao');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Pecas] DROP CONSTRAINT ' + @var14 + ';');
ALTER TABLE [Pecas] ALTER COLUMN [Descricao] nvarchar(150) NOT NULL;

DECLARE @var15 nvarchar(max);
SELECT @var15 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Pecas]') AND [c].[name] = N'Codigo');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Pecas] DROP CONSTRAINT ' + @var15 + ';');
ALTER TABLE [Pecas] ALTER COLUMN [Codigo] nvarchar(30) NOT NULL;

ALTER TABLE [Pecas] ADD [Ativo] bit NOT NULL DEFAULT CAST(1 AS bit);

ALTER TABLE [Pecas] ADD [EstoqueMinimo] int NOT NULL DEFAULT 0;

ALTER TABLE [Pecas] ADD [MargemLucro] decimal(7,2) NOT NULL DEFAULT 30.0;

ALTER TABLE [Pecas] ADD [QuantidadeEstoque] int NOT NULL DEFAULT 0;

DECLARE @var16 nvarchar(max);
SELECT @var16 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'JustificativaReprovacao');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var16 + ';');
ALTER TABLE [OrdensServicos] ALTER COLUMN [JustificativaReprovacao] nvarchar(1000) NULL;

DECLARE @var17 nvarchar(max);
SELECT @var17 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'HorasTrabalhadas');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var17 + ';');
ALTER TABLE [OrdensServicos] ALTER COLUMN [HorasTrabalhadas] decimal(8,2) NOT NULL;

DECLARE @var18 nvarchar(max);
SELECT @var18 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'FeedbackCliente');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var18 + ';');
ALTER TABLE [OrdensServicos] ALTER COLUMN [FeedbackCliente] nvarchar(1000) NULL;

DECLARE @var19 nvarchar(max);
SELECT @var19 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'DiagnosticoResponsavel');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var19 + ';');
ALTER TABLE [OrdensServicos] ALTER COLUMN [DiagnosticoResponsavel] nvarchar(2000) NULL;

DECLARE @var20 nvarchar(max);
SELECT @var20 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[OrdensServicos]') AND [c].[name] = N'DescricaoProblema');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [OrdensServicos] DROP CONSTRAINT ' + @var20 + ';');
ALTER TABLE [OrdensServicos] ALTER COLUMN [DescricaoProblema] nvarchar(1000) NOT NULL;

ALTER TABLE [OrdensServicos] ADD [DataAprovacao] datetime2 NULL;

ALTER TABLE [OrdensServicos] ADD [DataAvaliacao] datetime2 NULL;

ALTER TABLE [OrdensServicos] ADD [DataConclusao] datetime2 NULL;

ALTER TABLE [OrdensServicos] ADD [NotaAvaliacao] int NULL;

ALTER TABLE [OrdensServicos] ADD [ValorHoraAplicado] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [OrdemServicoPecas] ADD [CustoUnitario] decimal(18,2) NOT NULL DEFAULT 0.0;

DECLARE @var21 nvarchar(max);
SELECT @var21 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Mecanicos]') AND [c].[name] = N'UserId');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Mecanicos] DROP CONSTRAINT ' + @var21 + ';');
ALTER TABLE [Mecanicos] ALTER COLUMN [UserId] nvarchar(450) NULL;

DECLARE @var22 nvarchar(max);
SELECT @var22 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Mecanicos]') AND [c].[name] = N'Nome');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [Mecanicos] DROP CONSTRAINT ' + @var22 + ';');
ALTER TABLE [Mecanicos] ALTER COLUMN [Nome] nvarchar(150) NOT NULL;

DECLARE @var23 nvarchar(max);
SELECT @var23 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Mecanicos]') AND [c].[name] = N'Especialidade');
IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [Mecanicos] DROP CONSTRAINT ' + @var23 + ';');
ALTER TABLE [Mecanicos] ALTER COLUMN [Especialidade] nvarchar(60) NULL;

ALTER TABLE [Mecanicos] ADD [Ativo] bit NOT NULL DEFAULT CAST(1 AS bit);

CREATE TABLE [FotosOrdemServico] (
    [Id] int NOT NULL IDENTITY,
    [OrdemServicoId] int NOT NULL,
    [CaminhoArquivo] nvarchar(300) NOT NULL,
    [Descricao] nvarchar(300) NULL,
    [DataEnvio] datetime2 NOT NULL,
    [UsuarioId] nvarchar(450) NULL,
    CONSTRAINT [PK_FotosOrdemServico] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FotosOrdemServico_OrdensServicos_OrdemServicoId] FOREIGN KEY ([OrdemServicoId]) REFERENCES [OrdensServicos] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [HistoricoStatusOS] (
    [Id] int NOT NULL IDENTITY,
    [OrdemServicoId] int NOT NULL,
    [StatusAnterior] int NULL,
    [StatusNovo] int NOT NULL,
    [DataAlteracao] datetime2 NOT NULL DEFAULT (GETDATE()),
    [UsuarioId] nvarchar(450) NULL,
    CONSTRAINT [PK_HistoricoStatusOS] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HistoricoStatusOS_OrdensServicos_OrdemServicoId] FOREIGN KEY ([OrdemServicoId]) REFERENCES [OrdensServicos] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [MovimentacoesEstoque] (
    [Id] int NOT NULL IDENTITY,
    [PecaId] int NOT NULL,
    [Tipo] int NOT NULL,
    [Quantidade] int NOT NULL,
    [CustoUnitario] decimal(18,2) NOT NULL,
    [Data] datetime2 NOT NULL DEFAULT (GETDATE()),
    [OrdemServicoId] int NULL,
    [UsuarioId] nvarchar(450) NULL,
    [Observacao] nvarchar(300) NULL,
    CONSTRAINT [PK_MovimentacoesEstoque] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MovimentacoesEstoque_OrdensServicos_OrdemServicoId] FOREIGN KEY ([OrdemServicoId]) REFERENCES [OrdensServicos] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_MovimentacoesEstoque_Pecas_PecaId] FOREIGN KEY ([PecaId]) REFERENCES [Pecas] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Proprietarios_UserId] ON [Proprietarios] ([UserId]);

CREATE UNIQUE INDEX [IX_Pecas_Codigo] ON [Pecas] ([Codigo]);

CREATE INDEX [IX_OrdensServicos_DataAbertura] ON [OrdensServicos] ([DataAbertura]);

CREATE INDEX [IX_OrdensServicos_DataConclusao] ON [OrdensServicos] ([DataConclusao]);

CREATE INDEX [IX_OrdensServicos_Status] ON [OrdensServicos] ([Status]);

CREATE INDEX [IX_Mecanicos_UserId] ON [Mecanicos] ([UserId]);

CREATE INDEX [IX_FotosOrdemServico_OrdemServicoId] ON [FotosOrdemServico] ([OrdemServicoId]);

CREATE INDEX [IX_HistoricoStatusOS_OrdemServicoId_DataAlteracao] ON [HistoricoStatusOS] ([OrdemServicoId], [DataAlteracao]);

CREATE INDEX [IX_MovimentacoesEstoque_OrdemServicoId] ON [MovimentacoesEstoque] ([OrdemServicoId]);

CREATE INDEX [IX_MovimentacoesEstoque_PecaId_Data] ON [MovimentacoesEstoque] ([PecaId], [Data]);

ALTER TABLE [OrdensServicos] ADD CONSTRAINT [FK_OrdensServicos_Mecanicos_MecanicoId] FOREIGN KEY ([MecanicoId]) REFERENCES [Mecanicos] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [OrdensServicos] ADD CONSTRAINT [FK_OrdensServicos_Proprietarios_ProprietarioId] FOREIGN KEY ([ProprietarioId]) REFERENCES [Proprietarios] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [OrdensServicos] ADD CONSTRAINT [FK_OrdensServicos_Veiculos_VeiculoId] FOREIGN KEY ([VeiculoId]) REFERENCES [Veiculos] ([Id]) ON DELETE NO ACTION;


                UPDATE os SET ValorHoraAplicado = m.ValorHora
                FROM OrdensServicos os
                INNER JOIN Mecanicos m ON m.Id = os.MecanicoId
                WHERE os.Status <> 0;

UPDATE OrdensServicos SET DataAprovacao = DataAbertura WHERE Status IN (2, 4, 5);

UPDATE OrdensServicos SET DataConclusao = DataAbertura WHERE Status = 5;


                UPDATE osp SET CustoUnitario = p.PrecoCusto
                FROM OrdemServicoPecas osp
                INNER JOIN Pecas p ON p.Id = osp.PecaId;


                INSERT INTO HistoricoStatusOS (OrdemServicoId, StatusAnterior, StatusNovo, DataAlteracao)
                SELECT Id, NULL, Status, DataAbertura FROM OrdensServicos;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261020112855_PimIV_EstoqueCustoHistorico', N'10.0.13');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC(N'CREATE OR ALTER TRIGGER dbo.trg_OS_HistoricoStatus
ON dbo.OrdensServicos
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HistoricoStatusOS (OrdemServicoId, StatusAnterior, StatusNovo, DataAlteracao, UsuarioId)
    SELECT i.Id,
           d.Status,
           i.Status,
           GETDATE(),
           CAST(SESSION_CONTEXT(N''UserId'') AS NVARCHAR(450))
    FROM inserted i
    LEFT JOIN deleted d ON d.Id = i.Id
    WHERE d.Id IS NULL OR d.Status <> i.Status;
END');

EXEC(N'CREATE OR ALTER TRIGGER dbo.trg_OSPecas_BloqueiaAposAprovacao
ON dbo.OrdemServicoPecas
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM (SELECT OrdemServicoId FROM inserted
              UNION
              SELECT OrdemServicoId FROM deleted) alteradas
        INNER JOIN dbo.OrdensServicos os ON os.Id = alteradas.OrdemServicoId
        WHERE os.Status IN (2, 4, 5))
    BEGIN
        THROW 50002, N''As peças de uma O.S. aprovada, em execução ou concluída não podem ser alteradas.'', 1;
    END
END');

EXEC(N'CREATE OR ALTER TRIGGER dbo.trg_Pecas_ImpedeEstoqueNegativo
ON dbo.Pecas
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE QuantidadeEstoque < 0)
    BEGIN
        THROW 50001, N''Operação cancelada: o estoque da peça ficaria negativo.'', 1;
    END
END');

EXEC(N'CREATE OR ALTER TRIGGER dbo.trg_MovimentacoesEstoque_Imutavel
ON dbo.MovimentacoesEstoque
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 50003, N''Movimentações de estoque não podem ser alteradas nem excluídas. Registre um ajuste de inventário.'', 1;
END');

EXEC(N'CREATE OR ALTER VIEW dbo.vw_OrdemServicoResumo
AS
SELECT os.Id,
       os.DataAbertura,
       os.DataAprovacao,
       os.DataConclusao,
       os.Status,
       CASE os.Status
            WHEN 0 THEN N''Aberta''
            WHEN 1 THEN N''Aguardando Aprovação''
            WHEN 2 THEN N''Aprovada''
            WHEN 3 THEN N''Reprovada''
            WHEN 4 THEN N''Em Execução''
            WHEN 5 THEN N''Concluída''
            WHEN 6 THEN N''Cancelada''
       END AS StatusDescricao,
       COALESCE(p.NomeSocial, p.Nome) AS Cliente,
       v.Placa,
       v.Marca + N'' '' + v.Modelo AS Veiculo,
       m.Nome AS Mecanico,
       os.HorasTrabalhadas,
       os.ValorHoraAplicado,
       ISNULL(pc.ValorPecas, 0) AS ValorPecas,
       ISNULL(pc.CustoPecas, 0) AS CustoPecas,
       os.HorasTrabalhadas * os.ValorHoraAplicado AS ValorMaoDeObra,
       ISNULL(pc.ValorPecas, 0) + os.HorasTrabalhadas * os.ValorHoraAplicado AS ValorTotal,
       ISNULL(pc.ValorPecas, 0) + os.HorasTrabalhadas * os.ValorHoraAplicado - ISNULL(pc.CustoPecas, 0) AS LucroBruto,
       os.NotaAvaliacao
FROM dbo.OrdensServicos os
INNER JOIN dbo.Proprietarios p ON p.Id = os.ProprietarioId
INNER JOIN dbo.Veiculos v ON v.Id = os.VeiculoId
LEFT JOIN dbo.Mecanicos m ON m.Id = os.MecanicoId
OUTER APPLY (
    SELECT SUM(osp.Quantidade * osp.PrecoUnitario) AS ValorPecas,
           SUM(osp.Quantidade * osp.CustoUnitario) AS CustoPecas
    FROM dbo.OrdemServicoPecas osp
    WHERE osp.OrdemServicoId = os.Id
) pc;');

EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_ReceitaLucroPorMes
    @Meses INT = 6
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Inicio DATE = DATEADD(MONTH, -(@Meses - 1), DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));

    SELECT YEAR(r.DataConclusao)  AS Ano,
           MONTH(r.DataConclusao) AS Mes,
           COUNT(*)               AS QuantidadeOS,
           SUM(r.ValorTotal)      AS Receita,
           SUM(r.CustoPecas)      AS CustoPecas,
           SUM(r.LucroBruto)      AS LucroBruto
    FROM dbo.vw_OrdemServicoResumo r
    WHERE r.Status = 5 AND r.DataConclusao >= @Inicio
    GROUP BY YEAR(r.DataConclusao), MONTH(r.DataConclusao)
    ORDER BY Ano, Mes;
END');

EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_ProdutividadeMecanicos
    @Inicio DATE = NULL,
    @Fim    DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @Inicio = ISNULL(@Inicio, DATEADD(MONTH, -6, CAST(GETDATE() AS DATE)));
    SET @Fim    = ISNULL(@Fim, CAST(GETDATE() AS DATE));

    SELECT m.Id,
           m.Nome,
           m.Especialidade,
           COUNT(os.Id)                                  AS OSConcluidas,
           ISNULL(SUM(os.HorasTrabalhadas), 0)           AS HorasTrabalhadas,
           ISNULL(SUM(os.HorasTrabalhadas * os.ValorHoraAplicado), 0) AS ReceitaMaoDeObra,
           AVG(CAST(os.NotaAvaliacao AS DECIMAL(4, 2)))  AS NotaMedia
    FROM dbo.Mecanicos m
    LEFT JOIN dbo.OrdensServicos os
           ON os.MecanicoId = m.Id
          AND os.Status = 5
          AND CAST(os.DataConclusao AS DATE) BETWEEN @Inicio AND @Fim
    WHERE m.Ativo = 1
    GROUP BY m.Id, m.Nome, m.Especialidade
    ORDER BY OSConcluidas DESC, m.Nome;
END');

EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_PecasAbaixoMinimo
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id,
           p.Codigo,
           p.Descricao,
           p.QuantidadeEstoque,
           p.EstoqueMinimo,
           (p.EstoqueMinimo * 2) - p.QuantidadeEstoque AS SugestaoCompra,
           p.PrecoCusto
    FROM dbo.Pecas p
    WHERE p.Ativo = 1 AND p.QuantidadeEstoque <= p.EstoqueMinimo
    ORDER BY p.QuantidadeEstoque, p.Descricao;
END');

EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_EntradaEstoque
    @PecaId        INT,
    @Quantidade    INT,
    @CustoUnitario DECIMAL(18, 2),
    @UsuarioId     NVARCHAR(450) = NULL,
    @Observacao    NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Quantidade <= 0
        THROW 50010, N''A quantidade de entrada deve ser maior que zero.'', 1;
    IF @CustoUnitario < 0
        THROW 50011, N''O custo unitário não pode ser negativo.'', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Pecas WHERE Id = @PecaId)
        THROW 50012, N''Peça não encontrada.'', 1;

    BEGIN TRANSACTION;

        UPDATE dbo.Pecas
        SET PrecoCusto = ROUND((QuantidadeEstoque * PrecoCusto + @Quantidade * @CustoUnitario)
                               / (QuantidadeEstoque + @Quantidade), 2),
            QuantidadeEstoque = QuantidadeEstoque + @Quantidade
        WHERE Id = @PecaId;

        INSERT INTO dbo.MovimentacoesEstoque (PecaId, Tipo, Quantidade, CustoUnitario, Data, UsuarioId, Observacao)
        VALUES (@PecaId, 0, @Quantidade, @CustoUnitario, GETDATE(), @UsuarioId, @Observacao);

    COMMIT TRANSACTION;

    SELECT Id, Codigo, Descricao, QuantidadeEstoque, PrecoCusto FROM dbo.Pecas WHERE Id = @PecaId;
END');

EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_ResumoOrdemServico
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT * FROM dbo.vw_OrdemServicoResumo WHERE Id = @Id;

    SELECT p.Codigo,
           p.Descricao,
           osp.Quantidade,
           osp.PrecoUnitario,
           osp.Quantidade * osp.PrecoUnitario AS Subtotal
    FROM dbo.OrdemServicoPecas osp
    INNER JOIN dbo.Pecas p ON p.Id = osp.PecaId
    WHERE osp.OrdemServicoId = @Id
    ORDER BY p.Descricao;
END');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261113135826_PimIV_TriggersProceduresViews', N'10.0.13');

COMMIT;
GO

