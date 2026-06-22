namespace LinebattleStats.LinebattleStats.libs.HF_Firestore.Firestore.src.Domain.FirestoreTypes
{
	public interface IFirebaseArray<TData, TArrayValues>
		where TArrayValues : IFirebaseArrayValues<TData>
	{
		TArrayValues arrayValue { get; set; }
	}

	public interface IFirebaseArrayValues<TData>
	{
		TData[] values { get; set; }
	}
}



