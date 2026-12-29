# ImportCost Pro — compras personales + gestión empresarial

## Decisión de producto
Una sola aplicación con dos experiencias. El módulo de importaciones empresarial conserva rutas, entidades, servicios y datos. El módulo de cotización personal es independiente de PostgreSQL y no almacena datos ni compras.

## Primera versión funcional
- /PersonalImport: enlace de producto o captura, datos editables, país de origen/destino, monedas y tipo de cambio confirmado.
- Extracción de metadatos públicos schema.org Product, sin credenciales o evasión de bloqueos. Hosts concretos de Amazon US, eBay, AliExpress, Walmart, Target y Best Buy. Si no hay oferta única o moneda explícita, no se adivinan precios. Si una tienda niega el acceso, usa una captura.
- OCR local eng/spa con Tesseract.js; solamente se sugieren valores extraídos. Una imagen no se transmite al servidor. Si tiene varios precios, el usuario elige el correcto. Una foto sin texto no permite inferir peso real, dimensiones de empaque o precio.
- Comparación de envío directo y courier con peso volumétrico, seguro, fees, tipo de cambio y tributos introducidos manualmente. Los costos desconocidos permanecen pendientes; no se presenta un total final falso.
- Países ISO 3166 y monedas ISO vía Intl; no implica cobertura automática de reglas aduaneras de todos.
- Metadatos: solo HTTPS puerto 443, lista exacta de hosts, sin cookies ni proxies, DNS público validado y conexión a IP comprobada, sin saltos a destinos no permitidos, timeout, límite de memoria y límite global de consultas. Sin ejecutar JavaScript remoto ni descargar imágenes remotas. Revisión de seguridad necesaria antes de producción.

## Roadmap de automatización
1. Integraciones autorizadas de comercios: catálogos, variantes, precio con moneda, envío, fecha y procedencia. No eludir login, CAPTCHA o bloqueos. Vision multimodal opt-in para identificar producto o sugerir categoría, nunca inventar datos logísticos.
2. FX de fuente oficial o proveedor contratado, fecha y moneda verificables; tipo de cambio de tarjeta/courier editable.
3. Motor de reglas por país con versionado, origen de fabricación, HS code confirmado, CIF, método direct/courier, condiciones y exenciones. No utilizar reglas inventadas. República Dominicana primero, Costa Rica después, EE. UU. cuando reglas y tasas verificadas. No todos los envíos bajo US$200 son elegibles para régimen dominicano de bajo valor.
   - https://www.aduanas.gob.do/preguntas-frecuentes/
   - https://www.aduanas.gob.do/media/sdyf5xcz/decreto-755-22-reglamento-de-aplicacion-de-la-ley-num-168-21-de-aduanas.pdf
   - https://www.hacienda.go.cr/docs/CP1022024.pdf
   - https://www.help.cbp.gov/s/article/Article-1919?language=en_US
   Fuentes consultadas 2026-12-29; revisar vigencia antes de activar.
4. Tarifarios de courier aprobados: moneda, peso facturable, divisor, redondeo, mínimos, fees, seguro, restricciones y vigencia. Envíos reales necesitan tarifas verificadas para cada origen/destino.
5. Autenticación y aislamiento para gestión empresarial antes de guardar datos reales. Cotizaciones personales opcionalmente persistidas bajo sesión propia.
6. Antes de producción, migrar runtime .NET 9 (soporte finalizado 2026-11-10: https://learn.microsoft.com/en-us/dotnet/articles/core/versions/lts-current) a LTS soportado y actualizar dependencias; comprobar CI y flujos empresariales.

## Validación
    npm ci
    npm run build:css
    npm test
    dotnet run --project tests/MetadataChecks
    dotnet build "ImportCost-Pro.Web/ImportCost Pro.csproj" -c Release

CSS también copia assets OCR a wwwroot/ocr; binarios WASM/modelos generados no van en Git. La imagen permanece local al navegador. No publicar la rama sin aprobación, pruebas y una estrategia de tarifas verificadas.

## Resultados locales de esta rama
- Build .NET Release: 0 errores, 0 advertencias.
- 11 pruebas del motor financiero y parser de OCR; 22 checks de metadatos, unidades y bloqueo de URLs.
- OCR real (imagen de prueba sintética): nombre, precio USD, peso convertido a kg y dimensiones.
- HTTP local: página consumidor, assets OCR, bloqueo de URL localhost, home empresarial conservado; sin conexión a Neon.
- Pruebas visuales/E2E en navegador pendientes: Chromium no disponible en el entorno y la descarga oficial devolvió 403.
- npm audit detecta 4 avisos preexistentes también en main (nanoid, postcss, source-map-js, vite; uno crítico, dos altos y uno moderado); ninguno nuevo en esta rama. Corregirlos y el runtime fuera de soporte antes de publicar.
- Extracción real de tiendas depende de metadatos y acceso permitido; los checks de parsing usan fixtures sintéticas, no garantizan compatibilidad con cada sitio.
