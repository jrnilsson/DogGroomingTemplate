import { gql } from '@apollo/client'

// Mutations for owner operations
export const ADD_OWNER = gql`
  mutation AddOwner($input: OwnerInput!) {
    addOwner(input: $input) {
      id
      person {
        id
        firstName
        lastName
        dateOfBirth
      }
    }
  }
`

export const UPDATE_OWNER = gql`
  mutation UpdateOwner($id: Int!, $input: OwnerInput!) {
    updateOwner(id: $id, input: $input) {
      id
      person {
        id
        firstName
        lastName
        dateOfBirth
      }
    }
  }
`

export const DELETE_OWNER = gql`
  mutation DeleteOwner($id: Int!) {
    deleteOwner(id: $id)
  }
`