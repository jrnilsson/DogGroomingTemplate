import { gql } from '@apollo/client'

// Queries for fetching client data
export const GET_CLIENTS = gql`
  query GetClients {
    clients {
      nodes {
        id
        person {
          id
          firstName
          lastName
          dateOfBirth
        }
      }
    }
  }
`

export const GET_CLIENT_BY_ID = gql`
  query GetClientById($id: Int!) {
    client(id: $id) {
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