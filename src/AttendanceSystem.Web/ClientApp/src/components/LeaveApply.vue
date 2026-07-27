<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">申請請假</h1>

    <div class="row mb-4">
      <div class="col-6 col-md-3" v-for="b in balances" :key="b.leaveType">
        <div class="border rounded p-2 text-center">
          <div class="small text-muted">{{ leaveTypeLabel(b.leaveType) }}餘額</div>
          <div class="fs-5">{{ b.hours }} 小時</div>
        </div>
      </div>
    </div>

    <form @submit.prevent="submit">
      <div class="mb-3">
        <label class="form-label">假別</label>
        <select class="form-select" v-model="form.leaveType">
          <option v-for="t in leaveTypes" :key="t" :value="t">{{ leaveTypeLabel(t) }}</option>
        </select>
      </div>
      <div class="row mb-3">
        <div class="col-md-6">
          <label class="form-label">起始時間</label>
          <input type="datetime-local" class="form-control" v-model="form.startTime" required />
        </div>
        <div class="col-md-6">
          <label class="form-label">結束時間</label>
          <input type="datetime-local" class="form-control" v-model="form.endTime" required />
        </div>
      </div>
      <div class="mb-3">
        <label class="form-label">事由</label>
        <textarea class="form-control" v-model="form.reason" rows="3" required></textarea>
      </div>

      <div v-if="error" class="alert alert-danger">{{ error }}</div>
      <div v-if="success" class="alert alert-success">請假申請已送出，等待簽核。</div>

      <button class="btn btn-primary" type="submit" :disabled="submitting">送出申請</button>
    </form>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { api } from '../api.js';

const leaveTypes = ['Annual', 'Compensatory', 'Sick', 'Personal', 'Other'];
const leaveTypeLabels = { Annual: '年假', Compensatory: '補休', Sick: '病假', Personal: '事假', Other: '其他' };
function leaveTypeLabel(t) { return leaveTypeLabels[t] ?? t; }

const balances = ref([]);
const form = ref({ leaveType: 'Annual', startTime: '', endTime: '', reason: '' });
const error = ref('');
const success = ref(false);
const submitting = ref(false);

async function loadBalances() {
  balances.value = await api.get('/api/v1/leave-requests/balances');
}

async function submit() {
  error.value = '';
  success.value = false;
  submitting.value = true;
  try {
    await api.post('/api/v1/leave-requests', {
      leaveType: form.value.leaveType,
      startTime: new Date(form.value.startTime).toISOString(),
      endTime: new Date(form.value.endTime).toISOString(),
      reason: form.value.reason,
    });
    success.value = true;
    form.value.reason = '';
    await loadBalances();
  } catch (e) {
    error.value = e.message;
  } finally {
    submitting.value = false;
  }
}

onMounted(loadBalances);
</script>
