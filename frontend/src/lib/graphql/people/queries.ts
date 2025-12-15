import { gql } from '@apollo/client'

// Queries for people
export const GET_PERSON_BY_ID = gql`
  query GetPersonById($id: Int!) {
    personById(id: $id) {
      id
      firstName
      lastName
      dateOfBirth
    }
  }
`