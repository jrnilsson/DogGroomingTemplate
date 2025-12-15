import { gql } from '@apollo/client'

// Mutations for service operations
export const ADD_SERVICE = gql`
  mutation AddService($input: ServiceInput!) {
    addService(input: $input) {
      id
      name
      description
      price
      durationInMinutes
      category {
        id
        name
      }
    }
  }
`

export const UPDATE_SERVICE = gql`
  mutation UpdateService($id: Int!, $input: ServiceInput!) {
    updateService(id: $id, input: $input) {
      id
      name
      description
      price
      durationInMinutes
      category {
        id
        name
      }
    }
  }
`

export const DELETE_SERVICE = gql`
  mutation DeleteService($id: Int!) {
    deleteService(id: $id)
  }
`

// Mutations for service category operations
export const ADD_SERVICE_CATEGORY = gql`
  mutation AddServiceCategory($input: ServiceCategoryInput!) {
    addServiceCategory(input: $input) {
      id
      name
    }
  }
`

export const UPDATE_SERVICE_CATEGORY = gql`
  mutation UpdateServiceCategory($id: Int!, $input: ServiceCategoryInput!) {
    updateServiceCategory(id: $id, input: $input) {
      id
      name
    }
  }
`

export const DELETE_SERVICE_CATEGORY = gql`
  mutation DeleteServiceCategory($id: Int!) {
    deleteServiceCategory(id: $id)
  }
`