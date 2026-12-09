using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    public class CustomerRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public CustomerRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // READ: the directory, A to Z. branchId null = every branch. archived true = archived customers only.
        public List<Customer> GetAll(int? branchId, bool archived = false)
        {
            IQueryable<Customer> query = _ctx.Customers
                .AsNoTracking()
                .Include(c => c.Branch)
                .Include(c => c.Manager)
                .Where(c => c.IsArchived == archived);

            if (branchId != null)
                query = query.Where(c => c.BranchId == branchId);

            return query
                .OrderBy(c => c.Name)
                .ToList();
        }

        // For the customer dropdown on the interaction screens.
        // Feedback and complaints come from customers only, so Prospects are left out for them.
        public List<CustomerOptionDto> GetOptions(bool includeProspects, int? branchId)
        {
            IQueryable<Customer> query = _ctx.Customers.AsNoTracking().Where(c => !c.IsArchived);

            if (!includeProspects)
                query = query.Where(c => c.Status != CustomerStatus.Prospect);

            if (branchId != null)
                query = query.Where(c => c.BranchId == branchId);

            return query
                .OrderBy(c => c.Name)
                .Select(c => new CustomerOptionDto { Id = c.CustomerId, Name = c.Name })
                .ToList();
        }

        // Tracked, so changes are saved by Save()
        public Customer? Find(int customerId)
        {
            return _ctx.Customers.Find(customerId);
        }

        // CREATE
        public int Add(Customer customer)
        {
            _ctx.Customers.Add(customer);
            _ctx.SaveChanges();
            return customer.CustomerId;
        }

        // UPDATE: saves the changes made to a record returned by Find()
        public void Save()
        {
            _ctx.SaveChanges();
        }

        // DELETE
        public void Remove(Customer customer)
        {
            _ctx.Customers.Remove(customer);
            _ctx.SaveChanges();
        }

        // True when the customer has interactions, a retainer or a contract, so it can't be deleted
        public bool HasHistory(int customerId)
        {
            return _ctx.CustomerInteractions.Any(i => i.CustomerId == customerId)
                || _ctx.Retainers.Any(r => r.CustomerId == customerId)
                || _ctx.Contracts.Any(c => c.CustomerId == customerId)
                || _ctx.ContentRequests.Any(r => r.CustomerId == customerId);
        }

        // Tier name of each customer's Active retainer, for the Retainer tier column
        public Dictionary<int, string> GetActiveTierNames()
        {
            var rows = _ctx.Retainers
                .AsNoTracking()
                .Where(r => r.Status == RetainerStatus.Active && !r.IsArchived)
                .Select(r => new { r.CustomerId, TierName = r.Tier!.Name })
                .ToList();

            var result = new Dictionary<int, string>();
            foreach (var row in rows) result[row.CustomerId] = row.TierName;
            return result;
        }

        // Expiry of each customer's Active contract, for the Contract expiry column
        public Dictionary<int, System.DateTime> GetContractExpiries()
        {
            var rows = _ctx.Contracts
                .AsNoTracking()
                .Where(c => c.Status == ContractStatus.Active && !c.IsArchived)
                .Select(c => new { c.CustomerId, c.ExpiryDate })
                .ToList();

            var result = new Dictionary<int, System.DateTime>();
            foreach (var row in rows)
            {
                if (!result.ContainsKey(row.CustomerId) || row.ExpiryDate > result[row.CustomerId])
                    result[row.CustomerId] = row.ExpiryDate;
            }
            return result;
        }

        // Active managers for the Manager dropdown
        public List<Employee> GetManagers(int? branchId)
        {
            IQueryable<Employee> query = _ctx.Employees
                .AsNoTracking()
                .Where(e => e.Role == Role.Manager && e.IsActive);

            if (branchId != null)
                query = query.Where(e => e.BranchId == branchId);

            return query
                .OrderBy(e => e.FullName)
                .ToList();
        }

        public Employee? FindEmployee(int employeeId)
        {
            return _ctx.Employees.AsNoTracking().FirstOrDefault(e => e.EmployeeId == employeeId);
        }
    }
}