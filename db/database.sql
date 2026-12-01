
DROP SCHEMA public CASCADE;
CREATE SCHEMA public;
GRANT ALL ON SCHEMA public TO public;

CREATE TABLE Users
(
    user_id UUID PRIMARY KEY DEFAULT uuidv4(),
    username TEXT NOT NULL,
    password TEXT NOT NULL
);

CREATE TABLE Account
(
    account_id UUID PRIMARY KEY DEFAULT uuidv4(),
    user_id UUID REFERENCES Users (user_id),
    name TEXT NOT NULL,
    balance NUMERIC NOT NULL DEFAULT 0
);

CREATE TABLE Movements
(
    movement_id UUID PRIMARY KEY DEFAULT uuidv7(),
    account_id UUID REFERENCES Account (account_id),
    amount NUMERIC NOT NULL,
    created_at TIMESTAMPZ NOT NULL DEFAULT NOW()
);
    
CREATE TABLE Chats
(
    chat_id UUID PRIMARY KEY DEFAULT uuidv7(),
    account_id UUID REFERENCES Account (account_id)
);

CREATE TABLE ChatMembers
(
    chat_id UUID REFERENCES Chats (chat_id),
    user_id UUID REFERENCES Users (user_id),
    PRIMARY KEY (chat_id, user_id)    
);

CREATE TABLE Messages
(
    message_id UUID PRIMARY KEY DEFAULT uuidv7(),
    member_id UUID UUID REFERENCES ChatMembers (member_id),
    content TEXT,
    created_at TIMESTAMPZ NOT NULL DEFAULT NOW()
);