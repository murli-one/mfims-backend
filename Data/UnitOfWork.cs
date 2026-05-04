using Data.Entities;
using Data.Repositories;

namespace Data
{
    public class UnitOfWork
    {

        private readonly MfimsDbContext _context;

        public IGenericRepository<User> Users { get; }
        public IGenericRepository<Role> Roles { get; }
        public IGenericRepository<Taxpayer> Taxpayers { get; }
        public IGenericRepository<Invoice> Invoices { get; }
        public IGenericRepository<Payment> Payments { get; }
        public IGenericRepository<UserRole> UserRoles { get; }
        public IGenericRepository<Municipality> Municipalities { get; }

        public UnitOfWork(MfimsDbContext context)
        {
            _context = context;

            Users = new GenericRepository<User>(_context);  
            Roles = new GenericRepository<Role>(_context);
            Taxpayers = new GenericRepository<Taxpayer>(_context);
            Invoices = new GenericRepository<Invoice>(_context);
            Payments = new GenericRepository<Payment>(_context);
            UserRoles = new GenericRepository<UserRole>(_context);
            Municipalities = new GenericRepository<Municipality>(_context);

        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }


    }
}
