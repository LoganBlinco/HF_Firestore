namespace LinebattleStats.LinebattleStats.libs.HF_Firestore.Firestore.src.Domain.FirestoreTypes
{
	public interface IFirebaseMap<TData, TMapFields>
		where TMapFields : IFirebaseMapFields<TData>
	{
		TMapFields mapValue { get; set; }
	}

	public interface IFirebaseMapFields<TData>
	{
		TData fields { get; set; }
	}
}




