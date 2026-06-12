-- 0. Create DB Chillers
CREATE DATABASE chillersDB;

-- 1. Create the Owner/SuperAdmin Table
CREATE TABLE tblOwner
(
	ownerNum int PRIMARY KEY IDENTITY(1,1),
	LastName varchar(255) NOT NULL,
	FirstName varchar(255) NOT NULL,
	Email varchar(255) NOT NULL,
	Password varchar(255) NOT NULL,
	Postion varchar(255) NOT NULL,
	UNIQUE (Email)

);

-- 2. Create the Chillers Table
CREATE TABLE tblChillers
(
	chillerNum int PRIMARY KEY IDENTITY(1,1),
	LastName varchar(255) NOT NULL,
	FirstName varchar(255) NOT NULL,
	Email varchar(255) NOT NULL,
	Password varchar(255) NOT NULL,
	created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
	UNIQUE (Email)

);

-- 3. Create the Employee's of the investor Table
CREATE TABLE tblInvestEmployee
(
	employeeNum int PRIMARY KEY IDENTITY(1,1),
	LastName varchar(255) NOT NULL,
	FirstName varchar(255) NOT NULL,
	Email varchar(255) NOT NULL,
	Password varchar(255) NOT NULL,
	Salary decimal NOT NULL,
	Postion varchar(255) NOT NULL,
	UNIQUE (Email)
);

-- 4. Create the Investors Table
CREATE TABLE tblInvestors
(
	investNum int PRIMARY KEY IDENTITY(1,1),
	LastName varchar(255) NOT NULL,
	FirstName varchar(255) NOT NULL,
	Email varchar(255) NOT NULL,
	Password varchar(255) NOT NULL,
	UNIQUE (Email)
);

-- 5. Create the Store Table
CREATE TABLE tblStore
(
	storeNum int PRIMARY KEY IDENTITY(1,1),
	investNum int NOT NULL,
	storeName varchar(255) NOT NULL,
	description TEXT
	CONSTRAINT fk_Investor
    FOREIGN KEY (investNum)
    REFERENCES tblInvestors(investNum)
);

-- 6. Create the Products Table
CREATE TABLE tblProducts (
    productNum INT PRIMARY KEY IDENTITY(1,1),
    storeNum INT,
    name VARCHAR(255) NOT NULL,
    description TEXT,
    price DECIMAL(10, 2) NOT NULL,
    stock_quantity INT DEFAULT 0,
    created_at DATETIME2 DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT fk_Store
    FOREIGN KEY (storeNum) 
	REFERENCES tblStore(storeNum) ON DELETE SET NULL
);

-- 7. Create the Orders Table
CREATE TABLE tblOrders (
    orderNum INT PRIMARY KEY IDENTITY(1,1),
    chillerNum INT NOT NULL,
    order_date DATETIME2 DEFAULT CURRENT_TIMESTAMP,
    total_amount DECIMAL(10, 2) NOT NULL,
    status VARCHAR(50) DEFAULT 'Pending', -- e.g., Pending, Shipped, Delivered, Cancelled
    FOREIGN KEY (chillerNum) REFERENCES tblChillers(chillerNum) ON DELETE CASCADE
);

-- 8. Create the Order Items Table (The bridge between Orders and Products)
CREATE TABLE tbltems (
    itenNum INT PRIMARY KEY IDENTITY(1,1),
    orderNum INT NOT NULL,
    productNum INT NOT NULL,
    quantity INT NOT NULL,
    price_at_purchase DECIMAL(10, 2) NOT NULL, -- Crucial: Locks in the price in case it changes later
    FOREIGN KEY (orderNum) REFERENCES tblOrders(orderNum) ON DELETE CASCADE,
    FOREIGN KEY (productNum) REFERENCES tblProducts(productNum) ON DELETE NO ACTION
);
