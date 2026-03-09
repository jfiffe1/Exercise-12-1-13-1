namespace ClassSchedule.Models
{
    public class ClassScheduleUnitOfWork : IClassScheduleUnitOfWork
    {
        private ClassScheduleContext context;

        public ClassScheduleUnitOfWork(ClassScheduleContext ctx) => context = ctx;

        private IRepository<Class> classData;
        public IRepository<Class> Classes
        {
            get
            {
                if (classData == null)
                    classData = new Repository<Class>(context);
                return classData;
            }
        }

        private IRepository<Teacher> teacherData;
        public IRepository<Teacher> Teachers
        {
            get
            {
                if (teacherData == null)
                    teacherData = new Repository<Teacher>(context);
                return teacherData;
            }
        }

        private IRepository<Day> dayData;
        public IRepository<Day> Days
        {
            get
            {
                if (dayData == null)
                    dayData = new Repository<Day>(context);
                return dayData;
            }
        }

        public void Save() => context.SaveChanges();
    }
}