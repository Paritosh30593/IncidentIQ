import { PageHeader } from '../../components/common/PageHeader';

export const Settings = () => {
  return (
    <div className="flex flex-col gap-6">
      <PageHeader
        title="Settings"
        description="Configure workspace preferences and integrations."
      />
      <section className="rounded-lg border border-border bg-card p-6 text-card-foreground">
        <p className="text-sm text-muted-foreground">No settings available yet.</p>
      </section>
    </div>
  );
};
