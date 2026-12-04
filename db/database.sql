DROP SCHEMA public CASCADE;
CREATE SCHEMA public;
GRANT
    ALL
    ON SCHEMA public TO public;

CREATE TABLE Users
(
    user_id  UUID PRIMARY KEY DEFAULT uuidv4(),
    username TEXT UNIQUE NOT NULL,
    password TEXT        NOT NULL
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

CREATE TABLE PassTokens
(
    token_id UUID PRIMARY KEY DEFAULT uuidv4(),
    user_id  UUID REFERENCES Users (user_id),
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW()
);


CREATE FUNCTION logIn(_username TEXT, _password TEXT)
    RETURNS PassTokens AS
$$
DECLARE
    _user UUID;
    pass_token PassTokens := NULL;
BEGIN
    SELECT user_id INTO _user FROM Users WHERE username = _username AND password = _password;

    IF _user IS NULL THEN
        RETURN NULL;
    ELSE
        INSERT INTO PassTokens (user_id) VALUES (_user) RETURNING * INTO pass_token;
        RETURN pass_token;
    END IF; 
END;
$$ LANGUAGE plpgsql;

CREATE FUNCTION createDefaultAccount()
    RETURNS TRIGGER AS
$$
BEGIN
    INSERT INTO Accounts (user_id, name)
    VALUES (NEW.user_id, 'Default');

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;
CREATE TRIGGER triggerCreateDefaultAccount
    AFTER INSERT
    ON Users
    FOR EACH ROW
EXECUTE FUNCTION createDefaultAccount();

CREATE FUNCTION updateAccountBalance()
    RETURNS TRIGGER AS
$$
BEGIN
    IF TG_OP = 'INSERT' THEN
        UPDATE Accounts
        SET balance = balance + NEW.amount
        WHERE account_id = NEW.account_id;
        RETURN NEW;

    ELSIF TG_OP = 'DELETE' THEN
        UPDATE Accounts
        SET balance = balance - OLD.amount
        WHERE account_id = OLD.account_id;
        RETURN OLD;

    ELSIF TG_OP = 'UPDATE' THEN
        UPDATE Accounts
        SET balance = balance + NEW.amount - OLD.amount
        WHERE account_id = OLD.account_id;
    END IF;
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER triggerUpdateAccountBalance
    AFTER INSERT OR UPDATE OR DELETE
    ON Movements
    FOR EACH ROW
EXECUTE FUNCTION updateAccountBalance();


CREATE FUNCTION createAccountChat()
    RETURNS TRIGGER AS
$$
DECLARE
    chat UUID;
BEGIN
    INSERT INTO Chats (account_id)
    VALUES (NEW.account_id)
    RETURNING chat_id into chat;

    INSERT INTO ChatMembers (chat_id, user_id)
    VALUES (chat, NEW.user_id);

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;
CREATE TRIGGER triggerCreateAccountChat
    AFTER INSERT
    ON Accounts
    FOR EACH ROW
EXECUTE FUNCTION createAccountChat();

INSERT INTO Users (username, password)
VALUES ('admin', 'admin'),
       ('user', '12345678'),
       ('juan_perez', '12345678'),
       ('paco', 'password');

INSERT INTO Accounts (name, user_id)
VALUES ('Ahorros', (SELECT user_id FROM Users WHERE username = 'paco'));

INSERT INTO Movements (amount, account_id)
VALUES (9999, (SELECT account_id
               FROM Accounts
               WHERE user_id = (SELECT user_id FROM Users WHERE username = 'admin')
                 AND name = 'Default')),
       (-100, (SELECT account_id
               FROM Accounts
               WHERE user_id = (SELECT user_id FROM Users WHERE username = 'user')
                 AND name = 'Default')),
       (100, (SELECT account_id
              FROM Accounts
              WHERE user_id = (SELECT user_id FROM Users WHERE username = 'juan_perez')
                AND name = 'Default')),
       (200, (SELECT account_id
              FROM Accounts
              WHERE user_id = (SELECT user_id FROM Users WHERE username = 'paco')
                AND name = 'Default')),
       (3000, (SELECT account_id
               FROM Accounts
               WHERE user_id = (SELECT user_id FROM Users WHERE username = 'paco')
                 AND name = 'Ahorros'));

-- Chat is inserted automatically
-- Also default member is added

INSERT INTO Messages (content, user_id, chat_id)
SELECT 'Hello, World!',
       u.user_id,
       c.chat_id
FROM Users u
         JOIN Accounts a ON a.user_id = u.user_id
         JOIN Chats c ON c.account_id = a.account_id
WHERE u.username = 'paco'
  AND a.name = 'Personal';