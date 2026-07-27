import { createApp } from 'vue';
import AttendanceHistory from '../components/AttendanceHistory.vue';

const el = document.getElementById('app-attendance-history');
const isAdmin = el?.dataset.isAdmin === 'true';
createApp(AttendanceHistory, { isAdmin }).mount(el);
