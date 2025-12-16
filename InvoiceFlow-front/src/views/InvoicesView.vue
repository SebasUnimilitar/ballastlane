<template>
  <div class="invoices-container">
    <div class="invoices-header">
      <h1>Invoices</h1>
      <button @click="showCreateForm = !showCreateForm" class="btn-primary">
        {{ showCreateForm ? 'Cancel' : 'Create Invoice' }}
      </button>
    </div>

    <!-- Create Form -->
    <div v-if="showCreateForm" class="create-form-section">
      <h2>Create New Invoice</h2>
      <form @submit.prevent="handleCreateInvoice">
        <div class="form-row">
          <div class="form-group">
            <label for="invoiceNumber">Invoice Number</label>
            <input id="invoiceNumber" v-model="newInvoice.invoiceNumber" type="text" placeholder="INV-2025-001"
              required />
          </div>
          <div class="form-group">
            <label for="amount">Amount</label>
            <input id="amount" v-model.number="newInvoice.amount" type="number" placeholder="5000.00" min="0.01"
              step="0.01" required />
          </div>
        </div>

        <div class="form-row">
          <div class="form-group">
            <label for="vendorName">Vendor Name</label>
            <input id="vendorName" v-model="newInvoice.vendorName" type="text" placeholder="Tech Supplies Inc"
              required />
          </div>
          <div class="form-group">
            <label for="preferred">
              <input id="preferred" v-model="newInvoice.isPreferredVendor" type="checkbox" />
              Preferred Vendor
            </label>
          </div>
        </div>

        <div class="form-group">
          <label for="description">Description</label>
          <textarea id="description" v-model="newInvoice.description" placeholder="Enter invoice description"
            required></textarea>
        </div>

        <div v-if="createError" class="error-message">{{ createError }}</div>

        <button type="submit" class="btn-primary" :disabled="loadingCreate">
          {{ loadingCreate ? 'Creating...' : 'Create Invoice' }}
        </button>
      </form>
    </div>

    <!-- Invoices List -->
    <div class="invoices-list">
      <div v-if="loadingList" class="loading">Loading invoices...</div>
      <div v-else-if="invoices.length === 0" class="empty-state">
        <p>No invoices found. Create one to get started!</p>
      </div>
      <div v-else class="invoices-grid">
        <div v-for="invoice in invoices" :key="invoice.id" class="invoice-card">
          <div class="card-header">
            <h3>{{ invoice.invoiceNumber }}</h3>
            <span class="status-badge" :class="invoice.status.toLowerCase()">
              {{ invoice.status }}
            </span>
          </div>

          <div class="card-body">
            <div class="info-row">
              <span class="label">Vendor:</span>
              <span class="value">{{ invoice.vendorName }}</span>
            </div>
            <div class="info-row">
              <span class="label">Amount:</span>
              <span class="value">${{ invoice.amount.toFixed(2) }}</span>
            </div>
            <div class="info-row">
              <span class="label">Preferred Vendor:</span>
              <span class="value">{{ invoice.isPreferredVendor ? 'Yes' : 'No' }}</span>
            </div>
            <div class="info-row">
              <span class="label">Description:</span>
              <span class="value">{{ invoice.description }}</span>
            </div>
            <div class="info-row">
              <span class="label">Created:</span>
              <span class="value">{{ formatDate(invoice.createdAt) }}</span>
            </div>
          </div>

          <div class="card-actions">
            <button v-if="invoice.status === 'Pending'" @click="editInvoice(invoice)" class="btn-small btn-edit">
              Edit
            </button>
            <button v-if="invoice.status === 'Pending'" @click="deleteInvoice(invoice.id)" class="btn-small btn-delete"
              :disabled="loadingDelete === invoice.id">
              {{ loadingDelete === invoice.id ? 'Deleting...' : 'Delete' }}
            </button>
            <button @click="viewDetails(invoice)" class="btn-small btn-view">
              View Details
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Details Modal -->
    <div v-if="selectedInvoice" class="modal-overlay" @click="selectedInvoice = null">
      <div class="modal-content" @click.stop>
        <button class="modal-close" @click="selectedInvoice = null">&times;</button>
        <h2>Invoice Details</h2>

        <div class="details-section">
          <div class="detail-row">
            <span class="label">Invoice Number:</span>
            <span class="value">{{ selectedInvoice.invoiceNumber }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Status:</span>
            <span class="value status-badge" :class="selectedInvoice.status.toLowerCase()">
              {{ selectedInvoice.status }}
            </span>
          </div>
          <div class="detail-row">
            <span class="label">Amount:</span>
            <span class="value">${{ selectedInvoice.amount.toFixed(2) }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Vendor:</span>
            <span class="value">{{ selectedInvoice.vendorName }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Description:</span>
            <span class="value">{{ selectedInvoice.description }}</span>
          </div>
          <div class="detail-row">
            <span class="label">Created:</span>
            <span class="value">{{ formatDate(selectedInvoice.createdAt) }}</span>
          </div>
        </div>
      </div>
    </div>

    <!-- Edit Modal -->
    <div v-if="editingInvoice" class="modal-overlay" @click="closeEditModal">
      <div class="modal-content" @click.stop>
        <button class="modal-close" @click="closeEditModal">&times;</button>
        <h2>Edit Invoice</h2>

        <form @submit.prevent="handleUpdateInvoice" class="edit-form">
          <div class="form-group">
            <label for="edit-number">Invoice Number</label>
            <input id="edit-number" v-model="editingInvoice.invoiceNumber" type="text" required />
          </div>

          <div class="form-row">
            <div class="form-group">
              <label for="edit-amount">Amount</label>
              <input id="edit-amount" v-model.number="editingInvoice.amount" type="number" min="0.01" step="0.01"
                required />
            </div>
            <div class="form-group">
              <label for="edit-vendor">Vendor Name</label>
              <input id="edit-vendor" v-model="editingInvoice.vendorName" type="text" required />
            </div>
          </div>

          <div class="form-group">
            <label for="edit-description">Description</label>
            <textarea id="edit-description" v-model="editingInvoice.description" required></textarea>
          </div>

          <div class="form-group">
            <label for="edit-preferred">
              <input id="edit-preferred" v-model="editingInvoice.isPreferredVendor" type="checkbox" />
              Preferred Vendor
            </label>
          </div>

          <div class="modal-actions">
            <button type="submit" class="btn-primary" :disabled="loadingUpdate">
              {{ loadingUpdate ? 'Saving...' : 'Save Changes' }}
            </button>
            <button type="button" class="btn-secondary" @click="closeEditModal">
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import {
  invoiceService,
  type Invoice,
  type CreateInvoiceRequest,
  type ApprovalHistory,
} from '@/services/invoiceService'

const invoices = ref<Invoice[]>([])
const selectedInvoice = ref<Invoice | null>(null)
const showCreateForm = ref(false)
const editingInvoice = ref<Invoice | null>(null)

const loadingList = ref(false)
const loadingCreate = ref(false)
const loadingDelete = ref<number | null>(null)
const loadingUpdate = ref(false)

const createError = ref<string | null>(null)

const newInvoice = reactive<CreateInvoiceRequest>({
  invoiceNumber: '',
  amount: 0,
  vendorName: '',
  isPreferredVendor: false,
  description: '',
})

const formatDate = (dateString: string): string => {
  return new Date(dateString).toLocaleString()
}

const loadInvoices = async () => {
  loadingList.value = true
  try {
    invoices.value = await invoiceService.getInvoices()
  } catch (err) {
    console.error('Error loading invoices:', err)
  } finally {
    loadingList.value = false
  }
}

const handleCreateInvoice = async () => {
  createError.value = null
  loadingCreate.value = true

  try {
    await invoiceService.createInvoice(newInvoice)
    await loadInvoices()
    showCreateForm.value = false
    // Reset form
    newInvoice.invoiceNumber = ''
    newInvoice.amount = 0
    newInvoice.vendorName = ''
    newInvoice.isPreferredVendor = false
    newInvoice.description = ''
  } catch (err) {
    const errorMessage = err instanceof Error ? err.message : 'Error creating invoice'
    createError.value = errorMessage
  } finally {
    loadingCreate.value = false
  }
}

const deleteInvoice = async (id: number) => {
  if (!confirm('Are you sure you want to delete this invoice?')) return

  loadingDelete.value = id
  try {
    await invoiceService.deleteInvoice(id)
    await loadInvoices()
  } catch (err) {
    console.error('Error deleting invoice:', err)
  } finally {
    loadingDelete.value = null
  }
}

const editInvoice = (invoice: Invoice) => {
  editingInvoice.value = invoice
}

const handleUpdateInvoice = async () => {
  if (!editingInvoice.value) return

  loadingUpdate.value = true
  try {
    await invoiceService.updateInvoice(editingInvoice.value.id, {
      invoiceNumber: editingInvoice.value.invoiceNumber,
      amount: editingInvoice.value.amount,
      vendorName: editingInvoice.value.vendorName,
      isPreferredVendor: editingInvoice.value.isPreferredVendor,
      description: editingInvoice.value.description,
    })
    await loadInvoices()
    editingInvoice.value = null
  } catch (err) {
    console.error('Error updating invoice:', err)
  } finally {
    loadingUpdate.value = false
  }
}

const closeEditModal = () => {
  editingInvoice.value = null
}

const viewDetails = (invoice: Invoice) => {
  selectedInvoice.value = invoice
}

onMounted(() => {
  loadInvoices()
})
</script>

<style scoped>
.invoices-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem;
}

.invoices-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 2rem;
}

.invoices-header h1 {
  margin: 0;
  font-size: 2rem;
  color: #333;
}

.create-form-section {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 2rem;
  margin-bottom: 2rem;
}

.create-form-section h2 {
  margin-top: 0;
  color: #333;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
  margin-bottom: 1rem;
}

.form-group {
  display: flex;
  flex-direction: column;
}

.form-group label {
  margin-bottom: 0.5rem;
  color: #555;
  font-weight: 600;
  font-size: 0.9rem;
}

.form-group input,
.form-group textarea {
  padding: 0.75rem;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 0.95rem;
  font-family: inherit;
}

.form-group input:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #667eea;
  box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
}

