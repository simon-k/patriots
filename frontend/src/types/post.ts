import type { ReactionType, ReactionCounts } from './reaction'

export interface Post {
  id: string
  authorId: string
  authorUsername: string
  authorProfilePictureUrl?: string | null
  title: string
  content: string
  createdAt: string
  updatedAt: string
  isEdited: boolean
  replyCount: number
  reactionCounts: ReactionCounts
  userReaction?: ReactionType | null
}

export interface PostListResponse {
  posts: Post[]
  continuationToken: string | null
  count: number
}
