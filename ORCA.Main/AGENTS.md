# ORCA.Main

This is where all Discord logic resides. It's primary responsibilities include, but may not be limited to:
- Communication with Discord.
- Command logic.
- Token management.
- Error handling.

The `Bosses` directory contains managers for various functionalities, such as interacting with the local database, sending and receiving networking requests, and managing user sessions.

The `Exceptions` directory defines exceptions that can be thrown by different parts of the application. They are used by the `ModuleExceptionHandler` to determine what error message to return to Discord depending on the failure.

The `Extensions` directory defines commonly used helpers to extend functionality of existing objects and libraries.

The `Models` directory includes model classes, primarily used for but not limited to JSON serializing/parsing.

The `Util` directory defines static classes containing helper functions that don't work elegantly as extensions.
