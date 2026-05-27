# API Design: Province Master

## Endpoints (Minimal APIs)
All endpoints reside in `MasterData.API` under the `/api/v1/master-data/provinces` route.

- `GET /` - List provinces (supports `?page=1&pageSize=10&search=xyz`).
- `GET /{id}` - Get province by ID.
- `POST /` - Create a new province.
- `PUT /{id}` - Update an existing province.
- `DELETE /{id}` - Soft delete a province (mark inactive).

## Models
**Response**:
```json
{
  "id": 1,
  "code": "BKK",
  "nameTh": "กรุงเทพมหานคร",
  "nameEn": "Bangkok",
  "isActive": true
}
```

## Architecture
- **Handlers**: MediatR CQRS (e.g., `GetProvincesQuery`, `CreateProvinceCommand`).
- **Data Access**: Dapper repository (`IProvinceRepository`) injected into handlers.
