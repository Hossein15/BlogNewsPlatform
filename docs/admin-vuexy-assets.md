# Vuexy admin theme assets

The Admin Razor layout uses the original Vuexy static assets under:

`src/Presentation/BlogNewsPlatform.Web/wwwroot/admin/theme/`

The asset bundle supplied for this project was prepared from the Farsi ASP.NET Core Razor Pages template (Vuexy 10.0.0.3). It contains the theme CSS, icon fonts, JavaScript, and the dependencies currently referenced by the Admin layout. The RTL core and theme styles are loaded for Persian pages.

After downloading `vuexy-admin-assets.zip`, run this command from the repository root:

```powershell
Expand-Archive -Path "$env:USERPROFILE\Downloads\vuexy-admin-assets.zip" -DestinationPath ".\src\Presentation\BlogNewsPlatform.Web\wwwroot\admin" -Force
```

The archive contains a top-level `theme` folder, so the resulting paths must include:

- `wwwroot/admin/theme/vendor/css/rtl/core.dist.css`
- `wwwroot/admin/theme/vendor/css/rtl/theme-default.dist.css`
- `wwwroot/admin/theme/vendor/fonts/`
- `wwwroot/admin/theme/vendor/js/`
- `wwwroot/admin/theme/vendor/libs/`
- `wwwroot/admin/theme/css/demo.css`
- `wwwroot/admin/theme/css/rtl.css`
- `wwwroot/admin/theme/js/config.dist.js`
- `wwwroot/admin/theme/js/site.dist.js`
- `wwwroot/admin/theme/js/main.dist.js`
- `wwwroot/admin/theme/img/favicon/`

Do not copy the template's demo Razor Pages, Controllers, Models, appsettings, `.vs`, `bin`, or `obj` folders into BlogNewsPlatform. BlogNewsPlatform keeps its own Razor Pages, authentication, routing, and application services.

Keep the vendor CSS and JavaScript files unchanged. Application-specific RTL adjustments and page styling belong in `wwwroot/admin/css/admin.css`.
