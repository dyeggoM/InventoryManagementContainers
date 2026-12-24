# AI Inventory — InventoryManagementContainers / imcui/src/services/import.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **38 symbols** across **1 file** (0 C#, 0 Python, 38 JS/TS/Vue) · **179 resolved** in-project call edges, 70 unresolved (framework or dynamic). Analyzer states: {'ok': 38}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/import.ts` — 414 lines, 38 symbols

- `L8` **interface** `ImportItem` — fields: `key:string, label:string, code:string|null, brand:string|null, reference:string|null, serial:string|null, notes:string|null, dimensions:string|null, status:ImportStatus, reasons:string[], row:number, source:string|null, raw:Record<string,string>|null`
- `L24` **interface** `ImportCorrection` — fields: `source:string|undefined, row:number, label:string, code:string, subcategory:string, brand:string, reference:string, serial:string, notes:string, dimensions:string, attributes:Record<string,string>`
- `L38` **interface** `ImportSuggestion` — fields: `label:string, category:string, percent:number`
- `L44` **interface** `ImportGroup` — fields: `name:string, status:ImportStatus, note:string|null, suggestion:ImportSuggestion|null, green:number, yellow:number, red:number, items:ImportItem[]`
- `L55` **interface** `ImportSheet` — fields: `name:string, status:ImportStatus, green:number, yellow:number, red:number, skippedSections:number, groups:ImportGroup[]`
- `L65` **interface** `ImportSummary` — fields: `rows:number, sections:number, green:number, yellow:number, red:number, importable:number, skipped:number`
- `L75` **interface** `ImportIssue` — fields: `sheet:string, row:number, level:string, message:string`
- `L82` **interface** `ImportPreview` — fields: `sheets:ImportSheet[], summary:ImportSummary, issues:ImportIssue[], normalizations:string[], sourceHeaders:Record<string,string[]>, correctionIssues:string[]`
- `L91` **interface** `ImportRequest` — fields: `includeYellow:boolean, skipCodes:string[], corrections:ImportCorrection[]`
- `L97` **interface** `ImportOutcome` — fields: `createdSheets:number, createdGroups:number, createdItems:number, skippedRed:number, skippedYellow:number, skippedExisting:number, includeYellow:boolean, corrected:number, correctionIssues:string[]`
- `L109` **function** `toStatus`(value) · ← 3
- `L114` **function** `toNumber`(value) · ← 24
- `L120` **function** `toNullableText`(value) · ← 10
- `L125` **function** `toReasons`(value) · ← 1
- `L130` **function** `toStringList`(value) · ← 3
- `L135` **function** `toRawCells`(value) · ← 1
- `L145` **function** `toHeaders`(value) · → 2 (record, toStringList) · ← 1
- `L154` **function** `record`(value) · ← 9
- `L158` **function** `array`(value) · ← 5
- `L162` **function** `toItem`(raw, sheet, used) · → 12 (record, toNullableText, toNumber, toRawCells…) · ← 1
- `L187` **function** `toGroup`(raw, sheet, used) · → 9 (array, record, toItem, toNullableText…) · ← 1
- `L201` **function** `toSuggestion`(value) · → 4 (record, toNullableText, toNumber) · ← 1
- `L213` **function** `toSheet`(raw) · → 8 (array, record, toGroup, toNumber…)
- `L228` **function** `toSummary`(raw) · → 8 (record, toNumber) · ← 1
- `L241` **function** `toIssue`(raw) · → 2 (record, toNumber)
- `L251` **function** `toPreview`(raw) · → 7 (array, record, toHeaders, toStringList…) · ← 28
- `L265` **function** `toOutcome`(raw) · → 9 (record, toNumber, toStringList) · ← 8
- `L280` **function** `fileForm`(file) · ← 2
- `L297` **function** `toCorrectionPayload`(corrections) · ← 5
- `L334` **function** `appendCorrections`(form, corrections) · → 1 (toCorrectionPayload) · ← 2
- `L340` **function** `buildPreviewForm`(file, corrections = ...) · → 2 (appendCorrections, fileForm) · ← 5
- `L349` **function** `buildImportForm`(file, request = ...) · → 2 (appendCorrections, fileForm) · ← 20
- `L373` **function** `normalizeHeader`(value) · ← 1
- `L389` **function** `rawCell`(item, aliases) · → 1 (normalizeHeader) · ← 2
- `L396` **function** `subcategoryFromRaw`(item) · → 1 (rawCell) · ← 10
- `L400` **function** `descriptionFromRaw`(item) · → 1 (rawCell) · ← 9
- `L405` **method** `importService.preview`(file, corrections = ...) · → 2 (buildPreviewForm, toPreview) · ← 16
- `L411` **method** `importService.run`(file, request = ...) · → 2 (buildImportForm, toOutcome) · ← 10

