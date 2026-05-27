# DTO Translation Guide

## Anti-Corruption Layer (ACL)
- Use **AutoMapper** or manual mapping in the Infrastructure layer to translate legacy database models (DB2) to modern Domain entities.
- Ensure that date formats, precision, and nullability are handled consistently.
