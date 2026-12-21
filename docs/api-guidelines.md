# API Guidelines

## 1. Routes

Action style: `GET /v1/{Controller}/{Action}?{id}=`. Controller name in PascalCase, fixed explicitly on each controller (`[Route("v1/Stores")]`, never `[controller]` or `[action]`). Action name matches the method. Ids go as query parameters, never in the body for GET.

```text
GET    /v1/Stores/GetStores
GET    /v1/Stores/SearchStores
GET    /v1/Stores/GetStoreDetails?storeId=
GET    /v1/Stores/GetDashboard?storeId=
GET    /v1/Stores/GetMenu?storeId=
GET    /v1/Stores/GetRoute?storeId=&addressId=
POST   /v1/Customers/AddCustomer
GET    /v1/Customers/GetCustomer?customerId=
PUT    /v1/Customers/ChangeCustomer?customerId=
GET    /v1/Customers/GetAddresses?customerId=
GET    /v1/Customers/GetAddress?addressId=
POST   /v1/Customers/AddAddress?customerId=
PUT    /v1/Customers/ChangeAddress?addressId=
DELETE /v1/Customers/DeleteAddress?addressId=
GET    /v1/Carts/GetCart?customerId=
POST   /v1/Carts/AddLine?customerId=
PUT    /v1/Carts/ChangeQuantity?cartLineId=
DELETE /v1/Carts/RemoveLine?cartLineId=
DELETE /v1/Carts/EmptyCart?customerId=
POST   /v1/Orders/PlaceOrder?customerId=
GET    /v1/Orders/GetOrderDetails?orderId=
GET    /v1/Orders/GetOrders?customerId=
PUT    /v1/Orders/ChangeStatus?orderId=
GET    /v1/Products/SearchProducts
```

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
