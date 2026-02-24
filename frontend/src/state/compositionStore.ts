import { create } from 'zustand';
import type { ModuleInstance, CompositionValidationResult } from '../types';
import { v4 as uuidv4 } from 'uuid';

interface CompositionState {
  compositionName: string;
  modules: ModuleInstance[];
  validation: CompositionValidationResult | null;

  setCompositionName: (name: string) => void;
  addModule: (moduleId: string, displayName: string, version: string) => void;
  removeModule: (instanceId: string) => void;
  updateParameterValues: (instanceId: string, values: Record<string, unknown>) => void;
  setValidation: (result: CompositionValidationResult | null) => void;
  reset: () => void;
}

export const useCompositionStore = create<CompositionState>((set) => ({
  compositionName: 'My Stack',
  modules: [],
  validation: null,

  setCompositionName: (name) => set({ compositionName: name }),

  addModule: (moduleId, displayName, version) =>
    set((state) => ({
      modules: [
        ...state.modules,
        {
          instanceId: uuidv4(),
          moduleId,
          displayName,
          version,
          parameterValues: {},
          position: { x: 0, y: state.modules.length * 80 },
          links: [],
        },
      ],
      validation: null,
    })),

  removeModule: (instanceId) =>
    set((state) => ({
      modules: state.modules.filter((m) => m.instanceId !== instanceId),
      validation: null,
    })),

  updateParameterValues: (instanceId, values) =>
    set((state) => ({
      modules: state.modules.map((m) =>
        m.instanceId === instanceId ? { ...m, parameterValues: { ...m.parameterValues, ...values } } : m,
      ),
      validation: null,
    })),

  setValidation: (result) => set({ validation: result }),

  reset: () => set({ compositionName: 'My Stack', modules: [], validation: null }),
}));