## Call graph (resolved, in-project)

- `<object>` (imcui/src/components/dashboard/ImportPanel.vue) → subcategoryFromRaw(item)`(L859)`
- `ImportPanel.fileLabelOf(item)` (imcui/src/components/dashboard/ImportPanel.vue:785) → descriptionFromRaw(item)`(L786)`
- `ImportPanel.applyCorrections(list, message)` (imcui/src/components/dashboard/ImportPanel.vue:916) → importService.preview(file, corrections)`(L924)`
- `ImportPanel.analyse()` (imcui/src/components/dashboard/ImportPanel.vue:1092) → importService.preview(file, corrections)`(L1102)`
- `ImportPanel.runImport()` (imcui/src/components/dashboard/ImportPanel.vue:1117) → importService.run(file, request)`(L1132)`
- `<module>` (imcui/src/services/import.spec.ts) → importService.preview(file, corrections)`(L109)`, toPreview(raw)`(L164)`, buildImportForm(file, request)`(L221)`, importService.run(file, request)`(L259)`, toOutcome(raw)`(L297)`, subcategoryFromRaw(item)`(L497)`, descriptionFromRaw(item)`(L518)`, toCorrectionPayload(corrections)`(L525)`
- `toHeaders(value)` (imcui/src/services/import.ts:145) → record(value)`(L147)`, toStringList(value)`(L148)`
- `toItem(raw, sheet, used)` (imcui/src/services/import.ts:162) → record(value)`(L163)`, toNumber(value)`(L164)`, toNullableText(value)`(L173)`, toStatus(value)`(L179)`, toReasons(value)`(L180)`, toRawCells(value)`(L183)`
- `toGroup(raw, sheet, used)` (imcui/src/services/import.ts:187) → record(value)`(L188)`, toStatus(value)`(L191)`, toNullableText(value)`(L192)`, toSuggestion(value)`(L193)`, toNumber(value)`(L194)`, array(value)`(L197)`, toItem(raw, sheet, used)`(L197)`
- `toSuggestion(value)` (imcui/src/services/import.ts:201) → record(value)`(L203)`, toNullableText(value)`(L204)`, toNumber(value)`(L209)`
- `toSheet(raw)` (imcui/src/services/import.ts:213) → record(value)`(L214)`, toStatus(value)`(L219)`, toNumber(value)`(L220)`, array(value)`(L224)`, toGroup(raw, sheet, used)`(L224)`
- `toSummary(raw)` (imcui/src/services/import.ts:228) → record(value)`(L229)`, toNumber(value)`(L231)`
- `toIssue(raw)` (imcui/src/services/import.ts:241) → record(value)`(L242)`, toNumber(value)`(L245)`
- `toPreview(raw)` (imcui/src/services/import.ts:251) → record(value)`(L252)`, array(value)`(L254)`, toSummary(raw)`(L255)`, toHeaders(value)`(L260)`, toStringList(value)`(L261)`
- `toOutcome(raw)` (imcui/src/services/import.ts:265) → record(value)`(L266)`, toNumber(value)`(L268)`, toStringList(value)`(L276)`
- `appendCorrections(form, corrections)` (imcui/src/services/import.ts:334) → toCorrectionPayload(corrections)`(L335)`
- `buildPreviewForm(file, corrections)` (imcui/src/services/import.ts:340) → fileForm(file)`(L344)`, appendCorrections(form, corrections)`(L345)`
- `buildImportForm(file, request)` (imcui/src/services/import.ts:349) → fileForm(file)`(L350)`, appendCorrections(form, corrections)`(L361)`
- `rawCell(item, aliases)` (imcui/src/services/import.ts:389) → normalizeHeader(value)`(L392)`
- `subcategoryFromRaw(item)` (imcui/src/services/import.ts:396) → rawCell(item, aliases)`(L397)`
- `descriptionFromRaw(item)` (imcui/src/services/import.ts:400) → rawCell(item, aliases)`(L401)`
- `importService.preview(file, corrections)` (imcui/src/services/import.ts:405) → toPreview(raw)`(L406)`, buildPreviewForm(file, corrections)`(L407)`
- `importService.run(file, request)` (imcui/src/services/import.ts:411) → toOutcome(raw)`(L412)`, buildImportForm(file, request)`(L412)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `record(value)` ← toHeaders(value)`(imcui/src/services/import.ts:147)`, toItem(raw, sheet, used)`(imcui/src/services/import.ts:163)`, toGroup(raw, sheet, used)`(imcui/src/services/import.ts:188)`, toSuggestion(value)`(imcui/src/services/import.ts:203)`, toSheet(raw)`(imcui/src/services/import.ts:214)`, toSummary(raw)`(imcui/src/services/import.ts:229)` +3 more
- `toNumber(value)` ← toItem(raw, sheet, used)`(imcui/src/services/import.ts:164)`, toGroup(raw, sheet, used)`(imcui/src/services/import.ts:194)`, toSuggestion(value)`(imcui/src/services/import.ts:209)`, toSheet(raw)`(imcui/src/services/import.ts:220)`, toSummary(raw)`(imcui/src/services/import.ts:231)`, toIssue(raw)`(imcui/src/services/import.ts:245)` +1 more
- `toStatus(value)` ← toItem(raw, sheet, used)`(imcui/src/services/import.ts:179)`, toGroup(raw, sheet, used)`(imcui/src/services/import.ts:191)`, toSheet(raw)`(imcui/src/services/import.ts:219)`
- `toNullableText(value)` ← toItem(raw, sheet, used)`(imcui/src/services/import.ts:173)`, toGroup(raw, sheet, used)`(imcui/src/services/import.ts:192)`, toSuggestion(value)`(imcui/src/services/import.ts:204)`
- `toStringList(value)` ← toHeaders(value)`(imcui/src/services/import.ts:148)`, toPreview(raw)`(imcui/src/services/import.ts:261)`, toOutcome(raw)`(imcui/src/services/import.ts:276)`
- `array(value)` ← toGroup(raw, sheet, used)`(imcui/src/services/import.ts:197)`, toSheet(raw)`(imcui/src/services/import.ts:224)`, toPreview(raw)`(imcui/src/services/import.ts:254)`
- `importService.preview(file, corrections)` ← ImportPanel.applyCorrections(list, message)`(imcui/src/components/dashboard/ImportPanel.vue:924)`, ImportPanel.analyse()`(imcui/src/components/dashboard/ImportPanel.vue:1102)`, <module>`(imcui/src/services/import.spec.ts:109)`
- `toPreview(raw)` ← <module>`(imcui/src/services/import.spec.ts:164)`, importService.preview(file, corrections)`(imcui/src/services/import.ts:406)`
- `toOutcome(raw)` ← <module>`(imcui/src/services/import.spec.ts:297)`, importService.run(file, request)`(imcui/src/services/import.ts:412)`
- `fileForm(file)` ← buildPreviewForm(file, corrections)`(imcui/src/services/import.ts:344)`, buildImportForm(file, request)`(imcui/src/services/import.ts:350)`
- `toCorrectionPayload(corrections)` ← <module>`(imcui/src/services/import.spec.ts:525)`, appendCorrections(form, corrections)`(imcui/src/services/import.ts:335)`
- `appendCorrections(form, corrections)` ← buildPreviewForm(file, corrections)`(imcui/src/services/import.ts:345)`, buildImportForm(file, request)`(imcui/src/services/import.ts:361)`
- `buildPreviewForm(file, corrections)` ← <module>`(imcui/src/services/import.spec.ts:539)`, importService.preview(file, corrections)`(imcui/src/services/import.ts:407)`
- `buildImportForm(file, request)` ← <module>`(imcui/src/services/import.spec.ts:221)`, importService.run(file, request)`(imcui/src/services/import.ts:412)`
- `rawCell(item, aliases)` ← subcategoryFromRaw(item)`(imcui/src/services/import.ts:397)`, descriptionFromRaw(item)`(imcui/src/services/import.ts:401)`
- `subcategoryFromRaw(item)` ← <object>`(imcui/src/components/dashboard/ImportPanel.vue:859)`, <module>`(imcui/src/services/import.spec.ts:497)`
- `descriptionFromRaw(item)` ← ImportPanel.fileLabelOf(item)`(imcui/src/components/dashboard/ImportPanel.vue:786)`, <module>`(imcui/src/services/import.spec.ts:518)`
- `importService.run(file, request)` ← ImportPanel.runImport()`(imcui/src/components/dashboard/ImportPanel.vue:1132)`, <module>`(imcui/src/services/import.spec.ts:259)`
- `toReasons(value)` ← toItem(raw, sheet, used)`(imcui/src/services/import.ts:180)`
- `toRawCells(value)` ← toItem(raw, sheet, used)`(imcui/src/services/import.ts:183)`
- `toHeaders(value)` ← toPreview(raw)`(imcui/src/services/import.ts:260)`
- `toItem(raw, sheet, used)` ← toGroup(raw, sheet, used)`(imcui/src/services/import.ts:197)`
- `toGroup(raw, sheet, used)` ← toSheet(raw)`(imcui/src/services/import.ts:224)`
- `toSuggestion(value)` ← toGroup(raw, sheet, used)`(imcui/src/services/import.ts:193)`
- `toSummary(raw)` ← toPreview(raw)`(imcui/src/services/import.ts:255)`
- `normalizeHeader(value)` ← rawCell(item, aliases)`(imcui/src/services/import.ts:392)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/import.ts` — trim ×19, map ×7, isArray ×5

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 38}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **179** of 264 call sites (67%). Unresolved ones stay `?`-less and are not guessed.
- C#: no `new`-constructor, property-access or field/event edges; reflection/`dynamic` unresolved. A call through an interface resolves to the **interface member** (the contract), not to every implementation — search the symbol by name to find the classes that implement it.
- JS/TS: member calls on unknown receivers, computed access, barrel re-exports and dynamic `require` stay unresolved. Object-literal methods are indexed; `<script>` blocks only — template expressions (e.g. `@click="fn"`) are not.
- Purposes come from doc comments in the source; blank means the code has none (a comment-free repo renders blanks by design). Do not treat a blank purpose as 'unknown' behaviour — read the file.
- analyzer warning: error: js: analyzer exited 1: node:internal/modules/cjs/loader:1433
  throw err;
  ^

Error: Cannot find module '@babel/parser'
Require stack:
- /home/lilith/.hermes/skills/software-development/code-inventory/analyzers/js/analyze.js
    at Function._resolveFilename (node:internal/modules/cjs/loader:1430:15)
    at defaultResolve
