import Grid from "@mui/material/Grid2";
import { FormProvider, useForm } from "react-hook-form";
import { InputUseForm, Modal } from "src/components";
import {
  useCreateProductMutation,
  useUpdateProductMutation,
} from "src/redux/rtkquery/product";
import { ProductType } from "src/redux/types";
import { productFormSchema, ProductFormType } from "../schemas";
import { yupResolver } from "@hookform/resolvers/yup";

type ModalProps = {
  open: boolean;
  onClose: () => void;
  currentData?: ProductType;
};

function InsertProductModal({ open, onClose, currentData }: ModalProps) {
  const [createProduct] = useCreateProductMutation();
  const [updateProduct] = useUpdateProductMutation();

  const methods = useForm<ProductFormType>({
    resolver: yupResolver(productFormSchema, { stripUnknown: true }),
    values: {
      name: currentData?.name,
      description: currentData?.description,
      price: currentData?.price,
    } as ProductFormType,
  });

  const handleSubmitForm = methods.handleSubmit(async (data) => {
    if (currentData?.id) {
      await updateProduct({ id: currentData.id, ...data }).unwrap();
    } else {
      await createProduct(data).unwrap();
    }
    methods.reset();
    onClose();
  });

  const handleClose = () => {
    methods.reset();
    onClose();
  };
  return (
    <Modal
      open={open}
      onClose={handleClose}
      title={currentData ? "Məhsulu redaktə et" : "Məhsul əlavə et"}
      mainButton="Yadda Saxla"
      secondaryButton="İmtina Et"
      onClickMainButton={handleSubmitForm}
      onClickSecondaryButton={handleClose}
    >
      <FormProvider {...methods}>
        <Grid container spacing={2} direction={"column"}>
          <Grid>
            <InputUseForm name="name" label="Məhsulun adı" />
          </Grid>

          <Grid>
            <InputUseForm name="description" label="Təsvir" />
          </Grid>

          <Grid>
            <InputUseForm name="price" type="number" label="Qiymət" />
          </Grid>
        </Grid>
      </FormProvider>
    </Modal>
  );
}

export default InsertProductModal;
