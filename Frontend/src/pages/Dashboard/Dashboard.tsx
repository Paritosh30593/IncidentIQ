// import { useTestGet } from '../../features/test/hooks/useTestGet';
import { PageHeader } from '../../components/common/PageHeader';

export const Dashboard = () => {
  // const { data, isLoading, error } = useTestGet();

  return (
    <div className="flex flex-col gap-6">
      <PageHeader
        title="Dashboard"
        description="Overview of incident activity across your workspace."
      />
      <section className="rounded-lg border border-border bg-card p-6 text-card-foreground">
        <p className="text-sm text-muted-foreground">
          No widgets configured yet.
        </p>
        {/* {isLoading && <p>Loading...</p>}
        {error && <p>Failed to load test data.</p>}
        {data && <p>{data.sampleText}</p>} */}
      </section>
    </div>
  );
};
