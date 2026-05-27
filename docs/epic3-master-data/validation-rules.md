# Validation Rules: Province Master

## Domain Rules
- **Code**: Required, Max 3 characters, Must be unique.
- **NameTh**: Required, Max 100 characters.
- **NameEn**: Optional, Max 100 characters.

## Implementation
- **Backend**: FluentValidation rules executed in the MediatR pipeline pipeline behavior before hitting the handler.
- **Frontend**: Zod schema mirroring the FluentValidation rules, hooked into React Hook Form for immediate feedback.
