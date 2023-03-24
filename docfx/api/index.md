# NBoomackClient API

The architecture of this library is structured in

* Basic API
  + Client Configuration
  + Client
  + Responses
  + Request Models
* Fluent API
  + Client Builder
  + Display Request Builder
  + Evaluation Request Builder

## Basic API

* @Boomack.Client.ClientConfiguration
* @Boomack.Client.BoomackClient
* Responses
  + @Boomack.Client.Responses.ApiResponse
* Request Models
  + @Boomack.Client.Model.DisplayRequest
  + @Boomack.Client.Model.DisplayOptions
  + @Boomack.Client.Model.GridPanelLayout
  + @Boomack.Client.Model.DocumentPanelLayout
  + @Boomack.Client.Model.Slot
  + @Boomack.Client.Model.MediaType
  + @Boomack.Client.Model.BoomackAction

## Fluent API

* Client Builder
  + @Boomack.Client.IBoomackClientBuilder
  + @Boomack.Client.BoomackClientBuilderExtensions
* Display Request Builder
  + @Boomack.Client.Model.IDisplayRequestBuilder
  + @Boomack.Client.DefaultDisplayRequestBuilderExtensions
* Evaluation Request Builder
  + @Boomack.Client.Model.IEvaluationRequestBuilder
  + @Boomack.Client.DefaultEvaluationRequestBuilderExtensions
