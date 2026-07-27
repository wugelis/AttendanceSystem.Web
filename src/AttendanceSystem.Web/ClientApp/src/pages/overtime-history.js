import { createApp } from 'vue';
import OvertimeHistory from '../components/OvertimeHistory.vue';

const el = document.getElementById('app-overtime-history');
const isAdmin = el?.dataset.isAdmin === 'true';
createApp(OvertimeHistory, { isAdmin }).mount(el);
