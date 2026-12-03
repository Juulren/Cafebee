# Contributing to Cafebee

Thanks for helping! This is how we work.

## 1. Start from an issue

Every change starts with an issue. Use one of the templates:

- **Feature request**: something new for customers or staff
- **Bug report**: something that doesn't work

Add a label: `backend`, `frontend`, `testing`, `devops` or `documentation`.

## 2. Create a branch

```bash
git checkout main
git pull
git checkout -b feature/short-description
```

| Prefix | Use for |
|---|---|
| `feature/` | New functionality |
| `fix/` | Bug fixes |
| `test/` | Tests only |
| `docs/` | Documentation |
| `chore/` | Tooling, CI, dependencies |

## 3. Commit

We use [Conventional Commits](https://www.conventionalcommits.org):

```
feat(backend): add opening hours per weekday
fix(frontend): keep the cart open after removing an item
test: cover reservation capacity
docs: explain how to reset the database
```

Keep commits small and focused. Reference the issue: `Refs #12`, or `Closes #12` in the last commit.

## 4. Check before you push

```bash
cd backend
dotnet build
dotnet test
```

Then run the app (`dotnet run --project backend/src/Cafebee.Api`) and try your change in the browser, on desktop and phone width.

## 5. Open a pull request

- Target `main` and fill in the PR template.
- Write `Closes #<issue number>` so the issue closes when the PR is merged.
- Wait for CI to pass and for a review before merging.

## Code guidelines

### Backend (C#)
- Controllers only handle HTTP. Put business rules in services or in the entities themselves.
- Depend on interfaces (`IMenuItemService`, `IOrderRepository`) and register the implementations in `Extensions/ServiceCollectionExtensions.cs`.
- Throw `NotFoundException`, `BusinessRuleException` or `ConflictException`. The global handler turns them into 404/400/409 responses.
- New entity field? Add a migration (see the README) and update the DTOs and mappings.

### Frontend (JavaScript)
- Plain ES modules, no build step.
- Escape every value that comes from the API or from users with `escapeHtml()` before putting it in HTML.
- Reuse the components in `css/components.css` and the helpers in `js/ui/`.
- Respect `prefers-reduced-motion` for new animations.
