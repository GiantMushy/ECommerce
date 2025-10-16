#!/bin/bash

echo "🚀 E-Commerce Platform Setup"
echo "=============================="
echo ""

# Check if already configured
if grep -q "YOUR_M2M_CLIENT_ID" gateway/appsettings.json; then
    echo "⚠️  Not yet configured!"
    echo ""
    echo "Please follow these steps:"
    echo "1. Create Auth0 account at https://auth0.com"
    echo "2. Follow setup instructions in README.md"
    echo "3. Update gateway/appsettings.json with your Auth0 credentials"
    echo "4. Update docker-compose.yml with your Auth0 credentials"
    echo ""
    read -p "Have you completed Auth0 setup? (y/n) " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        echo "❌ Please complete Auth0 setup first!"
        exit 1
    fi
fi

# Generate AUTH0_SECRET if not set
if grep -q "AUTH0_SECRET=REPLACE" docker-compose.yml; then
    echo "🔐 Generating AUTH0_SECRET..."
    SECRET=$(openssl rand -hex 32)
    
    # For Mac/BSD
    if [[ "$OSTYPE" == "darwin"* ]]; then
        sed -i '' "s/AUTH0_SECRET=REPLACE_WITH_YOUR_SECRET/AUTH0_SECRET=$SECRET/" docker-compose.yml
    else
        # For Linux
        sed -i "s/AUTH0_SECRET=REPLACE_WITH_YOUR_SECRET/AUTH0_SECRET=$SECRET/" docker-compose.yml
    fi
    
    echo "✅ Generated and saved AUTH0_SECRET"
else
    echo "✅ AUTH0_SECRET already set"
fi

echo ""
echo "✅ Setup complete!"
echo ""
echo "🚀 Run this to start:"
echo "   docker-compose up --build"
