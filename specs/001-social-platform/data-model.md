# Data Model: Patriots Social Platform

**Date**: 2025-11-25  
**Phase**: Phase 1 - Design & Contracts  
**Database**: Azure CosmosDB (NoSQL)

## Overview

Patriots Social uses Azure CosmosDB with a container-per-entity design pattern. Each container uses an optimized partition key strategy based on query access patterns.

## Entities

### 1. User

**Container**: `Users`  
**Partition Key**: `/id`

```typescript
interface User {
  id: string;                    // GUID, partition key
  email: string;                 // Unique, indexed
  username: string;              // Unique, indexed, 3-20 chars
  passwordHash: string;          // BCrypt hash, work factor 12
  profilePictureUrl: string | null;  // Azure Blob Storage URL
  bio: string;                   // Max 500 characters
  createdAt: string;             // ISO 8601 timestamp
  updatedAt: string;             // ISO 8601 timestamp
  isDeleted: boolean;            // Soft delete flag
  deletedAt: string | null;      // Deletion timestamp
  _etag: string;                 // CosmosDB optimistic concurrency
}
```

**Validation Rules**:
- `email`: Must match RFC 5322 format, unique across users
- `username`: 3-20 characters, alphanumeric + underscore, unique, case-insensitive
- `passwordHash`: Never exposed in API responses
- `bio`: Max 500 characters
- `profilePictureUrl`: Valid HTTPS URL or null

**Indexes**:
```json
{
  "indexingPolicy": {
    "includedPaths": [
      { "path": "/email/?" },
      { "path": "/username/?" },
      { "path": "/createdAt/?" }
    ]
  }
}
```

**State Transitions**:
1. **Registration**: `isDeleted: false` → User created
2. **Update Profile**: `updatedAt` timestamp updated
3. **Delete Account**: `isDeleted: true`, `deletedAt` set, username/email preserved for uniqueness

---

### 2. Post

**Container**: `Posts`  
**Partition Key**: `/id`

```typescript
interface Post {
  id: string;                    // GUID, partition key
  authorId: string;              // User ID (foreign key)
  authorUsername: string;        // Denormalized for display
  content: string;               // HTML from TipTap, max 5,000 chars
  createdAt: string;             // ISO 8601 timestamp
  updatedAt: string;             // ISO 8601 timestamp
  isEdited: boolean;             // True if edited after creation
  replyCount: number;            // Denormalized count
  reactionCounts: ReactionCounts; // Denormalized reaction totals
  _etag: string;                 // CosmosDB optimistic concurrency
}

interface ReactionCounts {
  like: number;
  love: number;
  celebrate: number;
  insightful: number;
}
```

**Validation Rules**:
- `content`: 1-5,000 characters after HTML sanitization
- `authorId`: Must reference existing, non-deleted User
- `replyCount`: Calculated field, updated via triggers or service layer
- `reactionCounts`: All values >= 0

**Indexes**:
```json
{
  "indexingPolicy": {
    "includedPaths": [
      { "path": "/authorId/?" },
      { "path": "/createdAt/?" }
    ]
  }
}
```

**State Transitions**:
1. **Create**: New post with `replyCount: 0`, empty reaction counts
2. **Edit**: `updatedAt` updated, `isEdited: true`
3. **Reply Added**: `replyCount` incremented
4. **Reaction Added**: Corresponding reaction count incremented
5. **Reaction Removed**: Corresponding reaction count decremented

---

### 3. Reply

**Container**: `Replies`  
**Partition Key**: `/postId`

```typescript
interface Reply {
  id: string;                    // GUID
  postId: string;                // Post ID, partition key
  authorId: string;              // User ID (foreign key)
  authorUsername: string;        // Denormalized for display
  content: string;               // HTML from TipTap, max 2,000 chars
  createdAt: string;             // ISO 8601 timestamp
  updatedAt: string;             // ISO 8601 timestamp
  isEdited: boolean;             // True if edited after creation
  reactionCounts: ReactionCounts; // Denormalized reaction totals
  _etag: string;                 // CosmosDB optimistic concurrency
}
```

**Validation Rules**:
- `content`: 1-2,000 characters after HTML sanitization
- `postId`: Must reference existing Post
- `authorId`: Must reference existing, non-deleted User
- `reactionCounts`: All values >= 0

**Indexes**:
```json
{
  "indexingPolicy": {
    "includedPaths": [
      { "path": "/postId/?" },
      { "path": "/createdAt/?" },
      { "path": "/authorId/?" }
    ]
  }
}
```

**State Transitions**:
1. **Create**: New reply, parent post's `replyCount` incremented
2. **Edit**: `updatedAt` updated, `isEdited: true`
3. **Reaction Added**: Corresponding reaction count incremented
4. **Reaction Removed**: Corresponding reaction count decremented

---

### 4. Reaction

**Container**: `Reactions`  
**Partition Key**: `/targetId`

```typescript
type ReactionType = 'like' | 'love' | 'celebrate' | 'insightful';
type TargetType = 'post' | 'reply';

interface Reaction {
  id: string;                    // GUID
  targetId: string;              // Post or Reply ID, partition key
  targetType: TargetType;        // 'post' or 'reply'
  userId: string;                // User who reacted
  reactionType: ReactionType;    // Type of reaction
  createdAt: string;             // ISO 8601 timestamp
  _etag: string;                 // CosmosDB optimistic concurrency
}
```

