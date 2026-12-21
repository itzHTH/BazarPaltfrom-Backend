namespace BazarPlatform.Application.Common;



public readonly record struct Optional<T>(
    bool IsSet, // is Data Send in JSON or Not
    T? Value 
);

// this record handel those cases :       :-)

// Optional<string?> bio1 = default; ===> isset = false, Value = null, so the Property not send
// mean the user not need to change this property .

// var bio2 = new Optional<string?>(true, null); ===> IsSet = true , Value = null, soo the property send
// but the user need remove it (null) .

// var bio3 = new Optional<string?>(true, "Developer"); ===> IsSet = true, Value = "Developer", so the property send
// and user need to change it by the value .