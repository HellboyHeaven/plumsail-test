<template>
  <div class="list-container">
    <div class="list-card">
      <h2>Submissions</h2>

      <div class="filters">
        <div class="search-box">
          <input
            v-model="searchTerm"
            type="text"
            placeholder="Search submissions..."
            @input="loadSubmissions"
          />
        </div>

        <select v-model="filterFormType" @change="loadSubmissions">
          <option value="">All Forms</option>
          <option value="order">Order Forms</option>
          <option value="contact">Contact Forms</option>
        </select>
      </div>

      <div v-if="loading" class="loading">Loading...</div>

      <div v-else-if="submissions.length === 0" class="empty-state">
        <p>No submissions found</p>
      </div>

      <div v-else class="submissions-list">
        <SubmissionCard v-for="s in submissions" :key="s.id" :submission="s" />
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { ref, onMounted } from 'vue'
import api from '../api/axios'
import SubmissionCard from '../components/SubmissionCard.vue'
import { SubmissionDto } from '../types/submission'

export default {
  name: 'ListView',
  components: { SubmissionCard },

  setup() {
    const submissions = ref<SubmissionDto[]>([])
    const searchTerm = ref('')
    const filterFormType = ref('')
    const loading = ref(false)

    const loadSubmissions = async () => {
      loading.value = true
      try {
        const params: Record<string, string> = {}
        if (searchTerm.value) params.term = searchTerm.value

        const response = await api.get<SubmissionDto[]>('/api/submissions/search', { params })
        const data = response.data

        submissions.value = data.map((s: SubmissionDto): SubmissionDto => {
          s.type = s.type || 'Unkown'
          return s
        })

        if (filterFormType.value) {
          submissions.value = submissions.value.filter((s) => s.type === filterFormType.value)
        }
      } finally {
        loading.value = false
      }
    }

    onMounted(loadSubmissions)

    return {
      submissions,
      searchTerm,
      filterFormType,
      loading,
      loadSubmissions,
    }
  },
}
</script>

<style scoped>
.h2 {
  font-size: 1.875rem;
  font-weight: bold;
  color: #2d3748;
  margin-bottom: 1.5rem;
}
.filters {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
  margin-bottom: 1.5rem;
}
.search-box input,
.filters select {
  width: 100%;
  padding: 0.75rem 1rem;
  border: 1px solid #cbd5e0;
  border-radius: 0.5rem;
  font-size: 1rem;
}

.list-container {
  max-width: 1200px;
  margin: 0 auto;
}

.list-card {
  background: white;
  border-radius: 0.5rem;
  padding: 2rem;
  box-shadow: 0 10px 15px rgba(0, 0, 0, 0.1);
}

.filters {
  display: grid;
  gap: 1rem;
  grid-template-columns: 1fr 1fr;
  margin-bottom: 1.5rem;
}

.submissions-list {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.loading,
.empty-state {
  text-align: center;
  padding: 3rem;
  color: #718096;
}
</style>
