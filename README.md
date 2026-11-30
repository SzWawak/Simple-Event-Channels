# Simple Event Channels

## Overview

Simple Event Channels provides a flexible way for classes in Unity to communicate with each other.  
It works similarly to an event bus, but without relying on a single global singleton to manage all events.

This approach helps you define relationships between classes in a controlled way, without the need to manually drag references in the scene or implement a more complex dependency injection system.

The system is based on **Event Channels** — Scriptable Objects that act like a "walkie-talkie" between objects.  
When two classes reference the same Event Channel, one can raise an event and the other can subscribe to it.

The project also includes several quality-of-life features:

- **Event Channel Script Generator** — creates event and channel scripts automatically
- **Event Channels Handler** — manages multiple event channels from a single component
- **Fallback initialization system** — can assign missing event channel references when they are not set manually

### Unity version
Unity 6.3.10f1 (URP) [^4]

[^4]: Base code ("SimpleEventChannels/Scripts") is compatible with all versions since Unity 6, but demo may not work properly with previous versions of unity or with other render pipelines

## First Steps

1. **Declare an event** [^1]  
   An event must be a `struct` that implements the `IEvent` interface.

2. **Declare an event channel** [^1]  
   A channel must be a class that inherits from `EventChannel<T>`, where `T` is the event type handled by that channel.

3. **Create an Event Channel asset**  
   Create it from the `Assets/Create` menu like any other ScriptableObject.

4. **Assign references**  
   All classes that reference the same Event Channel asset can communicate with each other through it.

5. **Initialize channels** [^2]  
   Use `eventChannel = eventChannel.InitializeChannel()` to avoid null reference exceptions when a channel has not been assigned properly.

6. **Raise an event**  
   Call `eventChannel.Raise(...)` and pass the event instance as the payload.

7. **Subscribe to an event**  
   Call `eventChannel.Subscribe(...)` and pass the listener method as the callback.

[^1]: Both declarations can be generated automatically using the Event Channel Script Generator.

[^2]: This is an optional safety mechanism that requires Event Channels Storage to be configured correctly.

## Event Channels Handler

When a single component needs to raise and/or subscribe to multiple events on multiple channels, manually assigning and handling them can quickly clutter the Inspector.

To solve this, the project includes **Event Channels Handler**.  
After adding the component and assigning the required channels, you can raise and subscribe to events using only one reference to the handler.

## Event Channel Script Generator

Most event channels follow a similar code structure, so the project includes a generator that creates them automatically.

To open the generator, navigate to:

`Assets/Create/SimpleEventChannels/EventChannel Script`

You can also access it from the Project window context menu.

After opening the generator, enter the name of the event [^3] and, optionally, the arguments that should be used as the event payload.

[^3]: To follow the project naming convention, enter the event name itself, without the `Event` or `EventChannel` suffix.

## Event Channels Storage

To avoid writing null checks for every event channel reference, the project supports a fallback initialization system:

1. **Create a `Resources` folder**  
   The folder can be placed anywhere inside the project. If one already exists, you can use it.

2. **Create an `EventChannelsStorage` asset**  
   Place it inside the `Resources` folder.

3. **Assign event channels**  
   Add all event channels used in the project to the `eventChannels` list of the `EventChannelsStorage` asset.  
   Channels not listed there will not be supported by `InitializeChannel()`.

4. **Initialize channels before use**  
   Call `eventChannel = eventChannel.InitializeChannel()` before using the channel.

This method can automatically assign a channel if it has not been set manually.  
It is intended as a fallback mechanism, not as a replacement for normal serialized references, and it may be less performant than assigning references directly with `[SerializeField]`.
