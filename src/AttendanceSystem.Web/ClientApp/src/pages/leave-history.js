import { createApp } from 'vue';
import LeaveHistory from '../components/LeaveHistory.vue';

const el = document.getElementById('app-leave-history');
const isAdmin = el?.dataset.isAdmin === 'true';
createApp(LeaveHistory, { isAdmin }).mount(el);
