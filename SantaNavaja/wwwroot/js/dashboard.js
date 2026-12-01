/* =========================================
   SANTANAVAJA
   Gráficas del panel administrativo
   ========================================= */

document.addEventListener("DOMContentLoaded", function () {

    const origen = document.getElementById("dashboard-data");

    if (!origen || typeof Chart === "undefined") {
        return;
    }

    const datos = JSON.parse(origen.textContent);

    const colores = {
        dorado: "#C5A572",
        verde: "#6EAD8D",
        texto: "#AAAAAA",
        borde: "#363636",
        superficie: "#1C1C1C"
    };

    Chart.defaults.color = colores.texto;

    Chart.defaults.font.family =
        "'Inter', Arial, sans-serif";

    Chart.defaults.borderColor = colores.borde;

    Chart.defaults.animation =
        window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches
            ? false
            : { duration: 600 };

    // =====================================
    // GRÁFICA DE ACTIVIDAD SEMANAL
    // =====================================

    const actividadCanvas =
        document.getElementById("actividadChart");

    if (actividadCanvas) {

        actividadCanvas.parentElement.hidden = false;

        new Chart(actividadCanvas, {

            type: "bar",

            data: {

                labels: datos.actividad.etiquetas,

                datasets: [
                    {
                        label: "Reservaciones",
                        data: datos.actividad.citas,
                        backgroundColor: colores.dorado,
                        borderRadius: 5,
                        maxBarThickness: 28
                    },
                    {
                        label: "Completadas",
                        data: datos.actividad.completadas,
                        backgroundColor: colores.verde,
                        borderRadius: 5,
                        maxBarThickness: 28
                    }
                ]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                interaction: {
                    mode: "index",
                    intersect: false
                },

                plugins: {

                    legend: {
                        position: "bottom",
                        labels: {
                            usePointStyle: true,
                            padding: 20
                        }
                    },

                    tooltip: {
                        backgroundColor: "#252525",
                        titleColor: "#F5F1E8",
                        bodyColor: "#F5F1E8",
                        padding: 12
                    }

                },

                scales: {

                    x: {
                        grid: {
                            display: false
                        }
                    },

                    y: {

                        beginAtZero: true,

                        ticks: {
                            precision: 0
                        },

                        grid: {
                            color: colores.borde
                        }

                    }

                }

            }

        });

        const tablaActividad =
            document.getElementById("actividadDatos");

        if (tablaActividad) {
            tablaActividad.open = false;
        }

    }

    // =====================================
    // GRÁFICA DE ESTADOS
    // =====================================

    const estadosCanvas =
        document.getElementById("estadosChart");

    if (estadosCanvas) {

        estadosCanvas.parentElement.hidden = false;

        new Chart(estadosCanvas, {

            type: "doughnut",

            data: {

                labels: datos.estados.etiquetas,

                datasets: [
                    {
                        data: datos.estados.valores,
                        backgroundColor: datos.estados.colores,
                        borderColor: colores.superficie,
                        borderWidth: 3,
                        hoverOffset: 6
                    }
                ]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                cutout: "72%",

                plugins: {

                    legend: {
                        display: false
                    },

                    tooltip: {

                        backgroundColor: "#252525",

                        callbacks: {

                            label: function (context) {

                                const total =
                                    context.dataset.data
                                        .reduce((a, b) => a + b, 0);

                                const valor = context.raw;

                                const porcentaje = total > 0
                                    ? valor / total * 100
                                    : 0;

                                return context.label +
                                    ": " + valor +
                                    " (" +
                                    porcentaje.toFixed(1) +
                                    "%)";

                            }

                        }

                    }

                }

            }

        });

    }

});