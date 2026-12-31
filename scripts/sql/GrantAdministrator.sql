-- Run only after the Identity migration has been reviewed and applied,
-- and after the intended administrator has registered through the website.
DECLARE @Email nvarchar(320) = N'REPLACE_WITH_ADMIN_EMAIL';

UPDATE [identity].[Users]
SET
    [IsAdministrator] = 1,
    [SecurityStamp] = LOWER(REPLACE(CONVERT(nvarchar(36), NEWID()), N'-', N''))
WHERE [NormalizedEmail] = UPPER(LTRIM(RTRIM(@Email)));

IF @@ROWCOUNT <> 1
    THROW 50001, 'Exactly one matching user must be promoted to administrator.', 1;
