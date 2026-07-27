<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">員工管理</h1>

    <form class="row g-2 align-items-end mb-4" @submit.prevent="create">
      <div class="col-md-3">
        <label class="form-label">姓名</label>
        <input class="form-control" v-model="form.fullName" required />
      </div>
      <div class="col-md-3">
        <label class="form-label">Email</label>
        <input type="email" class="form-control" v-model="form.email" required />
      </div>
      <div class="col-md-2">
        <label class="form-label">角色</label>
        <select class="form-select" v-model="form.role">
          <option value="Employee">一般使用者</option>
          <option value="Admin">管理者</option>
        </select>
      </div>
      <div class="col-md-2">
        <label class="form-label">直屬主管</label>
        <select class="form-select" v-model="form.managerId">
          <option value="">（無）</option>
          <option v-for="u in users" :key="u.id" :value="u.id">{{ u.fullName }}</option>
        </select>
      </div>
      <div class="col-md-2">
        <button class="btn btn-primary w-100" type="submit">新增使用者</button>
      </div>
    </form>

    <div v-if="error" class="alert alert-danger">{{ error }}</div>
    <div v-if="message" class="alert alert-success">{{ message }}</div>

    <table class="table table-sm align-middle">
      <thead>
        <tr>
          <th>姓名</th>
          <th>Email</th>
          <th>角色</th>
          <th>直屬主管</th>
          <th>狀態</th>
          <th>操作</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="u in users" :key="u.id">
          <template v-if="editingId === u.id">
            <td><input class="form-control form-control-sm" v-model="editForm.fullName" /></td>
            <td>{{ u.email }}</td>
            <td>
              <select class="form-select form-select-sm" v-model="editForm.role">
                <option value="Employee">一般使用者</option>
                <option value="Admin">管理者</option>
              </select>
            </td>
            <td>
              <select class="form-select form-select-sm" v-model="editForm.managerId">
                <option value="">（無）</option>
                <option v-for="m in users.filter(x => x.id !== u.id)" :key="m.id" :value="m.id">{{ m.fullName }}</option>
              </select>
            </td>
            <td>
              <div class="form-check form-switch">
                <input class="form-check-input" type="checkbox" v-model="editForm.isActive" />
              </div>
            </td>
            <td class="d-flex gap-1">
              <button class="btn btn-sm btn-primary" @click="save(u.id)">儲存</button>
              <button class="btn btn-sm btn-outline-secondary" @click="editingId = null">取消</button>
            </td>
          </template>
          <template v-else>
            <td>{{ u.fullName }}</td>
            <td>{{ u.email }}</td>
            <td>{{ u.role === 'Admin' ? '管理者' : '一般使用者' }}</td>
            <td>{{ u.managerName ?? '—' }}</td>
            <td><span :class="u.isActive ? 'badge bg-success' : 'badge bg-secondary'">{{ u.isActive ? '啟用' : '停用' }}</span></td>
            <td class="d-flex gap-1">
              <button class="btn btn-sm btn-outline-primary" @click="edit(u)">編輯</button>
              <button class="btn btn-sm btn-outline-secondary" @click="resend(u.id)">重寄密碼信</button>
              <button class="btn btn-sm btn-outline-danger" @click="remove(u.id)">刪除</button>
            </td>
          </template>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { api } from '../api.js';

const users = ref([]);
const error = ref('');
const message = ref('');
const form = ref({ fullName: '', email: '', role: 'Employee', managerId: '' });
const editingId = ref(null);
const editForm = ref({ fullName: '', role: 'Employee', managerId: '', isActive: true });

async function load() {
  error.value = '';
  try {
    users.value = await api.get('/api/v1/users');
  } catch (e) {
    error.value = e.message;
  }
}

async function create() {
  error.value = '';
  message.value = '';
  try {
    await api.post('/api/v1/users', { ...form.value, managerId: form.value.managerId || null });
    message.value = '使用者已建立，密碼通知信已寄出。';
    form.value = { fullName: '', email: '', role: 'Employee', managerId: '' };
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

function edit(u) {
  editingId.value = u.id;
  editForm.value = { fullName: u.fullName, role: u.role, managerId: u.managerId ?? '', isActive: u.isActive };
}

async function save(id) {
  error.value = '';
  try {
    await api.put(`/api/v1/users/${id}`, { ...editForm.value, managerId: editForm.value.managerId || null });
    editingId.value = null;
    await load();
  } catch (e) {
    error.value = e.message;
  }
}

async function remove(id) {
  if (!window.confirm('確定要刪除此使用者嗎？')) return;
  error.value = '';
  try {
    await api.del(`/api/v1/users/${id}`);
    await load();
  } catch (e) {
    if (e.message?.includes('未結案')) {
      if (window.confirm(`${e.message}\n\n是否仍要強制刪除？`)) {
        await api.del(`/api/v1/users/${id}?force=true`);
        await load();
        return;
      }
    }
    error.value = e.message;
  }
}

async function resend(id) {
  error.value = '';
  message.value = '';
  try {
    await api.post(`/api/v1/users/${id}/resend-password-email`, {});
    message.value = '密碼通知信已重新寄送。';
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(load);
</script>
