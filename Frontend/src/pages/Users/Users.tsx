import { PageHeader } from '../../components/common/PageHeader';

export const Users = () => {
  return (
    <div className="flex flex-col gap-6">
      <PageHeader
        title="Users"
        description="Manage who has access to this workspace and what they can do."
      />
      <section className="rounded-lg border border-border bg-card p-6 text-card-foreground">
        <p className="text-sm text-muted-foreground">No users to show yet.</p>
      </section>
    </div>
  );
};
