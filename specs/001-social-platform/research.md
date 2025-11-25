# Research: Patriots Social Platform

**Date**: 2025-11-25  
**Phase**: Phase 0 - Technical Research  
**Purpose**: Document technology choices, best practices, and resolve technical uncertainties

## Research Tasks

### 1. WYSIWYG Editor for Vue 3

**Decision**: **Quill**

**Rationale**:
- Battle-tested and highly stable editor with proven track record
- Excellent documentation and large community support
- Supports all required formatting (bold, italic, underline, lists, links, text alignment)
- Clean API with straightforward Vue 3 integration via vue3-quill wrapper
- Built-in modules for toolbar customization
- Lightweight and performant
- MIT licensed

**Alternatives Considered**:
- **TipTap**: Vue 3 native but newer and less mature, more complex configuration
- **CKEditor**: Feature-rich but heavyweight, commercial licensing for some features
- **ProseMirror**: Lower-level, requires more setup

**Implementation Notes**:
- Use `quill` package with `vue3-quill` wrapper for Vue 3 integration
- Configure character limit with custom module for 5,000 (posts) and 2,000 (replies)
- Customize toolbar to match Patriots theme with Tailwind CSS
- Sanitize HTML on backend as defense-in-depth

### 2. CosmosDB Partition Key Strategy

**Decision**: Partition key strategies per container

**Rationale**:
- CosmosDB performance and cost optimization requires careful partition key selection
- Goal: Distribute load evenly, avoid hot partitions, optimize for query patterns

**Container Strategies**:

1. **Users Container**
   - Partition Key: `/id` (user ID)
   - Rationale: Users are accessed by ID, evenly distributed, low cardinality per partition
   - Query Pattern: Lookup by ID (registration, login, profile), lookup by email (login)
   - Note: Email lookups require cross-partition query but infrequent

2. **Posts Container**
   - Partition Key: `/id` (post ID)
   - Rationale: Posts accessed individually with replies, reasonable distribution
   - Query Pattern: Get post by ID with replies, list all posts (cross-partition)
   - Note: Main feed query is cross-partition but acceptable for 100 concurrent users
   - Alternative considered: `/userId` rejected - creates hot partitions for active users

3. **Replies Container**
   - Partition Key: `/postId`
   - Rationale: Replies always queried by post, natural grouping
   - Query Pattern: Get all replies for a post (single partition)
   - Benefit: Efficient threaded conversation loading

4. **Reactions Container**
   - Partition Key: `/targetId` (post or reply ID)
   - Rationale: Reactions always queried by target, natural grouping
   - Query Pattern: Get reactions for post/reply (single partition)
   - Benefit: Efficient reaction count aggregation

**Alternatives Considered**:
- Synthetic partition keys: Adds complexity without clear benefit at 100 users scale
- Hierarchical partition keys (CosmosDB preview): Too new, limited tooling

**Implementation Notes**:
- Use consistent ID generation (GUID/UUID)
- Create composite indexes for common queries
- Monitor RU consumption and adjust if needed
- Consider TTL for deleted user sessions

### 3. Image Storage Strategy

**Decision**: **Azure Blob Storage with CDN**

**Rationale**:
- Blob Storage optimized for large binary objects (images)
- Significantly cheaper than storing in CosmosDB
- Built-in support for image transformations (resize to 400x400)
- Easy CDN integration for global delivery
- SAS tokens for secure upload

**Implementation Approach**:
1. User uploads image to API endpoint
2. Backend validates size (<5MB) and format (JPG, PNG, GIF, WebP)
3. Backend generates unique blob name (userId-guid.ext)
4. Backend uses Azure.Storage.Blobs SDK to upload
5. Backend stores blob URL in User entity in CosmosDB
6. Use Azure Image Resizer or custom resize to 400x400
7. Return CDN URL to frontend

**Alternatives Considered**:
- Store in CosmosDB: Expensive, not optimized for blobs, 2MB document limit
- Direct client upload: Requires SAS token generation, more complex security

**Container Structure**:
```
profile-pictures/
  ├── {userId}-{guid}.jpg
  ├── {userId}-{guid}.png
  └── ...
```

### 4. Password Hashing Strategy

**Decision**: **BCrypt with work factor 12**

**Rationale**:
- Industry standard for password hashing
- Adaptive algorithm - work factor increases as hardware improves
- Built-in salt generation
- Available via BCrypt.Net-Next NuGet package
- Work factor 12 provides good security/performance balance

**Implementation**:
```csharp
// Registration
string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 12);

// Login
bool isValid = BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
```

**Alternatives Considered**:
- PBKDF2: Older, less resistant to GPU attacks
- Argon2: More secure but less mature .NET support
- bcrypt chosen for balance of security, performance, library maturity

### 5. JWT Token Configuration

**Decision**: JWT with 24-hour expiration, RS256 signing

**Rationale**:
- Stateless authentication suitable for API architecture
- 24-hour expiration balances security vs. user convenience
- RS256 (asymmetric) allows token verification without shared secret

