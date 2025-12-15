// Service-related interfaces
export interface Service {
  id: number
  name: string
  description?: string
  price?: number
  durationInMinutes?: number
  serviceCategory?: ServiceCategory
}

export interface ServiceCategory {
  id: number
  name: string
}

// Input types for mutations
export interface ServiceInput {
  name: string
  description?: string
  price?: number
  durationInMinutes?: number
  serviceCategoryId?: number
}

export interface ServiceCategoryInput {
  name: string
}