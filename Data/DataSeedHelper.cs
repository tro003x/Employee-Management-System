namespace EMS.Data
{
    public class DataSeedHelper
    {
        private readonly AppDbContext dbContext;
        public DataSeedHelper(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        
            public void InsertData()        
        {
            if(!dbContext.Employees.Any())
            {
                dbContext.Employees.Add(
                    new Entity.Employee
                    {
                        Name = "John Doe",
                        //Id = 1,
                    });
                dbContext.Employees.Add(
                    new Entity.Employee
                    {
                        Name = "Jane Smith",
                        //Id = 2,
                    });
            }
            dbContext.SaveChanges();
        }   
    }
}
