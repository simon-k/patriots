export type ReactionType = 'like' | 'love' | 'celebrate' | 'insightful'
export type TargetType = 'post' | 'reply'

export interface ReactionCounts {
  like: number
  love: number
  celebrate: number
  insightful: number
  total: number
}

export interface Reaction {
  id: string
  targetId: string
  targetType: TargetType
  userId: string
  reactionType: ReactionType
  createdAt: string
}

export interface AddReactionRequest {
  reactionType: ReactionType
}
