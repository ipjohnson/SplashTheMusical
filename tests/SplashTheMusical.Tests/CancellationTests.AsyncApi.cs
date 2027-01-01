using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.AsyncApi;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddAsyncApi(List<(IDiagramModule Module, string Source)> sources)
	{
		sources.Add((AsyncApiModule.Instance, "asyncapi: 3.0.0\ninfo:\n  title: Shop\n  version: 1.0.0\nchannels:\n  orders:\n    address: shop.orders\noperations:\n  announce:\n    action: send\n    channel:\n      $ref: '#/channels/orders'\n"));
		sources.Add((AsyncApiModule.Instance, "asyncapi: 2.6.0\ninfo:\n  title: Shop\n  version: 1.0.0\nchannels:\n  shop.orders:\n    subscribe:\n      message:\n        oneOf:\n          - payload: { type: string }\n"));
	}
}
