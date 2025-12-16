<template>
  <div class="approval-workflow">
    <h3>Approval Workflow</h3>
    <div v-if="approvers.length === 0" class="no-approvers">
      <p>No approvers required</p>
    </div>
    <div v-else class="workflow-container">
      <div v-for="(approver, index) in approvers" :key="index" class="approver-badge">
        <span class="badge-number">{{ index + 1 }}</span>
        <span class="badge-text">{{ approver }}</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  approvers: string[]
}>()
</script>

<style scoped>
.approval-workflow {
  padding: 1.5rem;
  background: white;
  border-radius: 8px;
  border: 1px solid #eee;
  max-width: 400px;
}

h3 {
  margin: 0 0 1rem 0;
  color: #333;
  font-size: 1.1rem;
}

.no-approvers {
  padding: 1rem;
  text-align: center;
  color: #999;
  background: #f5f5f5;
  border-radius: 4px;
}

.workflow-container {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.approver-badge {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem 1rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  border-radius: 4px;
  font-weight: 500;
  transition: transform 0.2s, box-shadow 0.2s;
}

.approver-badge:hover {
  transform: translateX(4px);
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.badge-number {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 28px;
  height: 28px;
  background: rgba(255, 255, 255, 0.3);
  border-radius: 50%;
  font-weight: bold;
  font-size: 0.9rem;
}

.badge-text {
  flex: 1;
  font-size: 1rem;
}
</style>
