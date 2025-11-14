<template>
  <div class="form-container">
    <div class="tabs-container">
      <button
        @click="activeTab = 'order'"
        :class="['tab-button', { active: activeTab === 'order' }]"
      >
        Order Form
      </button>
      <button
        @click="activeTab = 'contact'"
        :class="['tab-button', { active: activeTab === 'contact' }]"
      >
        Contact Form
      </button>
    </div>

    <div class="form-card">
      <OrderForm v-if="activeTab === 'order'" />
      <ContactForm v-if="activeTab === 'contact'" />
    </div>
  </div>
</template>

<script>
import { ref } from 'vue'
import OrderForm from '../components/OrderForm.vue'
import ContactForm from '../components/ContactForm.vue'

export default {
  name: 'MultiFormTabs',
  components: { OrderForm, ContactForm },
  setup() {
    const activeTab = ref('order')
    return { activeTab }
  },
}
</script>

<style></style>
