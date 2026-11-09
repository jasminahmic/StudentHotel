# API services

`api-services/` holds **thin services that call the backend controllers**. They are the lowest
frontend layer that talks to the API.

An API service is:

- **1:1 with a backend controller** – one folder and one service per controller
- **only HTTP calls** – no business logic, no UI logic (no forms, validation or messages)
- **stateless** – it does not keep or cache data
- **without transformations** – it returns the data exactly as the backend sends it

```
Backend controller (C#)
        ↓
API service (1:1)
        ↓
Component (uses the API service directly)
```

## Folder and file names

Each folder is one backend controller, in kebab-case:

```
api-services/
├── rooms/
│   ├── rooms-api.models.ts    // DTOs: requests, responses, commands
│   └── rooms-api.service.ts   // HTTP calls
├── contracts/
├── payments/
└── ...
```

Model names follow the backend:

| Suffix | Meaning | Example |
| --- | --- | --- |
| `Request` | Query parameters (extends `BasePagedQuery` for lists) | `ListRoomsRequest` |
| `Response` | Paged list result (`PageResult<T>`) | `ListRoomsResponse` |
| `...Dto` | One object returned by the backend | `RoomDetailsDto` |
| `Command` | Body of a create/update request | `UpsertRoomCommand` |

Nullable properties are written as `property?: type | null`.

## Example (rooms-api.service.ts)

```typescript
@Injectable({ providedIn: 'root' })
export class RoomsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Rooms`;
  private http = inject(HttpClient);

  /** GET /Rooms – paged list with filters */
  list(request?: ListRoomsRequest): Observable<ListRoomsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListRoomsResponse>(this.baseUrl, { params });
  }

  /** GET /Rooms/{id} */
  getById(id: number): Observable<GetRoomByIdQueryDto> {
    return this.http.get<GetRoomByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /Rooms – returns the new ID */
  create(payload: UpsertRoomCommand): Observable<number> {
    return this.http.post<number>(this.baseUrl, payload);
  }
}
```

Rules:

- `providedIn: 'root'` and `inject()` instead of constructor injection
- methods return `Observable<T>`; the component subscribes
- no `try/catch`: errors are handled in the component (and logged by the error interceptor)

## CRUD conventions

| Operation | HTTP | Endpoint | Method |
| --- | --- | --- | --- |
| List | GET | `/Rooms` | `list(request?)` |
| One by ID | GET | `/Rooms/{id}` | `getById(id)` |
| Create | POST | `/Rooms` | `create(payload)` |
| Update | PUT | `/Rooms/{id}` | `update(id, payload)` |
| Delete | DELETE | `/Rooms/{id}` | `delete(id)` |

## Query parameters

`buildHttpParams` (core/models/build-http-params.ts) turns a request object into `HttpParams`:
nested objects become `paging.page=1`, arrays become repeated keys, `null`, `undefined` and
empty strings are skipped, dates become ISO strings.

## Where does what go?

| Responsibility | Where |
| --- | --- |
| HTTP call to the backend | API service |
| DTO types | API models file |
| Business / UI logic, form validation, messages | Component |
| Loading state and paging | Component (`BaseListPagedComponent`) |
| Logging failed requests | `errorLoggingInterceptor` |
| Offline cache of GET requests (reception) | `offlineCacheInterceptor` |