**Validation Rules**:
- `targetId`: Must reference existing Post or Reply
- `userId`: Must reference existing, non-deleted User
- `reactionType`: Must be one of four valid types
- **Uniqueness**: User can only have ONE reaction per target (enforced by composite key)

**Indexes**:
```json
{
  "indexingPolicy": {
    "includedPaths": [
      { "path": "/targetId/?" },
      { "path": "/userId/?" },
      { "path": "/reactionType/?" }
    ],
    "compositeIndexes": [
      [
        { "path": "/targetId", "order": "ascending" },
        { "path": "/userId", "order": "ascending" }
      ]
    ]
  }
}
```

**Business Rules**:
- User can change their reaction type (delete old, create new)
- Deleting user doesn't cascade delete reactions (preserved for counts)
- Reactions query pattern: "Get all reactions for target X"

**State Transitions**:
1. **Add Reaction**: Create new Reaction, update target's `reactionCounts`
2. **Change Reaction**: Delete old Reaction, create new one, update counts
3. **Remove Reaction**: Delete Reaction, decrement target's reaction count

---

### 5. Session (Optional - Future Enhancement)

**Container**: `Sessions` (Not in MVP)  
**Partition Key**: `/userId`

```typescript
interface Session {
  id: string;                    // GUID
  userId: string;                // User ID, partition key
  token: string;                 // JWT token or session ID
  expiresAt: string;             // ISO 8601 timestamp
  createdAt: string;             // ISO 8601 timestamp
  ipAddress: string;             // Client IP
  userAgent: string;             // Client user agent
  _etag: string;
  _ttl: number;                  // CosmosDB TTL in seconds
}
```

**Note**: Not required for MVP. JWT tokens are stateless. This container would be needed if implementing refresh tokens or session management.

---

## Relationships

```
User (1) ───< (N) Post
User (1) ───< (N) Reply
User (1) ───< (N) Reaction

Post (1) ───< (N) Reply
Post (1) ───< (N) Reaction
Reply (1) ───< (N) Reaction
```

### Denormalization Strategy

To optimize read performance and reduce cross-partition queries:

1. **Post.authorUsername**: Denormalized from User
   - Avoids join on every post display
   - Trade-off: Must update all posts if username changes

2. **Reply.authorUsername**: Denormalized from User
   - Same rationale as Post

3. **Post.replyCount**: Aggregate count
   - Avoids counting replies on every view
   - Updated when replies created/deleted

4. **Post.reactionCounts / Reply.reactionCounts**: Aggregate counts
   - Avoids counting reactions on every view
   - Updated when reactions added/removed/changed

### Consistency Trade-offs

- **Eventual Consistency**: Reaction counts may briefly be inconsistent during updates
- **Acceptable**: Specification clarified eventual consistency on page refresh is acceptable
- **Implementation**: Use optimistic concurrency (_etag) to prevent lost updates

---

## Soft Delete Strategy

**Users**: Soft delete with `isDeleted: true`
- Username/email preserved to prevent reuse
- Display as "[deleted user]" in UI
- Posts/Replies/Reactions preserved

**Posts/Replies**: Not deleted
- Remain visible as "[deleted user]" content
- Per specification: "content preserved"

---

## Indexing Summary

| Container | Partition Key | Secondary Indexes |
|-----------|---------------|-------------------|
| Users | `/id` | `/email`, `/username`, `/createdAt` |
| Posts | `/id` | `/authorId`, `/createdAt` |
| Replies | `/postId` | `/createdAt`, `/authorId` |
| Reactions | `/targetId` | `/userId`, `/reactionType`, composite: (targetId, userId) |

---

## Capacity Planning

**Target**: 100 concurrent users

**Estimated Document Sizes**:
- User: ~500 bytes
- Post: ~5 KB (max content)
- Reply: ~2 KB (max content)
- Reaction: ~200 bytes

**Estimated Throughput** (Request Units):
- Post creation: ~15 RU
- Reply creation: ~10 RU
- Reaction toggle: ~10 RU
- Feed query (10 posts): ~50 RU
- Reply query (20 replies): ~30 RU

**Provisioned Throughput**: Start with 400 RU/s (shared across containers), scale as needed

---

## Migration Strategy

**Initial Schema Deployment**:
1. Create containers via Bicep templates
2. Configure partition keys and indexes
3. Seed with test data

**Future Schema Changes**:
- CosmosDB is schema-less - add properties without migration
- Use versioning for breaking changes (`schemaVersion` property)
- Backward-compatible reads via null-coalescing

---

## Data Validation Summary

| Field | Validation |
|-------|------------|
| User.email | RFC 5322, unique, indexed |
| User.username | 3-20 chars, alphanumeric+underscore, unique |
| User.bio | Max 500 chars |
| Post.content | 1-5,000 chars (sanitized HTML) |
| Reply.content | 1-2,000 chars (sanitized HTML) |
| Reaction.type | Enum: like, love, celebrate, insightful |
| All timestamps | ISO 8601 format |

All validation enforced via FluentValidation on backend.
