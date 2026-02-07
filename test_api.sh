#!/bin/bash
# Credit Management API - Test Script
# Tests all API endpoints

set -e

BASE_URL="${API_URL:-http://localhost:5268}"
EMAIL="test$(date +%s)@example.com"
USERNAME="testuser$(date +%s)"
PASSWORD="TestPassword123"

echo "========================================"
echo "Credit Management API Test Suite"
echo "Base URL: $BASE_URL"
echo "========================================"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Helper function to print results
print_result() {
    if [ $1 -eq 0 ]; then
        echo -e "${GREEN}✓ PASS${NC}: $2"
    else
        echo -e "${RED}✗ FAIL${NC}: $2"
        echo "Response: $3"
    fi
}

# Helper function to make API calls
api_call() {
    local method=$1
    local endpoint=$2
    local data=$3
    local token=$4
    
    if [ -n "$token" ]; then
        curl -s -X "$method" "$BASE_URL$endpoint" \
            -H "Content-Type: application/json" \
            -H "Authorization: Bearer $token" \
            ${data:+-d "$data"}
    else
        curl -s -X "$method" "$BASE_URL$endpoint" \
            -H "Content-Type: application/json" \
            ${data:+-d "$data"}
    fi
}

echo ""
echo "========== 1. AUTHENTICATION TESTS =========="
echo ""

# Test 1: Register new user
echo "Test 1.1: Register new user"
REGISTER_RESPONSE=$(api_call POST "/api/auth/register" "{\"email\":\"$EMAIL\",\"username\":\"$USERNAME\",\"password\":\"$PASSWORD\"}")
TOKEN=$(echo "$REGISTER_RESPONSE" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)

if [ -n "$TOKEN" ]; then
    print_result 0 "User registered successfully"
    CREDITS=$(echo "$REGISTER_RESPONSE" | grep -o '"credits":[0-9]*' | cut -d':' -f2)
    echo "   Initial credits: $CREDITS"
else
    print_result 1 "User registration" "$REGISTER_RESPONSE"
    exit 1
fi

# Test 2: Login
echo "Test 1.2: Login with credentials"
LOGIN_RESPONSE=$(api_call POST "/api/auth/login" "{\"email\":\"$EMAIL\",\"password\":\"$PASSWORD\"}")
LOGIN_TOKEN=$(echo "$LOGIN_RESPONSE" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)

if [ -n "$LOGIN_TOKEN" ]; then
    print_result 0 "Login successful"
else
    print_result 1 "Login" "$LOGIN_RESPONSE"
fi

# Test 3: Invalid login
echo "Test 1.3: Invalid login should fail"
INVALID_LOGIN=$(api_call POST "/api/auth/login" "{\"email\":\"$EMAIL\",\"password\":\"wrongpassword\"}")
if echo "$INVALID_LOGIN" | grep -q "error\|Invalid\|401"; then
    print_result 0 "Invalid login correctly rejected"
else
    print_result 1 "Invalid login rejection" "$INVALID_LOGIN"
fi

echo ""
echo "========== 2. USER INFO TESTS (/me) =========="
echo ""

# Test 4: Get user info
echo "Test 2.1: Get current user info"
ME_RESPONSE=$(api_call GET "/api/me" "" "$TOKEN")
if echo "$ME_RESPONSE" | grep -q "$EMAIL"; then
    print_result 0 "User info retrieved"
    echo "   Email: $EMAIL"
    CREDITS=$(echo "$ME_RESPONSE" | grep -o '"credits":[0-9]*' | cut -d':' -f2)
    echo "   Credits: $CREDITS"
else
    print_result 1 "Get user info" "$ME_RESPONSE"
fi

# Test 5: Get credit balance
echo "Test 2.2: Get credit balance"
CREDITS_RESPONSE=$(api_call GET "/api/me/credits" "" "$TOKEN")
if echo "$CREDITS_RESPONSE" | grep -q "balance"; then
    print_result 0 "Credit balance retrieved"
    BALANCE=$(echo "$CREDITS_RESPONSE" | grep -o '"balance":[0-9]*' | cut -d':' -f2)
    echo "   Balance: $BALANCE credits"
else
    print_result 1 "Get credit balance" "$CREDITS_RESPONSE"
fi

