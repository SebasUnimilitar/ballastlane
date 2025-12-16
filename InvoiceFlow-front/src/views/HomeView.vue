<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { authService } from '@/services/authService'
import InvoiceForm from '../components/InvoiceForm.vue'
import ApprovalWorkflow from '../components/ApprovalWorkflow.vue'

const router = useRouter()
const user = ref(authService.getUser())
const selectedApprovers = ref<string[]>([])
const invoiceFormRef = ref<InstanceType<typeof InvoiceForm>>()

const handleApproversLoaded = (approvers: string[]) => {
  selectedApprovers.value = approvers
}

const handleClean = () => {
  selectedApprovers.value = []
  invoiceFormRef.value?.resetForm()
}

const goToInvoices = () => {
  router.push('/invoices')
}

onMounted(() => {
  if (!authService.isAuthenticated()) {
    router.push('/login')
  }
})
</script>

<template>
  <div class="home">
    <div class="hero-section">
      <div class="hero-content">
        <h1>Welcome to Invoice Flow</h1>
        <button @click="goToInvoices" class="btn-primary-large">
          Go to Invoices
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 7l5 5m0 0l-5 5m5-5H6" />
          </svg>
        </button>
      </div>
    </div>

    <div class="container">
      <div class="section-header">
        <h2>Approval Calculator</h2>
        <p>Check which approvers will be required for a specific invoice amount</p>
      </div>
      <div class="content">
        <InvoiceForm ref="invoiceFormRef" @approversLoaded="handleApproversLoaded" />
        <ApprovalWorkflow :approvers="selectedApprovers" />
      </div>
      <div v-if="selectedApprovers.length > 0" class="action-footer">
        <button @click="handleClean" class="btn-clean">Clear Results</button>
        <button @click="goToInvoices" class="btn-action">Create Invoice</button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.home {
  min-height: 100vh;
  background: #f5f7fa;
}

.hero-section {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 4rem 2rem;
  color: white;
  position: relative;
  overflow: hidden;
}

.hero-section::before {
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

.hero-content {
  max-width: 1200px;
  margin: 0 auto;
  position: relative;
  z-index: 1;
  text-align: center;
}

.hero-content h1 {
  font-size: 3rem;
  margin: 0 0 1rem 0;
  font-weight: 700;
}

.hero-subtitle {
  font-size: 1.25rem;
  margin: 0 0 3rem 0;
  opacity: 0.95;
}

.hero-stats {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 2rem;
  margin-bottom: 3rem;
}

.btn-primary-large {
  display: inline-flex;
  align-items: center;
  gap: 0.75rem;
  padding: 1rem 2.5rem;
  background: white;
  color: #667eea;
  border: none;
  border-radius: 50px;
  font-size: 1.1rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.3s;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
}

.btn-primary-large:hover {
  transform: translateY(-3px);
  box-shadow: 0 15px 40px rgba(0, 0, 0, 0.3);
}

.btn-primary-large svg {
  width: 24px;
  height: 24px;
}

.container {
  max-width: 1000px;
  margin: 0 auto;
  padding: 3rem 2rem;
}

.section-header {
  text-align: center;
  margin-bottom: 3rem;
}

.section-header h2 {
  font-size: 2rem;
  color: #333;
  margin: 0 0 0.5rem 0;
}

.section-header p {
  color: #666;
  font-size: 1.1rem;
  margin: 0;
}

.content {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
  gap: 2rem;
  justify-items: center;
  margin-bottom: 2rem;
}

.action-footer {
  display: flex;
  justify-content: center;
  gap: 1rem;
  margin-top: 2rem;
}

.btn-clean {
  padding: 0.75rem 1.5rem;
  background: #e74c3c;
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-weight: 600;
  transition: all 0.2s;
}

.btn-clean:hover {
  background: #c0392b;
  transform: translateY(-2px);
}

.btn-action {
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-weight: 600;
  transition: all 0.2s;
}

.btn-action:hover {
  transform: translateY(-2px);
  box-shadow: 0 5px 20px rgba(102, 126, 234, 0.4);
}

@media (max-width: 1024px) {
  .hero-content h1 {
    font-size: 2rem;
  }

  .hero-section {
    padding: 2rem 1rem;
  }
}

@media (max-width: 768px) {
  .content {
    grid-template-columns: 1fr;
  }

  .hero-section {
    padding: 2rem 1rem;
  }

  .action-footer {
    flex-direction: column;
  }
}
</style>
