<template>
  <div class="invoice-form">
    <div class="form-group">
      <label for="amount">Invoice Amount ($)</label>
      <input id="amount" v-model.number="formData.amount" type="number" placeholder="Enter invoice amount" min="0"
        step="0.01" />
      <span v-if="amountError" class="validation-error">{{ amountError }}</span>
    </div>

    <div class="form-group checkbox">
      <input id="preferred" v-model="formData.isPreferredVendor" type="checkbox" />
      <label for="preferred">Preferred Vendor</label>
    </div>

    <button @click="submitForm" :disabled="loading || formData.amount === 0" class="btn-submit">
      {{ loading ? 'Loading...' : 'Get Approvers' }}
    </button>

    <div v-if="error" class="error-message">
      {{ error }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { invoiceService, type DetermineApproversRequest } from '@/services/invoiceService'

const emit = defineEmits<{
  approversLoaded: [approvers: string[]]
}>()

const formData = reactive<DetermineApproversRequest>({
  amount: 0,
  isPreferredVendor: false
})

const loading = ref(false)
const error = ref<string | null>(null)
const amountError = ref<string | null>(null)

const submitForm = async () => {
  amountError.value = null

  if (!formData.amount || formData.amount === 0) {
    amountError.value = 'Amount is required'
    return
  }

  if (formData.amount < 0) {
    amountError.value = 'Amount must be greater than zero'
    return
  }

  loading.value = true
  error.value = null

  try {
    const response = await invoiceService.determineApprovers(formData)
    emit('approversLoaded', response.approvers)
  } catch (err) {
    if (err instanceof Error) {
      error.value = err.message
    } else {
      error.value = 'Failed to fetch approvers'
    }
  } finally {
    loading.value = false
  }
}

const resetForm = () => {
  formData.amount = 0
  formData.isPreferredVendor = false
  amountError.value = null
  error.value = null
}

defineExpose({
  resetForm
})
</script>

<style scoped>
.invoice-form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  padding: 1.5rem;
  background: #f9f9f9;
  border-radius: 8px;
  max-width: 400px;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.form-group.checkbox {
  flex-direction: row;
  align-items: center;
}

.form-group.checkbox input {
  width: auto;
}

label {
  font-weight: 500;
  color: #333;
  font-size: 0.95rem;
}

input[type='number'],
input[type='text'] {
  padding: 0.75rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 1rem;
  transition: border-color 0.2s;
}

input[type='number']:focus,
input[type='text']:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 3px rgba(74, 144, 226, 0.1);
}

input[type='checkbox'] {
  width: 18px;
  height: 18px;
  cursor: pointer;
}

.btn-submit {
  padding: 0.75rem 1.5rem;
  background-color: #4a90e2;
  color: white;
  border: none;
  border-radius: 4px;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.2s;
  font-size: 1rem;
}

.btn-submit:hover:not(:disabled) {
  background-color: #357abd;
}

.btn-submit:disabled {
  background-color: #ccc;
  cursor: not-allowed;
}

.error-message {
  padding: 0.75rem;
  background-color: #fee;
  color: #c33;
  border-left: 4px solid #c33;
  border-radius: 4px;
  font-size: 0.9rem;
}

.validation-error {
  color: #c33;
  font-size: 0.85rem;
  margin-top: 0.25rem;
}
</style>
