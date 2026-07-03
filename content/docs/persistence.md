# Persistence

`IAppStorage` reads and writes JSON under the configured app data directory.

Writes are atomic:

1. Serialize to a temporary file in the target directory.
2. Replace or move the temporary file to the final path.
3. Clean up the temporary file when an error occurs.

Use SQLite only when relational querying or durable structured storage is required.
