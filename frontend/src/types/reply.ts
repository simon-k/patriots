import type { ReactionCounts, ReactionType } from './reaction'

export interface Reply {
  id: string
  postId: string
  authorId: string
  authorUsername: string
  authorProfilePictureUrl?: string
  content: string
  createdAt: string
  updatedAt: string
  isEdited: boolean
  reactionCounts: ReactionCounts
  userReaction?: ReactionType | null
}

export interface CreateReplyRequest {
  content: string
}

export interface EditReplyRequest {
  content: string
}
