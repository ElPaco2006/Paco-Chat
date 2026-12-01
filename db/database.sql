DROP SCHEMA public CASCADE;
CREATE SCHEMA public;
GRANT
ALL
ON SCHEMA public TO public;

CREATE TABLE Users
(
    user_id  UUID PRIMARY KEY DEFAULT uuidv4(),
    username TEXT NOT NULL,
    password TEXT NOT NULL
);

CREATE TABLE Accounts
(
    account_id UUID PRIMARY KEY DEFAULT uuidv4(),
    user_id    UUID REFERENCES Users (user_id),
    name       TEXT    NOT NULL,
    balance    NUMERIC NOT NULL DEFAULT 0
);

CREATE TABLE Movements
(
    movement_id UUID PRIMARY KEY                  DEFAULT uuidv7(),
    account_id  UUID REFERENCES Accounts (account_id),
    amount      NUMERIC                  NOT NULL,
    created_at  TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW()
);

CREATE TABLE Chats
(
    chat_id    UUID PRIMARY KEY DEFAULT uuidv7(),
    account_id UUID REFERENCES Accounts (account_id)
);

CREATE TABLE ChatMembers
(
    chat_id UUID REFERENCES Chats (chat_id),
    user_id UUID REFERENCES Users (user_id),
    PRIMARY KEY (chat_id, user_id)
);

CREATE TABLE Messages
(
    message_id UUID PRIMARY KEY                  DEFAULT uuidv7(),
    chat_id    UUID                     NOT NULL,
    user_id    UUID                     NOT NULL,
    content    TEXT,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),

    FOREIGN KEY (chat_id, user_id) REFERENCES ChatMembers (chat_id, user_id)
);



INSERT INTO Users (username, password)
VALUES ('admin', 'admin'),
       ('user', '12345678'),
       ('juan_perez', '12345678'),
       ('paco', 'password');

INSERT INTO Accounts (name, user_id)
VALUES ('Personal', (SELECT user_id FROM Users WHERE username = 'admin')),
       ('Personal', (SELECT user_id FROM Users WHERE username = 'user')),
       ('Personal', (SELECT user_id FROM Users WHERE username = 'juan_perez')),
       ('Personal', (SELECT user_id FROM Users WHERE username = 'paco')),
       ('Ahorros', (SELECT user_id FROM Users WHERE username = 'paco'));

INSERT INTO Movements (amount, account_id)
VALUES (9999, (SELECT account_id FROM Accounts WHERE user_id = (SELECT user_id FROM Users WHERE username = 'admin') AND name = 'Personal')),
       (-100, (SELECT account_id FROM Accounts WHERE user_id = (SELECT user_id FROM Users WHERE username = 'user') AND name = 'Personal')),
       (100, (SELECT account_id FROM Accounts WHERE user_id = (SELECT user_id FROM Users WHERE username = 'juan_perez') AND name = 'Personal')),
       (200, (SELECT account_id FROM Accounts WHERE user_id = (SELECT user_id FROM Users WHERE username = 'paco') AND name = 'Personal')),
       (3000, (SELECT account_id FROM Accounts WHERE user_id = (SELECT user_id FROM Users WHERE username = 'paco') AND name = 'Ahorros'));

-- Chat is inserted automatically
-- Also default member is added