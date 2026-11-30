import '@fontsource-variable/hanken-grotesk'
import '@fontsource-variable/source-serif-4/opsz.css'
import { createApp } from 'vue'
import App from './App.vue'
import { router } from './router'
import './style.css'

createApp(App).use(router).mount('#app')
