using JobFinder.Entities.Admininstation.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobFinder.Data.Db
{
    public class DataBuilder
    {
        private ModelBuilder _modelBuilder;
        #region Constructor
        public DataBuilder(ModelBuilder modelBuilder)
        {
            _modelBuilder = modelBuilder;
        }
        #endregion

        #region Methods
        public void Build()
        {
           this.SetupRoleData();
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Configure the initial data for the DbRole entity. This method seeds the database with predefined roles that can be used for user management and authorization purposes. Each role has a unique Id, a Name that identifies the role, and a Description that provides additional information about the role's purpose and responsibilities within the system.
        /// </summary>
        private void SetupRoleData()
        {
            this._modelBuilder.Entity<DbRole>().HasData(
                new DbRole
                {
                    Id = 1,
                    Name = "Employee",
                    Description = "This role is for employees who are looking for jobs."
                },
                new DbRole
                {
                    Id = 2,
                    Name = "Job Seeker",
                    Description = "This role is for job seekers who are looking for jobs."
                } ,
                new DbRole
                {
                    Id = 3,
                    Name = "SuperAdmin",
                    Description = "This role is for SuperAdmin who can manage the system and all the data"
                },
                new DbRole
                {
                    Id = 4,
                    Name = "Admin",
                    Description = "This role is for Admin whe can manage the system"
                }
            );
        }
        #endregion
    }
}
