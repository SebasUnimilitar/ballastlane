<template>
  <div class="login-container">
    <div class="login-content">
      <!-- Left Side: Branding -->
      <div class="login-branding">
        <div class="branding-content">
          <div class="logo-section">
            <svg class="logo-icon" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
              <path
                d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"
                stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
            </svg>
            <h1>Invoice Flow</h1>
          </div>
          <p class="tagline">Streamline your approval workflow</p>
          <div class="features">
            <div class="feature">
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                  d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>Automated approval routing</span>
            </div>
            <div class="feature">
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                  d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>Real-time tracking</span>
            </div>
            <div class="feature">
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                  d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
              <span>Complete audit history</span>
            </div>
          </div>
        </div>
      </div>

      <!-- Right Side: Login Form -->
      <div class="login-form-container">
        <div class="login-card">
          <h2>Welcome Back</h2>
          <p class="subtitle">Sign in to your account</p>

          <form @submit.prevent="handleSubmit">
            <div class="form-group">
              <label for="email">Email</label>
              <input id="email" v-model="formData.email" type="email" placeholder="admin@example.com" required />
            </div>

            <div class="form-group">
              <label for="password">Password</label>
              <input id="password" v-model="formData.password" type="password" placeholder="Enter your password"
                required />
            </div>

            <div v-if="error" class="error-message">{{ error }}</div>

            <button type="submit" class="btn-login" :disabled="loading">
              <span v-if="!loading">Sign In</span>
              <span v-else class="loading-spinner">
                <svg viewBox="0 0 24 24" fill="none">
                  <circle cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" opacity="0.25" />
                  <path fill="currentColor"
                    d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z" />
                </svg>
                Signing in...
              </span>
            </button>
          </form>

          <div class="demo-credentials">
            <p class="demo-title">Demo Credentials</p>
            <div class="credentials-grid">
              <div class="credential-item">
                <span class="role-badge admin">Admin</span>
                <span class="email">admin@example.com</span>
                <span class="password">AdminPass123</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { authService, type LoginRequest } from '@/services/authService'

const router = useRouter()

const formData = reactive<LoginRequest>({
  email: '',
  password: '',
})

const loading = ref(false)
const error = ref<string | null>(null)

