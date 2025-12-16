import { describe, it, expect, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import InvoiceForm from './InvoiceForm.vue'

vi.mock('@/services/invoiceService', () => {
  return {
    invoiceService: {
      determineApprovers: vi.fn(),
    },
  }
})

describe('InvoiceForm.vue', () => {
  it('renders the form', () => {
    const wrapper = mount(InvoiceForm)
    expect(wrapper.find('input[type="number"]').exists()).toBe(true)
    expect(wrapper.find('input[type="checkbox"]').exists()).toBe(true)
  })

  it('renders button for approval', () => {
    const wrapper = mount(InvoiceForm)
    const button = wrapper.find('button')
    expect(button.exists()).toBe(true)
    expect(button.text()).toContain('Get Approvers')
  })

  it('shows validation error when amount is negative', async () => {
    const wrapper = mount(InvoiceForm)
    const input = wrapper.find('input[type="number"]')

    await input.setValue(-100)
    await wrapper.vm.$nextTick()
    const button = wrapper.find('button')
    await button.trigger('click')
    await wrapper.vm.$nextTick()

    expect(wrapper.find('.validation-error').exists()).toBe(true)
  })

  it('disables button when amount is zero', () => {
    const wrapper = mount(InvoiceForm)
    const button = wrapper.find('button')

    expect(button.attributes('disabled')).toBeDefined()
  })
})
