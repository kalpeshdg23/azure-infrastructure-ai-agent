public class DeploymentStore
{
    private static readonly Dictionary<string, DeploymentRecord> _store = new();
    public void Save(DeploymentRecord deployment)
    {
        _store[deployment.DeploymentId] = deployment;
    }
    public DeploymentRecord Get(string deploymentId)
    {
        return _store.ContainsKey(deploymentId) ? _store[deploymentId] : null;
    }
}