# pgsched

I want to create a project that sets up a job scheduler based on postgresql with the pg-cron extension. 

# job scheduling 
The job scheduler should consist of a library (starting with C#, but want to do more languages later) that enables registering a cron job (via pg-cron) in the postgres database. Each application that uses this feature and registers a job should provide a unique name the cron-expression and a callback that gets invoked when executing the job. 

# job execution
When the cron job executes, it should create an entry in a job_executions table and notify all listening libraries via postgres' LISTEN/NOTIFY channels feature. each notified application should try to acquire a lock on the respective row in the job_exections table and try to execute the callback. 

# job completion
Once finished, the row in the database should be marked as successful. On failure the row should be marked as failed. the exception information (e.g. type, stacktrace) should be saved in a related table job_failures. 

# retries
On registration a job should have optional parameters on how often to retry the job_execution on failure. a cron job should query the job_executions table for failed and non-locked new jobs (could happen when application crashes without setting the job status to failure)