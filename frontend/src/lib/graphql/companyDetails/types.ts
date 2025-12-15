// CompanyDetails-related TypeScript interfaces
export interface CompanyDetails {
    name: string;
    email: string;
    phone: string;
    address: CompanyAddress;
    website?: string;
    socialMedia?: CompanySocialMedia;
}

export interface CompanyAddress {
    street: string;
    city: string;
    postalCode: string;
    country: string;
    formatted: string;
}

export interface CompanySocialMedia {
    facebook?: string;
    instagram?: string;
}
