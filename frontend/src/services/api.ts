import axios, { type AxiosInstance } from 'axios'

const apiClient: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'https://localhost:5001',
  headers: {
    'Content-Type': 'application/json',
  },
})

// Request interceptor to add auth token
apiClient.interceptors.request.use(
  config => {
    const token = localStorage.getItem('auth_token')
    console.log('[API] Request to:', config.url, 'Token exists:', !!token)
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
      console.log('[API] Authorization header set')
    } else {
      console.log('[API] No token found in localStorage')
    }
    return config
  },
  error => Promise.reject(error)
)

// Response interceptor to handle errors
apiClient.interceptors.response.use(
  response => response,
  error => {
    console.log('[API] Error response:', error.response?.status, error.response?.data)
    if (error.response?.status === 401) {
      console.log('[API] 401 Unauthorized - redirecting to login')
      // Clear auth and redirect to login
      localStorage.removeItem('auth_token')
      localStorage.removeItem('auth_user')
      window.location.href = '/login'
    }
    return Promise.reject(error)
  }
)

export default apiClient
