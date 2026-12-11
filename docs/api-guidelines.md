# API Guidelines

## 1. Routes

Action style: `GET /v1/{Controller}/{Action}?{id}=`. Controller name in PascalCase. Action name matches the method. Ids go as route segments or query parameters, never in the body for GET.

- `Stores`: `GET /v1/Stores/GetStores`, `GET /v1/Stores/GetMenu?storeId=1`, `GET /v1/Stores/GetRoute?storeId=1&addressId=1`
- `Customers`: `GET /v1/Customers/GetCustomerAddresses?userId=1`, `GET /v1/Customers/addresses/{id}`, `POST /v1/Customers/{userId}/addresses`, `PUT /v1/Customers/addresses/{id}`, `DELETE /v1/Customers/addresses/{id}`
- `Carts`: `GET /v1/Carts/GetCart?customerId=1`, `POST /v1/Carts/AddLine`, `PUT /v1/Carts/ChangeQuantity`, `DELETE /v1/Carts/RemoveLine`, `DELETE /v1/Carts/EmptyCart`

## 2. Verbs

- `GET`: read, no side effects.
- `POST`: create a new resource.
- `PUT`: update an existing resource.
- `DELETE`: soft-delete a resource (sets `IsDeleted = 1`, row stays).

## 3. Status codes

- `200`: GET success. Returns the requested resource.
- `201`: POST success. Created resource. Includes `Location` header pointing at the new resource.
- `204`: PUT/DELETE success. No body.
- `400`: Bad request. Invalid input or missing required field. `[ApiController]` automatic validation.
- `404`: No row has this id. `NotFoundException` gives it.
- `409`: Conflict. Another customer already has this phone or email. `ConflictException` gives it.
- `422`: Business rule violation. `BusinessRuleException` gives it.
- `500`: Server error. Unhandled exception.

## 4. Error bodies

Two shapes:

1. Middleware `ProblemDetails` (`application/problem+json`): `{ "status": 404, "title": "message", "traceId": "..." }`. Used by `AppException` children.
2. Automatic `[ApiController]` 400 (`application/json`): `{ "errors": { "PaymentMethod": [...] } }`. Uses C# property names.

## 5. Paging

Query parameters `page` and `pageSize`. First page is 1; no `page` means page 1. Page size is 10, 20, or 50; no `pageSize` means 20. Answer is one DTO: `PagedResultDto<T>` with `Items`, `TotalCount`, `Page`, `PageSize`.

## 6. JSON

camelCase: `storeId`, `orderCode`, `customerId`. Automatic 400 differs: its `errors` uses C# names like `PaymentMethod`. DTOs only — no entities leave the API. One DTO per file.

## 7. Answer to a POST

`POST` answers `201` with an empty body. One exception: placing an order answers `201` with the order's code in the body (`PlacedOrderDto`: `OrderId`, `OrderCode`, `Total`), because the app shows it at once. Includes `Location` header.
