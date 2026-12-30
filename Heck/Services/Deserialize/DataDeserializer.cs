using System;
using System.Collections.Generic;
using System.Reflection;
using CustomJSONData;
using CustomJSONData.CustomBeatmap;
using HarmonyLib;

namespace Heck.Deserialize;

internal class DataDeserializer
{
    private readonly ConstructorInfo _constructor;

    internal DataDeserializer(string? id, Type type)
    {
        _constructor = AccessTools.FirstConstructor(type, _ => true);
        Id = id;
    }

    internal string? Id { get; }

    internal bool Enabled { get; set; }

    public override string ToString()
    {
        return Id ?? "NULL";
    }

    internal object Create(object[] inputs)
    {
        object instance = _constructor.Invoke(_constructor.ActualParameters(inputs));
        if (instance is IEarlyDeserializer earlyDeserializer)
        {
            earlyDeserializer.DeserializeEarly();
        }

        return instance;
    }

    internal static DeserializedData Deserialize(object instance)
    {
        Dictionary<CustomEventData, ICustomEventCustomData>? customEventDatas = null;
        if (instance is ICustomEventsDeserializer customEventsDeserializer)
        {
            customEventDatas = customEventsDeserializer.DeserializeCustomEvents();
        }

        Dictionary<BeatmapEventData, IEventCustomData>? eventDatas = null;
        if (instance is IEventsDeserializer eventsDeserializer)
        {
            eventDatas = eventsDeserializer.DeserializeEvents();
        }

        Dictionary<BeatmapObjectData, IObjectCustomData>? objectDatas = null;
        if (instance is IObjectsDeserializer objectsDeserializer)
        {
            objectDatas = objectsDeserializer.DeserializeObjects();
        }

        customEventDatas ??= new Dictionary<CustomEventData, ICustomEventCustomData>();
        eventDatas ??= new Dictionary<BeatmapEventData, IEventCustomData>();
        objectDatas ??= new Dictionary<BeatmapObjectData, IObjectCustomData>();

        return new DeserializedData(customEventDatas, eventDatas, objectDatas);
    }
}
