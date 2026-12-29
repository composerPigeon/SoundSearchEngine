# Zadání projektu

Cílem projektu je naimplentovat vyhledávací engine pro audio záznamy s hlavním zaměřením na implementaci indexu LAESA. Výsledkem práce tak bude server aplikace s několika základními operacemi pro přidávání, odebírání a vyhledáván záznamů. API aplikace bude implementována pomocí několika HTTP endpointů, jenž budou umožňovat základní operace.

## Technologie

1. **ASP.NET core** - mám s ním největší zkušenost a budu se tak moci zaměřit na implementaci samotného indexu
1. **Microsoft.ML.OnnxRuntime** - rozhraní pro spouštění lokálních modelů v .NET
1. **System.Text.Json** - ukládání pouze pomocí souboru a serializací do formátu json

Využití lokálního modelu je jedna z variant pro extrakci feature z audio záznamů.
Aktuálně jde o favorizovanou možnost implementace.
Alternativou je využití API a modelů dostupných z internetu, zde je problém s licencemi a cenou využití těchto služeb.
Poslední variantou je tvorba vlastní lokální služby s jinými technologiemi (pro python existuje více nástrojů vhodných pro možnou implementaci).
Komunikace s APS.NET by pak fungovala stejným způsobem přes nějaké API rozhraní, pouze by služba pro extrakci feature běžela lokálně.

## Operace
Systém bude rozdělovat data do jmenných prostor, které budou nazývány Buckety.
Každý takový prostor bude mít vlastní instanci indexu a bude v něm možné vyhledávat.

### Vytvoření bucketu
Vytvoří nový jmenný prostor s daným názvem a parametry, které ale budou nastavovány s rozumným defaultem.
Uživatel je tak nebude muset nastavovat všechny, pokud to nebude vyloženě potřebovat.

#### Parametry
- Název bucketu,
- p (počet pivotů indexu)
- k (počet výsledků pro vyhodnocenní dotazu)
- t (treshhold pro zahrnutí objektu do výsledku)

### Update bucketu
Bucket půjde ořejmenovat případně upravit některé jeho parametry dodatečně.

#### Parametry
- Název bucketu
- Nový název
- k (počet výsledků pro vyhodnocenní dotazu)
- t (treshhold pro zahrnutí objektu do výsledku)

### Smazání bucketu
Smaže bucket dle zadaného názvu.

#### Parametry
- Název bucketu

### Přidání záznamu
Nahraje záznam do vyhledávacího enginu a provede aktualizaci indexu.
Audio záznamy bude možné nahrávat ve formátu wav (případně i mp3), tato věc bude závislá na volbě modelu pro extrakci feature.

#### Parametry
- Název bucketu
- Název záznamu
- vlastní záznam

### Odstranění záznamu
Odtraní záznam z daného bucketu a upraví index.

#### Parametry
- Název bucketu
- Název záznamu

### Vyhledávání
Systém dle nahraného audio záznamu bude vyhledávat jemu podobné záznamy uložené v systému.
Výsledkem dotazu bude k-tice nejlepších výsledků seřazená dle vzdálenosti k hledanému objektu.

#### Parametry
- audio záznam


