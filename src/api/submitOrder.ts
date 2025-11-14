import api from './axios'
import { OrderForm } from '../types/form'

export default function sumbitOrder(order: OrderForm) {
  api.post('/api/Submissions', { type: 'order', data: order })
}
