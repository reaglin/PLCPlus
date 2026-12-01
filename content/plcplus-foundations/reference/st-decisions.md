---
title: IF and CASE
---

# IF and CASE

```
IF cond1 THEN
    …
ELSIF cond2 THEN
    …
ELSE
    …
END_IF;
```

- The first TRUE condition wins: test the **highest** band first.
- An assignment inside IF writes **only when it runs**: the tag keeps its value otherwise. Clear it first, add an ELSE, or write `X := cond;`.

```
CASE Step OF
    1:      …
    2, 3:   …
    4..6:   …
ELSE
    …
END_CASE;
```

- CASE chooses by a whole number; choices are values, lists or ranges. ELSE catches the rest.

*Sources: IEC 61131-3:2013; Rockwell Automation 1756-PM007.*