**Token Claims**:
```json
{
  "sub": "userId",
  "email": "user@example.com",
  "username": "patriotsfan",
  "exp": "expiration-timestamp",
  "iat": "issued-at-timestamp"
}
```

**Implementation**:
- Use Microsoft.AspNetCore.Authentication.JwtBearer
- Store private key in Azure Key Vault
- Public key in appsettings for validation
- Refresh tokens not required for MVP (re-login acceptable)

**Alternatives Considered**:
- Session-based auth: Requires server-side state, doesn't scale well
- OAuth2/OpenID Connect: Over-engineered for simple social platform MVP

### 6. Frontend State Management

**Decision**: **Pinia for global state, Composition API for local state**

**Rationale**:
- Pinia is official Vue 3 state management (replaces Vuex)
- Lightweight, TypeScript-first design
- Composition API-style syntax
- DevTools support for debugging

**State Structure**:
```typescript
// stores/auth.ts
export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(null)
  const user = ref<User | null>(null)
  const isAuthenticated = computed(() => !!token.value)
  
  function login(newToken: string, newUser: User) { ... }
  function logout() { ... }
  
  return { token, user, isAuthenticated, login, logout }
})
```

**When to use Pinia vs. Composables**:
- **Pinia**: Auth state, current user (shared across app)
- **Composables**: Posts, replies, reactions (view-specific, can be local)

### 7. API Validation Strategy

**Decision**: **FluentValidation for DTOs**

**Rationale**:
- Explicit validation rules separate from models (SRP)
- Excellent error message customization
- Easy to test validators independently
- Chain multiple rules with clear syntax

**Example**:
```csharp
public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Post content is required")
            .MaximumLength(5000).WithMessage("Post cannot exceed 5,000 characters");
    }
}
```

**Integration**: Register validators in DI container, use validation filter

### 8. Error Handling Strategy

**Decision**: Custom exception filter with consistent error responses

**Rationale**:
- Consistent error format across all endpoints
- Clean separation of error handling from business logic
- Easy to log and monitor errors

**Error Response Format**:
```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Validation failed",
    "details": [
      { "field": "content", "message": "Post cannot exceed 5,000 characters" }
    ]
  }
}
```

**HTTP Status Codes**:
- 400: Validation errors, bad requests
- 401: Unauthenticated
- 403: Forbidden (authenticated but not authorized)
- 404: Resource not found
- 409: Conflict (e.g., duplicate username)
- 500: Internal server error

### 9. Tailwind CSS Configuration

**Decision**: Customize Tailwind with Patriots theme

**Rationale**:
- Patriots colors must be consistent across all components
- Tailwind purging ensures small CSS bundle
- Design system approach for consistent spacing, typography

**Configuration**:
```javascript
// tailwind.config.js
module.exports = {
  theme: {
    extend: {
      colors: {
        'patriots-navy': '#002244',
        'patriots-red': '#C60C30',
        'patriots-silver': '#B0B7BC',
      },
      fontFamily: {
        sans: ['Inter', 'system-ui', 'sans-serif'],
      },
    },
  },
  plugins: [
    require('@tailwindcss/forms'),
    require('@tailwindcss/typography'),
  ],
}
```

### 10. Testing Strategy

**Decision**: Unit tests (80%+), integration tests (critical paths), E2E optional

**Frontend Testing**:
- **Unit**: Vitest + Vue Test Utils for components and composables
- **Integration**: Test user flows (login → create post → view)
- Libraries: `@testing-library/vue` for user-centric tests

**Backend Testing**:
- **Unit**: xUnit + Shouldly for services, validators
- **Integration**: Testcontainers for Cosmos DB emulator
- **Contract**: OpenAPI validation

**Test Organization**:
```
tests/
├── unit/           # Fast, isolated tests
├── integration/    # Database, API tests
└── e2e/           # Full user journeys (optional)
```

**Coverage Goals**:
- Services: 90%+ (core business logic)
- Validators: 100% (exhaustive scenarios)
- Endpoints: 80%+ (happy + error paths)
- Components: 80%+ (rendering + interaction)

## Summary of Decisions

| Area | Technology | Rationale |
|------|-----------|-----------|
| WYSIWYG Editor | TipTap 2.x | Vue 3 native, TypeScript, Tailwind compatible |
| Image Storage | Azure Blob Storage | Cost-effective, CDN support, resize capabilities |
| Password Hashing | BCrypt (work factor 12) | Industry standard, adaptive, good .NET support |
| Auth | JWT (RS256, 24h expiration) | Stateless, scalable, Azure Key Vault integration |
| State Management | Pinia + Composition API | Official Vue 3 store, TypeScript-first |
| Validation | FluentValidation | Explicit rules, testable, clean separation |
| CSS Framework | Tailwind (custom Patriots theme) | Utility-first, small bundle, design system |
| Testing | xUnit + Shouldly, Vitest + VTU | Constitutional requirements, good DX |

## Next Steps

All research tasks completed. No outstanding NEEDS CLARIFICATION items.

**Ready for Phase 1**: Data model design and API contracts
