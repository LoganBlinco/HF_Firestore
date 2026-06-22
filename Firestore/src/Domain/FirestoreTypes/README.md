# Firebase Types Definition Sub-Module

This sub-module contains all the interface definitions for Firebase/Firestore types used throughout the project.

## Location
`Assets/LinebattleStats/LinebattleStats/libs/HF_Firestore/Firestore/src/Domain/FirestoreTypes/`

## Purpose
This module provides a centralized location for all Firebase type interface definitions, allowing for:
- Clean separation of interface contracts from implementation
- Better code organization and maintainability
- Easy reference for developers working with Firebase types
- Improved testability through interface-based programming

## Interface Definitions

### Basic Value Types
- **IFirebaseString** - Interface for Firebase string values
- **IFirebaseInteger** - Interface for Firebase integer values (stored as strings)
- **IFirebaseFloat** - Interface for Firebase float values
- **IFirebaseDouble** - Interface for Firebase double values
- **IFirebaseByte** - Interface for Firebase byte array values
- **IFirebaseTimeStamp** - Interface for Firebase timestamp values

### Collection Types
- **IFirebaseArray<TData, TArrayValues>** - Interface for Firebase array containers
- **IFirebaseArrayValues<TData>** - Interface for Firebase array value wrappers
- **IFirebaseMap<TData, TMapFields>** - Interface for Firebase map containers
- **IFirebaseMapFields<TData>** - Interface for Firebase map field wrappers

### Base Types
- **IBaseFirebaseObject<T>** - Base interface for Firebase document objects

## Implementation
All concrete implementations are located in:
`Assets/LinebattleStats/LinebattleStats/libs/elf-framework/Framework/Src/Firebase/Credentials/Data/FirebaseTypes/`

Each interface is implemented by its corresponding concrete class:
- `FirebaseString` implements `IFirebaseString`
- `FirebaseInteger` implements `IFirebaseInteger`
- `FirebaseFloat` implements `IFirebaseFloat`
- `FirebaseDouble` implements `IFirebaseDouble`
- `FirebaseByte` implements `IFirebaseByte`
- `FirebaseTimeStamp` implements `IFirebaseTimeStamp`
- `FirebaseArray<TData>` implements `IFirebaseArray<TData, FirebaseArrayValues<TData>>`
- `FirebaseArrayValues<TData>` implements `IFirebaseArrayValues<TData>`
- `FirebaseMap<TData>` implements `IFirebaseMap<TData, FirebaseMapFields<TData>>`
- `FirebaseMapFields<TData>` implements `IFirebaseMapFields<TData>`
- `BaseFirebaseObject<T>` implements `IBaseFirebaseObject<T>`

## Usage Example

```csharp
using LinebattleStats.LinebattleStats.libs.HF_Firestore.Firestore.src.Domain.FirestoreTypes;

// Use interfaces for loose coupling
public class MyService
{
    public void ProcessString(IFirebaseString firebaseString)
    {
        string value = firebaseString.stringValue;
        // ... process the value
    }
    
    public void ProcessData<TData>(IFirebaseArray<TData, IFirebaseArrayValues<TData>> firebaseArray)
    {
        TData[] values = firebaseArray.arrayValue.values;
        // ... process the array
    }
}
```

## Benefits
1. **Decoupling**: Code can depend on interfaces rather than concrete implementations
2. **Testability**: Easy to create mock implementations for unit testing
3. **Flexibility**: Can swap implementations without changing dependent code
4. **Documentation**: Interface definitions serve as contracts and documentation
5. **IDE Support**: Better IntelliSense and code completion

## Namespace
All interface definitions use the namespace:
`LinebattleStats.LinebattleStats.libs.HF_Firestore.Firestore.src.Domain.FirestoreTypes`

