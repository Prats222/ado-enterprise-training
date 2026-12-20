# ADO Enterprise Training Sandbox

A small ASP.NET Core API used to practise enterprise Git workflows and Azure DevOps.

## Practice scenarios

1. Create a bug in Azure Boards: `GET /api/tasks?status=open` incorrectly includes completed tasks.
2. Create a user story: add priority filtering to the task endpoint.
3. Create a feature branch for each work item.
4. Commit with the ADO work item ID, e.g. `AB#12 Fix open-task filtering`.
5. Open a PR to `main`, link the work item, request a review, and complete the PR.
6. Observe CI on pushes and pull requests.

## Run locally

```bash
dotnet restore
dotnet run --project src/TrainingApi
```

## API

- `GET /api/tasks` — list tasks; optional `status` query parameter (`open` or `done`).
- `GET /health` — health check.

Data is in-memory and resets when the app restarts. No database or cloud resources are required.
