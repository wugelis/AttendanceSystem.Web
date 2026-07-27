<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">出勤記錄</h1>

    <div class="d-flex gap-2 align-items-end mb-3 flex-wrap">
      <div>
        <label class="form-label small mb-0">起</label>
        <input type="date" class="form-control" v-model="from" />
      </div>
      <div>
        <label class="form-label small mb-0">迄</label>
        <input type="date" class="form-control" v-model="to" />
      </div>
      <button class="btn btn-primary" @click="load">查詢</button>
      <div v-if="isAdmin" class="form-check ms-2">
        <input class="form-check-input" type="checkbox" id="allUsers" v-model="allUsers" @change="load" />
        <label class="form-check-label" for="allUsers">查看全體員工</label>
      </div>
    </div>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <table class="table table-sm">
      <thead>
        <tr>
          <th v-if="allUsers">員工</th>
          <th>日期</th>
          <th>上班時間</th>
          <th>下班時間</th>
          <th>狀態</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="r in records" :key="r.id">
          <td v-if="allUsers">{{ r.userName }}</td>
          <td>{{ r.workDate }}</td>
          <td>{{ r.clockInTime ? formatTime(r.clockInTime) : '—' }}</td>
          <td>{{ r.clockOutTime ? formatTime(r.clockOutTime) : '—' }}</td>
          <td><span :class="badgeClass(r.status)">{{ statusLabel(r.status) }}</span></td>
        </tr>
        <tr v-if="records.length === 0">
          <td :colspan="allUsers ? 5 : 4" class="text-muted text-center">無資料</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { api } from '../api.js';

const props = defineProps({ isAdmin: { type: Boolean, default: false } });

const records = ref([]);
const error = ref('');
const from = ref('');
const to = ref('');
const allUsers = ref(false);

function formatTime(value) {
  return new Date(value).toLocaleTimeString('zh-TW', { hour12: false });
}

const statusLabels = { Normal: '正常', Late: '遲到', EarlyLeave: '早退', Missing: '缺卡' };
function statusLabel(status) {
  return statusLabels[status] ?? status;
}
function badgeClass(status) {
  return status === 'Normal' ? 'badge bg-success' : 'badge bg-danger';
}

async function load() {
  error.value = '';
  const params = new URLSearchParams();
  if (from.value) params.set('from', from.value);
  if (to.value) params.set('to', to.value);
  try {
    const url = props.isAdmin && allUsers.value
      ? `/api/v1/attendance?${params.toString()}`
      : `/api/v1/attendance/my?${params.toString()}`;
    records.value = await api.get(url);
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>
