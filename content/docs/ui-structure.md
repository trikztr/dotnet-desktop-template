# UI Structure

Views bind to ViewModels and avoid business logic.

ViewModels expose:

- observable properties for state
- relay commands for actions
- injected services for work outside presentation logic

Keep navigation lightweight until the app needs a dedicated navigation service.
