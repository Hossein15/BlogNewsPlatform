# Vuexy admin theme assets

The Admin Razor layout uses the original Vuexy static assets under:

`src/Presentation/BlogNewsPlatform.Web/wwwroot/admin/theme/`

Copy the following folders/files from the supplied `AspnetCoreFull` template archive, preserving their relative paths under `wwwroot/admin/theme`:

- `wwwroot/vendor/css/`
- `wwwroot/vendor/fonts/`
- `wwwroot/vendor/js/`
- `wwwroot/vendor/libs/jquery/`
- `wwwroot/vendor/libs/popper/`
- `wwwroot/vendor/libs/perfect-scrollbar/`
- `wwwroot/vendor/libs/node-waves/`
- `wwwroot/vendor/libs/hammer/`
- `wwwroot/vendor/libs/i18n/`
- `wwwroot/vendor/libs/typeahead-js/`
- `wwwroot/css/demo.css`
- `wwwroot/js/config.dist.js`
- `wwwroot/js/site.dist.js`
- `wwwroot/js/main.dist.js`
- `wwwroot/img/favicon/`

For example, the source file `AspnetCoreFull/wwwroot/vendor/css/core.dist.css` must end up at:

`src/Presentation/BlogNewsPlatform.Web/wwwroot/admin/theme/vendor/css/core.dist.css`

Do not copy the template's demo Razor Pages, Controllers, Models, appsettings, `.vs`, `bin`, or `obj` folders into BlogNewsPlatform. BlogNewsPlatform keeps its own Razor Pages, authentication, routing, and application services.

The original Vuexy customizer script is loaded by the Admin layout. Keep the vendor CSS and JavaScript files unchanged; application-specific RTL and page styling belongs in `wwwroot/admin/css/admin.css`.
