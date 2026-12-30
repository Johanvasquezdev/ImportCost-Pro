# Opt-in official catalog adapters (reviewed 2026-12-30)

Disabled and unregistered by default; no production calls, credentials or paid API use. Only US storefront URLs and exact product identifiers are supported. The operator must obtain provider approval for this specific import-budget use case, not merely obtain credentials. Unsupported storefronts, unknown variants, throttling, unavailable/ambiguous prices and failed authentication fall back to manual entry/OCR.

## Integration contract

Register `builder.Services.AddSingleton<CatalogAdapters>();` in the web application and inject it into the existing product lookup controller. Call `await catalog.LookupAsync(url, cancellationToken)` for a recognized URL before the existing authorized public metadata lookup (or no scraping fallback where terms disallow it). The return is `CatalogSuggestion?`, containing `Metadata` (existing ProductMetadata), `Source`, `SourceUrl`, `ObservedAtUtc` and nullable `CurrencyProvenance`. Keep provider disclosure and URL visible, treat amounts as indicative, show observation timestamp, and require user confirmation. A null result is unavailable, not a zero price. No dimensions, package weight, freight, origin or taxes inferred. Do not cache product content or feed it into AI, analytics or persistent quote history unless authorized by relevant provider terms; until those controls are implemented, do not enable this adapter. Display Amazon-required pricing disclaimer, affiliate disclosure and appropriate detail-page link if and when approved. Configuration only on server, **never** client-side or in Git. Token cache only, no product cache. All HTTP targets fixed in source; no arbitrary URL callback; redirects disabled, fixed timeout and bounded response. No secret/raw provider response returned on failure.

## eBay Browse

[Browse API overview](https://developer.ebay.com/api-docs/buy/browse/basics/overview.html), [legacy ID method](https://developer.ebay.com/api-docs/buy/browse/resources/item/methods/getItemByLegacyId), [OAuth client credentials](https://developer.ebay.com/api-docs/static/oauth-client-credentials-grant.html). Production Buy API access requires approval/contracts. Review [API license](https://developer.ebay.com/join/api-license-agreement) for display and retention.

Configuration:
- `Catalog__eBay__Enabled=true` (default absent/false)
- `Catalog__eBay__WrittenUseApproved=true` (only if operator confirmed approved use/license)
- `Catalog__eBay__ClientId`, `Catalog__eBay__ClientSecret`: approved production application credentials.

Validated legacy ID 358491491783; only exact returned REST item ID is accepted. An explicit `var` is required for a variation; mismatched returned variation is rejected. Price only for fixed-price items, explicit USD.

## Amazon Creators API

[Registration](https://affiliate-program.amazon.com/creatorsapi/docs/en-us/onboarding/register-for-creators-api), [OAuth / request examples](https://affiliate-program.amazon.com/creatorsapi/docs/en-us/get-started/using-curl), [GetItems](https://affiliate-program.amazon.com/creatorsapi/docs/en-us/api-reference/operations/get-items), [OffersV2](https://affiliate-program.amazon.com/creatorsapi/docs/en-us/api-reference/resources/offersV2), [Associates policies](https://affiliate-program.amazon.com/help/operating/policies). Amazon restricts the aggregation/repurposing of product advertising content without prior written approval; the ImportCost estimate and save flow therefore needs explicit authorization and compliance review before use. No Amazon account/application creation is performed. Note the official GetItems and OffersV2 response examples differ on itemResults/itemsResult; both are supported individually, never ambiguously combined.

Configuration:
- `Catalog__Amazon__Enabled=true` (default absent/false)
- `Catalog__Amazon__WrittenUseApproved=true` (only after express written approval of this use and licensing controls)
- `Catalog__Amazon__ClientId`, `Catalog__Amazon__ClientSecret`, `Catalog__Amazon__CredentialVersion=3.1`, `Catalog__Amazon__PartnerTag`: approved Creators API credentials and US Associate tracking tag.

Validated exact ASIN B0GKSGYKXT; accepts only matching single returned item and one in-stock, non-MAP, non-deal offer with a USD amount. Missing MAP/availability info results in title-only suggestion. Returned storefront product link must match the ASIN; verify correct tag at integration. No parent/child variant substitution.

## Other retailers

AliExpress has a documented [affiliate product detail API](https://developer.alibaba.com/docs/api.htm?apiId=48595) and [TOP signature specification](https://developer.alibaba.com/docs/doc.htm?articleId=108101&docType=1&treeId=502). The method uses the official HTTPS production endpoint, signed server-side using its documented HMAC-MD5 algorithm, sorted ASCII parameters and GMT+8 timestamp. It requires a TOP application key and secret plus affiliate tracking ID; seller/user OAuth is not required for this method, but operator must confirm app entitlement and permission for the import-budget use case. The [affiliate signup guide](https://developer.alibaba.com/docs/doc.htm?articleId=118193&docType=1) could not be retrieved; enrollment/production permission has not been independently verified. Do not enable prior to confirming the actual entitlement with the affiliate provider. The official response is product-level, and [AliExpress seller documentation](https://developer.alibaba.com/docs/doc.htm?articleId=120700&docType=1&treeId=727) confirms variants can have different prices. Consequently the adapter returns only an exact-matching product title and canonical source URL, never price/currency (even when product-level sale price returned), dimensions, shipping, tax or origin. Price must be supplied manually from selected variation.

Configuration:
- `Catalog__AliExpress__Enabled=true` (default absent/false)
- `Catalog__AliExpress__WrittenUseApproved=true` (only after licensed use confirmed)
- `Catalog__AliExpress__AppKey`, `Catalog__AliExpress__AppSecret`, `Catalog__AliExpress__TrackingId`: provider-issued approved affiliate app credentials. No signup or real API call performed. Temu and SHEIN general catalog entitlements were not established; seller integrations are not permission to scrape a buyer catalog. Keep those manual/OCR only until a documented licensed catalog provider is approved. No hidden/private endpoints, browser automation, anti-bot bypass or search-engine-derived prices.

## Tests

`dotnet run --project tests/CatalogChecks` uses injected mock HTTP exclusively. No actual item claims: fixture titles and prices are synthetic; the two example user identifiers are used only for deterministic parsing and matching. Test default off, canonical URLs, invalid origins, token caching, variant match, fixed/auction distinctions, exact Amazon item, MAP suppression and bounded response.
