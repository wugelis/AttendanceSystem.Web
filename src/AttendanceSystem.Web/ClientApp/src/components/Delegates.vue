<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">代理人設定</h1>
    <p class="text-muted">設定代理人後，於代理期間內，代理人可代為簽核指派給您的假單與加班單。</p>

    <form class="row g-2 align-items-end mb-4" @submit.prevent="create">
      <div class="col-md-4">
        <label class="form-label">代理人</label>
        <select class="form-select" v-model="form.delegateId" required>
          <option value="" disabled>請選擇</option>
          <option v-for="u in colleagues" :key="u.id" :value="u.id">{{ u.fullName }}</option>
        </select>
      </div>
      <div class="col-md-3">
        <label class="form-label">起始日期</label>
        <input type="date" class="form-control" v-model="form.startDate" required />
      </div>
      <div class="col-md-3">
        <label class="form-label">結束日期</label>
        <input type="date" class="form-control" v-model="form.endDate" required />
      </div>
      <div class="col-md-2">
        <button class="btn btn-primary w-100" type="submit">新增</button>
      </div>
    </form>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>

    <table class="table table-sm">
      <thead>
        <tr>
          <th>代理人</th>
          <th>起始日期</th>
          <th>結束日期</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="d in delegates" :key="d.id">
          <td>{{ d.delegateName }}</td>
          <td>{{ d.startDate }}</td>
          <td>{{ d.endDate }}</td>
          <td><button class="btn btn-sm btn-outline-danger" @click="remove(d.id)">刪除</button></td>
        </tr>
        <tr v-if="delegates.length === 0">
          <td colspan="4" class="text-muted text-center">尚未設定代理人</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { api } from '../api.js';

const delegates = ref([]);
const colleagues = ref([]);
const error = ref('');
const form = ref({ delegateId: '', startDate: '', endDate: '' });

async function load() {
  error.value = '';
  try {
    [delegates.value, colleagues.value] = await Promise.all([
      api.get('/api/v1/delegates'),
      api.get('/api/v1/directory/users'),
    ]);
  } catch (e) {
    error.value = e.message;
  }
}

async function create() {
  error.value = '';
  try {
    await api.post('/api/v1/delegates', { ...form.value });
    form.value = { delegateId: '', startDate: '', endDate: '' };
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

async function remove(id) {
  try {
    await api.del(`/api/v1/delegates/${id}`);
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>
