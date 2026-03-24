using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SoAPI.Context;
using SoAPI.Models;


namespace SoAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly TarefaSoApiContext _context;

        public TarefaController(TarefaSoApiContext context)
        {
            _context = context;
        }

        #region POST

        [HttpPost]
        public IActionResult CriarTarefa(TarefaSoApi tarefa)
        {
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            _context.Add(tarefa);
            _context.SaveChanges();

            return CreatedAtAction(nameof(ObterPorId), new { id = tarefa.Id }, tarefa);
        }

        #endregion

        #region GET

        [HttpGet("ObterTodasAsTarefas")]
        public IActionResult ObterTodasAsTarefas()
        {
            var tarefasTodas = _context.Tarefas.ToList();
            return Ok(tarefasTodas);
        }

        [HttpGet("id")]
        public IActionResult ObterPorId(int id)
        {
            var tarefaId = _context.Tarefas.Find(id);
            if (tarefaId == null)
                return NotFound();
            return Ok(tarefaId);
        }


        [HttpGet("ObterTarefaPorStatus")]
        public IActionResult ObterTarefaPorStatus(EnumStatusTarefa status)
        {
            var tarefasStatus = _context.Tarefas.Where(x => x.Status == status);
            return Ok(tarefasStatus);
        }

        [HttpGet("ObetrTarefasPorTitulo")]
        public IActionResult ObterTarefasPorTitulo(string titulo)
        {
            var tarefasTitulo = _context.Tarefas.Where(x => x.Titulo == titulo);
            return Ok(tarefasTitulo);
        }

        [HttpGet("ObterTarefasPorData")]
        public IActionResult ObterTarefasPorData(DateTime data)
        {
            var tarefasData = _context.Tarefas.Where(x => x.Data.Date == data.Date);
            return Ok(tarefasData);
        }
        #endregion

        #region PUT
        [HttpPut("AtualizarTarefa")]
        public IActionResult AtualizarTarefa(int id, TarefaSoApi tarefaAtualizada)
        {
            var tarefaBanco = _context.Tarefas.Find(id);

            if (tarefaBanco == null)
                return NotFound();

            if (tarefaAtualizada.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            tarefaBanco.Titulo = tarefaAtualizada.Titulo;
            tarefaBanco.Descricao = tarefaAtualizada.Descricao;
            tarefaBanco.Data = tarefaAtualizada.Data;
            tarefaBanco.Status = tarefaAtualizada.Status;

            _context.Tarefas.Update(tarefaBanco);
            _context.SaveChanges();

            return Ok();
        }

        #endregion

        #region DELETE

        [HttpDelete("ExcluirTarefa")]
        public IActionResult ExcluirTarefa(int id)
        {
            var tarefaDeletar = _context.Tarefas.Find(id);

            if (tarefaDeletar == null)
                return NotFound();

            _context.Remove(tarefaDeletar);
            _context.SaveChanges();

            return NoContent();
        }

        #endregion








    }
}