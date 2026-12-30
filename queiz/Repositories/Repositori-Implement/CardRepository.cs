using Dapper;
using queiz.DATA;
using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Repositori_Implement
{
    public class CardRepository : ICardRepository
    {
        protected readonly SqlConnectionFactory _connectionFactory;
        public CardRepository(SqlConnectionFactory connectionFactory) => _connectionFactory = connectionFactory;

        public void Add(Card card)
        {
            using var con = _connectionFactory.CreateConnection();

            var sql = @"INSERT INTO Card
                        (CardNumber,HolderName,Balance,IsActive,Password,FailedPasswordAttempts)
                           VALUES
                           (@CardNumber,@HolderName,@Balance,@IsActive,@Password,@FailedPasswordAttempts)";
            con.Execute(sql, card);


        }

        public int Delete(string cardNumber)
        {
            using var connection = _connectionFactory.CreateConnection();

            string sql = @"
              DELETE FROM Cards
               WHERE CardNumber = @CardNumber";

            return connection.Execute(sql, new { CardNumber = cardNumber });
        }

        public List<Card> GetAll()
        {
            using var con = _connectionFactory.CreateConnection();
            var sql = "SELECT * FROM Card";
            return con.Query<Card>(sql).ToList();
        }

        public Card GetByCardNumber(string cardNumber)
        {
            using var con = _connectionFactory.CreateConnection();
            var sql = @"
                         SELECT * FROM Card as C
                          WHERE C.CardNumber=@CardNumber";
            return con.QueryFirstOrDefault<Card>(sql, new { CardNumber = cardNumber });

        }

        public int Update(Card card)
        {
            using var con = _connectionFactory.CreateConnection();
            string sql = @"

 UPDATE Card

 SET

 HolderName = @HolderName,

 Balance = @Balance,

 IsActive = @IsActive,

 Password = @Password,

 FailedPasswordAttempts = @FailedPasswordAttempts

 WHERE CardNumber = @CardNumber

 ";

            return con.Execute(sql, card);
        }
    }
}
