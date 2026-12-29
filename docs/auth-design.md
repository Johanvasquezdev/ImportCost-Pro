# Authentication surface design

**Goal:** a focused account task without dashboard chrome or dead space. Established ImportCost Pro palette and approved logos are unchanged.

**Direction:** the import route is the organizing visual. The left pane is the account form, with clear guest access and theme control. The right pane is an original schematic of origin, transport, customs and destination, followed by the actual landed-cost components. No usage statistics, shipment status, tracking service, or fabricated totals. The SVG is an illustration and explicitly labeled as such.

**System:** cool neutral form surfaces; deep navy story; one blue action color. 8px controls, 12px blueprint, 16px story frame. 4/8px spacing increments; readable system sans; no web font dependency on auth. Form retains keyboard access, focus, errors, validation summary, existing antiforgery and local enrollment gate. Reduce-motion disables all feedback transitions. Story is below form on narrow viewports. No page entrance animation delays access.

**Scope:** login, registration and registration-unavailable share the standalone layout. Personal estimator, workspaces and history retain functions and shell; wider content, calmer panel treatment, better focus feedback. No application behavior or production data changed.

**Review:** local Release build, synthetic PostgreSQL account/workspace smoke test and browser screenshot review; see development handoff for measured results and limitations.
