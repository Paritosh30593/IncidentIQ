import { PageHeader } from '../../components/common/PageHeader';

export const Incidents = () => {
  return (
    <div className="flex flex-col gap-6">
      <PageHeader
        title="Incidents"
        description="Track, triage, and resolve reported incidents."
      />
      <section className="rounded-lg border border-border bg-card p-6 text-card-foreground">
        <p className="text-sm text-muted-foreground">No incidents to show yet.</p>
      </section>
    </div>
  );
};
