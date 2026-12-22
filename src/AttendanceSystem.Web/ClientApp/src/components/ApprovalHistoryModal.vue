<template>
  <div v-if="visible" class="modal-backdrop-custom" @click.self="close">
    <div class="modal-box card-panel">
      <div class="d-flex justify-content-between align-items-center mb-3">
        <h2 class="h5 mb-0">簽核歷程</h2>
        <button type="button" class="btn-close" aria-label="關閉" @click="close"></button>
      </div>

      <div v-if="error" class="alert alert-danger">{{ error }}</div>

      <table class="table table-sm">
        <thead>
          <tr>
            <th>關卡</th>
            <th>簽核人</th>
            <th>實際簽核人（代理）</th>
            <th>動作</th>
            <th>時間</th>
            <th>備註</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="s in steps" :key="s.id">
            <td>{{ s.stepOrder }}</td>
            <td>{{ s.approverName }}</td>
            <td>{{ s.actualApproverName && s.actualApproverName !== s.approverName ? s.actualApproverName : '—' }}</td>
            <td>{{ actionLabel(s.action) }}</td>
            <td>{{ s.actionTime ? new Date(s.actionTime).toLocaleString('zh-TW', { hour12: false }) : '—' }}</td>
            <td>{{ s.comment ?? '—' }}</td>
          </tr>
          <tr v-if="!loading && steps.length === 0">
            <td colspan="6" class="text-muted text-center">尚無簽核紀錄</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { api } from '../api.js';

const visible = ref(false);
const loading = ref(false);
const steps = ref([]);
const error = ref('');

const pathSegment = { LeaveRequest: 'leave-requests', OvertimeRequest: 'overtime-requests' };
const actionLabels = { Submitted: '送出', Approved: '核准', Rejected: '駁回', Withdrawn: '撤回' };
function actionLabel(a) { return actionLabels[a] ?? a; }

async function open(requestType, requestId) {
  error.value = '';
  steps.value = [];
  loading.value = true;
  visible.value = true;
  try {
    steps.value = await api.get(`/api/v1/approvals/${pathSegment[requestType]}/${requestId}/history`);
  } catch (e) {
    error.value = e.message;
  } finally {
    loading.value = false;
  }
}

function close() {
  visible.value = false;
}

defineExpose({ open });
</script>

<style scoped>
.modal-backdrop-custom {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1050;
}
.modal-box {
  background: #fff;
  max-width: 720px;
  width: 90%;
  max-height: 80vh;
  overflow-y: auto;
}
</style>
