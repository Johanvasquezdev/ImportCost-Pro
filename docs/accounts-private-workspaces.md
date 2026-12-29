# ImportCost — cuentas, historial personal y empresas privadas

Rama de desarrollo; no desplegar directamente. El calculador sigue disponible para invitados, incluso sin conectar a servicios de correo. Las cuentas administran únicamente sus propios presupuestos guardados, favoritos y preferencias. El guardado utiliza el identificador GUID de Identity, vuelve a calcular los totales con decimales en el servidor y no almacena la imagen, el enlace de la tienda ni datos de terceros. Los tributos desconocidos siguen pendientes. Reutilizar una cotización recupera sus valores originales, no una cotización de mercado actualizada.

## Empresa privada
- Crear empresa otorga Owner; invitación manual de un solo uso (token aleatorio de 256 bits almacenado únicamente como hash, 24 horas) permite Editor o Viewer. No se envían correos ni se busca un destinatario en cuentas externas. El propietario puede revocar membresías; la selección del espacio se valida por pertenencia en cada solicitud.
- Owner y Editor pueden cambiar operaciones. Viewer puede consultar pero middleware de autorización bloquea cambios. Solo Owner crea invitaciones/revoca acceso.
- Todos los 14 modelos de negocio existentes incorporan WorkspaceId, filtros por el espacio activo del DbContext, índices únicos por empresa, claves alternativas y relaciones compuestas. Las escrituras de EF comprueban espacio y rol; WorkspaceId es token de concurrencia. Las relaciones de PostgreSQL rechazan asociaciones con un registro de otra empresa. No hay filtro controlado por el cliente.
- El cambio de esquema conserva registros previamente existentes con WorkspaceId vacío. No pertenecen a una cuenta nueva y no se muestran; su eventual asignación requiere una revisión y migración explícita, conservando las relaciones. No usar IgnoreQueryFilters o SQL sin validar WorkspaceId en código nuevo.

## Prueba local reproducible
Se requiere PostgreSQL y SDK .NET 9 para compilar esta rama heredada, más herramienta dotnet-ef 9.0.23. Utilizar una base desechable y los datos de prueba únicamente. IMPORTCOST_MIGRATION_CONNECTION y ConnectionStrings__DefaultConnection deben señalar explícitamente el entorno de prueba local. Los design-time factories no seleccionan destino implícito.

    dotnet ef database update --project Persistence --startup-project ImportCost-Pro.Web --context AppDbContext
    dotnet ef database update --project ImportCost-Pro.Web --startup-project ImportCost-Pro.Web --context AccountsDbContext

Los comandos anteriores son para una base vacía de prueba. Las cuentas almacenan tablas en esquema accounts y mantienen historial de migraciones separado del de negocio. El despliegue nunca ejecuta migraciones o asignación de datos automáticamente. Las nuevas empresas comienzan con catálogos vacíos; el módulo empresarial existente permite configurar sus países, monedas, etc.

Para validar el flujo de signup sin un proveedor de email, arrancar solo en localhost con ASPNETCORE_ENVIRONMENT=Development y Accounts__AllowLocalSignup=true. El registro sin correo confirmado está bloqueado fuera de este modo de prueba explícito. Al correr el servidor aislado en http://127.0.0.1:5193:

    python3 tests/accounts-http-smoke.py

## Requisitos antes de publicar
1. Configurar correo real verificado, flujo de confirmación y recuperación de contraseña; no habilitar el registro de prueba fuera de localhost. Revisar límites de abuso, políticas de privacidad, manejo de cuentas y expiración de invitaciones.
2. Persistir las claves de ASP.NET Data Protection en volumen seguro o servicio de gestión de claves compartido, configurar proxy HTTPS de confianza, observabilidad sin PII, cuotas, auditoría de acciones y recuperación de datos.
3. Actualizar .NET 9 (fuera de soporte) a .NET 10 LTS junto con EF/Npgsql y las dependencias JS vulnerables anteriores. Esta rama mantiene el framework heredado, actualiza las referencias Microsoft EF/Identity a 9.0.23 para compatibilidad de compilación y pruebas; no debe presentarse como runtime soportado.
4. **No apuntar una nueva versión con datos reales a la base compartida con la versión anterior sin autenticación.** El Render anterior y Railway main deben dejar de poder acceder a datos del nuevo esquema o se debe utilizar una nueva base con credencial distinta. Planificar respaldo y cutover coordinado, comprobar que no existen FKs históricas inválidas, revisar los scripts de migración antes de aplicar a una copia de la base real. La base productiva no fue leída ni modificada en este trabajo.
5. Validar todos los formularios B2B restantes con cuentas y datos ficticios, completar pruebas visuales móvil/escritorio, revisar formularios para lectores (el servidor ya niega sus escrituras), y conectar reglas/tarifas verificadas de aduanas antes de prometer un costo de importación real.

## Resultados en entorno aislado (29/12/2026)
- Compilación Release en SDK 9.0.321: 0 errores y 0 advertencias.
- Migraciones InitialPostgres, WorkspaceIsolation e InitialAccounts aplicadas a un PostgreSQL 17 local de prueba. Una fila previa sintética se conserva con WorkspaceId vacío; no se reasigna.
- 35 comprobaciones HTTP aprobadas con dos cuentas aleatorias de prueba: cotización invitado, autenticación, historial aislado, IDOR de favoritos/reutilización/borrado, CSRF, creación de empresas, unicidad por empresa, filtros de lectura, intentos de editar/borrar entre empresas, selección no autorizada, invitación de un solo uso, Viewer sin escritura, Editor autorizado únicamente en empresa seleccionada, revocación de acceso inmediata.
- SQL directo contra la base de prueba confirma que una FK compuesta rechaza un importador con un país de otra empresa.
- Chromium local comprobó carga de logotipo aprobado en login claro/oscuro y ancho móvil 390px sin desbordamiento horizontal.
- Las pruebas de aislamiento cubren el flujo de países y membresías; no sustituyen una revisión completa de todos los servicios B2B ni RLS a nivel de base. Se requiere verificar roles/permisos SQL específicos antes de usar datos reales.
