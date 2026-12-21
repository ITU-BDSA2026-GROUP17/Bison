---
title: Bison Project Report
subtitle: ITU BDSA 2026 Group 17
author:
    - Andreas aebn@itu.dk github:[salamise](https://github.com/salamise)
    - Luca lrec@itu.dk github:[lrecinella](https://github.com/lrecinella)
    - Magnus mawb@itu.dk github:[MaggyMage](https://github.com/MaggyMage)
    - Parker pask@itu.dk github:[pask-creator](https://github.com/pask-creator)
    - Tobias toov@itu.dk github:[tobiO0310](https://github.com/tobiO0310)
keywords: [itu, bdsa, report, bison, group17, group, 17]
numbersections: true
toc: true
lof: true
colorlinks: true
linkcolor: blue
urlcolor: cyan
toccolor: black
hyperrefoptions:
    - linktoc=all
include-before: |
    Full names are ommitted on the repository's `report.md` file for privacy concerns. They are included in the exam submission **ONLY**.

    [Instance Link](https://bdsagroup17bison-ata5hqd0ftgzd4fy.denmarkeast-01.azurewebsites.net/) |
    [GitHub Repo Link](https://github.com/ITU-BDSA2026-GROUP17/Bison) |
    Course code: BSANDSA1KU
header-includes:
    - \usepackage{float}
    - \makeatletter\def\fps@figure{H}\makeatother
---

\pagebreak

# Design and Architecture of Bison

## Domain model

Domain Model UML (UML 1 - Domain model)

![Bison Domain Model - Diagram of how our models are connected](./images/domain-model.png)

The 'Picture' is a regular image with the format of `.jpg`, `.png` or `.gif`.
The 'Has' relations without an arrow have an implicit arrow pointing downwards.

## Architecture — In the small

The layers in the Onion architecture corresponds to our codebase in the following ways:

- Entities: Bison.Models
- Infrastructure: Bison.Database & Bison.Verified
- Web: Bison.Razor

![How our program fits into the Onion Architecture](./images/onion.png)

## Architecture of deployed application

Below we have illustrated the architecture of our deployed application in the form of a deployment diagram.

![Deployment diagram of our website's deployment to Azure](./images/azure-deployment.png)

## User activities

### Non-Authorized (Non Logged In) User

A non-authorized user is met by the front page, where the public timeline exists.
The public timeline is filled with observations of different animals — wherein a discussion about the observation exists with comments and proposals about which taxonomy is observed.
As a non-authorized user, they can view things on the website, but cannot themselves add to it.

From there, if the unauthorized user wishes to create an account, they can do so by pressing 'Register', which sends them to account creation.
The user can then either decide to use their GitHub to create an account, or create an account manually.

After account creation, they have to confirm their email and can then log in.
Once they are logged in, they become an authenticated user.

### Authenticated (Logged In) User

As an authenticated user, they also start on the front page. From here they can now create observations themselves.
When viewing an observation, the user can leave a comment or propose a taxonomy for the observed animal.

They also have a page called 'My observations' which contains all the posts that they have made.
'My observations' does not contain the comments and proposals the user has made.
An authenticated user can also edit the posts they've made if they wish to do so, although it is not possible to edit the pictures on an observation.
A 'post' can be an observation, a proposal, or a comment.

An authenticated user also has an 'About me' page, which contains all the information we store on the user[^aboutMe].
If the user wishes to remove this information from Bison, they can click the red 'Forget me!' button at the bottom, and a pop up will ask whether or not they also want to delete the contents of all their posts.
If they choose to do so, all their posts and username will be changed to "\[DELETED\]". Any taxonomies will be changed to 'Årefodede', as that is our top-level taxon.
If a user instead decides not to delete their posts, the username will be replaced with "\[DELETED\]", but the posts themselves will remain.

[^aboutMe]: Information includes items such as e-mail, username, the ids of their posts, comments, and proposals, among other information about their account. The ids of their posts are hyper-linked to the observation the posts are connected to.

And lastly, an authenticated user has a logout button, which immediately signs them out and takes them back to the front page as an unauthorized user.

### Illustration of User Activity

Below we have illustrated our user journey in the form of an activity diagram.

![An illustrated version of our User Journey](./images/user-journey.png)

## Sequence of functionality/calls through Bison

### UML Sequence Diagram

Below we have illustrated a sequence of calls through our application, that happens when a user accesses the 'Public Observations' page.

![Sequence Diagram for Rendering Front Page](./images/sequence-logged-out.png)

## Own Feature

### Our feature

Our feature is an `edit` button that allows users to edit their own posts[^whatIsPost].

[^whatIsPost]: Posts are the superclass of observations, proposals, and comments.

### Interaction with other features

To begin editing a post, the user has to be logged in and have created the post, then press the associated `edit` button.
For observations and proposals, you can change the text of the post and the currently selected taxonomy by using the dropdown menu.
You cannot edit the picture attached to an observation.
For comments you can only change the text.
When using the editing feature, the program will also update the post to show '(edited)' after the timestamp.
The timestamp itself is not updated to the most recent change, it is still shown as the original timestamp of the post.

### Development process & CI/CD Scripts

Throughout our development, we have mostly been utilising feature-based branching, which means that the development of our edit button was done in isolation to other features we may have been developing simultaneously.

At first, we tried to utilise trunk-based branching, but we couldn't get this branching strategy to work for our project.
Because the project required constant refactoring, and we were unable to figure out how feature flags function in C# and .NET, we switched to a different branching strategy.
Instead of trunk-based branching, we decided to utilise feature-based branching to avoid pushing broken code to our dev branch.

In the early stages of our project, we would start a pull request only once we felt that the feature was done.
Later in the project, after consulting our provided TA, we learned that it would be a good idea to document the reasoning behind our decisions in our pull requests.
To do this, we discovered it was ideal to create a draft pull request as soon as we started a new branch so we could comment on each stage of the coding process.
This would also update our project board automatically, to make it accurately follow our development process.

Our CI script runs on every push made to either master or dev, along with every push made to a branch with an open pull request merging into either master or dev.
The script runs meta-tests[^metaTests] along with building and testing our program.
We used Codefactor's static analysis for our pull requests, but that is not part of the CI script itself.

[^metaTests]: Our meta tests only included checking that formatting was consistent. We looked into adding more static analysis meta tests, however we did not find any that were relevant enough to add.

For CD (Continuous Deployment, in our case), we have the `Build and deploy ASP.Net Core app to Azure Web App - bdsagroup17bison` GitHub workflow, which deploys our program to Azure on every push to master by running the `master_bdsagroup17bison.yml` workflow. See [the deployment subsection](#deployment-workflow).

# Process

## Build, test, release, and deployment

All three (Publish, Deployment, and CI) workflows build our project.

'Setup Runner' does the following:
Checks out the repo, sets up .NET, sets up Z3, installs dependencies, and finally installs the necessary tools.

### Publish (release) workflow

When something is pushed to the repository with valid tag(s) (v.\*.\*.\*), the runner is setup via our standard setup.
Afterwards, Dafny is transpiled[^transpile], the program is published and zipped, and finally, the program is released on GitHub.

[^transpile]: Our diagram uses "Build" instead of transpiling. Specifically "Build Dafny" here refers to the act of transpiling Dafny code. Since we do not change any of the transpiled code, we regard it as close enough as building the code.

![Activity Diagram of our Publish workflow](./images/publish-diagram.png)

### Deployment (deploy) workflow {#deployment-workflow}

When something is deployed to master, the runner is setup via our standard setup.
The runner then builds the application by transpiling Dafny, running a release build, then building the published app.
The runner sends this to GitHub to upload the app.
Afterwards it is sent to Azure, which logs in and deploys the app.

![Activity Diagram of our Deployment workflow](./images/deploy-diagram.png)

### CI (test) workflow

When something is pushed to- or a pull request is made to the master or dev branch, it gets sent to the runner, which splits the task into two swimlanes.
The first swimlane checks out the repo, sets up .NET, installs dependencies, and checks formatting.
The second swimlane sets up a second runner via our standard setup, which transpiles Dafny, builds the project, ensures Playwright browsers are installed, and finally runs the tests.

![Activity Diagram of our CI workflow](./images/CI-diagram.png)

## Team work

We have no unresolved tasks.

![Screenshot of our project board](./images/project_board.png)

### Flow of activities

When an issue is created, it gets automatically added to the 'Todo' section of our project board.
When a pull request is linked to an issue, the issue gets moved to the 'In progress' section.
When a pull request closes an issue, the issue gets moved to the 'Done' section.

When a pull request is made and not linked to an issue, the pull request gets added to the 'Todo' section of our project board.
When the pull request is merged, the pull request gets moved to the 'Done' section.

## How to make Bison work locally

Go to the GitHub repository linked at the top of this report, click the button called `<> code` and copy the web URL displayed under the section labeled `HTTPS`.
Then open a terminal and write `git clone` followed by the copied web URL. This will fetch the repository into your current directory of the terminal. To fetch master, the command is as follows:

```bash=
git clone https://github.com/ITU-BDSA2026-GROUP17/Bison.git
```

Once you have cloned the repository, you must setup a few things to ensure the program works as intended. First, you must ensure you have a GitHub OAuth application created[^githubOAuth]. Afterwards, you must set the `"authentication:github:clientId"` configuration[^setConfiguration] to the client id and set `"authentication:github:clientSecret"` to the client secret of your created GitHub OAuth app.

[^githubOAuth]: Please see [this article](https://docs.github.com/en/apps/oauth-apps/building-oauth-apps/creating-an-oauth-app) on how to create a GitHub OAuth application.

[^setConfiguration]: Either via environmental variables or .NET's user secrets. If they're set via environmental variables ensure that ":" is replaced by "", depending on your OS.

Lastly, you could optionally set `"BISONDBPATH"` configuration to the file where the database should be located[^dbFile]. If it is not set, a file named `bison.db` will be created inside your temporary files folder and used. If you wish to change the base path of where pictures are stored, you can use the `"PictureRepositorySettings:BasePath"` configuration. If it is not set, it will be set to `"%ROOT%/pictures`[^rootFolder] by default. Please note, this configuration **MUST** be absolute.

[^dbFile]: It is recommended to use an absolute path, as some unexpected behavior may occur if relative paths are used. Especially when running using `dotnet run`.

[^rootFolder]: `"%ROOT%"` is a special folder syntax available for `"PictureRepositorySettings:BasePath"`, that will automatically convert to the folder containing `"Bison.sln"` file. Please note, **IT IS ONLY** available in Development environment.

Once you've set these configuration values, you run the following command:
```bash=
dotnet run --project src/Bison.Razor --launch-profile https
```

If you have not set `"BISONDBPATH"`, and would like to use our default configuration, you can run[^makeCmdFail]:
```bash=
make run
```

[^makeCmdFail]: The `make` command may fail to run in certain .NET 8 setups in the Bash shell, as Bash does not always run .bashrc in non-interactive shells like how Makefile runs. Also on Linux Makefile technically runs it's commands in `/bin/sh`, so note that could also become an issue.

Afterwards you should at one point see an output like:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7102
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5273
```

Once you do so, you can open <https://localhost:7102> to view the site.

## How to run test suite locally

To run all our test suites, run the command `dotnet test` from the root folder in our repository.
If you wish to also generate a clean coverage report for the tests run the command `dotnet test && make coverage-report` instead[^failedCoverage].
The coverage report will be generated in the "coverage-report" folder located in the root folder of the directory.

[^failedCoverage]: If the command didn't work, try running `dotnet test && dotnet reportgenerator -reports:"test/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html` instead.

Our program has 2 test suites, one for our database, and one for razor.
To run only one of the test suites, add `--filter [folder name]` to the end of the test, meaning either `dotnet test --filter Bison.Database.Tests` or `dotnet test --filter Bison.Razor.Tests`[^testsTakesTime].
If you wish to run only a specific sub-suite of tests, you can also do so by specifying the name of the file in the filter, rather than the name of the folder, i.e. `dotnet test --filter UITests` or `dotnet test --filter AboutMeTests`. 

[^testsTakesTime]: Running the tests take a while, so be patient

Our first test suite — the database tests — tests the different parts in our database infrastructure. This includes but is not limited to: database repositories, services, DTOs, License names, etc.

Our second test suite — the razor/web tests — tests the website and the logic behind them. These include tests like: testing if certain UI sections are conditionally shown, ensuring accessibility across our pages, and checking that certain actions changes the shown data.

# Ethics

## License

The software license we chose for our application is the 'MIT License', which grants others full rights to use our software however they please, as long as the copyright notice is attached. This is also shown under the file 'LICENSE' [^LicenseConfusion] on our GitHub repository.

[^LicenseConfusion]: Do not confuse 'LICENSE' under the root file with License.cs under Bison.Models.

## LLMs, ChatGPT, CoPilot, and others

We did not use any LLMs in the making of this project or report.
