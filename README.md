# Bison

[![.NET CI](https://github.com/ITU-BDSA2026-GROUP17/Bison/actions/workflows/ci.yml/badge.svg)](https://github.com/ITU-BDSA2026-GROUP17/Bison/actions/workflows/ci.yml)

This project is a developed during the course "Analysis, Design And Software Architecture" at ITU.

## How to run

To run locally, ensure you have set the following configuration:

- "authentication:github:clientId" must be a GitHub OAuth Client Id
- "authentication:github:clientSecret" must be a GitHub OAuth Client Secret
- "BISONDBPATH" can be set to persist the database in a non-temporary folder. It must be set to the actual file it should store the database in, etc. "/home/user/bison.db"
- "PictureRepositorySettings:BasePath" must be set to the base path of where pictures should be located.
    - In the Development environment it is set automatically to "./pictures"

These should be set via environmental variables or user-secrets. If they're set via environmental variables, ensure that ":" is replaced by "__".

After that, you can simply run

```bash
$ dotnet run --project src/Bison.Razor
```

> [!NOTE]
> If you've set the GitHub OAuth Client Id and Secret as a user-secret or environmental variable,
> you can use the following make command to simplify setting the last configuration
>
> ```bash
> $ make run
> ```

## Sorting by Taxon

The public page has the ability to sort by taxon id or vernacular name.
This must currently be done manually by setting the "taxonId" query part in the URL to a valid DwC Taxon Id or vernacular name.

Some example urls are:

- "https://localhost:7102/?taxonId=Hejrer"
- "https://localhost:7102/?page=2&taxonId=MSTSNM:Arter:3e4e67e4-f785-ea11-aa77-501ac539d1ea"
