"""Draws Mermaid diagrams as SVG with SplashTheMusical (STM), without a browser."""

from __future__ import annotations

import json
from collections.abc import Iterable, Mapping
from datetime import datetime
from typing import Any, Literal

from ._native import Diagnostic, DiagramError, Rendered, draw

__all__ = ["Diagnostic", "DiagramError", "Rendered", "render", "render_svg"]


def render_svg(
    source: str,
    *,
    svg_id: str | None = None,
    output: Literal["stylesheet", "attributes"] | None = None,
    look: str | None = None,
    site_config: Mapping[str, Any] | None = None,
    allow_remote_images: bool | None = None,
    state: str | None = None,
    data: Mapping[str, Any] | None = None,
    collapsed_groups: Iterable[str] | None = None,
    focus: str | None = None,
    level_page: int | None = None,
    level_filter: str | None = None,
    open_rows: Iterable[str] | None = None,
    now: datetime | None = None,
) -> str:
    """Draws ``source`` and gives its SVG. ``render`` describes the options and the errors."""
    return render(
        source,
        svg_id=svg_id,
        output=output,
        look=look,
        site_config=site_config,
        allow_remote_images=allow_remote_images,
        state=state,
        data=data,
        collapsed_groups=collapsed_groups,
        focus=focus,
        level_page=level_page,
        level_filter=level_filter,
        open_rows=open_rows,
        now=now,
    ).svg


def render(
    source: str,
    *,
    svg_id: str | None = None,
    output: Literal["stylesheet", "attributes"] | None = None,
    look: str | None = None,
    site_config: Mapping[str, Any] | None = None,
    allow_remote_images: bool | None = None,
    state: str | None = None,
    data: Mapping[str, Any] | None = None,
    collapsed_groups: Iterable[str] | None = None,
    focus: str | None = None,
    level_page: int | None = None,
    level_filter: str | None = None,
    open_rows: Iterable[str] | None = None,
    now: datetime | None = None,
) -> Rendered:
    """Draws ``source`` and gives its SVG with the warnings of the drawing.

    :param svg_id: The ``id`` of the ``svg`` element, which scopes its stylesheet. Give each diagram of one page its own.
        Default: ``mermaid``.
    :param output: ``stylesheet`` holds the styles in a ``style`` element. ``attributes`` holds them on each element, for
        a viewer without CSS. Default: ``stylesheet``.
    :param look: The name of the look, such as ``calm``, ``neon``, or ``mermaid`` for mermaid.js's own drawing.
    :param site_config: The config every diagram starts from, as mermaid.js's ``initialize`` takes it.
    :param allow_remote_images: Whether the SVG may name images of the web, which its viewer then loads.
    :param state: The state a mockup is drawn in.
    :param data: A mockup's data sets by name. A value that is not a string is given as its JSON.
    :param collapsed_groups: The ids of the groups a flowchart draws collapsed.
    :param focus: The level that a diagram drawn one level at a time shows, such as an OpenAPI spec.
    :param level_page: The page of the level's rows, from 0.
    :param level_filter: The filter of the level's rows.
    :param open_rows: The rows of a data document that are open.
    :param now: The time a gantt chart draws its today marker at, with a time zone. Default: the time now.
    :raises DiagramError: The source is not a diagram STM draws, or it is past a limit.
    :raises ValueError: An option has a wrong value.
    """
    if now is not None and now.utcoffset() is None:
        raise ValueError("now has no time zone. Give it one, such as datetime.now(timezone.utc).")

    options = {
        "svgId": svg_id,
        "output": output,
        "look": look,
        "siteConfig": None if site_config is None else dict(site_config),
        "allowRemoteImages": allow_remote_images,
        "state": state,
        "data": None if data is None else {name: _data_set(value) for name, value in data.items()},
        "collapsedGroups": _texts("collapsed_groups", collapsed_groups),
        "focus": focus,
        "levelPage": level_page,
        "levelFilter": level_filter,
        "openRows": _texts("open_rows", open_rows),
        "now": None if now is None else now.isoformat(),
    }
    given = {name: value for name, value in options.items() if value is not None}
    return draw(source, json.dumps(given, allow_nan=False) if given else "")


def _data_set(value: Any) -> str:
    return value if isinstance(value, str) else json.dumps(value, allow_nan=False)


def _texts(name: str, values: Iterable[str] | None) -> list[str] | None:
    if isinstance(values, str):
        raise TypeError(f"{name} is one string. Give a list of strings.")
    return None if values is None else list(values)
