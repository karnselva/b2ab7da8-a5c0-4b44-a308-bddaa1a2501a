# Longest Increasing Subsequence (LIS) Calculator

A clean C# .NET 8 implementation of the LIS algorithm.

## Quick Start (Local)

1. **Test the solution:**

    ```bash
    dotnet test
    ```

2. **Run the application:**
    ```bash
    dotnet run --project LIS.Console
    ```

## Quick Start (Docker)

If you have Docker installed, you can build and run the entire solution in an isolated container:

1. **Build the image:**

    ```bash
    docker build -t lis-solution .
    ```

2. **Run the app:**
    ```bash
    docker run -it lis-solution
    ```

## Project Features

- **Clean Architecture**: Separated logic (Core) from UI (Console).
- **Quality Gates**: Unit tests are automatically run during Docker builds and CI.
- **Linting**: Enforced via `.editorconfig`.
