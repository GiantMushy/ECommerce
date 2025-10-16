'use client';

import { Box, Heading, SimpleGrid, Card, CardBody, Text, Link, Spinner, Alert, AlertIcon } from '@chakra-ui/react';
import { useEffect, useState } from 'react';
import { useUser } from '@auth0/nextjs-auth0/client';

interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  categoryId: number;
}

export default function ProductsPage() {
  const { user, isLoading: userLoading } = useUser();
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  // Call useEffect BEFORE any conditional returns
  useEffect(() => {
    if (!user && !userLoading) return;
    
    fetch('http://localhost:5000/api/products')
      .then(res => {
        if (!res.ok) {
          throw new Error(`HTTP error! status: ${res.status}`);
        }
        return res.json();
      })
      .then((data: Product[]) => {
        setProducts(data);
        setLoading(false);
      })
      .catch(err => {
        console.error('Error fetching products:', err);
        setError(err.message);
        setLoading(false);
      });
  }, [user, userLoading]);

  // Check authentication AFTER all hooks
  if (userLoading) {
    return (
      <Box p={8} textAlign="center">
        <Spinner size="xl" />
        <Text mt={4}>Loading...</Text>
      </Box>
    );
  }

  if (!user) {
    if (typeof window !== 'undefined') {
      window.location.href = '/api/auth/login?returnTo=/products';
    }
    return null;
  }

  if (loading) {
    return (
      <Box p={8} textAlign="center">
        <Spinner size="xl" />
        <Text mt={4}>Loading products...</Text>
      </Box>
    );
  }

  return (
    <Box maxW="container.xl" mx="auto" p={8}>
      <Heading as="h1" size="xl" mb={6}>
        Products
      </Heading>
      
      {error && (
        <Alert status="error" mb={4}>
          <AlertIcon />
          Error: {error}
        </Alert>
      )}
      
      {products.length === 0 ? (
        <Alert status="warning">
          <AlertIcon />
          No products found.
        </Alert>
      ) : (
        <SimpleGrid columns={{ base: 1, md: 3 }} spacing={4}>
          {products.map((product) => (
            <Card key={product.id}>
              <CardBody>
                <Heading as="h2" size="md" mb={2}>{product.name}</Heading>
                <Text color="gray.600" mb={2}>{product.description}</Text>
                <Text fontSize="lg" fontWeight="bold" color="blue.600">
                  ${product.price}
                </Text>
              </CardBody>
            </Card>
          ))}
        </SimpleGrid>
      )}
      
      <Box mt={6}>
        <Link href="/" color="blue.500">
          ← Back to Home
        </Link>
      </Box>
    </Box>
  );
}
