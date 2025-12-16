import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import ApprovalWorkflow from './ApprovalWorkflow.vue'

describe('ApprovalWorkflow.vue', () => {
  it('renders badges for each approver', () => {
    const approvers = ['Manager', 'Director', 'VP']
    const wrapper = mount(ApprovalWorkflow, {
      props: {
        approvers,
      },
    })

    const badges = wrapper.findAll('.approver-badge')
    expect(badges).toHaveLength(3)
  })

  it('shows message when no approvers', () => {
    const wrapper = mount(ApprovalWorkflow, {
      props: {
        approvers: [],
      },
    })

    expect(wrapper.text()).toContain('No approvers required')
  })

  it('displays approver names correctly', () => {
    const approvers = ['Manager', 'Director']
    const wrapper = mount(ApprovalWorkflow, {
      props: {
        approvers,
      },
    })

    expect(wrapper.text()).toContain('Manager')
    expect(wrapper.text()).toContain('Director')
  })
})