.form-group label input[type='checkbox'] {
  margin-right: 0.5rem;
  width: auto;
}

textarea {
  min-height: 100px;
  resize: vertical;
}

.error-message {
  color: #e74c3c;
  margin-bottom: 1rem;
  padding: 0.75rem;
  background: #fadbd8;
  border-radius: 4px;
}

.btn-primary {
  padding: 0.75rem 1.5rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border: none;
  border-radius: 4px;
  font-size: 1rem;
  font-weight: 600;
  cursor: pointer;
  transition: transform 0.2s, box-shadow 0.2s;
}

.btn-primary:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 5px 20px rgba(102, 126, 234, 0.4);
}

.btn-primary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-secondary {
  padding: 0.75rem 1.5rem;
  background: #95a5a6;
  color: white;
  border: none;
  border-radius: 4px;
  font-size: 1rem;
  font-weight: 600;
  cursor: pointer;
  transition: transform 0.2s, box-shadow 0.2s;
}

.btn-secondary:hover {
  transform: translateY(-2px);
  box-shadow: 0 5px 20px rgba(149, 165, 166, 0.4);
}

.invoices-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 1.5rem;
}

.invoice-card {
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  overflow: hidden;
  transition: transform 0.2s, box-shadow 0.2s;
}

.invoice-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.15);
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem;
  border-bottom: 1px solid #eee;
  background: #f8f9fa;
}

