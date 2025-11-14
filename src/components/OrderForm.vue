<template>
  <div>
    <h2>Order Form</h2>

    <div v-if="submitSuccess" class="success-message">✓ Order submitted successfully!</div>

    <div class="form-group">
      <label>Full Name *</label>
      <input
        v-model="form.fullName"
        type="text"
        placeholder="John Doe"
        :class="{ error: errors.fullName }"
        @input="clearError('fullName')"
      />
      <span v-if="errors.fullName" class="error-text">{{ errors.fullName }}</span>
    </div>

    <div class="form-group">
      <label>Email Address *</label>
      <input
        v-model="form.email"
        type="email"
        placeholder="john@example.com"
        :class="{ error: errors.email }"
        @input="clearError('email')"
      />
      <span v-if="errors.email" class="error-text">{{ errors.email }}</span>
    </div>

    <div class="form-group">
      <label>Order Type *</label>
      <select
        v-model="form.orderType"
        :class="{ error: errors.orderType }"
        @change="clearError('orderType')"
      >
        <option value="">Select order type</option>
        <option value="standard">Standard Delivery</option>
        <option value="express">Express Delivery</option>
        <option value="overnight">Overnight Delivery</option>
        <option value="pickup">Store Pickup</option>
      </select>
      <span v-if="errors.orderType" class="error-text">{{ errors.orderType }}</span>
    </div>

    <div class="form-group">
      <label>Delivery Date * (From tomorrow)</label>
      <input
        v-model="form.deliveryDate"
        type="date"
        :min="tomorrowDate"
        :class="{ error: errors.deliveryDate }"
        @input="clearError('deliveryDate')"
      />
      <span v-if="errors.deliveryDate" class="error-text">{{ errors.deliveryDate }}</span>
    </div>

    <div class="form-group">
      <label>Priority</label>
      <div class="radio-group">
        <label class="radio-label"
          ><input type="radio" v-model="form.priority" value="normal" />Normal</label
        >
        <label class="radio-label"
          ><input type="radio" v-model="form.priority" value="high" />High</label
        >
        <label class="radio-label"
          ><input type="radio" v-model="form.priority" value="urgent" />Urgent</label
        >
      </div>
    </div>

    <div class="form-group">
      <label class="checkbox-label">
        <input type="checkbox" v-model="form.newsletter" />Subscribe to newsletter
      </label>
    </div>

    <div class="form-group">
      <label class="checkbox-label">
        <input type="checkbox" v-model="form.terms" />I accept the terms and conditions *
      </label>
      <span v-if="errors.terms" class="error-text">{{ errors.terms }}</span>
    </div>

    <button @click="handleSubmit" class="submit-button" :disabled="isSubmitting">
      {{ isSubmitting ? 'Submitting...' : 'Submit Order' }}
    </button>
  </div>
</template>

<script lang="ts">
import { ref, computed } from 'vue'
import api from '../api/axios'
import { OrderErrors, OrderForm } from '../types/form'
import sumbitOrder from '../api/submitOrder'

export default {
  name: 'OrderForm',
  setup() {
    const form = ref<OrderForm>({
      fullName: '',
      email: '',
      orderType: '',
      deliveryDate: '',
      priority: 'normal',
      newsletter: false,
      terms: false,
    })

    const errors = ref<OrderErrors>({})
    const submitSuccess = ref(false)
    const isSubmitting = ref(false)

    const tomorrowDate = computed(() => {
      const tomorrow = new Date()
      tomorrow.setDate(tomorrow.getDate() + 1)
      return tomorrow.toISOString().split('T')[0]
    })

    const validate = () => {
      const errs: OrderErrors = {}
      if (!form.value.fullName.trim()) errs.fullName = 'Full name is required'
      else if (form.value.fullName.length < 2) errs.fullName = 'Name must be at least 2 characters'

      if (!form.value.email.trim()) errs.email = 'Email is required'
      else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email))
        errs.email = 'Invalid email format'

      if (!form.value.orderType) errs.orderType = 'Please select an order type'

      if (!form.value.deliveryDate) errs.deliveryDate = 'Delivery date is required'
      else {
        const selected = new Date(form.value.deliveryDate)
        const tomorrow = new Date()
        tomorrow.setDate(tomorrow.getDate() + 1)
        tomorrow.setHours(0, 0, 0, 0)
        if (selected < tomorrow) errs.deliveryDate = 'Delivery available from tomorrow onwards'
      }

      if (!form.value.terms) errs.terms = 'You must accept the terms'
      errors.value = errs
      return Object.keys(errs).length === 0
    }

    const handleSubmit = async () => {
      if (!validate()) return
      isSubmitting.value = true
      try {
        await sumbitOrder(form.value)
        submitSuccess.value = true
        form.value = {
          fullName: '',
          email: '',
          orderType: '',
          deliveryDate: '',
          priority: 'normal',
          newsletter: false,
          terms: false,
        }
        setTimeout(() => (submitSuccess.value = false), 3000)
      } catch (err) {
        console.error(err)
        alert('Failed to submit order')
      } finally {
        isSubmitting.value = false
      }
    }

    const clearError = (field: keyof OrderErrors) => {
      if (errors.value[field]) delete errors.value[field]
    }

    return { form, errors, submitSuccess, isSubmitting, tomorrowDate, handleSubmit, clearError }
  },
}
</script>
