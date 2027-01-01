# Vuexy admin theme assets

The Admin Razor layout uses the original Persian Vuexy ASP.NET Core Razor Pages static assets under:

`src/Presentation/BlogNewsPlatform.Web/wwwroot/admin/theme/`

The complete static asset bundle was extracted from the supplied Farsi Vuexy 10.0.0.3 archive. It contains the compiled theme CSS and JavaScript, RTL styles, icon libraries, font files, images, and vendor dependencies. Source-only Sass and TypeScript files are intentionally excluded.

After downloading `BlogNewsPlatform-Vuexy-Admin-Fix.zip`, run this command from the **BlogNewsPlatform solution root**:

```powershell
Expand-Archive -Path "$env:USERPROFILE\Downloads\BlogNewsPlatform-Vuexy-Admin-Fix.zip" -DestinationPath "." -Force
```

The archive already contains the full destination path. The resulting structure must include:

- `wwwroot/admin/theme/vendor/css/rtl/core.dist.css`
- `wwwroot/admin/theme/vendor/css/rtl/theme-default.dist.css`
- `wwwroot/admin/theme/vendor/fonts/`
- `wwwroot/admin/theme/vendor/js/`
- `wwwroot/admin/theme/vendor/libs/`
- `wwwroot/admin/theme/farsi-fonts/`
- `wwwroot/admin/theme/css/demo.css`
- `wwwroot/admin/theme/css/rtl.css`
- `wwwroot/admin/theme/js/config.dist.js`
- `wwwroot/admin/theme/js/site.dist.js`
- `wwwroot/admin/theme/js/main.dist.js`
- `wwwroot/admin/theme/img/`

Do not extract into `wwwroot/admin/theme` itself; doing so duplicates the folder path.

Do not copy the template's demo Razor Pages, Controllers, Models, appsettings, database, migrations, `.vs`, `bin`, or `obj` folders into BlogNewsPlatform. BlogNewsPlatform keeps its own Razor Pages, authentication, routing, and application services.

Keep vendor CSS and JavaScript files unchanged. Application-specific RTL adjustments and page styling belong in `wwwroot/admin/css/admin.css`.
