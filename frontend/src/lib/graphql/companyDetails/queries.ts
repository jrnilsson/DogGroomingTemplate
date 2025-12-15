import { gql } from '@apollo/client'

// Queries for fetching owner data
export const GET_COMPANY_DETAILS = gql`
query GetCompanyDetails {
  companyDetails {
    email
    name
    phone
    website
    address {
      city
      country
      formatted
      postalCode
      street
    }
    socialMedia {
      facebook
      instagram
    }
  }
}
`
