// Product-related interfaces
export interface Product {
  id: number
  name: string
  description?: string
  price?: number
  productCategory?: ProductCategory
}

export interface ProductCategory {
  id: number
  name: string
}

// Input types for mutations
export interface ProductInput {
  name: string
  description?: string
  price?: number
  productCategoryId?: number
}

export interface ProductCategoryInput {
  name: string
}