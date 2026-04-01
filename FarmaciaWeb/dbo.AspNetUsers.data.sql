INSERT INTO [dbo].[AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]) VALUES (N'9c266728-aa36-47b6-98a2-fdaac4950243', N'diegotorquatosalazar2006@gmail.com', N'DIEGOTORQUATOSALAZAR2006@GMAIL.COM', N'diegotorquatosalazar2006@gmail.com', N'DIEGOTORQUATOSALAZAR2006@GMAIL.COM', 0, N'AQAAAAIAAYagAAAAEMrI1HY7iBcAYbkjPGv3SIhoQTZi67CP2zu80OT5shAW+53EB8v4H+jJL/KxgRkFQw==', N'FWFPWPW6EHFGYM3RG4U74MGM5ZPQJJQ5', N'2d2905ce-9343-4d1b-bfe3-a680962c701b', NULL, 0, 0, NULL, 1, 0)
INSERT INTO [dbo].[AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]) VALUES (N'e4220b58-7c1d-47a5-bb97-a900cb0b0ebb', N'admin@farmacia.com', N'ADMIN@FARMACIA.COM', N'admin@farmacia.com', N'ADMIN@FARMACIA.COM', 1, N'AQAAAAIAAYagAAAAEI6DQG7PT7sp2giYF18RfeF6P+HXDV6hURWKvcQ/0tWy6Qzt8KZ0vhM3m9Ub/Y0Csw==', N'OF256X5C3LAHPFULJKYY553RMS4L5ZD5', N'fb9b055f-5bda-4cf1-aa66-0eae8a52d197', NULL, 0, 0, NULL, 1, 0)
-- Primero, obtener el ID del usuario que acabamos de crear
DECLARE @UserId NVARCHAR(450);
SELECT @UserId = Id FROM AspNetUsers WHERE Email = 'admin@farmacia.com';

-- Obtener el ID del rol Administrador (el que viste en la tabla)
DECLARE @RoleId NVARCHAR(450);
SELECT @RoleId = Id FROM AspNetRoles WHERE Name = 'Administrador';

-- Verificar si ya tiene asignado el rol
SELECT * FROM AspNetUserRoles WHERE UserId = @UserId AND RoleId = @RoleId;

-- Si no tiene el rol, asignarlo
IF NOT EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId = @UserId AND RoleId = @RoleId)
BEGIN
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@UserId, @RoleId);
    PRINT 'Rol Administrador asignado correctamente';
END
ELSE
BEGIN
    PRINT 'El usuario ya tiene el rol Administrador';
END