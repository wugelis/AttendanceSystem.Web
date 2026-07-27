<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">打卡</h1>
    <div class="text-center mb-4">
      <div class="display-6">{{ nowText }}</div>
      <div class="text-muted">{{ todayText }}</div>
    </div>
    <div class="d-flex gap-2 justify-content-center mb-4">
      <button class="btn btn-primary btn-lg" :disabled="loading || hasClockIn" @click="clockIn">上班打卡</button>
      <button class="btn btn-outline-secondary btn-lg" :disabled="loading || !hasClockIn || hasClockOut" @click="clockOut">下班打卡</button>
    </div>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <div class="border-top pt-3">
      <h2 class="h6">今日出勤狀況</h2>
      <div class="row">
        <div class="col-6">
          <div class="text-muted small">上班時間</div>
          <div>{{ record?.clockInTime ? formatTime(record.clockInTime) : '—' }}</div>
        </div>
        <div class="col-6">
          <div class="text-muted small">下班時間</div>
          <div>{{ record?.clockOutTime ? formatTime(record.clockOutTime) : '—' }}</div>
        </div>
      </div>
      <span v-if="record?.status && record.status !== 'Normal'" class="badge bg-danger mt-2">{{ statusLabel(record.status) }}</span>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue';
import { api } from '../api.js';

const now = ref(new Date());
const record = ref(null);
const loading = ref(false);
const error = ref('');
let timer;

const nowText = computed(() => now.value.toLocaleTimeString('zh-TW', { hour12: false }));
const todayText = computed(() => now.value.toLocaleDateString('zh-TW', { year: 'numeric', month: 'long', day: 'numeric', weekday: 'long' }));
const hasClockIn = computed(() => !!record.value?.clockInTime);
const hasClockOut = computed(() => !!record.value?.clockOutTime);

function formatTime(value) {
  return new Date(value).toLocaleTimeString('zh-TW', { hour12: false });
}

const statusLabels = { Late: '遲到', EarlyLeave: '早退', Missing: '缺卡' };
function statusLabel(status) {
  return statusLabels[status] ?? status;
}

async function loadToday() {
  const today = new Date();
  const iso = today.toISOString().slice(0, 10);
  const list = await api.get(`/api/v1/attendance/my?from=${iso}&to=${iso}`);
  record.value = list?.[0] ?? null;
}

async function clockIn() {
  loading.value = true;
  error.value = '';
  try {
    record.value = await api.post('/api/v1/attendance/clock-in');
  } catch (e) {
    error.value = e.message;
  } finally {
    loading.value = false;
  }
}

async function clockOut() {
  loading.value = true;
  error.value = '';
  try {
    record.value = await api.post('/api/v1/attendance/clock-out');
  } catch (e) {
    error.value = e.message;
  } finally {
    loading.value = false;
  }
}

onMounted(() => {
  timer = setInterval(() => { now.value = new Date(); }, 1000);
  loadToday().catch((e) => { error.value = e.message; });
});

onUnmounted(() => clearInterval(timer));
</script>
