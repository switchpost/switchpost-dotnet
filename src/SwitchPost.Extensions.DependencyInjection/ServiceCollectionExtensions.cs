// Copyright 2026 SwitchPost Authors
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SwitchPost.Extensions.DependencyInjection;

/// <summary>Extension methods for registering SwitchPostClient with DI.</summary>
public static class ServiceCollectionExtensions
{
	/// <summary>Register SwitchPostClient with configuration delegate.</summary>
	public static IServiceCollection AddSwitchPost(
		this IServiceCollection services,
		Action<SwitchPostClientOptions> configure)
	{
		var options = new SwitchPostClientOptions();
		configure(options);

		services.AddHttpClient("SwitchPost");

		services.AddSingleton(sp =>
		{
			var factory = sp.GetRequiredService<IHttpClientFactory>();
			var httpClient = factory.CreateClient("SwitchPost");
			return new SwitchPostClient(httpClient, options);
		});

		return services;
	}

	/// <summary>Register SwitchPostClient with IConfiguration binding.</summary>
	public static IServiceCollection AddSwitchPost(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		var section = configuration.GetSection("SwitchPost");

		var options = new SwitchPostClientOptions
		{
			BaseUrl = section["BaseUrl"],
			ApiKey = section["ApiKey"],
			AccessToken = section["AccessToken"],
		};

		services.AddHttpClient("SwitchPost");

		services.AddSingleton(sp =>
		{
			var factory = sp.GetRequiredService<IHttpClientFactory>();
			var httpClient = factory.CreateClient("SwitchPost");
			return new SwitchPostClient(httpClient, options);
		});

		return services;
	}
}
