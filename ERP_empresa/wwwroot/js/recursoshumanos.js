$(document).ready(function () {
    // Cargar detalles al hacer clic
    $('.btn-details').click(function () {
        var id = $(this).data('id');
        $.get('/RecursosHumanos/Details/' + id, function (data) {
            $('#detalleContenido').html(data);
            $('#detalleModal').modal('show');
        });
    });

    // Validaciones personalizadas en formularios
    $('input[data-val-text]').on('input', function () {
        this.value = this.value.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ\s]/g, '');
    });
    $('input[data-val-number]').on('input', function () {
        this.value = this.value.replace(/[^0-9]/g, '');
    });

    // Cargar gráfico cuando se activa el tab dashboard
    $('#dashboard-tab').on('shown.bs.tab', function () {
        $.get('/RecursosHumanos/CumplimientoPorDepartamento', function (data) {
            const ctx = document.getElementById('cumplimientoChart').getContext('2d');
            if (window.myChart) window.myChart.destroy();
            window.myChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: data.departamentos,
                    datasets: [{
                        label: '% Cumplimiento de Objetivos',
                        data: data.porcentajes,
                        backgroundColor: '#0d6efd'
                    }]
                },
                options: { scales: { y: { beginAtZero: true, max: 100 } } }
            });
        });
    });

    // ========== NUEVO: Manejo de envío del formulario ==========

    // Mostrar errores de validación del servidor
    if ($('#validation-summary').length) {
        var summaryErrors = $('#validation-summary').find('li');
        if (summaryErrors.length > 0) {
            console.log('Errores de validación en el servidor:');
            summaryErrors.each(function () {
                console.log($(this).text());
            });
        }
    }

    // Prevenir doble envío del formulario
    $('form').on('submit', function () {
        var $btn = $(this).find('button[type="submit"]');
        if ($btn.data('submitted')) {
            return false;
        }
        $btn.data('submitted', true);
        $btn.text('Guardando...').prop('disabled', true);

        // Re-habilitar después de 10 segundos en caso de error
        setTimeout(function () {
            $btn.data('submitted', false);
            $btn.text('Guardar').prop('disabled', false);
        }, 10000);
    });

    // Log para ver si el formulario se envía
    $('form').on('submit', function (e) {
        console.log('Formulario enviado');
        if (!$(this).valid()) {
            console.log('Formulario NO válido');
            var errors = $(this).validate().errorList;
            for (var i = 0; i < errors.length; i++) {
                console.log('Error cliente: ' + errors[i].message);
            }
        } else {
            console.log('Formulario válido, enviando al servidor...');
        }
    });
});
$(document).ready(function () {
    // Toggle de selección Individual / Grupal
    $('#TipoObjetivoSelect').change(function () {
        var tipoId = $(this).val();
        var tipoNombre = $('#TipoObjetivoSelect option:selected').text();

        $('#IndividualField').hide();
        $('#GrupalField').hide();

        if (tipoNombre === 'Individual') {
            $('#IndividualField').show();
        } else if (tipoNombre === 'Grupal') {
            $('#GrupalField').show();
        }
    });
});