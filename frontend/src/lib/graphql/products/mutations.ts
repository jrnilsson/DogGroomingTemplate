import { gql } from '@apollo/client'

// Mutations for product operations
export const ADD_PRODUCT = gql`
  mutation AddProduct($input: ProductInput!) {
    addProduct(input: $input) {
      id
      name
      description
      price
      category {
        id
        name
      }
    }
  }
`

export const UPDATE_PRODUCT = gql`
  mutation UpdateProduct($id: Int!, $input: ProductInput!) {
    updateProduct(id: $id, input: $input) {
      id
      name
      description
      price
      category {
        id
        name
      }
    }
  }
`

export const DELETE_PRODUCT = gql`
  mutation DeleteProduct($id: Int!) {
    deleteProduct(id: $id)
  }
`

// Mutations for product category operations
export const ADD_PRODUCT_CATEGORY = gql`
  mutation AddProductCategory($input: ProductCategoryInput!) {
    addProductCategory(input: $input) {
      id
      name
    }
  }
`

export const UPDATE_PRODUCT_CATEGORY = gql`
  mutation UpdateProductCategory($id: Int!, $input: ProductCategoryInput!) {
    updateProductCategory(id: $id, input: $input) {
      id
      name
    }
  }
`

export const DELETE_PRODUCT_CATEGORY = gql`
  mutation DeleteProductCategory($id: Int!) {
    deleteProductCategory(id: $id)
  }
`