// Handle successful login (e.g., redirect to dashboard)



document.addEventListener("DOMContentLoaded", () => {

    //checkAccessToken();

    getDashboard();

});

async function getDashboard(){

    const accessToken = sessionStorage.getItem('Access_Token');

     var result =  await apiRequest(Access_Token, '/Dashboard/getdash', 'GET', null)

    if (result.statusCode === 200) {


    } else if (result.statusCode === 401) {

        swal("Unauthorized User!", result.message, "warning")
            .then(() => {
                forceLogout();
            });

    } else {

        swal("Could not load data!", result.message, "warning");

    }

}

async function LoadChart() { 

    var Net = [44, 55, 57, 56, 61, 58, 63, 60, 66];
    var Revenue = [76, 85, 101, 98, 87, 105, 91, 114, 94];

    new ApexCharts(document.querySelector("#columnChart"), {
        series: [{
            name: 'Net Profit',
            data: Net
        }, {
            name: 'Revenue',
            data: Revenue
        }],
        chart: {
            type: 'bar',
            height: 350
        },
        plotOptions: {
            bar: {
                horizontal: false,
                columnWidth: '55%',
                endingShape: 'rounded'
            },
        },
        dataLabels: {
            enabled: false
        },
        stroke: {
            show: true,
            width: 2,
            colors: ['transparent']
        },
        xaxis: {
            categories: ['Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct'],
        },
        yaxis: {
            title: {
                text: '$ (thousands)'
            }
        },
        fill: {
            opacity: 1
        },
        tooltip: {
            y: {
                formatter: function (val) {
                    return "$ " + val + " thousands"
                }
            }
        }
    }).render();

}
async function apiRequest(AccessToken, Endpoint, Method, Body) {

    try {

        const response = await fetch(Endpoint, {
            method: Method,
            headers: {
                'Content-Type': 'application/json',
                'Access_Token': AccessToken
            },
            body: Body ? JSON.stringify(Body) : undefined
            //body: (Method === 'POST' || Method === 'PUT') && Body ? JSON.stringify(Body) : undefined
        });

        var result = await response.json();

        return result;


    } catch (e) {

        return { statusCode: 500, message: "The System encounters an internal error, please try again." };

    }
}