# Abroady

All the information you need for your relocation, in one place.

What to do, in which order, by when.

## Why

Information about relocating abroad is scattered across government websites, forums and social media groups, and nothing tells you exactly what to do.
B2B relocation platforms exist, but they are sold to HR departments for employees whose company organises the move.
People moving on their own are not served.

## Features

## Tech stack

.NET 10, ASP.NET Core, xUnit v3

## Getting started

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```
dotnet build
dotnet test
dotnet run --project src/Abroady.Api
```

## Design

### Task ordering

Tasks are ordered so that every task comes after the tasks it depends on.

The ordering uses a depth-first search: before a task is placed, all its dependencies are placed first. Each task and each dependency is visited once, so the ordering runs in O(tasks + dependencies).

A dependency cycle is detected when a task's dependency is already in the path currently being visited. The error names the tasks of the cycle, for example `dicit -> cpr-number -> dicit`.

Invalid task data throws an `InvalidCatalogueException` that names the problem: a dependency cycle, a duplicate task id, or a dependency on an unknown task.

### Task selection

Tasks are selected from the user's profile, which describes the person's situation: destination, arrival date, job start date, EU citizenship, signed contract and housing.

A task can have conditions. It applies only if all of them are met by the profile, and a task with no condition applies to everyone. Each task declares its own conditions, so a task that is only useful for a visa holder carries the same condition as the visa.

The full catalogue is ordered first, then the tasks that don't apply are removed. Removing tasks keeps the order valid, and a dependency that doesn't apply is simply ignored. If tasks were removed first, a task like "tax-card" that depends on "work-visa" would fail ordering with an unknown dependency for any profile the visa doesn't apply to.

### Deadlines

A task can have a deadline rule, which computes its due date from the profile, or no deadline at all.

There are three deadline rules:

- N days before or after the arrival date
- N days before or after the job start date
- a fixed date, the same for every profile

If a profile has no job start date, tasks relative to it have no due date.

### Plan generation

A plan is a copy: each plan task keeps its id, its title, the dependencies that apply to the profile, and its due date. Changes to the catalogue don't change existing plans.

The main rule of a plan is: **no task is due later than any task that depends on it**. A dependency without a due date receives one from the tasks that depend on it.

To apply this rule, tasks are visited in reverse dependency order, so each due date is final before it's pushed down to the task's dependencies, in a single pass.

### Task statuses

A plan task is to do, in progress or done. Every status change is allowed, except:

- completing a task whose dependencies aren't all done
- reopening a done task while a task that depends on it has started

A refused change throws an `InvalidStatusTransitionException`.

The plan shows the tasks that are:

- ready now: to do, with all their dependencies done
- blocked: not done, with the dependencies that block them
- overdue: not done, with a due date before today

Today's date is passed in by the caller: the domain doesn't read the clock, which keeps it easy to test.

### Country catalogues

Each country has one JSON file in `catalogues/`, named by its country code: `dk.json` for Denmark. It lists the tasks to complete when moving there.

Each task has:

- `id` and `title`
- `dependencies`: ids of other tasks in the file
- `conditions`: who the task applies to. Types: `euCitizen`, `housing`, `signedContract`
- `deadline`: `null`, or one of these types:
  - `fromArrival` or `fromJobStart`, with a number of `days` (negative = before)
  - `fixedDate`, with a `date`
- `sources`: at least one official URL
- `lastVerified`: the date the task was checked against its sources

```json
{
  "id": "tax-card",
  "title": "Get your tax card",
  "dependencies": [],
  "conditions": [{ "type": "signedContract", "requires": true }],
  "deadline": { "type": "fromJobStart", "days": -14 },
  "sources": ["https://skat.dk/en-us/businesses/employees-and-pay/non-danish-labour/get-a-tax-card-as-a-non-danish-employee?oid=2244407"],
  "lastVerified": "2026-12-23"
}
```

Only official sources are used. Adding a country means adding a file, with no new code as long as the existing condition and deadline types are enough.

### Catalogue validation

All country catalogues are loaded when the app starts, and an invalid one stops it. The app never runs with wrong data.

Each file is checked in two steps:

1. Every task is read, and all the mistakes of the file are reported together: missing fields, unknown condition or deadline types, invalid dates, no source.
2. Once every task is readable, the dependencies are checked: duplicate ids, unknown dependencies and cycles.

The error names the file, the task and the problem:

```
Error in dk.json: Task 'eu-residence-document': deadline 'fromArival' has an unknown type, or its 'days' or 'date' is missing or invalid.
```

The `Infrastructure` project reads the files and turns them into domain objects. The `Domain` project knows nothing about JSON.

## License

All rights reserved. See [LICENSE](LICENSE).