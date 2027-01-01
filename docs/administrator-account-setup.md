# Initial administrator account

The application can create the first administrator idempotently at startup. No password is committed to the repository.

## 1. Configure the local credentials

Create this file locally:

`src/Presentation/BlogNewsPlatform.Web/appsettings.Development.json`

It is ignored by Git. Add the following configuration and replace the password with a unique, strong password (at least 10 characters, including uppercase, lowercase and a digit):

```json
{
  "Identity": {
    "BootstrapAdministrator": {
      "Email": "info@blog.com",
      "DisplayName": "مدیر",
      "Password": "REPLACE-WITH-A-UNIQUE-STRONG-PASSWORD"
    }
  }
}
```

Do not commit this file or share the password.

## 2. Ensure the Identity database is ready

The SQL Server database must be reachable and the Identity migrations must already be applied. If they are not, apply the existing Identity migrations from the solution before starting the web application.

## 3. Start the application

Run the web project in Development configuration. On startup, the application creates the `Administrator` role if needed, creates `info@blog.com` if it does not exist, and assigns the role. Repeated starts do not create duplicate accounts or reset an existing password.

If the email already belongs to an account, the bootstrap process assigns the Administrator role to that account; it does not replace its password or other profile information.

After confirming that the administrator can sign in, remove the `Identity:BootstrapAdministrator:Password` setting from the local configuration. The seeded account and its role remain in the database.
