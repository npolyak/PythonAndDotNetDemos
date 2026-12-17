import plotly.express as px

def test_plotly() -> str:
    fig = px.bar(x=["a", "b", "c"], y=[1, 3, 2])
    plot_html = fig.to_html()
    return plot_html


