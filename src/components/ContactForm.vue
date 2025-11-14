<template>
  <div>
    <h2>Contact Form</h2>

    <div v-if="submitSuccess" class="success-message">✓ Message sent successfully!</div>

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
      <label>Phone Number *</label>
      <input
        v-model="form.phone"
        type="tel"
        placeholder="+1 (555) 123-4567"
        :class="{ error: errors.phone }"
        @input="clearError('phone')"
      />
      <span v-if="errors.phone" class="error-text">{{ errors.phone }}</span>
    </div>

    <div class="form-group">
      <label>Subject *</label>
      <input
        v-model="form.subject"
        type="text"
        placeholder="How can we help you?"
        :class="{ error: errors.subject }"
        @input="clearError('subject')"
      />
      <span v-if="errors.subject" class="error-text">{{ errors.subject }}</span>
    </div>

    <div class="form-group">
      <label>Message *</label>
      <textarea
        v-model="form.message"
        placeholder="Tell us more..."
        rows="5"
        :class="{ error: errors.message }"
        @input="clearError('message')"
      ></textarea>
      <span v-if="errors.message" class="error-text">{{ errors.message }}</span>
    </div>

    <div class="form-group">
      <label>Preferred Contact Method</label>
      <div class="radio-group">
        <label class="radio-label"
          ><input type="radio" v-model="form.contactMethod" value="email" />Email</label
        >
        <label class="radio-label"
          ><input type="radio" v-model="form.contactMethod" value="phone" />Phone</label
        >
        <label class="radio-label"
          ><input type="radio" v-model="form.contactMethod" value="any" />Any Method</label
        >
      </div>
    </div>

    <button @click="handleSubmit" class="submit-button" :disabled="isSubmitting">
      {{ isSubmitting ? 'Sending...' : 'Send Message' }}
    </button>
  </div>
</template>

<script lang="ts">
import { ref } from 'vue'
import api from '../api/axios'
import { ContactErrors, ContactForm } from '../types/form'
import sumbitContact from '../api/sumbitContact'

export default {
  name: 'ContactForm',
  setup() {
    const form = ref<ContactForm>({
      fullName: '',
      email: '',
      phone: '',
      subject: '',
      message: '',
      contactMethod: 'email',
    })
    const errors = ref<ContactErrors>({})
    const submitSuccess = ref(false)
    const isSubmitting = ref(false)
    const validate = () => {
      if (!form.value.fullName.trim()) errors.value.fullName = 'Full name is required'
      else if (form.value.fullName.length < 2)
        errors.value.fullName = 'Name must be at least 2 characters'
      if (!form.value.email.trim()) errors.value.email = 'Email is required'
      else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email))
        errors.value.email = 'Invalid email format'
      if (!form.value.phone.trim()) errors.value.phone = 'Phone number is required'
      else if (!/^\+?[\d\s\-()]{10,}$/.test(form.value.phone))
        errors.value.phone = 'Invalid phone number format'
      if (!form.value.subject.trim()) errors.value.subject = 'Subject is required'
      if (!form.value.message.trim()) errors.value.message = 'Message is required'
      else if (form.value.message.length < 10)
        errors.value.message = 'Message must be at least 10 characters'
      errors.value
      return Object.keys(errors.value).length === 0
    }

    const handleSubmit = async () => {
      if (!validate()) return
      isSubmitting.value = true
      try {
        await sumbitContact(form.value)
        submitSuccess.value = true
        form.value = {
          fullName: '',
          email: '',
          phone: '',
          subject: '',
          message: '',
          contactMethod: 'email',
        }
      } catch (err) {
        console.error(err)
        alert('Failed to send message')
      } finally {
        isSubmitting.value = false
      }
    }

    const clearError = (field: keyof ContactErrors) => {
      if (errors.value[field]) delete errors.value[field]
    }

    return { form, errors, submitSuccess, isSubmitting, handleSubmit, clearError }
  },
}
</script>
