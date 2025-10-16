'use client';

import { 
  Box, Heading, SimpleGrid, Card, CardBody, Text, 
  Spinner, Alert, AlertIcon, Badge, VStack 
} from '@chakra-ui/react';
import { useEffect, useState } from 'react';
import { useUser } from '@auth0/nextjs-auth0/client';

interface Order {
  id: number;
  emailAddress: string;
  totalAmount: number;
  status: string;
  createdAt: string;
}

export default function ViewOrdersPage() {
  const { user, isLoading: userLoading } = useUser();
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  // Call useEffect BEFORE any conditional returns
  useEffect(() => {
    if (!user && !userLoading) return;
    
    fetch('http://localhost:5000/api/orders')
      .then(res => {
        if (!res.ok) throw new Error('Failed to fetch orders');
        return res.json();
      })
      .then((data: Order[]) => {
        setOrders(data);
        setLoading(false);
      })
      .catch(err => {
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
      window.location.href = '/api/auth/login?returnTo=/view-orders';
    }
    return null;
  }

  if (loading) {
    return (
      <Box p={8} textAlign="center">
        <Spinner size="xl" />
        <Text mt={4}>Loading orders...</Text>
      </Box>
    );
  }

  return (
    <Box maxW="container.xl" mx="auto" p={8}>
      <Heading as="h1" size="xl" mb={6}>
        All Orders
      </Heading>
      
      {error && (
        <Alert status="error" mb={4}>
          <AlertIcon />
          {error}
        </Alert>
      )}
      
      {orders.length === 0 ? (
        <Text>No orders yet.</Text>
      ) : (
        <SimpleGrid columns={{ base: 1, md: 2, lg: 3 }} spacing={4}>
          {orders.map((order) => (
            <Card key={order.id}>
              <CardBody>
                <VStack align="start" spacing={2}>
                  <Heading size="sm">Order #{order.id}</Heading>
                  <Text fontSize="sm">{order.emailAddress}</Text>
                  <Text fontSize="lg" fontWeight="bold" color="green.600">
                    ${order.totalAmount.toFixed(2)}
                  </Text>
                  <Badge colorScheme="blue">{order.status}</Badge>
                  <Text fontSize="xs" color="gray.500">
                    {new Date(order.createdAt).toLocaleDateString()}
                  </Text>
                </VStack>
              </CardBody>
            </Card>
          ))}
        </SimpleGrid>
      )}
      
      <Box mt={6}>
        <a href="/" style={{ color: 'blue' }}>← Back to Home</a>
      </Box>
    </Box>
  );
}