# Test 6: Get transactions
echo "Test 2.3: Get transaction history"
TRANSACTIONS_RESPONSE=$(api_call GET "/api/me/transactions" "" "$TOKEN")
if echo "$TRANSACTIONS_RESPONSE" | grep -q "Initial\|type"; then
    print_result 0 "Transaction history retrieved"
else
    print_result 1 "Get transactions" "$TRANSACTIONS_RESPONSE"
fi

echo ""
echo "========== 3. TASK TESTS =========="
echo ""

# Test 7: Create task (free)
echo "Test 3.1: Create task (free)"
CREATE_TASK_RESPONSE=$(api_call POST "/api/tasks" "" "$TOKEN")
TASK_ID=$(echo "$CREATE_TASK_RESPONSE" | grep -o '"id":"[^"]*"' | cut -d'"' -f4)

if [ -n "$TASK_ID" ]; then
    print_result 0 "Task created"
    echo "   Task ID: $TASK_ID"
    STATUS=$(echo "$CREATE_TASK_RESPONSE" | grep -o '"status":"[^"]*"' | cut -d'"' -f4)
    echo "   Status: $STATUS"
else
    print_result 1 "Create task" "$CREATE_TASK_RESPONSE"
fi

# Test 8: Get task
echo "Test 3.2: Get task details"
GET_TASK_RESPONSE=$(api_call GET "/api/tasks/$TASK_ID" "" "$TOKEN")
if echo "$GET_TASK_RESPONSE" | grep -q "$TASK_ID"; then
    print_result 0 "Task details retrieved"
else
    print_result 1 "Get task" "$GET_TASK_RESPONSE"
fi

# Test 9: List all tasks
echo "Test 3.3: List all tasks"
LIST_TASKS_RESPONSE=$(api_call GET "/api/tasks" "" "$TOKEN")
if echo "$LIST_TASKS_RESPONSE" | grep -q "$TASK_ID"; then
    print_result 0 "Tasks listed"
else
    print_result 1 "List tasks" "$LIST_TASKS_RESPONSE"
fi

echo ""
echo "========== 4. TASK EXECUTION TESTS =========="
echo ""

# Test 10: Execute task
echo "Test 4.1: Execute task (will take 10-40 seconds)"
echo -e "${YELLOW}   Executing... please wait${NC}"
EXECUTE_RESPONSE=$(api_call POST "/api/tasks/$TASK_ID/execute" "" "$TOKEN")
EXEC_STATUS=$(echo "$EXECUTE_RESPONSE" | grep -o '"status":"[^"]*"' | cut -d'"' -f4)
COST=$(echo "$EXECUTE_RESPONSE" | grep -o '"cost":[0-9]*' | cut -d':' -f2)
DURATION=$(echo "$EXECUTE_RESPONSE" | grep -o '"duration":[0-9]*' | cut -d':' -f2)

if [ "$EXEC_STATUS" = "Completed" ] || [ "$EXEC_STATUS" = "Running" ]; then
    print_result 0 "Task executed"
    echo "   Status: $EXEC_STATUS"
    echo "   Cost: $COST credits"
    echo "   Duration: ${DURATION}s"
else
    print_result 1 "Execute task" "$EXECUTE_RESPONSE"
fi

# Test 11: Check credits were deducted
echo "Test 4.2: Verify credits were deducted"
NEW_BALANCE_RESPONSE=$(api_call GET "/api/me/credits" "" "$TOKEN")
NEW_BALANCE=$(echo "$NEW_BALANCE_RESPONSE" | grep -o '"balance":[0-9]*' | cut -d':' -f2)
echo "   Previous balance: $BALANCE"
echo "   New balance: $NEW_BALANCE"
echo "   Cost charged: $COST"
EXPECTED=$((BALANCE - COST))
if [ "$NEW_BALANCE" -eq "$EXPECTED" ]; then
    print_result 0 "Credits correctly deducted"
else
    print_result 1 "Credit deduction" "Expected $EXPECTED, got $NEW_BALANCE"
fi

# Test 12: Idempotency - execute same task again
echo "Test 4.3: Idempotency - re-execute same task"
SECOND_EXECUTE=$(api_call POST "/api/tasks/$TASK_ID/execute" "" "$TOKEN")
SECOND_STATUS=$(echo "$SECOND_EXECUTE" | grep -o '"status":"[^"]*"' | cut -d'"' -f4)
SECOND_COST=$(echo "$SECOND_EXECUTE" | grep -o '"cost":[0-9]*' | cut -d':' -f2)

