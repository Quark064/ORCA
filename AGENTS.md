ORCA is primarily a Discord bot designed for interacting with official Nintendo APIs via Discord commands.

The solution is broken into several sub-projects with the following responsibilities:

- `NSA.Security.Core`: Translation layer between the emulated NSA app instance to handle attestation and encryption.
- `NSA.Network.Core`: Contains outlines of specific requests made to Nintendo APIs. Each file contains a URL, along with request and response parsing models.
- `NSA.Api`: An ASP.NET frontend for the `NSA.Security.Core` library. Allows clients to request encryption and attestation services via network requests.

- `ORCA.Main`: The main Discord bot application. It links to both the `NSA.Security.Core` and `NSA.Network.Core` libraries to facilitate communication with Nintendo. It's primary responsibility is communicating with Discord, housing the logic of the available Discord commands, and firing off networking requests to Nintendo. Detailed information about its structure can be found in its respective `AGENTS.md` file.
- `ORCA.Test`: A test project designed for quickly testing code contained in the `NSA` library family. If in the future, unit tests for `ORCA.Main` are added, they will live in this directory.

When contributing to this repository, please be mindful of the existing conventions and coding style. Please value keeping the code easily digestible and parsable at a glance.

## Scope and Efficiency

- Make only the changes explicitly requested.
- For straightforward edits, prefer direct file edits with minimal investigation.
- Do not build, restore, run tests, or execute terminal commands unless explicitly requested.
- Do not inspect Git history, status, or diffs unless explicitly requested.
- Do not create temporary projects, scripts, or test files unless explicitly requested.
- Do not modify unrelated files or update downstream callers unless requested.
- If a change introduces breaking changes elsewhere, briefly mention them rather than fixing them automatically.
- Avoid excessive planning, progress updates, and explanations for simple tasks.
- Favor simplicity and minimal diffs over comprehensive solutions.
