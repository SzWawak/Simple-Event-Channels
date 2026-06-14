### Simple Event Channels

## Overwiew

Simple Event Channels provides flexible form of communication between classes in Unity enviroment, simmilar to Event Bus, but without one singleton being in charge of all the events.
This solution provides controlled way to assign relations between classes without neccesity to manually drag referances in scene or implementing complicated dependency injection systems.
System is based on the idea of classes being able to communicate using Event Channels - Scriptable Objects that operate like "walkie-talkie".
When two classes have referance to the same Event Channel, they can raise and subscribe to events handled by those channels.
Project also contains additional quality of life features like:
- event channel creator window
- EventChannelsHandler component automaticly managing multiple event channels from single component
- safety system to assign unassigned event channels in case of null referance

## First Steps

1. Declaring an event [^1] - event needs to be a struct that inherits `IEvent` interface.
2. Declaring an event channel [^1] - channel needs to be a class that inherits `EventChannel<T>` and generic needs to de an event handled by this event channel.
3. Create Event Channel object - using `Assets/Create` menu like every other ScriptableObject
4. Assign referances - all classes that have referance to same event channel object will be able to communicate witch each other
5. Initialize channels [^2] - use `eventChannel = eventChannel.InitializeChannel()` to avoid null referance exeption in case of event channels not being assigned properly
6. Raising the event - use `eventChannel.Raise()` providing new event as payload
7. Subscribing to the event - use `eventChannel.Subscribe<T>()` providing event listener as parameter and type of event as generic
   
[^1]: Both declarations can be done automaticaly using Event Channel Script Generator

[^2]: Optional null check, needs Event Channels Storage to be setup to work properly

## Event Channels Handler
In case when one component needs to raise and/or subscribe to multiple events on multiple channels, assigning all of them and using them manually would make a mess in the inspector.
For that reason EventChannelsHandler was created. After adding the component and assigning all necessary channels, events can be raised / subscribed to by using only one referance to handler component.

## Event Channel Script Generator
Since most of event channels and events have simmilar code structure there is implemented method to create them automaticaly.
To access the generator wizard navigate to `Assets/Create/SimpleEventChannels/EventChannel Script` (or right click in project tab) and once it's opened provide name of event [^3] as well as optional arguments that will be a payload to that event.

[^3]: To stick to the projects naming convention, provide name of event itself instead of name that ends with *"Event"* or *"EventChannel"*

## Event Channels Storage

To avoid wrighting null checks for every assignment of an event channel, there is suggested way to handle those:
1. Create `Resources` folder - Folder can be placed anywhere inside project files or if there is one already it can be used instead.
2. Create `EventChannelsStorage` object - It needs to be inside `Resources` folder.
3. Assign event channels - Put all the channels used in the project inside `eventChannels` list of `EventChannelsStorage` objects. Channels not listed in the list will not be supported by `InitializeChannel` method.
4. Initialize channels before using them - Initialization can be done by `eventChannel = eventChannel.InitializeChannel()` at any point before using them.
Using the method mantioned above will assign channels if they are not assigned and theoreticaly be alternative of assigning them using `[SerializeField]` modifier, but it's important to note that it is less performant way.