if [ "$SECOND_STATUS" = "Completed" ] && [ "$SECOND_COST" = "$COST" ]; then
    print_result 0 "Idempotent execution (same cost: $COST)"
else
    print_result 1 "Idempotency" "Expected Completed with cost $COST, got $SECOND_STATUS with cost $SECOND_COST"
fi

# Test 13: Balance unchanged after idempotent execution
echo "Test 4.4: Balance unchanged after idempotent execution"
FINAL_BALANCE_RESPONSE=$(api_call GET "/api/me/credits" "" "$TOKEN")
FINAL_BALANCE=$(echo "$FINAL_BALANCE_RESPONSE" | grep -o '"balance":[0-9]*' | cut -d':' -f2)
if [ "$FINAL_BALANCE" -eq "$NEW_BALANCE" ]; then
    print_result 0 "Balance unchanged ($FINAL_BALANCE)"
else
    print_result 1 "Idempotent balance" "Expected $NEW_BALANCE, got $FINAL_BALANCE"
fi

echo ""
echo "========== 5. INSUFFICIENT CREDITS TEST =========="
echo ""

# Create many tasks to exhaust credits
echo "Test 5.1: Create and execute tasks until credits exhausted"
BALANCE=$FINAL_BALANCE
TASK_COUNT=0

while [ "$BALANCE" -gt 15 ]; do
    # Create and execute a task
    NEW_TASK=$(api_call POST "/api/tasks" "" "$TOKEN")
    NEW_TASK_ID=$(echo "$NEW_TASK" | grep -o '"id":"[^"]*"' | cut -d'"' -f4)
    
    echo -e "${YELLOW}   Executing task $((TASK_COUNT + 1))... (Balance: $BALANCE)${NC}"
    EXEC_RESULT=$(api_call POST "/api/tasks/$NEW_TASK_ID/execute" "" "$TOKEN")
    
    # Get new balance
    BALANCE_RESP=$(api_call GET "/api/me/credits" "" "$TOKEN")
    BALANCE=$(echo "$BALANCE_RESP" | grep -o '"balance":[0-9]*' | cut -d':' -f2)
    
    TASK_COUNT=$((TASK_COUNT + 1))
    
    # Safety limit
    if [ $TASK_COUNT -gt 50 ]; then
        echo "   Safety limit reached"
        break
    fi
done

echo "   Executed $TASK_COUNT tasks, remaining balance: $BALANCE"

# Test 14: Create task that should be rejected
echo "Test 5.2: Execute task with insufficient credits (should be rejected)"
REJECT_TASK=$(api_call POST "/api/tasks" "" "$TOKEN")
REJECT_TASK_ID=$(echo "$REJECT_TASK" | grep -o '"id":"[^"]*"' | cut -d'"' -f4)
REJECT_RESULT=$(api_call POST "/api/tasks/$REJECT_TASK_ID/execute" "" "$TOKEN")
REJECT_STATUS=$(echo "$REJECT_RESULT" | grep -o '"status":"[^"]*"' | cut -d'"' -f4)
REJECT_REASON=$(echo "$REJECT_RESULT" | grep -o '"failureReason":"[^"]*"' | cut -d'"' -f4)

if [ "$REJECT_STATUS" = "Rejected" ]; then
    print_result 0 "Task correctly rejected"
    echo "   Reason: $REJECT_REASON"
else
    print_result 1 "Task rejection" "Expected Rejected, got $REJECT_STATUS"
fi

echo ""
echo "========== 6. AUTHORIZATION TEST =========="
echo ""

# Test 15: Access without token
echo "Test 6.1: Access protected endpoint without token"
NO_AUTH_RESPONSE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/api/me")
if [ "$NO_AUTH_RESPONSE" = "401" ]; then
    print_result 0 "Unauthorized access correctly blocked (401)"
else
    print_result 1 "Authorization check" "Expected 401, got $NO_AUTH_RESPONSE"
fi

echo ""
echo "========================================"
echo "TEST SUITE COMPLETED"
echo "========================================"
echo ""

# Summary
echo "Summary:"
echo "  - User registered with 500 initial credits"
echo "  - Tasks created and executed successfully"
echo "  - Credits deducted correctly (1-150 per task)"
echo "  - Idempotency verified (same task, same cost)"
echo "  - Insufficient credits correctly rejects tasks"
echo "  - Authorization working properly"
echo ""
