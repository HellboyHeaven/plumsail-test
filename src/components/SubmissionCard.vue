<template>
  <div class="submission-card">
    <div class="submission-header">
      <span class="form-type-badge" :class="typeClass">
        {{ submission.type }}
      </span>

      <span class="submission-date">{{ formattedDate }}</span>
    </div>

    <div class="submission-data">
      <div v-for="(value, key) in submission.data" :key="String(key)" class="data-item">
        <span class="data-label">{{ formatLabel(String(key)) }}:</span>
        <span class="data-value">{{ formatValue(value) }}</span>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
export default {
  name: 'SubmissionCard',
  props: {
    submission: {
      type: Object,
      required: true,
    },
  },
  computed: {
    formattedDate() {
      return new Date(this.submission.createdAt).toLocaleString()
    },
    typeClass(): string {
      const t = this.submission.type.toLowerCase()

      if (t.includes('order')) return 'badge-order'
      if (t.includes('contact')) return 'badge-contact'
      if (t.includes('feedback')) return 'badge-feedback'

      return 'badge-default'
    },
  },
  methods: {
    formatLabel(key: string) {
      return key.replace(/([A-Z])/g, ' $1').replace(/^./, (v) => v.toUpperCase())
    },
    formatValue(value: any) {
      if (typeof value === 'boolean') return value ? 'Yes' : 'No'
      return value || 'N/A'
    },
  },
}
</script>

<style scoped>
.badge-order {
  background: #0b7d7036;
  color: #0b7d70;
}

.badge-contact {
  background: #317bd444;
  color: #2c5282;
}

.submission-card {
  border: 1px solid #e2e8f0;
  border-radius: 0.5rem;
  padding: 1.5rem;
  transition: all 0.2s;
}
.submission-card:hover {
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  transform: translateY(-2px);
}
.submission-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 1rem;
}
.form-type-badge {
  padding: 0.25rem 0.75rem;
  /* background: #ebf4ff; */
  /* color: #2c5282; */
  border-radius: 9999px;
}
.submission-date {
  color: #718096;
}
.submission-data {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 1rem;
}
.data-label {
  color: #718096;
  font-size: 0.875rem;
}
.data-value {
  color: #2d3748;
}
</style>
