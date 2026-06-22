using System;

namespace LinebattleStats.LinebattleStats.libs.HF_Firestore.Firestore.src.Domain.FirestoreTypes
{
	public interface IBaseFirebaseObject<T>
	{
		T fields { get; set; }
		DateTime createTime { get; set; }
		DateTime updateTime { get; set; }
	}
}


