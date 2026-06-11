Overwiew

Simple Event Channels provides flexible form of communication between classes in Unity enviroment, simmilar to Event Bus, but without one singleton being in charge of all the events.
This solution provides controlled way to assign relations between classes without neccesity to manually drag referances in scene or implementing complicated dependency injection systems.
System is based on the idea of classes being able to communicate using Event Channels - Scriptable Objects that operate like "walkie-talkie".
When two classes have referance to the same Event Channel, they can raise and subscribe to events handled by those channels.
Project also contains additional quality of life features like:
- event channel creator window
- EventChannelsHandler component automaticly managing multiple event channels from single component
- safety system to assign unassigned event channels in case of null referance
