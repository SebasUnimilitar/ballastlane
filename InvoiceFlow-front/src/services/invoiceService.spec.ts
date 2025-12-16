import { describe, it, expect, vi, beforeEach } from 'vitest'
import axios from 'axios'
import type { AxiosInstance } from 'axios'
import { invoiceService } from './invoiceService'

vi.mock('axios')

describe('invoiceService', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('should call determineApprovers with correct endpoint', async () => {
    const mockPost = vi.fn().mockResolvedValue({
      data: {
        approvers: ['Manager', 'Director'],
      },
    })

    const mockClient: Partial<AxiosInstance> = {
      post: mockPost,
    }

    vi.mocked(axios.create).mockReturnValue(mockClient as AxiosInstance)

    const payload = {
      amount: 5000,
      isPreferredVendor: false,
    }

    const result = await invoiceService.determineApprovers(payload)

    expect(mockPost).toHaveBeenCalledWith('/api/invoices/determine-approvers', payload)
    expect(result.approvers).toEqual(['Manager', 'Director'])
  })

  it('should return empty approvers array', async () => {
    const mockPost = vi.fn().mockResolvedValue({
      data: {
        approvers: [],
      },
    })

    const mockClient: Partial<AxiosInstance> = {
      post: mockPost,
    }

    vi.mocked(axios.create).mockReturnValue(mockClient as AxiosInstance)

    const payload = {
      amount: 500,
      isPreferredVendor: true,
    }

    const result = await invoiceService.determineApprovers(payload)

    expect(result.approvers).toHaveLength(0)
  })

  it('should pass correct headers', () => {
    const mockPost = vi.fn().mockResolvedValue({
      data: { approvers: [] },
    })

    const mockClient: Partial<AxiosInstance> = {
      post: mockPost,
    }

    const mockAxiosCreate = vi.mocked(axios.create)
    mockAxiosCreate.mockReturnValue(mockClient as AxiosInstance)

    invoiceService.determineApprovers({
      amount: 1000,
      isPreferredVendor: false,
    })

    expect(mockAxiosCreate).toHaveBeenCalledWith(
      expect.objectContaining({
        headers: {
          'Content-Type': 'application/json',
        },
      }),
    )
  })
})
