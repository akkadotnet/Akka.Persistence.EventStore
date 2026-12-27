using Akka.Actor;
using Akka.Hosting;
using Akka.Persistence.EventStore.Query;
using Akka.Persistence.EventStore.Tests;
using Akka.Persistence.Query;
using Akka.Streams;
using Akka.Streams.TestKit;
using Xunit;

namespace Akka.Persistence.EventStore.Hosting.Tests;

[Collection(nameof(EventStoreHostingTestsDatabaseCollection))]
public class EventStoreEndToEndSpec(ITestOutputHelper output, EventStoreContainer fixture)
    : Akka.Hosting.TestKit.TestKit(nameof(EventStoreEndToEndSpec), output)
{
    private const string GetAll = "getAll";
    private const string Ack = "ACK";
    private const string SnapshotAck = "SnapACK";
    private const string PId = "ac1";

    protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
    {
        builder.AddHocon(
                $@"akka.actor.serialization-bindings.""{typeof(List<int>).AssemblyQualifiedName}"" = json",
                HoconAddMode.Prepend)
            .WithEventStorePersistence(
                connectionString: fixture.ConnectionString ?? "",
                autoInitialize: true,
                tenant: "hosting-spec")
            .StartActors(
                (system, registry) =>
                {
                    var myActor = system.ActorOf(Props.Create(() => new MyPersistenceActor(PId)));
                    registry.Register<MyPersistenceActor>(myActor);
                });
    }

    [Fact]
    public async Task Should_Start_ActorSystem_wth_EventStore_Persistence()
    {
        var senderProbe = CreateTestProbe();
        
        var timeout = TimeSpan.FromSeconds(3);

        // arrange
        var myPersistentActor = await ActorRegistry.GetAsync<MyPersistenceActor>(TestContext.Current.CancellationToken);

        // act
        myPersistentActor.Tell(1, senderProbe);
        await senderProbe.ExpectMsgAsync<string>(Ack, cancellationToken: TestContext.Current.CancellationToken);
        myPersistentActor.Tell(2, senderProbe);
        await senderProbe.ExpectMsgAsync<string>(Ack, cancellationToken: TestContext.Current.CancellationToken);
        await senderProbe.ExpectMsgAsync<string>(SnapshotAck, cancellationToken: TestContext.Current.CancellationToken);
        var snapshot = await myPersistentActor.Ask<int[]>(GetAll, timeout, TestContext.Current.CancellationToken);

        // assert
        Assert.Equivalent(new[] { 1, 2 }, snapshot, strict: true);

        // kill + recreate actor with same PersistentId
        await myPersistentActor.GracefulStop(timeout);
        var myPersistentActor2 = Sys.ActorOf(Props.Create(() => new MyPersistenceActor(PId)));

        var snapshot2 = await myPersistentActor2.Ask<int[]>(GetAll, timeout, TestContext.Current.CancellationToken);
        Assert.Equivalent(new[] { 1, 2 }, snapshot2, strict: true);

        // validate configs
        var config = Sys.Settings.Config;
        Assert.Equal("akka.persistence.journal.eventstore", config.GetString("akka.persistence.journal.plugin"));
        Assert.Equal("akka.persistence.snapshot-store.eventstore", config.GetString("akka.persistence.snapshot-store.plugin"));

        // validate that query is working
        var readJournal = Sys.ReadJournalFor<EventStoreReadJournal>("akka.persistence.query.journal.eventstore");
        var source = readJournal.AllEvents(Offset.NoOffset());
        var probe = source.RunWith(this.SinkProbe<EventEnvelope>(), Sys.Materializer());
        probe.Request(2);
        await probe.ExpectNextAsync<EventEnvelope>(p => p.PersistenceId == PId && p.SequenceNr == 1L && p.Event.Equals(1), TestContext.Current.CancellationToken);
        await probe.ExpectNextAsync<EventEnvelope>(p => p.PersistenceId == PId && p.SequenceNr == 2L && p.Event.Equals(2), TestContext.Current.CancellationToken);
        await probe.CancelAsync();
    }

    private sealed class MyPersistenceActor : ReceivePersistentActor
    {
        private List<int> _values = new();
        private IActorRef? _sender;

        public MyPersistenceActor(string persistenceId)
        {
            PersistenceId = persistenceId;

            Recover<SnapshotOffer>(offer =>
            {
                if (offer.Snapshot is IEnumerable<int> ints)
                    _values = [..ints];
            });

            Recover<int>(_values.Add);

            Command<int>(i =>
            {
                _sender = Sender;
                Persist(
                    i,
                    _ =>
                    {
                        _values.Add(i);
                        if (LastSequenceNr % 2 == 0)
                            SaveSnapshot(_values);
                        _sender.Tell(Ack);
                    });
            });

            Command<string>(str => str.Equals(GetAll), _ => Sender.Tell(_values.ToArray()));

            Command<SaveSnapshotSuccess>(_ => _sender.Tell(SnapshotAck));
        }
        
        public override string PersistenceId { get; }
    }
}