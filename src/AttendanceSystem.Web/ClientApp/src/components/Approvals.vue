<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">待簽核清單</h1>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <table class="table table-sm align-middle">
      <thead>
        <tr>
          <th>申請人</th>
          <th>內容</th>
          <th>送出時間</th>
          <th>代理</th>
          <th>操作</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="`${item.requestType}-${item.requestId}`">
          <td>{{ item.applicantName }}</td>
          <td>{{ item.summary }}</td>
          <td>{{ new Date(item.submittedAt).toLocaleString('zh-TW', { hour12: false }) }}</td>
          <td>
            <span v-if="item.isDelegated" class="badge bg-info text-dark">代理 {{ item.originalApproverName }}</span>
          </td>
          <td>
            <div class="d-flex gap-1">
              <button class="btn btn-sm btn-success" @click="approve(item)">核准</button>
              <button class="btn btn-sm btn-outline-danger" @click="reject(item)">駁回</button>
            </div>
          </td>
        </tr>
        <tr v-if="items.length === 0">
          <td colspan="5" class="text-muted text-center">目前沒有待簽核的申請</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { api } from '../api.js';

const items = ref([]);
const error = ref('');

const pathSegment = { LeaveRequest: 'leave-requests', OvertimeRequest: 'overtime-requests' };

async function load() {
  error.value = '';
  try {
    items.value = await api.get('/api/v1/approvals/pending');
  } catch (e) {
    error.value = e.message;
  }
}

async function approve(item) {
  try {
    await api.post(`/api/v1/approvals/${pathSegment[item.requestType]}/${item.requestId}/approve`, {});
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

async function reject(item) {
  const comment = window.prompt('請輸入駁回原因');
  if (!comment) return;
  try {
    await api.post(`/api/v1/approvals/${pathSegment[item.requestType]}/${item.requestId}/reject`, { comment });
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>
