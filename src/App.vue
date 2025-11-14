<template>
  <div class="app-container">
    <nav class="navigation">
      <button @click="activeTab = 'form'" :class="{ active: activeTab === 'form' }">
        Submit Form
      </button>
      <button @click="activeTab = 'list'" :class="{ active: activeTab === 'list' }">
        View Submissions
      </button>
    </nav>

    <FormView v-if="activeTab === 'form'" @submitted="handleSubmitted" />
    <ListView v-else />
  </div>
</template>

<script>
import { ref } from 'vue'
import FormView from './views/FormView.vue'
import ListView from './views/ListView.vue'

export default {
  name: 'App',
  components: {
    FormView,
    ListView,
  },
  setup() {
    const activeTab = ref('form')

    const handleSubmitted = () => {
      activeTab.value = 'list'
    }

    return {
      activeTab,
      handleSubmitted,
    }
  },
}
</script>

<style scoped>
.app-container {
  min-height: 100vh;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 2rem;
  /* margin: -10px; */
}

.navigation {
  max-width: 1200px;
  margin: 0 auto 2rem;
  background: rgba(255, 255, 255, 0.5);
  border-radius: 0.5rem;
  padding: 0.5rem;
  display: flex;
  gap: 0.5rem;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.navigation button {
  flex: 1;
  padding: 1rem;
  border: none;
  border-radius: 0.375rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
  background: transparent;
  color: #4a5568;
}

.navigation button.active {
  background: #667eea;
  color: white;
}

.navigation button:hover:not(.active) {
  background: #f7fafc;
}
</style>
