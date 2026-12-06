---
title: Why not JSON converters
category: Explanations
categoryindex: 3
index: 2
---

# Why not JSON converters

A JSON converter reports its first failure as an exception without the name of the argument. The library binds all arguments in one pass instead, so that one error result lists every failing argument and every failing leaf with its path. This page is written together with the first release.
