using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskOps.Api.Models;
using Xunit;

namespace TaskOps.Tests.IntegrationTests;

public class TareasIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TareasIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/health");
        
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.Equal("ok", content?.status);
    }

    [Fact]
    public async Task Post_CreateTarea_ReturnsCreated()
    {
        var newTarea = new CreateTareaDto("Tarea Test", "Descripcion Test", 1, EstadoTarea.Pendiente);
        
        var response = await _client.PostAsJsonAsync("/api/tareas", newTarea);
        
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdTarea = await response.Content.ReadFromJsonAsync<Tarea>();
        Assert.NotNull(createdTarea);
        Assert.NotEqual(Guid.Empty, createdTarea.Id);
        Assert.Equal(newTarea.Titulo, createdTarea.Titulo);
    }

    [Fact]
    public async Task Post_CreateInvalidTarea_ReturnsBadRequest()
    {
        // Titulo is too short (min 3)
        var invalidTarea = new CreateTareaDto("A", "Desc", 1, EstadoTarea.Pendiente);
        
        var response = await _client.PostAsJsonAsync("/api/tareas", invalidTarea);
        
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("Datos inválidos", error.error);
        Assert.NotEmpty(error.detalles);
    }

    [Fact]
    public async Task Get_NonExistentTarea_ReturnsNotFound()
    {
        var randomId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/tareas/{randomId}");
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_UpdateTarea_ReturnsOkAndPersists()
    {
        // 1. Create
        var newTarea = new CreateTareaDto("To Update", "Desc", 1, EstadoTarea.Pendiente);
        var createResponse = await _client.PostAsJsonAsync("/api/tareas", newTarea);
        var createdTarea = await createResponse.Content.ReadFromJsonAsync<Tarea>();
        
        // 2. Update
        var updateDto = new UpdateTareaDto("Updated Desc", 2, EstadoTarea.EnProgreso);
        var updateResponse = await _client.PutAsJsonAsync($"/api/tareas/{createdTarea!.Id}", updateDto);
        
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        
        // 3. Verify Persistence
        var getResponse = await _client.GetAsync($"/api/tareas/{createdTarea.Id}");
        var fetchedTarea = await getResponse.Content.ReadFromJsonAsync<Tarea>();
        
        Assert.Equal("Updated Desc", fetchedTarea!.Descripcion);
        Assert.Equal(EstadoTarea.EnProgreso, fetchedTarea.Estado);
    }

    [Fact]
    public async Task Delete_Tarea_ReturnsNoContentAndNotFoundOnGet()
    {
        // 1. Create
        var newTarea = new CreateTareaDto("To Delete", "Desc", 1, EstadoTarea.Pendiente);
        var createResponse = await _client.PostAsJsonAsync("/api/tareas", newTarea);
        var createdTarea = await createResponse.Content.ReadFromJsonAsync<Tarea>();

        // 2. Delete
        var deleteResponse = await _client.DeleteAsync($"/api/tareas/{createdTarea!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 3. Verify
        var getResponse = await _client.GetAsync($"/api/tareas/{createdTarea.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    // Records for deserialization
    record HealthResponse(string status);
    record ErrorResponse(string error, List<string> detalles);
}