const handleSubmit = async () => {
  error.value = null
  loading.value = true

  try {
    const response = await authService.login(formData)
    authService.setToken(response.token, response.expiresAt)
    authService.setUser({
      email: response.email,
      role: response.role,
    })
    router.push('/')
  } catch (err) {
    const errorMessage = err instanceof Error ? err.message : 'Login failed. Please try again.'
    error.value = errorMessage
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-container {
  display: flex;
  min-height: 100vh;
  background: #f5f7fa;
}

.login-content {
  display: flex;
  width: 100%;
  flex: 1;
}

/* Left Side - Branding */
.login-branding {
  flex: 1;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  position: relative;
  overflow: hidden;
}

.login-branding::before {
  content: '';
  position: absolute;
  width: 200%;
  height: 200%;
  background: radial-gradient(circle, rgba(255, 255, 255, 0.1) 1px, transparent 1px);
  background-size: 50px 50px;
  animation: move 20s linear infinite;
}

@keyframes move {
  0% {
    transform: translate(0, 0);
  }

  100% {
    transform: translate(50px, 50px);
  }
}

.branding-content {
  position: relative;
  z-index: 1;
  color: white;
  max-width: 500px;
}

.logo-section {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.logo-icon {
  width: 60px;
  height: 60px;
  color: white;
}

.branding-content h1 {
  font-size: 3rem;
  font-weight: 700;
  margin: 0;
  color: white;
  text-align: left;
}

.tagline {
  font-size: 1.25rem;
  opacity: 0.95;
  margin: 0 0 3rem 0;
  font-weight: 300;
}

.features {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.feature {
  display: flex;
  align-items: center;
  gap: 1rem;
  font-size: 1.1rem;
  opacity: 0.95;
}

.feature svg {
  width: 28px;
  height: 28px;
  flex-shrink: 0;
}

/* Right Side - Login Form */
.login-form-container {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  background: white;
}

.login-card {
  width: 100%;
  max-width: 450px;
}

.login-card h2 {
  font-size: 2rem;
  color: #333;
  margin: 0 0 0.5rem 0;
  font-weight: 700;
}

.subtitle {
  color: #666;
  margin: 0 0 2rem 0;
  font-size: 1rem;
}

.form-group {
  margin-bottom: 1.5rem;
}

label {
  display: block;
  margin-bottom: 0.5rem;
  color: #333;
  font-weight: 600;
  font-size: 0.95rem;
}

input {
  width: 100%;
  padding: 0.875rem 1rem;
  border: 2px solid #e0e6ed;
  border-radius: 8px;
  font-size: 1rem;
  transition: all 0.3s;
  box-sizing: border-box;
  background: #f8f9fa;
}

input:focus {
  outline: none;
  border-color: #667eea;
  background: white;
  box-shadow: 0 0 0 4px rgba(102, 126, 234, 0.1);
}

.error-message {
  color: #e74c3c;
  margin-bottom: 1rem;
  padding: 0.875rem 1rem;
  background: #fee;
  border-left: 4px solid #e74c3c;
  border-radius: 4px;
  font-size: 0.9rem;
}

.btn-login {
  width: 100%;
  padding: 0.875rem 1rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 1rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.3s;
  margin-bottom: 2rem;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
}

.btn-login:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 8px 25px rgba(102, 126, 234, 0.35);
}

.btn-login:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

.loading-spinner {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.loading-spinner svg {
  width: 20px;
  height: 20px;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from {
    transform: rotate(0deg);
  }

  to {
    transform: rotate(360deg);
  }
}

.demo-credentials {
  background: #f8f9fa;
  padding: 1.5rem;
  border-radius: 12px;
  border: 1px solid #e0e6ed;
}

.demo-title {
  font-weight: 700;
  color: #333;
  margin: 0 0 1rem 0;
  font-size: 0.95rem;
}

.credentials-grid {
  display: grid;
  gap: 0.75rem;
}

.credential-item {
  display: grid;
  grid-template-columns: auto 1fr auto;
  gap: 0.75rem;
  align-items: center;
  padding: 0.75rem;
  background: white;
  border-radius: 8px;
  border: 1px solid #e0e6ed;
  transition: all 0.2s;
  font-size: 0.85rem;
}

.credential-item:hover {
  border-color: #667eea;
  box-shadow: 0 2px 8px rgba(102, 126, 234, 0.1);
}

.role-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.role-badge.admin {
  background: #fee;
  color: #c41e3a;
}

.role-badge.manager {
  background: #e3f2fd;
  color: #1565c0;
}

.role-badge.director {
  background: #f3e5f5;
  color: #6a1b9a;
}

.role-badge.user {
  background: #e8f5e9;
  color: #2e7d32;
}

.email {
  color: #555;
  font-weight: 500;
}

.password {
  color: #999;
  font-family: 'Courier New', monospace;
  font-size: 0.8rem;
}

@media (max-width: 1024px) {
  .login-content {
    flex-direction: column;
  }

  .login-branding {
    min-height: 300px;
    padding: 2rem;
  }

  .branding-content h1 {
    font-size: 2rem;
  }

  .tagline {
    font-size: 1rem;
    margin-bottom: 2rem;
  }

  .features {
    flex-direction: row;
    flex-wrap: wrap;
  }

  .feature {
    font-size: 0.95rem;
  }

  .login-form-container {
    padding: 2rem 1rem;
  }
}

@media (max-width: 640px) {
  .credential-item {
    grid-template-columns: 1fr;
    gap: 0.5rem;
  }

  .login-branding {
    display: none;
  }
}
</style>
