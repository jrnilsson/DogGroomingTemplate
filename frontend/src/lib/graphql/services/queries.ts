import { gql } from '@apollo/client'

// Queries for fetching services data
export const GET_SERVICES = gql`
  query GetServices {
    services(
    first: 200
  ) {
      nodes {
        id
        name
        category {
          id
          name
        }
        durationInMinutes
        price
      }
    }
  }
`

export const GET_SERVICE_CATEGORIES = gql`
  query GetServiceCategories {
    serviceCategories {
      id
      name
      description
      services {
        id
        name
        description
        price
        durationInMinutes
      }
    }
  }
`

export const GET_SERVICE_BY_ID = gql`
  query GetServiceById($id: ID!) {
    service(id: $id) {
      id
      name
      description
      price
      durationInMinutes
      serviceCategory {
        id
        name
        description
      }
    }
  }
`

export const GET_SERVICE_CATEGORY_BY_ID = gql`
  query GetServiceCategoryById($id: Int!) {
    serviceCategoryById(id: $id) {
      id
      name
    }
  }
`
