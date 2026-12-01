import sys, re, html
from reportlab.lib.pagesizes import A4
from reportlab.lib import colors
from reportlab.lib.units import cm
from reportlab.lib.styles import ParagraphStyle
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, ListFlowable, ListItem, PageBreak

origem, destino = sys.argv[1], sys.argv[2]
pdfmetrics.registerFont(TTFont("Arial", "C:/Windows/Fonts/arial.ttf"))
pdfmetrics.registerFont(TTFont("Arial-Bold", "C:/Windows/Fonts/arialbd.ttf"))
pdfmetrics.registerFont(TTFont("Arial-Italic", "C:/Windows/Fonts/ariali.ttf"))
from reportlab.pdfbase.pdfmetrics import registerFontFamily
registerFontFamily("Arial", normal="Arial", bold="Arial-Bold", italic="Arial-Italic", boldItalic="Arial-Bold")

OURO = colors.HexColor("#8A6A1F")
ESCURO = colors.HexColor("#1F1A14")
base = ParagraphStyle("base", fontName="Arial", fontSize=10, leading=14, textColor=ESCURO, spaceAfter=4)
celula = ParagraphStyle("celula", parent=base, fontSize=8.5, leading=11, spaceAfter=0)
estilos = {
    "titulo": ParagraphStyle("titulo", parent=base, fontName="Arial-Bold", fontSize=30, leading=36, textColor=OURO, spaceAfter=10),
    "h2": ParagraphStyle("h2", parent=base, fontName="Arial-Bold", fontSize=16, leading=20, textColor=OURO, spaceBefore=12, spaceAfter=6),
    "h3": ParagraphStyle("h3", parent=base, fontName="Arial-Bold", fontSize=12, leading=16, spaceBefore=8, spaceAfter=4),
}

def inline(t):
    t = html.escape(t, quote=False)
    t = re.sub(r"\*\*(.+?)\*\*", r"<b>\1</b>", t)
    t = re.sub(r"`(.+?)`", r"<font face='Courier'>\1</font>", t)
    return t

linhas = open(origem, encoding="utf-8").read().splitlines()
historia, i, primeiro_h2 = [], 0, True
while i < len(linhas):
    l = linhas[i].rstrip()
    if not l:
        i += 1; continue
    if l.startswith("# "):
        historia.append(Spacer(1, 5 * cm)); historia.append(Paragraph(inline(l[2:]), estilos["titulo"])); i += 1; continue
    if l.startswith("## "):
        if primeiro_h2: historia.append(PageBreak()); primeiro_h2 = False
        historia.append(Paragraph(inline(l[3:]), estilos["h2"])); i += 1; continue
    if l.startswith("### "):
        historia.append(Paragraph(inline(l[4:]), estilos["h3"])); i += 1; continue
    if l.startswith("|"):
        bloco = []
        while i < len(linhas) and linhas[i].startswith("|"):
            bloco.append(linhas[i]); i += 1
        dados = [[c.strip() for c in b.strip().strip("|").split("|")] for b in bloco if not re.match(r"^\|[-| ]+\|$", b.strip())]
        n = len(dados[0])
        largura = (A4[0] - 4 * cm) / n
        corpo = [[Paragraph(("<b>%s</b>" if r == 0 else "%s") % inline(c), celula) for c in linha] for r, linha in enumerate(dados)]
        t = Table(corpo, colWidths=[largura] * n, repeatRows=1)
        t.setStyle(TableStyle([
            ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#EFE3C2")),
            ("GRID", (0, 0), (-1, -1), 0.4, colors.HexColor("#B8A270")),
            ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ("TOPPADDING", (0, 0), (-1, -1), 3), ("BOTTOMPADDING", (0, 0), (-1, -1), 3),
        ]))
        historia.append(t); historia.append(Spacer(1, 6)); continue
    m = re.match(r"^(- |\d+\. )", l)
    if m:
        numerada = l[0].isdigit()
        itens = []
        while i < len(linhas) and re.match(r"^(- |\d+\. )", linhas[i]):
            texto = re.sub(r"^(- |\d+\. )", "", linhas[i]); i += 1
            itens.append(ListItem(Paragraph(inline(texto), base), leftIndent=12))
        historia.append(ListFlowable(itens, bulletType="1" if numerada else "bullet", start="1" if numerada else None,
                                     bulletFontName="Arial", bulletFontSize=8 if not numerada else 10, leftIndent=14))
        continue
    paragrafo = [l]; i += 1
    while i < len(linhas) and linhas[i].strip() and not re.match(r"^(#|\||- |\d+\. )", linhas[i]):
        paragrafo.append(linhas[i].strip()); i += 1
    historia.append(Paragraph(inline(" ".join(paragrafo)), base))

def rodape(canvas, doc):
    if doc.page == 1: return
    canvas.saveState(); canvas.setFont("Arial", 8); canvas.setFillColor(colors.grey)
    canvas.drawString(2 * cm, 1.2 * cm, "A Lot of Damage — Roteiro v0.3")
    canvas.drawRightString(A4[0] - 2 * cm, 1.2 * cm, str(doc.page))
    canvas.restoreState()

SimpleDocTemplate(destino, pagesize=A4, leftMargin=2 * cm, rightMargin=2 * cm, topMargin=2 * cm, bottomMargin=2 * cm,
                  title="A Lot of Damage — Roteiro v0.3").build(historia, onFirstPage=rodape, onLaterPages=rodape)
print("ok")
