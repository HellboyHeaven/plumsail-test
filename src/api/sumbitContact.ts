import { ContactForm } from '../types/form'
import api from './axios'

export default function sumbitContact(contact: ContactForm) {
  api.post('/api/Submissions', { type: 'contact', data: contact })
}
