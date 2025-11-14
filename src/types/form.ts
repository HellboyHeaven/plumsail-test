export type ContactForm = {
  fullName: string
  email: string
  phone: string
  subject: string
  message: string
  contactMethod: 'email' | 'phone' | 'any'
}

export type ContactErrors = {
  fullName?: string
  email?: string
  phone?: string
  subject?: string
  message?: string
}

export type OrderForm = {
  fullName: string
  email: string
  orderType: string
  deliveryDate: string
  priority: 'normal' | 'high' | 'urgent'
  newsletter: boolean
  terms: boolean
}
export type OrderErrors = {
  fullName?: string
  email?: string
  orderType?: string
  deliveryDate?: string
  priority?: string
  newsletter?: string
  terms?: string
}
