'use client';

import { 
  Box, Heading, Button, VStack, FormControl, FormLabel, 
  Input, Select, useToast, Card, CardBody, Spinner, Text
} from '@chakra-ui/react';
import { useState, useEffect } from 'react';
import { useUser } from '@auth0/nextjs-auth0/client';

interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  categoryId: number;
}

export default function OrdersPage() {
  const { user, isLoading } = useUser();
  const [email, setEmail] = useState('');
  const [productId, setProductId] = useState('');
  const [quantity, setQuantity] = useState('1');
  const [loading, setLoading] = useState(false);
  const [products, setProducts] = useState<Product[]>([]);
  const [loadingProducts, setLoadingProducts] = useState(true);
  const toast = useToast();

  // Fetch products when component loads
  useEffect(() => {
    if (!user && !isLoading) return;

    fetch('http://localhost:5000/api/products')
      .then(res => res.json())
      .then((data: Product[]) => {
        setProducts(data);
        if (data.length > 0) {
          setProductId(data[0].id.toString());
        }
        setLoadingProducts(false);
      })
      .catch(err => {
        console.error('Error fetching products:', err);
        setLoadingProducts(false);
      });
  }, [user, isLoading]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);

    try {
      const orderData = {
        emailAddress: email,
        items: [
          {
            productId: parseInt(productId),
            quantity: parseInt(quantity)
          }
        ],
        shippingAddress: {
          street: "123 Main St",
          city: "Test City",
          state: "Test State",
          zipCode: "12345",
          country: "USA"
        }
      };

      const response = await fetch('http://localhost:5000/api/orders', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(orderData)
      });

      if (!response.ok) {
        throw new Error('Failed to create order');
      }

      const result = await response.json();
      
      toast({
        title: 'Order Created!',
        description: `Order #${result.id} created successfully`,
        status: 'success',
        duration: 5000,
      });

      setEmail('');
      setQuantity('1');
    } catch (err) {
      toast({
        title: 'Error',
        description: err instanceof Error ? err.message : 'Failed to create order',
        status: 'error',
        duration: 5000,
      });
    } finally {
      setLoading(false);
    }
  };

  // Check authentication AFTER all hooks
  if (isLoading || loadingProducts) {
    return (
      <Box p={8} textAlign="center">
        <Spinner size="xl" />
        <Text mt={4}>Loading...</Text>
      </Box>
    );
  }

  if (!user) {
    if (typeof window !== 'undefined') {
      window.location.href = '/api/auth/login?returnTo=/orders';
    }
    return null;
  }

  return (
    <Box maxW="container.md" mx="auto" p={8}>
      <Heading as="h1" size="xl" mb={6}>
        Create Order
      </Heading>

      <Card>
        <CardBody>
          <form onSubmit={handleSubmit}>
            <VStack spacing={4}>
              <FormControl isRequired>
                <FormLabel>Email Address</FormLabel>
                <Input 
                  type="email" 
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  placeholder="your@email.com"
                />
              </FormControl>

              <FormControl isRequired>
                <FormLabel>Product</FormLabel>
                <Select 
                  value={productId} 
                  onChange={(e) => setProductId(e.target.value)}
                  placeholder="Select a product"
                >
                  {products.map((product) => (
                    <option key={product.id} value={product.id}>
                      {product.name} - ${product.price.toFixed(2)}
                    </option>
                  ))}
                </Select>
              </FormControl>

              <FormControl isRequired>
                <FormLabel>Quantity</FormLabel>
                <Input 
                  type="number" 
                  min="1"
                  value={quantity}
                  onChange={(e) => setQuantity(e.target.value)}
                />
              </FormControl>

              <Button 
                type="submit" 
                colorScheme="blue" 
                width="full"
                isLoading={loading}
                isDisabled={!productId || products.length === 0}
              >
                Create Order
              </Button>
            </VStack>
          </form>
        </CardBody>
      </Card>

      <Box mt={6}>
        <Button as="a" href="/" variant="link" colorScheme="blue">
          ← Back to Home
        </Button>
      </Box>
    </Box>
  );
}
