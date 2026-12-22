<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">假單記錄</h1>

    <div v-if="isAdmin" class="form-check mb-3">
      <input class="form-check-input" type="checkbox" id="allUsers" v-model="allUsers" @change="load" />
      <label class="form-check-label" for="allUsers">查看全體員工</label>
    </div>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <table class="table table-sm">
      <thead>
        <tr>
          <th v-if="allUsers">員工</th>
          <th>假別</th>
          <th>起訖時間</th>
          <th>時數</th>
          <th>狀態</th>
          <th>操作</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="r in requests" :key="r.id">
          <td v-if="allUsers">{{ r.userName }}</td>
          <td>{{ leaveTypeLabel(r.leaveType) }}<span v-if="r.cancelsLeaveRequestId" class="badge bg-secondary ms-1">銷假</span></td>
          <td>{{ formatRange(r.startTime, r.endTime) }}</td>
          <td>{{ r.hours }}</td>
          <td><span :class="badgeClass(r.status)">{{ statusLabel(r.status) }}</span></td>
          <td>
            <div class="d-flex gap-1">
              <button v-if="!allUsers && r.status === 'PendingApproval'" class="btn btn-sm btn-outline-danger" @click="withdraw(r.id)">撤回</button>
              <button v-if="!allUsers && r.status === 'Approved' && !r.cancelsLeaveRequestId" class="btn btn-sm btn-outline-secondary" @click="cancelLeave(r.id)">銷假</button>
              <button class="btn btn-sm btn-outline-primary" @click="showHistory(r.id)">簽核歷程</button>
            </div>
          </td>
        </tr>
        <tr v-if="requests.length === 0">
          <td :colspan="allUsers ? 6 : 5" class="text-muted text-center">無資料</td>
        </tr>
      </tbody>
    </table>

    <ApprovalHistoryModal ref="historyModal" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { api } from '../api.js';
import ApprovalHistoryModal from './ApprovalHistoryModal.vue';

const props = defineProps({ isAdmin: { type: Boolean, default: false } });

const requests = ref([]);
const error = ref('');
const allUsers = ref(false);
const historyModal = ref(null);

function showHistory(id) {
  historyModal.value.open('LeaveRequest', id);
}

const leaveTypeLabels = { Annual: '年假', Compensatory: '補休', Sick: '病假', Personal: '事假', Other: '其他' };
function leaveTypeLabel(t) { return leaveTypeLabels[t] ?? t; }
const statusLabels = { PendingApproval: '待簽核', Approved: '已核准', Rejected: '已駁回', Withdrawn: '已撤回' };
function statusLabel(s) { return statusLabels[s] ?? s; }
function badgeClass(s) {
  if (s === 'Approved') return 'badge bg-success';
  if (s === 'Rejected') return 'badge bg-danger';
  if (s === 'Withdrawn') return 'badge bg-secondary';
  return 'badge bg-warning text-dark';
}
function formatRange(start, end) {
  const f = (v) => new Date(v).toLocaleString('zh-TW', { hour12: false });
  return `${f(start)} - ${f(end)}`;
}

async function load() {
  error.value = '';
  try {
    requests.value = props.isAdmin && allUsers.value
      ? await api.get('/api/v1/leave-requests')
      : await api.get('/api/v1/leave-requests/my');
  } catch (e) {
    error.value = e.message;
  }
}

async function withdraw(id) {
  try {
    await api.post(`/api/v1/leave-requests/${id}/withdraw`);
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

async function cancelLeave(id) {
  const reason = window.prompt('請輸入銷假原因');
  if (!reason) return;
  try {
    await api.post(`/api/v1/leave-requests/${id}/cancellation`, { reason });
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>
