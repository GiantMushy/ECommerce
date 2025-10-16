'use client';

import { Box, Heading, Button, VStack, Text, HStack } from '@chakra-ui/react';
import { useUser } from '@auth0/nextjs-auth0/client';

export default function Home() {
  const { user, isLoading } = useUser();

  if (isLoading) return <Box p={24}>Loading...</Box>;

  return (
    <Box minH="100vh" display="flex" flexDirection="column" alignItems="center" justifyContent="center" p={24}>
      <Heading as="h1" size="2xl" mb={8}>
        E-Commerce Platform
      </Heading>
      
      {user ? (
        <VStack spacing={4}>
          <Text>Welcome, {user.email}!</Text>
          <HStack spacing={4}>
            <Button as="a" href="/products" colorScheme="blue">
              View Products
            </Button>
            <Button as="a" href="/orders" colorScheme="green">
              Create Order
            </Button>
            <Button as="a" href="/view-orders" colorScheme="purple">
              View Orders
            </Button>
          </HStack>
          <Button as="a" href="/api/auth/logout" colorScheme="red">
            Log Out
          </Button>
        </VStack>
      ) : (
        <Button as="a" href="/api/auth/login" colorScheme="blue">
          Log In
        </Button>
      )}
    </Box>
  );
}
