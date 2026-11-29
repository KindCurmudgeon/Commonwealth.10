interface ICreationFactory<D,M>
{
    public D Create(M mgr);
    public M CreateMgr();
}