.card-header h3 {
  margin: 0;
  color: #333;
  font-size: 1.1rem;
}

.status-badge {
  padding: 0.25rem 0.75rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
}

.status-badge.pending {
  background: #fff3cd;
  color: #856404;
}

.status-badge.approved {
  background: #d4edda;
  color: #155724;
}

.status-badge.rejected {
  background: #f8d7da;
  color: #721c24;
}

.card-body {
  padding: 1rem;
}

.info-row {
  display: flex;
  justify-content: space-between;
  margin-bottom: 0.75rem;
  font-size: 0.9rem;
}

.info-row .label {
  font-weight: 600;
  color: #666;
}

.info-row .value {
  color: #333;
  text-align: right;
}

.card-actions {
  display: flex;
  gap: 0.5rem;
  padding: 1rem;
  border-top: 1px solid #eee;
  background: #f8f9fa;
}

.btn-small {
  flex: 1;
  padding: 0.5rem;
  border: none;
  border-radius: 4px;
  font-size: 0.85rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
}

.btn-edit {
  background: #667eea;
  color: white;
}

.btn-edit:hover {
  background: #5568d3;
}

.btn-delete {
  background: #e74c3c;
  color: white;
}

.btn-delete:hover:not(:disabled) {
  background: #c0392b;
}

.btn-delete:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-view {
  background: #95a5a6;
  color: white;
}

.btn-view:hover {
  background: #7f8c8d;
}

.loading,
.empty-state {
  text-align: center;
  padding: 2rem;
  color: #666;
}

.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}

.modal-content {
  background: white;
  border-radius: 8px;
  padding: 2rem;
  max-width: 600px;
  max-height: 90vh;
  overflow-y: auto;
  position: relative;
  box-shadow: 0 10px 40px rgba(0, 0, 0, 0.3);
}

.modal-close {
  position: absolute;
  top: 1rem;
  right: 1rem;
  background: none;
  border: none;
  font-size: 2rem;
  cursor: pointer;
  color: #999;
  transition: color 0.2s;
}

.modal-close:hover {
  color: #333;
}

.modal-content h2 {
  margin-top: 0;
  color: #333;
}

.details-section {
  margin-bottom: 2rem;
}

.detail-row {
  display: flex;
  justify-content: space-between;
  padding: 0.75rem 0;
  border-bottom: 1px solid #eee;
}

.detail-row .label {
  font-weight: 600;
  color: #666;
}

.detail-row .value {
  color: #333;
  text-align: right;
}

.edit-form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.modal-actions {
  display: flex;
  gap: 1rem;
  margin-top: 1.5rem;
}

.modal-actions button {
  flex: 1;
}

@media (max-width: 768px) {
  .invoices-header {
    flex-direction: column;
    gap: 1rem;
    align-items: flex-start;
  }

  .form-row {
    grid-template-columns: 1fr;
  }

  .invoices-grid {
    grid-template-columns: 1fr;
  }

  .card-actions {
    flex-direction: column;
  }
}
</style>
