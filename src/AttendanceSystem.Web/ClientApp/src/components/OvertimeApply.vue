<template>
  <div class="card-panel">
    <h1 class="h4 mb-3">申請加班</h1>

    <form @submit.prevent="submit">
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
      <div v-if="success" class="alert alert-success">加班申請已送出，等待簽核。</div>

      <button class="btn btn-primary" type="submit" :disabled="submitting">送出申請</button>
    </form>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { api } from '../api.js';

const form = ref({ startTime: '', endTime: '', reason: '' });
const error = ref('');
const success = ref(false);
const submitting = ref(false);

async function submit() {
  error.value = '';
  success.value = false;
  submitting.value = true;
  try {
    await api.post('/api/v1/overtime-requests', {
      startTime: new Date(form.value.startTime).toISOString(),
      endTime: new Date(form.value.endTime).toISOString(),
      reason: form.value.reason,
    });
    success.value = true;
    form.value.reason = '';
  } catch (e) {
    error.value = e.message;
  } finally {
    submitting.value = false;
  }
}
</script>
