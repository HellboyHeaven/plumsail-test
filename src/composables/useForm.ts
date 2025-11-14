import { ref } from 'vue'

export function useForm<T, E>() {
  const form = ref<T>({} as T)
  const errors = ref<E>({} as E)

  const clearError = (field: keyof E) => {
    if (errors.value[field]) delete errors.value[field]
  }

  return { form, errors, clearError }
}
