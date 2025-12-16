import axios from 'axios'
import type { AxiosInstance } from 'axios'
import { authService } from './authService'

// Tipos
export interface DetermineApproversRequest {
  amount: number
  isPreferredVendor: boolean
}

export interface DetermineApproversResponse {
  approvers: string[]
}

export interface Invoice {
  id: number
  invoiceNumber: string
  amount: number
  vendorName: string
  isPreferredVendor: boolean
  status: string
  description: string
  userId: number
  createdAt: string
  updatedAt: string | null
}

export interface CreateInvoiceRequest {
  invoiceNumber: string
  amount: number
  vendorName: string
  isPreferredVendor: boolean
  description: string
}

export interface UpdateInvoiceRequest {
  invoiceNumber: string
  amount: number
  vendorName: string
  isPreferredVendor: boolean
  description: string
}

export interface ApprovalRequest {
  status: 'Approved' | 'Rejected'
  comment: string
}

export interface ApprovalResponse {
  success: boolean
  message: string
  nextApproverRole: string | null
}

export interface ApprovalHistory {
  id: number
  invoiceId: number
  approverRole: string
  approverUserId: number
  status: string
  comment: string
  approvedAt: string
}

// Crear instancia de axios
const createApiClient = (): AxiosInstance => {
  const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5268'
  const token = authService.getToken()

  return axios.create({
    baseURL: API_BASE_URL,
    headers: {
      'Content-Type': 'application/json',
      ...(token && { Authorization: `Bearer ${token}` }),
    },
  })
}

// Servicio
export const invoiceService = {
  // Approval Workflow
  determineApprovers: async (
    payload: DetermineApproversRequest,
  ): Promise<DetermineApproversResponse> => {
    const apiClient = createApiClient()
    const response = await apiClient.post<DetermineApproversResponse>(
      '/api/invoices/determine-approvers',
      payload,
    )
    return response.data
  },

  // Create Invoice
  createInvoice: async (payload: CreateInvoiceRequest): Promise<Invoice> => {
    const apiClient = createApiClient()
    const response = await apiClient.post<Invoice>('/api/invoices', payload)
    return response.data
  },

  // Get All Invoices
  getInvoices: async (): Promise<Invoice[]> => {
    const apiClient = createApiClient()
    const response = await apiClient.get<Invoice[]>('/api/invoices')
    return response.data
  },

  // Get Invoice Detail
  getInvoice: async (id: number): Promise<Invoice> => {
    const apiClient = createApiClient()
    const response = await apiClient.get<Invoice>(`/api/invoices/${id}`)
    return response.data
  },

  // Update Invoice
  updateInvoice: async (id: number, payload: UpdateInvoiceRequest): Promise<Invoice> => {
    const apiClient = createApiClient()
    const response = await apiClient.put<Invoice>(`/api/invoices/${id}`, payload)
    return response.data
  },

  // Delete Invoice
  deleteInvoice: async (id: number): Promise<void> => {
    const apiClient = createApiClient()
    await apiClient.delete(`/api/invoices/${id}`)
  },

  // Approve Invoice
  approveInvoice: async (id: number, payload: ApprovalRequest): Promise<ApprovalResponse> => {
    const apiClient = createApiClient()
    const response = await apiClient.post<ApprovalResponse>(`/api/invoices/${id}/approve`, payload)
    return response.data
  },

  // Get Approval History
  getApprovalHistory: async (id: number): Promise<ApprovalHistory[]> => {
    const apiClient = createApiClient()
    const response = await apiClient.get<ApprovalHistory[]>(`/api/invoices/${id}/history`)
    return response.data
  },
}
