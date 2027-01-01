import type { WorkspaceConfig } from '@/types/layout'
import type { SensorSnapshot } from '@/types/sensors'

export const INITIAL_MOCK_SNAPSHOT: SensorSnapshot = {
  OBC_STATE: 2,
  ALTITUDE: 0,
  SEP_1: 0,
  SEP_2: 0,
  STAGE_1_DONE: 0,
  STAGE_2_DONE: 0,
  N2_VENT_CHARGER_TEMP: 21.5,
  N2_VENT_CHARGING: 1,
  N2_VENT_CONSUMPTION: 0.42,
  TANK_WEIGHT: 12.4,
}

export const MOCK_WORKSPACE: WorkspaceConfig = {
  version: '1.0',
  title: 'SouRCE Mission Control (Mock)',
  leftBar: {
    id: 'left-bar',
    type: 'columns',
    columns: [
      {
        id: 'bb-sep-1',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'SEP_1', label: 'SEP 1' },
      },
    ],
  },
  rightBar: {
    id: 'right-bar',
    type: 'columns',
    columns: [
      {
        id: 'bb-sep-1',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'SEP_1', label: 'SEP 1' },
      },
    ],
  },
  bottomBar: {
    id: 'bottom-bar',
    type: 'columns',
    columns: [
      {
        id: 'bb-sep-1',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'SEP_1', label: 'SEP 1' },
      },
      {
        id: 'bb-sep-2',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'SEP_2', label: 'SEP 2' },
      },
      {
        id: 'bb-stage-1',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'STAGE_1_DONE', label: 'STAGE 1' },
      },
      {
        id: 'bb-stage-2',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'STAGE_2_DONE', label: 'STAGE 2' },
      },
      {
        id: 'bb-n2-charging',
        type: 'widget',
        widget: { type: 'indicator', sensorId: 'N2_VENT_CHARGING', label: 'N2 CHARGING' },
      },
    ],
  },
  views: [
    {
      id: 'flight-monitor',
      title: 'Flight monitor',
      order: 1,
      root: {
        id: 'fm-root',
        type: 'columns',
        ratio: [1, 1],
        columns: [
          {
            id: 'fm-left-stack',
            type: 'stack',
            title: 'Flight data',
            children: [
              {
                id: 'fm-obc-state',
                type: 'widget',
                widget: { type: 'sensor', sensorId: 'OBC_STATE', label: 'OBC State' },
              },
              {
                id: 'fm-altitude',
                type: 'widget',
                widget: { type: 'sensor', sensorId: 'ALTITUDE', label: 'Altitude' },
              },
            ],
          },
          {
            id: 'fm-right-grid',
            type: 'grid',
            title: 'Recovery status',
            columns: 2,
            rows: 2,
            items: [
              {
                placement: { col: 1, row: 1, w: 1, h: 1 },
                node: {
                  id: 'fm-sep-1',
                  type: 'widget',
                  widget: { type: 'indicator', sensorId: 'SEP_1', label: 'SEP 1' },
                },
              },
              {
                placement: { col: 2, row: 1, w: 1, h: 1 },
                node: {
                  id: 'fm-sep-2',
                  type: 'widget',
                  widget: { type: 'indicator', sensorId: 'SEP_2', label: 'SEP 2' },
                },
              },
              {
                placement: { col: 1, row: 2, w: 1, h: 1 },
                node: {
                  id: 'fm-stage-1',
                  type: 'widget',
                  widget: { type: 'indicator', sensorId: 'STAGE_1_DONE', label: 'Stage 1 Done' },
                },
              },
              {
                placement: { col: 2, row: 2, w: 1, h: 1 },
                node: {
                  id: 'fm-stage-2',
                  type: 'widget',
                  widget: { type: 'indicator', sensorId: 'STAGE_2_DONE', label: 'Stage 2 Done' },
                },
              },
            ],
          },
        ],
      },
    },
    {
      id: 'filling',
      title: 'Filling',
      order: 2,
      root: {
        id: 'fill-root',
        type: 'grid',
        columns: 12,
        rows: 2,
        items: [
          {
            placement: { col: 1, row: 1, w: 6, h: 1 },
            node: {
              id: 'fill-n2-temp',
              type: 'widget',
              widget: {
                type: 'sensor',
                sensorId: 'N2_VENT_CHARGER_TEMP',
                label: 'N2 Vent Charger Temp',
              },
            },
          },
          {
            placement: { col: 1, row: 2, w: 6, h: 1 },
            node: {
              id: 'fill-n2-consumption',
              type: 'widget',
              widget: {
                type: 'sensor',
                sensorId: 'N2_VENT_CONSUMPTION',
                label: 'N2 Vent Consumption',
              },
            },
          },
          {
            placement: { col: 7, row: 1, w: 6, h: 2 },
            node: {
              id: 'fill-tank-weight',
              type: 'widget',
              widget: { type: 'sensor', sensorId: 'TANK_WEIGHT', label: 'Tank Weight' },
            },
          },
        ],
      },
    },
  ],
}
