import { gql } from '@apollo/client'

// Mutations for client operations
export const ADD_CLIENT = gql`
  mutation AddClient($input: ClientInput!) {
    addClient(input: $input) {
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

export const UPDATE_CLIENT = gql`
  mutation UpdateClient($id: Int!, $input: ClientInput!) {
    updateClient(id: $id, input: $input) {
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

export const DELETE_CLIENT = gql`
  mutation DeleteClient($id: Int!) {
    deleteClient(id: $id)
  }
`