import { gql } from '@apollo/client'

// Queries for fetching owner data
export const GET_OWNERS = gql`
  query GetOwners {
    owners {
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

export const GET_OWNER_BY_ID = gql`
  query GetOwnerById($id: Int!) {
    ownerById(id: $id) {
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