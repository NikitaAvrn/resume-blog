using System;
using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public class SkillDAL: ISkillDAL
	{
        public async Task<int?> AddProfileSkill(ProfileSkillModel model)
        {
            string sql = @"
                INSERT INTO ProfileSkill (ProfileId, SkillId, Level)
                VALUES (@ProfileId, @SkillId, @Level) RETURNING ProfileSkillId;";
            var result = await DbHelper.ExecuteAsync(sql, new { ProfileId = model.ProfileId, SkillId = model.SkillId, Level = model.Level });
            return result;
        }

        public async Task<int?> Create(string model)
        {
            string sql = @"
                INSERT INTO Skill (SkillName)
                VALUES (@Skillname) RETURNING SkillId;";
            var result = await DbHelper.ExecuteAsync(sql, new { Skillname = model });
            return result;
        }

        public async Task<SkillModel> Get(string skillname)
        {
            string sql = @"
                SELECT SkillId, SkillName
                FROM Skill
                WHERE SkillName = @Skillname
                LIMIT 1";
            return await DbHelper.QuerySingleAsync<SkillModel>(sql, new { Skillname = skillname }) ?? new SkillModel();
        }

        public async Task<IEnumerable<ProfileSkillModel>> GetProfileSkills(int profileId)
        {
            string sql = @"
                SELECT ProfileSkill.ProfileId, ProfileSkill.SkillId, Skill.SkillName, ProfileSkill.Level, ProfileSkill.ProfileSkillId
                FROM ProfileSkill
                INNER JOIN Skill ON Skill.SkillId = ProfileSkill.SkillId
                WHERE ProfileId = @id";
            return await DbHelper.QueryAsync<ProfileSkillModel>(sql, new { id = profileId });
        }

        public async Task<IEnumerable<SkillModel>?> Search(int top, string skillname)
        {
            string sql = @"
                SELECT SkillId, SkillName
                FROM Skill
                WHERE SkillName ILIKE @Skillname
                LIMIT @Top";
            return await DbHelper.QueryAsync<SkillModel>(sql, new { Skillname = $"%{skillname}%", Top = top });
        }
    }
}

