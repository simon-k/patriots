export interface User {
  id: string
  email: string
  username: string
  profilePictureUrl: string | null
  bio: string | null
  createdAt: string
}

export interface UserProfile extends User {
  // UserProfile is the same as User for now
}

export interface AuthResponse {
  user: UserProfile
  token: string
}
