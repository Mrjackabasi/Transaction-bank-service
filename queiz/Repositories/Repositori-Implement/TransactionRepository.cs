using Dapper;
using Microsoft.Data.SqlClient;
using queiz.DATA;
using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace queiz.Repositories.Repositori_Implement
{
    public class TransactionRepository : ITransactionRepository
    {

        private readonly SqlConnectionFactory _sqlConnectionFactory;

        public TransactionRepository(SqlConnectionFactory sqlConnection)
                {
                    
            _sqlConnectionFactory = sqlConnection;
                }
        public void Add(TransAction transaction)
        {
            using var con= _sqlConnectionFactory.CreateConnection();

            var sql = @"INSERT INTO [TransAction]
                        (TransactionId,SourceCardNumber,DestinationCardNumber,Amount,TransactionDate,IsSuccessful)
                           VALUES
                           (@TransactionId,@SourceCardNumber,@DestinationCardNumber,@Amount,@TransactionDate,@IsSuccessful)";
            con.Execute(sql, transaction);
        }

        public List<TransAction> GetAll()
        {
            using var con = _sqlConnectionFactory.CreateConnection();
            var sql = "SELECT * FROM [TransAction]";
            return con.Query<TransAction>(sql).ToList();
        }

        public List<TransAction> GetByCardNumber(string cardNumber)
        {
            using var con = _sqlConnectionFactory.CreateConnection();
            var sql = @"SELECT * FROM [TransAction] AS T
                        WHERE T.SourceCardNumber=@CardNumber OR T.DestinationCardNumber=@CardNumber";
            return con.Query<TransAction>(sql, new { CardNumber = cardNumber }).ToList();
        }

        public TransAction GetById(Guid transactionId)
        {
            using var con = _sqlConnectionFactory.CreateConnection();
            var sql = @"SELECT * FROM [TransAction] AS T
                        WHERE T.TransactionId=@TransactionId
                      ";
            return con.QueryFirstOrDefault<TransAction>(sql, new { TransactionId = transactionId });
        }

        public decimal GetDailyTransferredAmount(string cardNumber, DateTime date)
        {
            using var con = _sqlConnectionFactory.CreateConnection();



            var sql = @"

 SELECT ISNULL(SUM(Amount), 0)

 FROM [TransAction]

 WHERE SourceCardNumber = @CardNumber

 AND IsSuccessful = 1

 AND TransactionDate >= @StartDate

 AND TransactionDate < @EndDate

 ";



            return con.QuerySingle<decimal>(

            sql,

            new

            {

                CardNumber = cardNumber,

                StartDate = date.Date,

                EndDate = date.Date.AddDays(1)

            });
        }
    }
}
