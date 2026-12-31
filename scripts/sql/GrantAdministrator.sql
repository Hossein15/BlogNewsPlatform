-- Run only after the Identity migration has been reviewed and applied,
-- and after the intended administrator has registered through the website.
DECLARE @Email nvarchar(256) = N'REPLACE_WITH_ADMIN_EMAIL';
DECLARE @UserId uniqueidentifier;
DECLARE @RoleId uniqueidentifier;

SELECT @UserId = [Id]
FROM [identity].[AspNetUsers]
WHERE [NormalizedEmail] = UPPER(LTRIM(RTRIM(@Email)));

IF @UserId IS NULL
    THROW 50001, 'No user was found for the supplied email address.', 1;

SELECT @RoleId = [Id]
FROM [identity].[AspNetRoles]
WHERE [NormalizedName] = N'ADMINISTRATOR';

IF @RoleId IS NULL
BEGIN
    SET @RoleId = NEWID();

    INSERT INTO [identity].[AspNetRoles]
        ([Id], [Name], [NormalizedName], [ConcurrencyStamp], [Description], [IsSystemRole])
    VALUES
        (@RoleId, N'Administrator', N'ADMINISTRATOR', CONVERT(nvarchar(36), NEWID()),
         N'Full platform administration', 1);
END;

IF NOT EXISTS
(
    SELECT 1
    FROM [identity].[AspNetUserRoles]
    WHERE [UserId] = @UserId AND [RoleId] = @RoleId
)
BEGIN
    INSERT INTO [identity].[AspNetUserRoles] ([UserId], [RoleId])
    VALUES (@UserId, @RoleId);
END;

-- Force existing cookies to be revalidated after the role change.
UPDATE [identity].[AspNetUsers]
SET [SecurityStamp] = CONVERT(nvarchar(36), NEWID())
WHERE [Id] = @UserId;
