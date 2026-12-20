# Convention Checker .NET fundamentals

## Overzicht
<details>
<summary>Referentie naar de leerstof</summary>

Elke check komt uit de slides van de cursus. Per categorie staat hieronder in welke slidedeck en op welke slides de regel staat.

<details>
<summary><b>Fundamentals</b> (C# Language Fundamentals)</summary>

| Check | Slides |
|---|---|
| `CSharpNamingCheck` | p.33 (naming conventions: PascalCase, camelCase voor private fields, parameters en locals) |
| `PublicFieldCheck` | p.49–50 (velden en properties, public field is "BAD practice") |

</details>

<details>
<summary><b>N-Layer</b> (N-Layer Architectuur)</summary>

| Check | Slides |
|---|---|
| `LayerDependencyCheck` | p.4 (lagen mogen enkel van de laag eronder afhangen), p.8–9 (Domain-project), p.12 (transitive dependencies) |
| `LooseCouplingCheck` | p.13 (loose coupling), p.15–17 (interfaces en dependency injection) |
| `NamingCheck` | p.14 (suffix `Manager` in BL, `Repository` in DAL) |
| `CrudPrefixCheck` | p.14 (BL: Add/Get/Change/Remove, DAL: Create/Read/Update/Delete) |
| `NamespaceCheck` | p.18 (namespaces per project: `.UI.CA`, `.BL`, `.BL.Domain`, `.DAL`) |

</details>

<details>
<summary><b>Validation</b> (Validatie)</summary>

| Check | Slides |
|---|---|
| `ValidationAttributeCheck` | p.7–11 (`[Required]` p.8, `[MinLength]`/`[MaxLength]`/`[StringLength]` p.9, `[EmailAddress]` p.10, voorbeeld p.11) |

</details>

<details>
<summary><b>Entity Framework</b> (deel 1 en deel 2)</summary>

| Check | Deel | Slides |
|---|---|---|
| `ModelRestrictionCheck` | deel 1 | p.19 (enkel classes, geen structs; elk model heeft een unique identifier) |
| `DbSetCheck` | deel 1 | p.23 (een `DbSet<T>` per model in de container-klasse) |
| `DomainPollutionCheck` | deel 2 | p.6–7 (Data Annotations vs Fluent API, attributen vervuilen de BL-laag) |
| `ForeignKeyPropertyCheck` | deel 2 | p.19, p.24–25 (FK via shadow property in plaats van een FK-property) |
| `RelationshipCheck` | deel 2 | p.22 (beide kanten van een relatie), p.27 (0..1-op-0..1), p.28 (1-op-1 als owned type), p.29–30 (n-op-n met eigen tussen-model en PK-keuze) |
| `DeleteBehaviorCheck` | deel 2 | p.45 (cascading delete: verplicht = Cascade, optioneel = ClientSetNull) |

</details>

<details>
<summary><b>Web</b> (ASP.NET MVC en 06b ASP.NET Web API)</summary>

| Check |  Slides |
|---|---|
| `ControllerNamingCheck` | 06a p.33, 06b p.19 (naming convention: suffix `Controller`) |
| `ControllerBaseCheck` | p.19 (`ControllerBase` voor Web API, `Controller` voegt view-functionaliteit toe voor MVC) |
| `ApiControllerCheck` |  p.13 (prefix `api` en meervoud in de url), p.22 (`[Route]`), p.32–33 (`[ApiController]`) |
| `HttpAttributeCheck` | p.21–22 (action-methodes mappen op `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`) |

</details>
</details>

<details>
<summary>Hoe gebruik je het?</summary>

### 1. Package downloaden
Download `KdG.ConventionChecker.<versie>.nupkg` van de [Releases](../../releases)-pagina van deze repo.

### 2. Lokale NuGet-feed instellen (eenmalig)
Zet het `.nupkg` in een map, bijvoorbeeld `C:\nuget-local`, en registreer die map als bron:

```
dotnet nuget add source C:\nuget-local --name Local
```

Controleer met `dotnet nuget list source` of `Local` in de lijst staat. Nieuwe versie? Zet het nieuwe `.nupkg` in dezelfde map.

### 3. Package toevoegen aan je startproject
Voeg het toe aan het project dat je opstart (de composition root, bv. `UI-MVC`). `dotnet add package` werkt op een `.csproj`, niet op de solution, dus geef het pad mee:

```
dotnet add ".\UI-MVC\UI-MVC.csproj" package KdG.ConventionChecker --version <laatste-versie>
```

### 4. Check toevoegen in `Program.cs`
Zet dit direct na `var app = builder.Build();` en vóór de database-seeding, zodat je database niet opnieuw aangemaakt wordt:

```csharp
using KdG.ConventionChecker;

// ...

var app = builder.Build();

if (args.Contains("--check"))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ProbesInSpaceDbContext>();

    ConventionRunner.WithAllChecks().RunAndReport(
        ConventionRunner.Solution(),
        Path.Combine(Path.GetTempPath(), "convention-report.html"),
        openInBrowser: true,
        context: context);
    return;
}
```

Vervang `ProbesInSpaceDbContext` door jouw eigen `DbContext`. Zonder `context` worden de EF-checks overgeslagen.

### 5. Uitvoeren
Bouw eerst de hele solution, want `Solution()` leest de gebouwde DLL's van alle projecten:

```
dotnet build
dotnet run --project .\UI-MVC -- --check
```

Het rapport opent automatisch in je browser. In Rider kun je `--check` ook instellen onder *Edit Configurations → Program arguments*.

### Goed om te weten
- `Solution()` zoekt het `.sln`/`.slnx` boven de outputmap, dus het werkt alleen op je ontwikkelmachine.
- Testprojecten (namen eindigend op `Test`/`Tests`) en de checker zelf worden automatisch uitgesloten. Meer uitsluiten kan met `ConventionRunner.Solution("Mijn.Project")`.
- Zie je `No built DLL for ...` in de console, dan is dat project niet gebouwd.
- Ik garandeer niet dat alles getest wordt. Deze versie is zo volledig als mogelijk maar het kan zijn dat een regel vergeten is
</detail>
</details>



(*tests in de test module zijn door ai geschreven dus het kan zijn dat de checker faalt op een edge case, open gerust een issue als je dit merkt*)













