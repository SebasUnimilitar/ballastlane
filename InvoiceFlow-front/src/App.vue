<script setup lang="ts">
import { computed } from 'vue'
import { RouterView, useRouter } from 'vue-router'
import { authService, type User } from './services/authService'

const router = useRouter()

const isAuthenticated = computed(() => authService.isAuthenticated())
const user = computed(() => authService.getUser())

const handleLogout = () => {
  authService.clearToken()
  router.push('/login')
}
</script>

<template>
  <div id="app">
    <nav v-if="isAuthenticated" class="navbar">
      <div class="navbar-container">
        <div class="navbar-brand">
          <span class="app-title">Invoice Flow</span>
        </div>
        <ul class="navbar-menu">
          <li>
            <RouterLink to="/">Dashboard</RouterLink>
          </li>
          <li>
            <RouterLink to="/invoices">Invoices</RouterLink>
          </li>
        </ul>
        <div class="navbar-user">
          <span class="user-info">
            <span class="user-email">{{ user?.email }}</span>
            <span class="user-role">{{ user?.role }}</span>
          </span>
          <button @click="handleLogout" class="btn-logout">Logout</button>
        </div>
      </div>
    </nav>

    <main>
      <RouterView />
    </main>
  </div>
</template>

<style scoped>
#app {
  min-height: 100vh;
}

.navbar {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 0;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  position: sticky;
  top: 0;
  z-index: 100;
}

.navbar-container {
  max-width: 1200px;
  margin: 0 auto;
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 2rem;
}

.navbar-brand {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.app-title {
  color: white;
  font-size: 1.5rem;
  font-weight: 700;
  letter-spacing: 0.5px;
}

.navbar-menu {
  display: flex;
  list-style: none;
  margin: 0;
  padding: 0;
  gap: 0;
}

.navbar-menu li {
  margin: 0;
}

.navbar-menu a {
  color: rgba(255, 255, 255, 0.9);
  text-decoration: none;
  padding: 0.75rem 1.5rem;
  display: block;
  transition: all 0.2s;
  font-weight: 500;
}

.navbar-menu a:hover {
  color: white;
  background: rgba(255, 255, 255, 0.1);
}

.navbar-menu .router-link-active {
  color: white;
  background: rgba(255, 255, 255, 0.2);
  border-bottom: 3px solid white;
}

.navbar-user {
  display: flex;
  align-items: center;
  gap: 1.5rem;
}

.user-info {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  color: white;
  font-size: 0.9rem;
}

.user-email {
  font-weight: 600;
}

.user-role {
  font-size: 0.8rem;
  opacity: 0.9;
}

.btn-logout {
  padding: 0.5rem 1rem;
  background: rgba(255, 255, 255, 0.2);
  color: white;
  border: 1px solid rgba(255, 255, 255, 0.3);
  border-radius: 4px;
  cursor: pointer;
  font-weight: 600;
  transition: all 0.2s;
}

.btn-logout:hover {
  background: rgba(255, 255, 255, 0.3);
  border-color: rgba(255, 255, 255, 0.5);
}

main {
  background: #f5f5f5;
  min-height: calc(100vh - 70px);
}

@media (max-width: 768px) {
  .navbar-container {
    padding: 1rem;
    flex-wrap: wrap;
    gap: 1rem;
  }

  .navbar-menu {
    order: 3;
    width: 100%;
    gap: 0;
  }

  .navbar-user {
    flex-direction: column;
    gap: 0.75rem;
  }

  .user-info {
    align-items: flex-end;
  }
}
</style>
