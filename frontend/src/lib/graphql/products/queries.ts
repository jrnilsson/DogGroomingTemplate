import { gql } from '@apollo/client'

// Queries for fetching product data
export const GET_PRODUCTS = gql`
  query GetProducts {
    products(
    first: 200
  ) {
      nodes {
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
  }
`

export const GET_PRODUCT_BY_ID = gql`
  query GetProductById($id: Int!) {
    productById(id: $id) {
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

export const GET_PRODUCT_CATEGORIES = gql`
  query GetProductCategories {
    productCategories {
      nodes {
        id
        name
      }
    }
  }
`

export const GET_PRODUCT_CATEGORY_BY_ID = gql`
  query GetProductCategoryById($id: Int!) {
    productCategoryById(id: $id) {
      id
      name
    }
  }
`
