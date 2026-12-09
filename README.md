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
```

## Design

### Task ordering

Tasks are ordered so that every task comes after the tasks it depends on.

The ordering uses a depth-first search: before a task is placed, all its dependencies are placed first. Each task and each dependency is visited once, so the ordering runs in O(tasks + dependencies).

A dependency cycle is detected when a task's dependency is already in the path currently being visited. The error names the tasks of the cycle, for example `dicit -> cpr-number -> dicit`.

Invalid task data throws an `InvalidCatalogueException` that names the problem: a dependency cycle, a duplicate task id, or a dependency on an unknown task.

## License

All rights reserved. See [LICENSE](LICENSE).