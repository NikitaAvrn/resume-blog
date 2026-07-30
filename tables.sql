CREATE TABLE IF NOT EXISTS AppUser(
	UserId serial primary key,
	Email varchar(50),
	Password varchar(100),
	Salt varchar(50),
	FirstName varchar(50),
	LastName varchar(50),
	ProfileImage varchar(200),
	Status int
);

CREATE TABLE IF NOT EXISTS UserSecurity(
	UserSecurityId serial primary key,
	UserId int,
	VerificationCode varchar(50)
);

CREATE TABLE IF NOT EXISTS Profile(
	ProfileId serial primary key,
	UserId int,
	ProfileName varchar(50),
	FirstName varchar(50),
	LastName varchar(50),
	ProfileImage  varchar(200)
);

ALTER TABLE Profile ADD IF NOT EXISTS ProfileStatus INT NOT NULL DEFAULT 0;

CREATE TABLE IF NOT EXISTS EmailQueue(
	EmailQueueId serial primary key,
	EmailTo varchar(200),
	EmailFrom varchar(200),
	EmailSubject varchar(200),
	EmailBody text,
	Created time,
	ProcessingId varchar(100),
	Retry int
);

CREATE TABLE IF NOT EXISTS DbSession(
	DbSessionId uuid primary key,
	SessionData text,
	Created timestamp,
	LastAccess timestamp,
	UserId int
);

CREATE TABLE IF NOT EXISTS UserToken(
	UserTokenId uuid primary key,
	UserId int,
	Created timestamp
);

CREATE TABLE IF NOT EXISTS Skill(
	SkillId serial primary key,
	SkillName varchar(64)
);

CREATE TABLE IF NOT EXISTS ProfileSkill(
	ProfileSkillId serial primary key,
	ProfileId int,
	SkillId int,
	Level int
);

CREATE TABLE IF NOT EXISTS Post(
	PostId serial primary key,
	UserId int,
	UniqueId varchar(250),
	Title varchar(250),
	Intro varchar(250),
	Created timestamp,
	Modified timestamp,
	Status int
);

CREATE TABLE IF NOT EXISTS PostContent(
	PostContentId serial primary key,
	PostId int,
	ContentItemType int,
	Value text
);

CREATE INDEX IF NOT EXISTS IX_Post_UserId ON Post (UserId);
CREATE INDEX IF NOT EXISTS IX_PostContent_PostId ON Post (PostId);

CREATE INDEX IF NOT EXISTS IX_ProfileSkill_ProfileId ON ProfileSkill(ProfileId);

CREATE INDEX IF NOT EXISTS IX_AppUser_Email ON AppUser(Email);