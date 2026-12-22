<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">加班記錄</h1>

    <div v-if="isAdmin" class="form-check mb-3">
      <input class="form-check-input" type="checkbox" id="allUsers" v-model="allUsers" @change="load" />
      <label class="form-check-label" for="allUsers">查看全體員工</label>
    </div>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <table class="table table-sm">
      <thead>
        <tr>
          <th v-if="allUsers">員工</th>
          <th>起訖時間</th>
          <th>狀態</th>
          <th>換算補休時數</th>
          <th>操作</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="r in requests" :key="r.id">
          <td v-if="allUsers">{{ r.userName }}</td>
          <td>{{ formatRange(r.startTime, r.endTime) }}</td>
          <td><span :class="badgeClass(r.status)">{{ statusLabel(r.status) }}</span></td>
          <td>{{ r.convertedLeaveHours ?? '—' }}</td>
          <td>
            <div class="d-flex gap-1">
              <button v-if="!allUsers && r.status === 'PendingApproval'" class="btn btn-sm btn-outline-danger" @click="withdraw(r.id)">撤回</button>
              <button class="btn btn-sm btn-outline-primary" @click="showHistory(r.id)">簽核歷程</button>
            </div>
          </td>
        </tr>
        <tr v-if="requests.length === 0">
          <td :colspan="allUsers ? 5 : 4" class="text-muted text-center">無資料</td>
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
  historyModal.value.open('OvertimeRequest', id);
}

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
      ? await api.get('/api/v1/overtime-requests')
      : await api.get('/api/v1/overtime-requests/my');
  } catch (e) {
    error.value = e.message;
  }
}

async function withdraw(id) {
  try {
    await api.post(`/api/v1/overtime-requests/${id}/withdraw`);
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>
