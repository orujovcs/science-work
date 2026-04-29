import { useCallback, useState } from "react";

type BooleanKeyValueMap = { [key: string]: boolean };
type ModalTypeWithId = { id?: number; modalType?: string };

export function useSetIdModalToggle(modalList: BooleanKeyValueMap) {
  const [currentId, setCurrentId] = useState<number>(0);
  const [modals, setModalsTypesToggle] =
    useState<BooleanKeyValueMap>(modalList);
  const setModalsToggle = useCallback((name: string) => {
    setModalsTypesToggle((prev: BooleanKeyValueMap) => {
      return { ...prev, [name]: !prev[name] };
    });
  }, []);
  const toggleModalAndId = ({ id = 0, modalType }: ModalTypeWithId) => {
    setCurrentId(id);
    if (modalType) {
      setModalsToggle(modalType);
    }
  };

  return { currentId, modals, toggleModalAndId };
}
